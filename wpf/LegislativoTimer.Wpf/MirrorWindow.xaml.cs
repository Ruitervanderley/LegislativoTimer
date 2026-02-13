using System.Windows;
using LegislativoTimer.Wpf.ViewModels;

namespace LegislativoTimer.Wpf;

public partial class MirrorWindow : Window
{
    public MirrorWindow(TimerViewModel timerViewModel)
    {
        InitializeComponent();
        DataContext = timerViewModel;
    }
}
