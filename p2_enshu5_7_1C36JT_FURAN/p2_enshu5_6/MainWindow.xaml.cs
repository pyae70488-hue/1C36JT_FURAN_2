using System.ComponentModel;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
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

    private void RegistButton_Click(object sender, RoutedEventArgs e)
    {
        string name= NameTextBox.Text;
        string buyingPriceText = BuyingPriceTextBox.Text;
        string sellingPriceText = SellingPriceTextBox.Text;

        MessageBox.Show($"Name: {name}\nBuying Price: {buyingPriceText}\nSelling Price: {sellingPriceText}", "Item Information", MessageBoxButton.OK, MessageBoxImage.Information);
        string connestionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\pyae7\source\repos\p2_enshu5_7\p2_enshu5_6\Database.mdf;Integrated Security=True";
        using (SqlConnection connection = new SqlConnection(connestionString))
        {
         connection.ConnectionString= connestionString;
            using (SqlCommand command = new SqlCommand())
            {
                command.CommandText = "INSERT INTO Item VALUES(@name,@bprice,@sprice)";
                command.Parameters.Add("@name", SqlDbType.NVarChar).Value = NameTextBox.Text;
                command.Parameters.Add("@bprice", SqlDbType.Int).Value = int.Parse(BuyingPriceTextBox.Text);
                command.Parameters.Add("@sprice", SqlDbType.Int).Value = int.Parse(SellingPriceTextBox.Text);

                command.Connection = connection;
                try
                {
                    connection.Open();
                    int recordcount = command.ExecuteNonQuery();
                    if (recordcount > 0)
                    {
                        MessageBox.Show("Item registered successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to register item.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}