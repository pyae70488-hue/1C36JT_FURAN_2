using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _1C36JT_FURAN_Calculator
{ 
    
        public partial class MainWindow : Window
        {
            double firstNumber = 0;
            double secondNumber = 0;
            string operation = "";

            public MainWindow()
            {
                InitializeComponent();
            }

            // Number Button + Backspace
            private void Button_Click(object sender, RoutedEventArgs e)
            {
                Button btn = (Button)sender;

                if (btn == clear)
                {
                    if (textblock.Text.Length > 0)
                    {
                        textblock.Text = textblock.Text.Remove(textblock.Text.Length - 1);
                    }
                }
                else
                {
                    textblock.Text += btn.Content.ToString().Trim();
                }
            }

            // +
            private void Button_PlusClick(object sender, RoutedEventArgs e)
            {
                firstNumber = Convert.ToDouble(textblock.Text);
                operation = "+";
                textblock.Text = "";
            }

            // -
            private void Button_MinusClick(object sender, RoutedEventArgs e)
            {
                firstNumber = Convert.ToDouble(textblock.Text);
                operation = "-";
                textblock.Text = "";
            }

            // ×
            private void Button_CrossClick(object sender, RoutedEventArgs e)
            {
                firstNumber = Convert.ToDouble(textblock.Text);
                operation = "×";
                textblock.Text = "";
            }

            // ÷
            private void Button_DivideClick(object sender, RoutedEventArgs e)
            {
                firstNumber = Convert.ToDouble(textblock.Text);
                operation = "÷";
                textblock.Text = "";
            }

            // =
            private void btnEqual_Click(object sender, RoutedEventArgs e)
            {
                secondNumber = Convert.ToDouble(textblock.Text);

                if (operation == "+")
                {
                    textblock.Text = (firstNumber + secondNumber).ToString();
                }
                else if (operation == "-")
                {
                    textblock.Text = (firstNumber - secondNumber).ToString();
                }
                else if (operation == "×")
                {
                    textblock.Text = (firstNumber * secondNumber).ToString();
                }
                else if (operation == "÷")
                {
                    if (secondNumber == 0)
                    {
                        textblock.Text = "Error";
                    }
                    else
                    {
                        textblock.Text = (firstNumber / secondNumber).ToString();
                    }
                }
            }
        }
    

}