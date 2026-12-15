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
using Microsoft.Data.SqlClient;

namespace p2_enshu5_1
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

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\pyae7\source\repos\p2_enshu5_1\p2_enshu5_1\userDB.mdf;Integrated Security=True";
                try
                {
                    conn.Open();
                    DBTextBlock.Text = ("データベースに接続しました.");
                }
                catch (Exception ex)
                {
                    DBTextBlock.Text = ("データベースに接続できませんでした。");
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}