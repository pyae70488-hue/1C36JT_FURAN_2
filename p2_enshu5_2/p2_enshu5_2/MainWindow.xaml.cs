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

namespace p2_enshu5_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\pyae7\source\repos\p2_enshu5_2\p2_enshu5_2\tbl01.mdf;Integrated Security=True";
                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = "SELECT*FROM [Name Table] WHERE ID = ''";
                    command.Connection = conn;

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                DBTextBlock.Text = "入力されたIDは登録のみです.";
                            }
                            else
                            {
                                DBTextBlock.Text = "入力されたIDは登録されていません.";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        DBTextBlock.Text = "DB接続に失敗しました。";
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
    }
}