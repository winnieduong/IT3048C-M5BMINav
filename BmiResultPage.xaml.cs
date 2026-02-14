using System;
using M5BMINav.Models;

namespace M5BMINav;

public partial class BmiResultPage : ContentPage
{
    private readonly BmiSession _session;

    public BmiResultPage(BmiSession session)
    {
        InitializeComponent();
        _session = session;

        Render();
    }

    private void Render()
    {
        LblSummary.Text = $"BMI: {_session.Bmi:F1}  •  Category: {_session.Category}";
        LblDetails.Text =
            $"Gender: {_session.Gender}\n" +
            $"Height: {_session.HeightIn:F0} in\n" +
            $"Weight: {_session.WeightLb:F0} lb\n\n" +
            $"Note: Category thresholds vary by gender in this app.";
    }

    private async void BtnGoToRecs_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HealthRecommendationsPage(_session));
    }

    private async void BtnBackToInput_Clicked(object sender, EventArgs e)
    {
        // Return to Page 1
        await Navigation.PopAsync();
    }
}
