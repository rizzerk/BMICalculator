namespace BMICalculator;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
    
    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(HeightEntry.Text, out double heightCm) || heightCm <= 0)
        {
            await DisplayAlert("Invalid Input", "Please enter a valid height in cm.", "OK");
            return;
        }

        if (!double.TryParse(WeightEntry.Text, out double weightKg) || weightKg <= 0)
        {
            await DisplayAlert("Invalid Input", "Please enter a valid weight in kg.", "OK");
            return;
        }

        double heightM = heightCm / 100.0;
        double bmi = weightKg / (heightM * heightM);

        await Navigation.PushAsync(new ResultPage(bmi));
    }
    
}