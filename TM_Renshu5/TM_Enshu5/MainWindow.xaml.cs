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

namespace TM_Enshu5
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

        public void btnCheck_Click(object sender, RoutedEventArgs e)
        {
            WeightChecker checker = new WeightChecker();
            txbBmi.Text = checker.CalcBmi(txtHeight.Text, txtWeight.Text);
            txbJudge.Text = checker.CalcObesity(txbBmi.Text);
        }
    }
}