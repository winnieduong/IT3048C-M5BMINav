namespace M5BMINav.Models
{
    public class BmiSession
    {
        public string Gender { get; set; } = "Male";
        public double HeightIn { get; set; } = 50;   // inches
        public double WeightLb { get; set; } = 90;   // pounds

        public double Bmi { get; set; }
        public string Category { get; set; } = "";
    }
}
