using AppMusic.View;
using AppMusic.Views;

namespace AppMusic
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("LoginPage", typeof(logginPage));
            Routing.RegisterRoute("InitialPage", typeof(innitialPage));
            
        }
    }
}
