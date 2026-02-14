using System;
using M5BMINav.Models;
using M5BMINav.Services;
using Microsoft.Maui.Graphics;

namespace M5BMINav;

public partial class TapPage : ContentPage
{
    private string _gender = "Male";

    public TapPage()
    {
        InitializeComponent();

        LblHeight.Text = ((int)Math.Round(SliderHeight.Value)).ToString();
        LblWeight.Text = ((int)Math.Round(SliderWeight.Value)).ToString();

        SetGenderUI();
    }

    private void TapMale_Tapped(object sender, TappedEventArgs e)
    {
        _gender = "Male";
        SetGenderUI();
    }

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        _gender = "Female";
        SetGenderUI();
    }

    private void SetGenderUI()
    {
        // Use MAUI Colors (NOT System.Drawing)
        var selected = Color.FromArgb("#0a0e29");
        var unselected = Color.FromArgb("#E5E7EB");

        if (_gender == "Male")
        {
            FrameMale.BorderColor = selected;
            FrameFemale.BorderColor = unselected;
            FrameMale.Opacity = 1.0;
            FrameFemale.Opacity = 0.85;
        }
        else
        {
            FrameMale.BorderColor = unselected;
            FrameFemale.BorderColor = selected;
            FrameMale.Opacity = 0.85;
            FrameFemale.Opacity = 1.0;
        }
    }

    private void SliderHeight_ValueChanged(object sender, ValueChangedEventArgs e)
        => LblHeight.Text = ((int)Math.Round(e.NewValue)).ToString();

    private void SliderWeight_ValueChanged(object sender, ValueChangedEventArgs e)
        => LblWeight.Text = ((int)Math.Round(e.NewValue)).ToString();

    private async void BtnGoToResult_Clicked(object sender, EventArgs e)
    {
        double height = SliderHeight.Value;
        double weight = SliderWeight.Value;

        if (height <= 0)
        {
            await DisplayAlert("Invalid input", "Height must be greater than 0.", "OK");
            return;
        }

        var session = new BmiSession
        {
            Gender = _gender,
            HeightIn = height,
            WeightLb = weight
        };

        session.Bmi = BmiService.CalculateBmi(session.WeightLb, session.HeightIn);
        session.Category = BmiService.GetCategory(session.Gender, session.Bmi);

        await Navigation.PushAsync(new BmiResultPage(session));
    }
}
