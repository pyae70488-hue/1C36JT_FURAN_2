using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using p2_renshu8_1;
using p2_renshu8_1.Models;

namespace p2_renshu8_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            listBox_Refresh();
        }

        private void listBox_Refresh()
        {
            throw new NotImplementedException();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = txtProductName.Text;
            int price = int.Parse(txtPrice.Text);

            Item item = new Item();
            item.ItemName = name;
            item.ItemPrice = price;
        }
    }
}