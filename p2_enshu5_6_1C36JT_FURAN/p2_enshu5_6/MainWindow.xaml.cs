using System.Reflection.PortableExecutable;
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

namespace p2_enshu5_6;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void RegistButton_Click(object sender, RoutedEventArgs e)
    {
        // 接続文字列を準備する
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\pyae7\source\repos\p2_enshu5_6\p2_enshu5_6\Database1.mdf;Integrated Security=True";

        // SQL文を準備する
        using (SqlConnection connection = new SqlConnection())
        {
            connection.ConnectionString = connectionString;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = "SELECT * FROM Item WHERE Id=@Id";
                command.Parameters.Add("@Id", System.Data.SqlDbType.Int);
                command.Parameters["@Id"].Value = idTextBox.Text;

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if(reader.HasRows)
                    {
                       reader.Read();
                        
                        string name=reader.GetString(1);
                        int buyingprice=reader.GetInt32(2);
                        int sellingprice=reader.GetInt32(3);

                        NameTextBlock.Text = name;
                        BuyingPriceTextBlock.Text = buyingprice.ToString();
                        SellingPriceTextBlock.Text = sellingprice.ToString();
                    }
                    else
                    {
                        MessageBox.Show("データが見つかりませんでした。");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}