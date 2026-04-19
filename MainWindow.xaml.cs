using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace password_analyzer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void check_pass(object sender, TextChangedEventArgs e)
        {
            TextBox box = sender as TextBox;
            string value = box.Text;

            if (string.IsNullOrEmpty(value))
            {
                opinion.Text = "";
                return;
            }

            int length = value.Length;
            int lower = 0;
            int upper = 0;
            int digits = 0;
            int special = 0;
            string specialChars = "!@#$%^&*()_+-=?>/.<'\"";

            foreach (char c in value)
            {
                if (char.IsLower(c))
                    lower++;
                else if (char.IsUpper(c))
                    upper++;
                else if (char.IsDigit(c))
                    digits++;
                else if (specialChars.Contains(c))
                    special++;
            }

            // Determine charset size
            int charsetSize = 0;
            if (lower > 0)
                charsetSize += 26;
            if (upper > 0) 
                charsetSize += 26;
            if (digits > 0) 
                charsetSize += 10;
            if (special > 0)
                charsetSize += specialChars.Length;

            // Entropy calculation
            double entropy = length > 0 && charsetSize > 0 ? Math.Log(Math.Pow(charsetSize, length), 2) : 0;

            // Build opinion
            List<string> notes = new List<string>();
            if (length < 8)
                notes.Add("too short");
            if (upper == 0)
                notes.Add("no uppercase letters");
            if (lower == 0) 
                notes.Add("no lowercase letters");
            if (digits == 0)
                notes.Add("no digits");
            if (special == 0) 
                notes.Add("no special characters");

            string strength = "";
            if (entropy < 40)
                strength = "weak";
            else if (entropy < 60)
                strength = "medium";
            else if (entropy < 80)
                strength = "strong";
            else 
                strength = "very strong";

            opinion.Text = $"password is {strength} ({Math.Round(entropy, 1)} bits)";
            if (notes.Count > 0)
                opinion.Text += " — issues: " + string.Join(", ", notes);
            double guessesPerSecond = 9e9;//9*10^9
            double combinations = Math.Pow(2, entropy);
            double seconds = combinations / guessesPerSecond;
            seconds = Math.Round(seconds);
            string timeStr;
            if (seconds < 60)
                timeStr = $"{Math.Round(seconds, 1)} seconds";
            else if (seconds < 3600)
                timeStr = $"{Math.Round(seconds / 60, 1)} minutes";
            else if (seconds < 86400)
                timeStr = $"{Math.Round(seconds / 3600, 1)} hours";
            else if (seconds < 604800)
                timeStr = $"{Math.Round(seconds / 86400, 1)} days";
            else if (seconds < 2592000) // ≈30 days
                timeStr = $"{Math.Round(seconds / 604800, 1)} weeks";
            else if (seconds < 31536000) // ≈1 year
                timeStr = $"{Math.Round(seconds / 2592000, 1)} months";
            else if (seconds < 3153600000) // ≈100 years
                timeStr = $"{Math.Round(seconds / 31536000, 1)} years";
            else
                timeStr = $"{Math.Round(seconds / 3153600000, 1)} centuries";

            opinion.Text += "\nbrute force time to crack password: " + timeStr;
        }
    }
}
