using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using ExposureUnnoticed2.Scripts.Base;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace SkilldiezRus
{
    [BepInPlugin("com.skilldiez.manaka.ru", "SkilldiezRus", "1.1.0")]
    public sealed class SkilldiezRusPlugin : BasePlugin
    {
        internal static ManualLogSource Logger = null!;
        private static readonly Dictionary<string, string> Ru = new(StringComparer.Ordinal);
        private static string _lastDumpSignature = string.Empty;

        // IL2CPP array layout: Il2CppObject(16) + bounds ptr(8) + max_length(8) => elements at +0x20
        private const int ArrayDataOffset = 0x20;

        public override void Load()
        {
            Logger = base.Log;

            var dir = Path.Combine(Paths.PluginPath, "SkilldiezRus");
            Directory.CreateDirectory(dir);
            var transPath = Path.Combine(dir, "ru.json");
            if (File.Exists(transPath))
            {
                try
                {
                    var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(transPath));
                    if (loaded != null)
                        foreach (var kv in loaded)
                            Ru[kv.Key] = kv.Value;
                    Logger.LogInfo($"[SkilldiezRus] translations loaded: {Ru.Count}");
                }
                catch (Exception e)
                {
                    Logger.LogError($"[SkilldiezRus] ru.json parse error: {e.Message}");
                }
            }

            var harmony = new Harmony("com.skilldiez.manaka.ru");
            harmony.Patch(
                AccessTools.Method(typeof(Localizer), nameof(Localizer.LoadLocalizeDataIfNot)),
                postfix: new HarmonyMethod(typeof(LocalizerPatch), nameof(LocalizerPatch.AfterLoad)));

            // The setter is an IL2CPP field accessor and cannot be patched, but try anyway
            // in case a future BepInEx/Il2CppInterop build supports it.
            try
            {
                var setter = AccessTools.Method(typeof(Localizer), "set_localizeData");
                if (setter != null)
                    harmony.Patch(setter, postfix: new HarmonyMethod(typeof(LocalizerPatch), nameof(LocalizerPatch.AfterSet)));
            }
            catch (Exception e)
            {
                Logger.LogInfo($"[SkilldiezRus] set_localizeData patch skipped (expected): {e.GetType().Name}");
            }

            Logger.LogInfo("[SkilldiezRus] plugin loaded (v1.1.0, GC-safe array writes)");
        }

        internal static void Process()
        {
            try
            {
                var dict = Localizer.localizeData;
                if (dict == null)
                    return;

                Dump(dict);
                Apply(dict);
                if (File.Exists(Path.Combine(Paths.PluginPath, "SkilldiezRus", "selftest")))
                    SelfTest(dict);
            }
            catch (Exception e)
            {
                Logger.LogError($"[SkilldiezRus] Process error: {e}");
            }
        }

        private static unsafe void Apply(Il2CppSystem.Collections.Generic.Dictionary<string, Il2CppStringArray> dict)
        {
            if (Ru.Count == 0)
                return;

            int applied = 0, slots = 0, missing = 0;
            foreach (var kv in dict)
            {
                if (!Ru.TryGetValue(kv.Key, out var ru) || ru == null)
                {
                    missing++;
                    continue;
                }

                var arr = kv.Value;
                if (arr == null)
                    continue;

                var arrPtr = arr.Pointer;
                var len = arr.Length;
                for (var i = 0; i < len; i++)
                {
                    // Convert managed -> il2cpp string (allocates on the il2cpp heap).
                    var strPtr = IL2CPP.ManagedStringToIl2Cpp(ru);
                    if (strPtr == IntPtr.Zero)
                        continue;

                    // 1) Root the string permanently so the collector can never free it.
                    //    (Freed refs inside il2cpp arrays were the cause of the 0xC0000005 crash.)
                    IL2CPP.il2cpp_gchandle_new(strPtr, false);

                    // 2) Store it with a proper GC write barrier (incremental GC requires it).
                    var slot = IntPtr.Add(arrPtr, ArrayDataOffset + i * IntPtr.Size);
                    try
                    {
                        IL2CPP.il2cpp_gc_wbarrier_set_field(arrPtr, slot, strPtr);
                    }
                    catch
                    {
                        // Fallback: plain pointer write (safe because the handle above keeps it alive).
                        *(IntPtr*)slot = strPtr;
                    }

                    slots++;
                }
                applied++;
            }

            if (applied > 0)
                Logger.LogInfo($"[SkilldiezRus] applied {applied} translations ({slots} language slots)");
            if (missing > 0)
                Logger.LogInfo($"[SkilldiezRus] {missing} game keys have no translation (left as-is)");
        }

        /// <summary>
        /// Diagnostic: forces a full il2cpp GC and then reads every translated slot back
        /// (both directly and through Localizer.Trans, i.e. the same path the game uses).
        /// If any il2cpp string reference had been collected, this would crash here instead.
        /// Only runs when the file "selftest" exists next to the plugin.
        /// </summary>
        private static void SelfTest(Il2CppSystem.Collections.Generic.Dictionary<string, Il2CppStringArray> dict)
        {
            try
            {
                Logger.LogInfo("[SkilldiezRus] selftest: forcing full GC...");
                IL2CPP.il2cpp_gc_collect(0);

                int ok = 0, bad = 0, transOk = 0, transBad = 0, transDiff = 0;
                foreach (var kv in dict)
                {
                    if (!Ru.TryGetValue(kv.Key, out var ru) || kv.Value == null)
                        continue;

                    for (var i = 0; i < kv.Value.Length; i++)
                    {
                        var got = kv.Value[i]; // dereferences the stored il2cpp string pointer
                        if (got == ru) ok++;
                        else
                        {
                            bad++;
                            if (bad <= 5)
                                Logger.LogError($"[SkilldiezRus] selftest direct mismatch {kv.Key}[{i}]: {got ?? "<null>"} != {ru}");
                        }
                    }

                    var t = Localizer.Trans(kv.Key); // goes through String.Replace like the UI does
                    if (t == null)
                    {
                        transBad++;
                        if (transBad <= 5)
                            Logger.LogError($"[SkilldiezRus] selftest Trans returned null for {kv.Key}");
                    }
                    else if (t != ru)
                    {
                        transDiff++;
                        if (transDiff <= 5)
                            Logger.LogInfo($"[SkilldiezRus] selftest Trans differs (expected for tags) {kv.Key}: {t}");
                    }
                    else transOk++;
                }
                Logger.LogInfo($"[SkilldiezRus] selftest done: direct ok={ok} bad={bad}, Trans ok={transOk} null={transBad} differs={transDiff}");
            }
            catch (Exception e)
            {
                Logger.LogError($"[SkilldiezRus] selftest error: {e}");
            }
        }

        private static void Dump(Il2CppSystem.Collections.Generic.Dictionary<string, Il2CppStringArray> dict)
        {
            try
            {
                var dir = Path.Combine(Paths.PluginPath, "SkilldiezRus");
                var sb = new System.Text.StringBuilder();
                sb.Append('{');
                var first = true;
                foreach (var kv in dict)
                {
                    if (!first) sb.Append(',');
                    first = false;
                    sb.Append(JsonSerializer.Serialize(kv.Key));
                    sb.Append(":[");
                    var arr = kv.Value;
                    for (var i = 0; i < arr.Length; i++)
                    {
                        if (i > 0) sb.Append(',');
                        sb.Append(JsonSerializer.Serialize(arr[i] == null ? null : arr[i].ToString()));
                    }
                    sb.Append(']');
                }
                sb.Append('}');

                var json = sb.ToString();
                if (json == _lastDumpSignature)
                    return;
                _lastDumpSignature = json;

                var file = Path.Combine(dir, $"dump_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                File.WriteAllText(file, json);
                File.WriteAllText(Path.Combine(dir, "dump_latest.json"), json);
                Logger.LogInfo($"[SkilldiezRus] dumped {dict.Count} keys -> {file}");
            }
            catch (Exception e)
            {
                Logger.LogError($"[SkilldiezRus] dump error: {e.Message}");
            }
        }
    }

    internal static class LocalizerPatch
    {
        public static void AfterLoad() => SkilldiezRusPlugin.Process();
        public static void AfterSet() => SkilldiezRusPlugin.Process();
    }
}
