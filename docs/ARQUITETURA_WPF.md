# Arquitetura WPF (proposta)

## Stack
- WPF (.NET 8)
- MVVM
- Microsoft.Data.Sqlite
- BCrypt.Net-Next
- Serilog

## Estrutura sugerida
- App/
  - App.xaml, App.xaml.cs
- Views/
  - LoginView.xaml
  - MenuView.xaml
  - TimerView.xaml
  - ConfigView.xaml
  - UsersView.xaml
- ViewModels/
  - LoginViewModel
  - MenuViewModel
  - TimerViewModel
  - ConfigViewModel
  - UsersViewModel
- Services/
  - TimerService (Stopwatch)
  - AudioService (SoundPlayer/NAudio)
  - DatabaseService (SQLite)
  - LicenseService
  - SettingsService
- Models/
  - User
  - License
  - Settings
- Utils/
  - RelayCommand
  - Converters

## Timer (precisao)
- Use Stopwatch para calcular tempo restante.
- Atualize UI com DispatcherTimer (100ms) mas derive tempo do Stopwatch.
- Quando tempo chegar a zero: som + bloqueio de acoes.

## Audio
- WAV com SoundPlayer (simples) ou NAudio (mais robusto).

## Multi-tela
- Se usar HDMI splitter, basta fullscreen na tela principal.
- Se precisar duplicar janela, abrir 2a Window com TimerView.
