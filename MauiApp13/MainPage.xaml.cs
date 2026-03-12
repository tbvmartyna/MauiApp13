using Microsoft.Maui.ApplicationModel.Communication;

namespace MauiApp13
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }

        private void OnEmailTextChanged(object? sender, TextChangedEventArgs e)
        {
            string email = e.NewTextValue ?? string.Empty;
            bool isValid = !string.IsNullOrWhiteSpace(email) && email.Contains('@') && email.Contains('.');
            EmailErrorLabel.IsVisible = !isValid;

        }
        private void OnLoginClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(email) && email.Contains('@') && email.Contains('.'))
            { 
                
                DisplayAlert("Success", "Email is valid!", "OK");
            }
            else
            {
                DisplayAlert("Error", "Please enter a valid email address.", "OK");
            }
        }
    }
}
