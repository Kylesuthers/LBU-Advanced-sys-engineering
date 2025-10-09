using System;
using System.Windows.Forms;

namespace week1Tasksapp
{
    internal class Program
    {
        private static string bmiBand;

        [STAThread]
        static void Main(string[] args)
        {
            MessageBox.Show("You are about to take a BMI measurement test", "Title",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            while (true)
            {
                Console.Write("Enter your weight in kilograms: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Enter your height in meters: ");
                double height = double.Parse(Console.ReadLine());

                Console.Write("Enter your Gender : M = Male F = Female: ");
                string gender = Console.ReadLine();

                double bmi = weight / (height * height);

                if (gender == "F")
                {
                    if (bmi < 17.5) bmiBand = "Severely underweight";
                    else if (bmi < 19.1) bmiBand = "Underweight";
                    else if (bmi < 25.8) bmiBand = "In normal range";
                    else if (bmi < 27.3) bmiBand = "Marginally overweight";
                    else if (bmi < 32.3) bmiBand = "Overweight";
                    else if (bmi < 35) bmiBand = "Very overweight or obese";
                    else if (bmi < 40) bmiBand = "Severely obese";
                    else if (bmi < 50) bmiBand = "Morbidly obese";
                    else if (bmi < 60) bmiBand = "Super obese";
                    else bmiBand = "Extremely obese";
                }
                else if (gender == "M")
                {
                    if (bmi < 18.5) bmiBand = "Severely underweight";
                    else if (bmi < 20.7) bmiBand = "Underweight";
                    else if (bmi < 26.4) bmiBand = "In normal range";
                    else if (bmi < 27.8) bmiBand = "Marginally overweight";
                    else if (bmi < 31.1) bmiBand = "Overweight";
                    else if (bmi < 35) bmiBand = "Very overweight or obese";
                    else if (bmi < 40) bmiBand = "Severely obese";
                    else if (bmi < 50) bmiBand = "Morbidly obese";
                    else if (bmi < 60) bmiBand = "Super obese";
                    else bmiBand = "Extremely obese";
                }

                Console.WriteLine($"Your BMI is {bmi:F2}. Category: {bmiBand}");

                Console.Write("enter another measurement? (Y/N): ");
                string again = Console.ReadLine();
                if (!again.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            }
        }
    }
}
