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

namespace 演習課題10_2_1C36JT_FURAN
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int n;
            txtblock.Text = "";
            if (int.TryParse(txtbox.Text, out n))
            {
                for(int  i = 0; i < n; i++)
                {
                    txtblock.Text += "★";
                }
            }
        }
    }
}