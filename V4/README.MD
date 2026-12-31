# Український переклад Unrailed! — V4

## Встановлення

1. Закрийте гру, якщо вона запущена.
2. Якщо раніше встановлювали версію перекладу, яка модифікувала `UnrailedGame.exe`, спочатку відновіть оригінальні файли гри через Steam (див. розділ «Видалення»).
3. У бібліотеці Steam натисніть правою кнопкою миші на **Unrailed!** → **Керування** → **Переглянути локальні файли** (Browse local files).
4. Розпакуйте вміст архіву **Unrailed UA V4.zip** безпосередньо в теку гри, де знаходиться `UnrailedGame.exe`. Підтвердьте заміну файлів, якщо буде запропоновано.
5. Запустіть гру звичайним способом через Steam або безпосередньо через `UnrailedGame.exe`.
6. У налаштуваннях мови гри оберіть **English** — український переклад замінює англійський.

Якщо оновлюєте попередню збірку V4, скопіюйте весь комплект DLL разом із новою `UnrailedUA.dll`. Старі версії MonoMod і Mono.Cecil потрібно замінити.

### Вміст архіву

```text
Unrailed UA V4.zip
├── UnrailedGame.exe.config
├── UnrailedUA.dll
├── MonoMod.RuntimeDetour.dll
├── MonoMod.Utils.dll
├── MonoMod.Core.dll
├── MonoMod.Iced.dll
├── MonoMod.Backports.dll
├── MonoMod.ILHelpers.dll
├── Mono.Cecil.dll
├── Mono.Cecil.Mdb.dll
├── Mono.Cecil.Pdb.dll
├── Mono.Cecil.Rocks.dll
├── System.ValueTuple.dll
└── Content/
    ├── text.csv
    └── fonts/
        └── font.xnb
```

## Видалення

1. Закрийте гру.
2. Видаліть із теки гри такі файли українізатора:

   - `UnrailedGame.exe.config`
   - `UnrailedUA.dll`
   - `MonoMod.RuntimeDetour.dll`
   - `MonoMod.Utils.dll`
   - `MonoMod.Core.dll`
   - `MonoMod.Iced.dll`
   - `MonoMod.Backports.dll`
   - `MonoMod.ILHelpers.dll`
   - `Mono.Cecil.dll`
   - `Mono.Cecil.Mdb.dll`
   - `Mono.Cecil.Pdb.dll`
   - `Mono.Cecil.Rocks.dll`
   - `System.ValueTuple.dll`
   - `UnrailedUA-test.log` (якщо існує)
   - `Content/text.csv`

   Якщо якийсь із цих файлів використовує інша встановлена модифікація, відновіть його попередню версію замість видалення.

3. У Steam відкрийте **Unrailed!** → **Властивості** → **Встановлені файли** (Installed Files) → **Перевірити цілісність файлів гри** (Verify integrity of game files).
4. Дочекайтеся завершення перевірки. Steam відновить оригінальні файли гри, зокрема шрифт `Content/fonts/font.xnb`.

> Перевірка цілісності файлів Steam не обов'язково видаляє файли, яких немає в оригінальній грі. Тому додані файли українізатора слід видалити вручну.

## Компіляція UnrailedUA.dll із вихідного коду

Для встановлення перекладу достатньо готової DLL з архіву.

У `V4` вже є всі DLL, потрібні для компіляції та запуску. Версії пакетів NuGet для `net452` наведено нижче.

| Пакет | Версія | Файли |
| --- | --- | --- |
| [MonoMod.RuntimeDetour](https://www.nuget.org/packages/MonoMod.RuntimeDetour/25.3.6) | 25.3.6 | `MonoMod.RuntimeDetour.dll` |
| MonoMod.Utils | 25.0.14 | `MonoMod.Utils.dll` |
| MonoMod.Core | 1.3.6 | `MonoMod.Core.dll`, `MonoMod.Iced.dll` |
| MonoMod.Backports | 1.1.2 | `MonoMod.Backports.dll` |
| MonoMod.ILHelpers | 1.1.0 | `MonoMod.ILHelpers.dll` |
| Mono.Cecil | 0.11.6 | `Mono.Cecil.dll`, `Mono.Cecil.Mdb.dll`, `Mono.Cecil.Pdb.dll`, `Mono.Cecil.Rocks.dll` |
| System.ValueTuple | 4.5.0 | `System.ValueTuple.dll` |

Щоб зібрати **UnrailedUA.dll** під **.NET Framework 4.5.2** (Any CPU), відкрийте PowerShell 7 у теці `V4` на Windows. Потрібні компілятор `csc.exe` з .NET Framework 4.x, файл `UnrailedUA.cs` і наведені вище бібліотеки.


Завантажте [еталонні збірки Microsoft для .NET Framework 4.5.2](https://www.nuget.org/packages/Microsoft.NETFramework.ReferenceAssemblies.net452/1.0.3) у тимчасову теку й запустіть компілятор.

```powershell
$tmp = Join-Path $env:TEMP 'UnrailedUA-net452-1.0.3'
New-Item -ItemType Directory -Force -Path $tmp | Out-Null
$url = 'https://api.nuget.org/v3-flatcontainer/microsoft.netframework.referenceassemblies.net452/1.0.3/microsoft.netframework.referenceassemblies.net452.1.0.3.nupkg'
Invoke-WebRequest -Uri $url -OutFile "$tmp\net452.zip" -ErrorAction Stop
Expand-Archive -Path "$tmp\net452.zip" -DestinationPath $tmp -Force -ErrorAction Stop
$ref = "$tmp\build\.NETFramework\v4.5.2"
& "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" `
    /nologo /noconfig /nostdlib+ /target:library /platform:anycpu /optimize+ `
    /out:UnrailedUA.dll `
    /reference:"$ref\mscorlib.dll" `
    /reference:"$ref\System.dll" `
    /reference:"$ref\System.Core.dll" `
    /reference:Mono.Cecil.dll `
    /reference:MonoMod.Utils.dll `
    /reference:MonoMod.RuntimeDetour.dll `
    /reference:MonoMod.Core.dll `
    /reference:MonoMod.Backports.dll `
    /reference:MonoMod.ILHelpers.dll `
    /reference:System.ValueTuple.dll `
    UnrailedUA.cs
if ($LASTEXITCODE -ne 0) { throw "csc.exe ($LASTEXITCODE)" }
```

Параметри `/noconfig` і `/nostdlib+` дають змогу явно вказати системні бібліотеки версії 4.5.2. Після успішної збірки в теці `V4` з’явиться або оновиться `UnrailedUA.dll`. До архіву перекладу додайте лише файли з розділу «Вміст архіву». Еталонні збірки потрібні тільки для компіляції.


## Як це працює

Під час запуску гри .NET Framework читає `UnrailedGame.exe.config`, завантажує `UnrailedUA.dll` через механізм `AppDomainManager`, а [MonoMod.RuntimeDetour](https://monomod.dev/) перенаправляє завантаження вбудованого перекладу на зовнішній файл `Content/text.csv`. Патч виконується в оперативній пам'яті, не змінюючи `UnrailedGame.exe`.

## Усунення проблем

- Якщо переклад не завантажується, перевірте, чи вибрана мова English, чи правильно розпаковано архів та чи є в теці гри журнал `UnrailedUA-test.log`.
- Записи `Hook applied: True; valid: True` і `Game requested external CSV` в журналі (`UnrailedUA-test.log`) свідчать про застосування патча та запит зовнішнього CSV-файлу.