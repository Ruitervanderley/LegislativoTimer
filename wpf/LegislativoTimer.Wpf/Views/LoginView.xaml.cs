using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using LegislativoTimer.Wpf.ViewModels;

namespace LegislativoTimer.Wpf.Views;

public partial class LoginView : System.Windows.Controls.UserControl
{
    public LoginView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && vm.RememberMe && !string.IsNullOrEmpty(vm.Password))
            PasswordBox.Password = vm.Password;
    }

    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && sender is PasswordBox pb)
            vm.Password = pb.Password;
    }

    private void Field_GotFocus(object sender, RoutedEventArgs e)
    {
        var parent = sender is DependencyObject d ? VisualTreeHelper.GetParent(d) as Border : null;
        if (parent != null)
        {
            var brush = parent.BorderBrush as SolidColorBrush;
            if (brush is { IsFrozen: true })
            {
                brush = brush.Clone();
                parent.BorderBrush = brush;
            }
            brush?.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(
                System.Windows.Media.Color.FromRgb(0x60, 0xA5, 0xFA), TimeSpan.FromMilliseconds(180))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
            parent.BeginAnimation(Border.BorderThicknessProperty, new ThicknessAnimation(
                new Thickness(2), TimeSpan.FromMilliseconds(150))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
        }
    }

    private void Field_LostFocus(object sender, RoutedEventArgs e)
    {
        var parent = sender is DependencyObject d ? VisualTreeHelper.GetParent(d) as Border : null;
        if (parent != null)
        {
            var brush = parent.BorderBrush as SolidColorBrush;
            if (brush is { IsFrozen: true })
            {
                brush = brush.Clone();
                parent.BorderBrush = brush;
            }
            brush?.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(
                System.Windows.Media.Color.FromRgb(0x4A, 0x55, 0x68), TimeSpan.FromMilliseconds(200))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
            parent.BeginAnimation(Border.BorderThicknessProperty, new ThicknessAnimation(
                new Thickness(1), TimeSpan.FromMilliseconds(150))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
        }
    }
}
