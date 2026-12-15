using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using _1C36JT_FURAN.Models;

namespace _1C36JT_FURAN
{
    public partial class MainWindow : Window
    {
        private int currentBalance = 0;
        public ObservableCollection<TransactionItem> HistoryList { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            HistoryList = new ObservableCollection<TransactionItem>();
            lstHistory.ItemsSource = HistoryList;

            LoadDataFromDatabase();
        }

        private void LoadDataFromDatabase()
        {
            HistoryList.Clear();
            currentBalance = 0;

            try
            {
                using (var db = new LISTFIRBANK())
                {
                    db.Database.EnsureCreated();
                    var records = db.Lists.OrderBy(x => x.Id).ToList();

                    foreach (var item in records)
                    {
                        if (item.Type == "ADD MONEY")
                        {
                            currentBalance += item.Amount;
                        }
                        else if (item.Type == "WITHDRAW MONEY")
                        {
                            currentBalance -= item.Amount;
                        }

                        HistoryList.Insert(0, new TransactionItem
                        {
                            HeaderText = $"{item.Type} : {item.Amount:N0}",
                            DateText = $"Date : {item.Date}",
                            TimeText = $"Time : {item.Time}",
                            MemoText = $"Memo : {(string.IsNullOrWhiteSpace(item.Memo) ? "-" : item.Memo)}"
                        });
                    }
                }
                remainmoney.Text = currentBalance.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error:\n" + (ex.InnerException?.Message ?? ex.Message), "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveToDatabase(string type, int amount, string memoText)
        {
            DateTime now = DateTime.Now;

            using (var db = new LISTFIRBANK())
            {
                db.Database.EnsureCreated();
                int nextId = db.Lists.Any() ? db.Lists.Max(x => x.Id) + 1 : 1;

                var newRecord = new List
                {
                    Id = nextId,
                    Type = type,
                    Amount = amount,
                    Date = now.ToString("yyyy-MM-dd"),
                    Time = now.ToString("HH:mm:ss"),
                    Memo = string.IsNullOrWhiteSpace(memoText) ? null : memoText
                };

                db.Lists.Add(newRecord);
                db.SaveChanges();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(addmoney.Text.Trim(), out int amount) && amount > 0)
            {
                try
                {
                    SaveToDatabase("ADD MONEY", amount, memo.Text);
                    LoadDataFromDatabase();

                    addmoney.Text = "";
                    memo.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to add money:\n" + (ex.InnerException?.Message ?? ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid whole number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Withdraw_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(Nmoney.Text.Trim(), out int amount) && amount > 0)
            {
                if (amount <= currentBalance)
                {
                    try
                    {
                        SaveToDatabase("WITHDRAW MONEY", amount, memo.Text);
                        LoadDataFromDatabase();

                        Nmoney.Text = "";
                        memo.Text = "";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to withdraw money:\n" + (ex.InnerException?.Message ?? ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show($"Insufficient balance. Current balance is {currentBalance:N0}.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid whole number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            LoadDataFromDatabase();
            MessageBox.Show($"Current Balance: {currentBalance:N0}", "Balance Check", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class TransactionItem
    {
        public string HeaderText { get; set; }
        public string DateText { get; set; }
        public string TimeText { get; set; }
        public string MemoText { get; set; }
    }
}