using System.Linq.Expressions;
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

namespace 復習問題WPF_ー１_１C36JT_FURAN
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TextBlockState.Text = "お会計中";
                double totalmoney = double.Parse(tbxSum.Text);
                double totalpay = double.Parse(tbxPay.Text);
                if (totalmoney > totalpay)
                {
                    lblChanges.Content = "エラー";
                    TextBlockState.Text = "支払金額が足りません";
                }
                else
                {
                    lblChanges.Content = $"{totalpay - totalmoney}円";
                    TextBlockState.Text = "ありがとうございました";
                }
            }
            catch (FormatException)
            {
                TextBlockState.Text = "数字を入力してください";
            }
            catch (OverflowException)
            {
                TextBlockState.Text = "数値がおおきすぎです。";
            }
            catch(Exception)
            {
                TextBlockState.Text = "エラーが発生しました。";
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbxPay.Text = "";
            tbxSum.Text = "";
            TextBlockState.Text = "";
            lblChanges.Content = "おつり:";
        }
    }
}