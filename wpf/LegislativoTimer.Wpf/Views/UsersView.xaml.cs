using System.Windows.Controls;
using LegislativoTimer.Wpf.ViewModels;

namespace LegislativoTimer.Wpf.Views;

public partial class UsersView : System.Windows.Controls.UserControl
{
    public UsersView()
    {
        InitializeComponent();
    }

    private void OnNewPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UsersViewModel vm && sender is PasswordBox pb)
        {
            vm.NewPassword = pb.Password;
        }
    }

    private void OnResetPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UsersViewModel vm && sender is PasswordBox pb)
        {
            vm.ResetPassword = pb.Password;
        }
    }
}
