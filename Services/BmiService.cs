using System;

namespace M5BMINav.Services
{
    public static class BmiService
    {
        public static double CalculateBmi(double weightLb, double heightIn)
        {
            if (heightIn <= 0) return 0;
            return (weightLb * 703.0) / Math.Pow(heightIn, 2);
        }

        public static string GetCategory(string gender, double bmi)
        {
            // Gender-based thresholds (as required)
            if (string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase))
            {
                if (bmi < 18.5) return "Underweight";
                if (bmi < 25.0) return "Normal weight";
                if (bmi < 30.0) return "Overweight";
                return "Obese";
            }
            else
            {
                if (bmi < 18.0) return "Underweight";
                if (bmi < 24.0) return "Normal weight";
                if (bmi < 29.0) return "Overweight";
                return "Obese";
            }
        }

        public static string GetRecommendation(string gender, string category)
        {
            // Personalized: keep core advice + add small gender-specific notes
            bool male = string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase);

            return category switch
            {
                "Underweight" =>
                    "• Increase calorie intake with nutrient-rich foods (nuts, lean protein, whole grains).\n" +
                    "• Strength training 2–3x/week to build muscle.\n" +
                    (male
                        ? "• Consider tracking protein intake to support lean mass."
                        : "• If fatigue/irregular cycles occur, consider talking to a clinician."),

                "Normal weight" =>
                    "• Maintain a balanced diet (protein, healthy fats, fiber).\n" +
                    "• Stay active ~150 minutes/week + 2 days strength.\n" +
                    (male
                        ? "• Include cardio + resistance for heart health and strength."
                        : "• Include strength training to support bone health."),

                "Overweight" =>
                    "• Reduce processed foods; focus on portion control.\n" +
                    "• Do regular aerobic exercise + strength training.\n" +
                    (male
                        ? "• Watch liquid calories; add steps daily (walks)."
                        : "• Prioritize sleep and stress management to support healthy habits."),

                "Obese" =>
                    "• Consider consulting a doctor for a personalized plan.\n" +
                    "• Start with low-impact exercise (walking, cycling).\n" +
                    "• Follow a structured meal plan; build consistent routines.\n" +
                    (male
                        ? "• Monitor blood pressure/cholesterol regularly."
                        : "• Discuss metabolic/thyroid factors if weight changes are unexplained."),

                _ => "No recommendation available."
            };
        }
    }
}
