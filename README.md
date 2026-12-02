<div align="center">

<img src="docs/banner.png" alt="Skilldiez Rus — русский перевод Secret Flasher Manaka" width="100%">

# Skilldiez Rus

**Полный русский перевод игры Secret Flasher Manaka v1.07**

[![Release](https://img.shields.io/github/v/release/skilldiez/Secret-Flasher-Manaka-Rus?style=for-the-badge&label=%D1%80%D0%B5%D0%BB%D0%B8%D0%B7&color=2ea043)](../../releases/latest)
[![Downloads](https://img.shields.io/github/downloads/skilldiez/Secret-Flasher-Manaka-Rus/total?style=for-the-badge&label=%D1%81%D0%BA%D0%B0%D1%87%D0%B0%D0%BB%D0%B8&color=0969da)](../../releases)
[![License](https://img.shields.io/badge/%D0%BB%D0%B8%D1%86%D0%B5%D0%BD%D0%B7%D0%B8%D1%8F-MIT-blue?style=for-the-badge)](LICENSE)
[![Game](https://img.shields.io/badge/%D0%B8%D0%B3%D1%80%D0%B0-v1.07-orange?style=for-the-badge)](#требования)

[**Скачать**](../../releases/latest) · [Установка](#-установка) · [Что переведено](#-что-переведено) · [FAQ](#-частые-вопросы) · [Сборка](#-сборка-из-исходников)

</div>

---

Переведено **1183 строки**: весь интерфейс, меню и настройки, предметы, костюмы и косплей,
причёски, миссии и ранги, навыки, обучение, подсказки управления, диалоги NPC и сцены.

> [!IMPORTANT]
> Перевод работает при **любом** языке, выбранном в настройках игры. Плагин подменяет все пять
> языковых слотов сразу — переключать язык ради русского **не нужно**.

<div align="center">
<img src="docs/screenshot.png" alt="Интерфейс игры на русском" width="85%">
<br><sub>Интерфейс игры после установки русификатора</sub>
</div>

---

## 🚀 Быстрый старт

Нужен только рабочий BepInEx 6 для IL2CPP. Если он уже стоит — хватит одного шага.

| # | Что сделать |
|---|---|
| 1  | Скачай `SkilldiezRus-*.zip` со страницы [**Releases**](../../releases/latest) |
| 2  | Распакуй архив **в папку с игрой** (туда, где лежит `SecretFlasherManaka.exe`) |
| 3  | Запусти игру |

Всё. Ничего настраивать и включать не надо.

---

## 📥 Установка

### Шаг 1. BepInEx 6 (IL2CPP)

Если BepInEx ещё не установлен:

1. Скачай `BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.*.zip` со
   [**builds.bepinex.dev**](https://builds.bepinex.dev/projects/bepinex_be).
2. Распакуй в папку с игрой, рядом с `SecretFlasherManaka.exe`.
3. **Запусти игру и закрой её.** BepInEx создаст `BepInEx\interop\` — из этих сборок плагин
   берёт типы игры. Без этого шага плагин не загрузится.

### Шаг 2. Русификатор

Распакуй архив релиза в папку с игрой. Должно получиться так:

```text
Secret Flasher Manaka\
├── SecretFlasherManaka.exe
└── BepInEx\
    ├── core\
    ├── interop\                 ← появляется после первого запуска с BepInEx
    └── plugins\
        └── SkilldiezRus\
            ├── SkilldiezRus.dll
            └── ru.json
```

### Шаг 3. Проверка

Запусти игру. В файле `BepInEx\LogOutput.log` должны быть строки:

```text
[Info   :SkilldiezRus] [SkilldiezRus] translations loaded: 1183
[Info   :SkilldiezRus] [SkilldiezRus] applied 1183 translations (5915 language slots)
```

Если они есть — перевод применён.

### Удаление

Удали папку `BepInEx\plugins\SkilldiezRus`. Игра вернётся к оригинальным языкам.

---

## ✅ Что переведено

| Раздел | Примеры |
|---|---|
| **Интерфейс** | главное меню, пауза, системное меню, HUD, уведомления, подтверждения |
| **Настройки** | графика, звук, управление, переназначение клавиш, все подписи и подсказки |
| **Предметы** | названия и описания, магазины, инвентарь |
| **Внешний вид** | костюмы, косплей, причёски, аксессуары |
| **Прогресс** | миссии, ранги, награды, условия выполнения |
| **Навыки** | названия и описания, эффекты |
| **Обучение** | все туториалы и подсказки управления |
| **Диалоги** | реплики NPC и текст сцен |

Технические теги `<n>` (перенос строки) и плейсхолдеры `{0}…{3}` сохранены как в оригинале —
игра подставляет их сама, поэтому форматирование и подстановка клавиш не ломаются.

<details>
<summary><b>Что осталось без перевода и почему</b></summary>

<br>

- **Текст на текстурах и в префабах** — надписи на вывесках, плакатах и моделях вшиты в ассеты
  игры и идут мимо системы локализации. Их можно заменить только правкой самих ассетов.
- **Служебный ключ `key`** — это заголовок TSV-таблицы (`ja|en|sc|tc|ko`), а не строка в игре.
- **Названия клавиш** (`W`, `Shift`, `Esc`) — берутся из системы ввода, а не из таблицы.

Если видишь непереведённый текст — [создай issue](../../issues/new/choose) со скриншотом.

</details>

---

## Требования

| | |
|---|---|
| **Игра** | Secret Flasher Manaka **v1.07** (Unity 2022.3.40f1, IL2CPP, x64) |
| **Загрузчик** | BepInEx **6.0.0-be.735** или новее, сборка **IL2CPP, x64** |
| **ОС** | Windows 10 / 11 x64 |

Другие версии игры не тестировались: таблица локализации может отличаться, и часть строк
останется непереведённой. Ставь на свой страх и риск — и лучше сделай бэкап сейвов.

---

## ❓ Частые вопросы

<details>
<summary><b>Плагин не загружается, в логе нет <code>[SkilldiezRus]</code></b></summary>

<br>

1. BepInEx должен быть именно **IL2CPP**-версией (не Mono).
2. Проверь, что существует папка `BepInEx\interop\` с `Assembly-CSharp.dll`.
   Если её нет — запусти игру один раз с установленным BepInEx и закрой.
3. Убедись, что DLL и `ru.json` лежат в `BepInEx\plugins\SkilldiezRus\`, а не в корне `plugins`.

</details>

<details>
<summary><b>Текст остался на английском или японском</b></summary>

<br>

- В логе должно быть `applied 1183 translations`. Если строки нет — плагин не увидел `ru.json`.
- `ru.json` обязан лежать **рядом** с `SkilldiezRus.dll`.
- Проверь, что в `BepInEx\plugins\` нет второй копии русификатора (например, старой папки) —
  два плагина одновременно могут конфликтовать.

</details>

<details>
<summary><b>Игра падает при запуске или загрузке сейва</b></summary>

<br>

- Проверь версию игры: плагин собран под **v1.07**.
- Проверь разрядность BepInEx: нужен **x64**.
- Приложи `BepInEx\LogOutput.log` в issue — по нему видно, на каком этапе падает.

</details>

<details>
<summary><b>Нужно ли менять язык в настройках игры?</b></summary>

<br>

Нет. Плагин записывает русский текст во **все пять** языковых слотов, поэтому язык в
настройках ни на что не влияет — русский будет при любом выборе.

</details>

<details>
<summary><b>Сломает ли это сейвы?</b></summary>

<br>

Нет. Плагин меняет только текстовую таблицу в памяти, файлы сохранений не затрагиваются.
Удаление плагина возвращает оригинальные языки.

</details>

<details>
<summary><b>Как включить диагностику</b></summary>

<br>

Создай пустой файл с именем `selftest` рядом с `SkilldiezRus.dll`. При следующем запуске
плагин принудительно вызовет полный GC, перечитает все переведённые строки и вызовет
`Localizer.Trans()` для каждого ключа. Результат — в `LogOutput.log`:

```text
[SkilldiezRus] selftest done: direct ok=5915 bad=0, Trans ok=1133 null=0 differs=50
```

`differs` — это нормально: строки с тегом `<n>`, который игра заменяет на перенос строки.

</details>

---

## 🔧 Как это работает

Вся локализация игры идёт через статический класс
`ExposureUnnoticed2.Scripts.Base.Localizer`:

```csharp
static Dictionary<string, string[]> localizeData;  // ключ -> [ja, en, sc, tc, ko]
static string Trans(string key);                   // localizeData[key][lang].Replace("<n>", "\n")
```

Плагин ставит Harmony-postfix на `LoadLocalizeDataIfNot()` и после загрузки таблицы
перезаписывает **все пять** языковых слотов текстом из `ru.json`.

### Почему нельзя просто написать `array[i] = value`

Этот наивный вариант **роняет игру**. Сеттер `Il2CppStringArray` в Il2CppInterop пишет сырой
указатель **без GC write barrier**, а Unity 2022 использует инкрементальный Boehm GC: строки,
добавленные в уже просканированный массив, сборщик не видит и освобождает. В `localizeData`
остаются висячие указатели, и первый же `Trans()` падает с `0xC0000005` внутри
`String.Replace` (`GameAssembly.dll+0x1445A59`) — обычно при загрузке сейва или смене языка,
когда UI перестраивается массово.

Правильный способ, который используется здесь:

```csharp
var strPtr = IL2CPP.ManagedStringToIl2Cpp(ru);
IL2CPP.il2cpp_gchandle_new(strPtr, false);                  // укореняем строку навсегда
IL2CPP.il2cpp_gc_wbarrier_set_field(arrPtr, slot, strPtr);  // пишем с write barrier
```

> [!WARNING]
> Если делаешь форк и правишь этот код — не возвращай обычный `arr[i] = ...`.
> Это гарантированный краш, который проявляется не сразу, а через несколько минут игры.

---

## 🛠 Сборка из исходников

Нужен [.NET SDK 6.0+](https://dotnet.microsoft.com/download), игра и установленный BepInEx
(с уже сгенерированными interop-сборками).

```powershell
git clone https://github.com/skilldiez/Secret-Flasher-Manaka-Rus.git
cd Secret-Flasher-Manaka-Rus

.\build.ps1 -GameDir "D:\Games\Secret Flasher Manaka (V1.07)"
```

Результат — `dist\SkilldiezRus-<версия>.zip`, готовый к загрузке в релиз.

| Флаг | Что делает |
|---|---|
| `-GameDir "путь"` | путь к игре (или переменная окружения `SFM_GAME_DIR`) |
| `-Deploy` | сразу скопировать сборку в `BepInEx\plugins\SkilldiezRus` |
| `-NoZip` | только собрать, без архива |
| `-Configuration Debug` | отладочная сборка |

Без скрипта:

```powershell
dotnet build src\SkilldiezRus.csproj -c Release -p:GameDir="C:\Games\Secret Flasher Manaka (V1.07)"
```

---

## 📁 Структура репозитория

```text
.
├── src\
│   ├── Plugin.cs              # вся логика плагина
│   └── SkilldiezRus.csproj    # пути к игре не захардкожены
├── res\
│   └── ru.json                # 1183 перевода
├── docs\                      # баннер и скриншот для README
├── build.ps1                  # сборка + упаковка релиза
├── CHANGELOG.md
└── LICENSE
```

---

## 📄 Лицензия

- Код плагина — [MIT](LICENSE).
- Текст перевода — некоммерческая фанатская работа.
- Все права на игру и её содержимое принадлежат **SheableSoft**.
- Спасибо проектам **BepInEx** и **Il2CppInterop**.

---

<div align="center">
<sub>English: <b>Skilldiez Rus</b> is a Russian localization mod for Secret Flasher Manaka v1.07.
Requires BepInEx 6 (IL2CPP, x64). Extract the release into the game folder so that
<code>BepInEx/plugins/SkilldiezRus/{SkilldiezRus.dll, ru.json}</code> exists, then launch.
All five localization slots are replaced, so it works with any in-game language.</sub>
</div>
