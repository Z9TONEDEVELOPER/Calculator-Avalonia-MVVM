# CalculatorAvalonia

Учебный проект калькулятора на Avalonia с использованием архитектуры MVVM и ReactiveUI.

## Описание

Это простой калькулятор, реализованный на платформе Avalonia для кросс-платформенной разработки. Проект демонстрирует применение паттерна MVVM (Model-View-ViewModel) и библиотеки ReactiveUI для реактивного программирования в C#.

## Архитектура

Проект следует архитектуре MVVM:
- **Models**: Содержит модели данных, такие как `Operation.cs` для определения операций калькулятора.
- **ViewModels**: Логика представления, включая `MainWindowViewModel.cs` с командами ReactiveUI.
- **Views**: Пользовательский интерфейс, реализованный в XAML (`MainWindow.axaml`).

## Технологии

- **Avalonia**: Кросс-платформенный UI фреймворк.
- **ReactiveUI**: Библиотека для реактивного программирования и привязки команд.
- **CommunityToolkit.Mvvm**: Инструменты для MVVM, включая базовый класс ViewModel.
- **.NET 9**: Версия .NET для сборки проекта.

## Как запустить

1. Убедитесь, что у вас установлен .NET SDK 9.
2. Клонируйте репозиторий или скачайте проект.
3. В корневой папке проекта выполните команду:
   ```
   dotnet run
   ```
4. Приложение запустится и откроется окно калькулятора.

## Структура проекта

```
CalculatorAvalonia/
├── App.axaml
├── App.axaml.cs
├── CalculatorAvalonia.csproj
├── Program.cs
├── ViewLocator.cs
├── Assets/
│   └── avalonia-logo.ico
├── Models/
│   └── Operation.cs
├── ViewModels/
│   ├── MainWindowViewModel.cs
│   └── ViewModelBase.cs
└── Views/
    ├── MainWindow.axaml
    └── MainWindow.axaml.cs
```

## Зависимости

Проект использует следующие NuGet пакеты:
- Avalonia
- ReactiveUI
- CommunityToolkit.Mvvm
- Другие зависимости Avalonia (Avalonia.Desktop, Avalonia.Themes.Fluent и т.д.)

## Автор
Z9TONE

Проект создан для учебных целей.
