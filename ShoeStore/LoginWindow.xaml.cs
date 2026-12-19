using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.SqlClient;


namespace ShoeStore
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() { InitializeComponent(); }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTB.Text.Trim();
            string password = PasswordPB.Password;

            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                string sql = "SELECT UserID, FIO, roles FROM Users WHERE Login=@l AND Password=@p";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@l", login);
                cmd.Parameters.AddWithValue("@p", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        CurrentUser.UserID = reader.GetInt32(0);
                        CurrentUser.FIO = reader.GetString(1);
                        CurrentUser.RoleID = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);

                        var main = new MainMenuWindow();
                        main.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.UserID = 0;
            CurrentUser.FIO = "Гость";
            CurrentUser.RoleID = 0;

            var main = new MainMenuWindow();
            main.Show();
            this.Close();
        }
    }
}