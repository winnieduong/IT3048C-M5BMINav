using System;
using M5BMINav.Models;
using M5BMINav.Services;

namespace M5BMINav;

public partial class HealthRecommendationsPage : ContentPage
{
    private readonly BmiSession _session;

    public HealthRecommendationsPage(BmiSession session)
    {
        InitializeComponent();
        _session = session;

        Render();
    }

    private void Render()
    {
        LblHeader.Text = $"Gender: {_session.Gender} • BMI {_session.Bmi:F1} • {_session.Category}";
        LblRecs.Text = BmiService.GetRecommendation(_session.Gender, _session.Category);
    }

    private async void BtnBackToResult_Clicked(object sender, EventArgs e)
    {
        // Back to Page 2
        await Navigation.PopAsync();
    }

    private async void BtnBackToInput_Clicked(object sender, EventArgs e)
    {
        // Back to Page 1 (root of stack)
        await Navigation.PopToRootAsync();
    }
}
