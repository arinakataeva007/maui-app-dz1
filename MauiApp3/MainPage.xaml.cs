namespace MauiApp3;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
    
    private void OnAgeChanged(object sender, ValueChangedEventArgs e)
    {
        var age = (int)e.NewValue;

        AgeSlider.Value = age;
        AgeStepper.Value = age;
        AgeLabel.Text = age.ToString();
    }
    
    private void OnPhoneChanged(object sender, TextChangedEventArgs e)
    {
        PhoneEntry.TextColor = e.NewTextValue?.Length == 11 ? Colors.Green : Colors.Red;
    }
    
    private void OnAgreeToggled(object sender, ToggledEventArgs e)
    {
        SubmitButton.IsEnabled = e.Value;
    }
}