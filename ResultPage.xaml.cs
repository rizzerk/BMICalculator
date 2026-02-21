using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMICalculator;

public partial class ResultPage : ContentPage
{
    public ResultPage(double bmi)
    {
        InitializeComponent();

        var (category, description, color) = GetBmiCategory(bmi);

        BmiValueLabel.Text = bmi.ToString("F1");
        BmiValueLabel.TextColor = color;

        BmiCategoryLabel.Text = category;
        BmiCategoryLabel.TextColor = color;

        BmiDescriptionLabel.Text = description;
    }

    private static (string category, string description, Color color) GetBmiCategory(double bmi)
    {
        return bmi switch
        {
            < 18.5 => ("Underweight", "Consider consulting a nutritionist\nto reach a healthy weight.", Colors.SteelBlue),
            < 25.0 => ("Normal Weight", "Great job! You're within\na healthy BMI range.", Colors.SeaGreen),
            < 30.0 => ("Overweight", "Consider a balanced diet\nand regular exercise.", Colors.Orange),
            _      => ("Obese", "Please consult a doctor\nfor personalized advice.", Colors.Crimson)
        };
    }
}