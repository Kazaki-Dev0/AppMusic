using AppMusic.Views;

namespace AppMusic.View;

public partial class innitialPage : ContentPage
{
	public innitialPage()
	{
		InitializeComponent();


    }
    
        private async void OnLoginWithPasswordClicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync("LoginPage");
    }
    

}