using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using LegislativoTimer.Wpf.ViewModels;

namespace LegislativoTimer.Wpf.Views;

public partial class TimerView : System.Windows.Controls.UserControl
{
    private TimerViewModel? _timerVm;

    public TimerView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_timerVm != null)
            _timerVm.PropertyChanged -= OnTimerViewModelPropertyChanged;
        _timerVm = e.NewValue as TimerViewModel;
        if (_timerVm != null)
        {
            _timerVm.PropertyChanged += OnTimerViewModelPropertyChanged;
            AplicarEscalaSuave(_timerVm.ElementScale, instant: true);
        }
    }

    private void OnTimerViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(TimerViewModel.ElementScale) || _timerVm == null) return;
        AplicarEscalaSuave(_timerVm.ElementScale, instant: false);
    }

    private void AplicarEscalaSuave(double valor, bool instant)
    {
        if (ScaleTransformElement == null) return;
        valor = Math.Clamp(valor, 0.5, 1.5);
        if (instant)
        {
            ScaleTransformElement.ScaleX = valor;
            ScaleTransformElement.ScaleY = valor;
            return;
        }
        var duracao = new Duration(TimeSpan.FromMilliseconds(220));
        var ease = new QuadraticEase { EasingMode = EasingMode.EaseOut };
        var animX = new DoubleAnimation(valor, duracao) { EasingFunction = ease };
        var animY = new DoubleAnimation(valor, duracao) { EasingFunction = ease };
        ScaleTransformElement.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, animX);
        ScaleTransformElement.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, animY);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Focusable = true;
        Focus();
        PreviewKeyDown += OnPreviewKeyDown;
        Unloaded += (_, _) => PreviewKeyDown -= OnPreviewKeyDown;
        if (_timerVm != null)
            AplicarEscalaSuave(_timerVm.ElementScale, instant: true);
    }

    private void OnPreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (DataContext is not TimerViewModel vm) return;
        // Não capturar atalhos quando o usuário está editando o campo de minutos
        if (Keyboard.FocusedElement is System.Windows.Controls.TextBox) return;

        switch (e.Key)
        {
            case Key.Return:
                if (vm.StartCommand.CanExecute(null))
                {
                    vm.StartCommand.Execute(null);
                    e.Handled = true;
                }
                break;
            case Key.Space:
                if (vm.PauseCommand.CanExecute(null))
                {
                    vm.PauseCommand.Execute(null);
                    e.Handled = true;
                }
                break;
            case Key.R:
                vm.ResetCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.P:
                vm.StopCommand.Execute(null);
                e.Handled = true;
                break;
        }
    }
}
