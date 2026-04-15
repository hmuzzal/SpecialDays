using SpecialDays.Views;

namespace SpecialDays;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(EditDayPage), typeof(EditDayPage));
    }
}
