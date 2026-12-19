using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ShoeStore
{
    public partial class AddEditOrderWindow : Window
    {
        private int? _number;

        public AddEditOrderWindow(int? number)
        {
            InitializeComponent();
            _number = number;

            LoadArtikuls();
            LoadAdresy();

            if (number == null)
            {
                Title = "Добавление заказа";
                DeleteBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                Title = "Редактирование заказа";
                LoadOrder(number.Value);
            }
        }

        private void LoadArtikuls()
        {
            ArtikulCB.Items.Clear();
            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT artikul, nameOfTovar FROM Tovar ORDER BY artikul", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ArtikulCB.Items.Add(r["artikul"].ToString());
                    }
                }
            }
        }

        private void LoadAdresy()
        {
            AdresCB.Items.Clear();
            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT id, gorod, ulitsa, dom FROM PunktyVydachi WHERE id IS NOT NULL ORDER BY id", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string text = $"{r["id"]}: {r["gorod"]}, {r["ulitsa"]}, д. {r["dom"]}";
                        AdresCB.Items.Add(new ComboBoxItem
                        {
                            Content = text,
                            Tag = r["id"].ToString()
                        });
                    }
                }
            }
        }

        private void LoadOrder(int number)
        {
            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Zakaz WHERE number=@n", conn);
                cmd.Parameters.AddWithValue("@n", number);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        ArtikulCB.Text = r["artikul"].ToString();
                        string st = r["status"].ToString().Trim();
                        StatusCB.SelectedIndex = st == "Новый" ? 0 : 1;
                        // выбрать адрес по id
                        string adresId = r["adres"] == DBNull.Value ? "" : r["adres"].ToString();
                        foreach (ComboBoxItem item in AdresCB.Items)
                            if (item.Tag?.ToString() == adresId) { AdresCB.SelectedItem = item; break; }

                        if (r["dataZataza"] != DBNull.Value) DataZakazaDP.SelectedDate = (DateTime)r["dataZataza"];
                        if (r["dataDostavki"] != DBNull.Value) DataVydachiDP.SelectedDate = (DateTime)r["dataDostavki"];
                        ClientTB.Text = r["clientFIO"].ToString();
                        CodeTB.Text = r["code"] == DBNull.Value ? "" : r["code"].ToString();
                    }
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string art = ArtikulCB.Text;
            string status = ((ComboBoxItem)StatusCB.SelectedItem)?.Content.ToString();
            int adres = 0;
            if (AdresCB.SelectedItem is ComboBoxItem ai && ai.Tag != null)
                int.TryParse(ai.Tag.ToString(), out adres);

            int code = 0;
            int.TryParse(CodeTB.Text, out code);
            string client = ClientTB.Text;

            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                try
                {
                    if (_number == null)
                    {
                        var cmd = new SqlCommand(
                            "INSERT INTO Zakaz(artikul,status,adres,dataZataza,dataDostavki,clientFIO,code) " +
                            "VALUES(@a,@s,@ad,@dz,@dd,@c,@code)", conn);
                        Fill(cmd, art, status, adres, DataZakazaDP.SelectedDate, DataVydachiDP.SelectedDate, client, code);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        var cmd = new SqlCommand(
                            "UPDATE Zakaz SET artikul=@a,status=@s,adres=@ad,dataZataza=@dz," +
                            "dataDostavki=@dd,clientFIO=@c,code=@code WHERE number=@n", conn);
                        Fill(cmd, art, status, adres, DataZakazaDP.SelectedDate, DataVydachiDP.SelectedDate, client, code);
                        cmd.Parameters.AddWithValue("@n", _number.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); return; }
            }
            DialogResult = true;
            Close();
        }

        private void Fill(SqlCommand cmd, string art, string status, int adres,
                          DateTime? dz, DateTime? dd, string client, int code)
        {
            cmd.Parameters.AddWithValue("@a", art ?? "");
            cmd.Parameters.AddWithValue("@s", status ?? "");
            cmd.Parameters.AddWithValue("@ad", adres);
            cmd.Parameters.AddWithValue("@dz", (object)dz ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dd", (object)dd ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@c", client ?? "");
            cmd.Parameters.AddWithValue("@code", code);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_number == null) return;
            if (MessageBox.Show("Удалить заказ?", "Подтверждение",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Zakaz WHERE number=@n", conn);
                cmd.Parameters.AddWithValue("@n", _number.Value);
                cmd.ExecuteNonQuery();
            }
            DialogResult = true;
            Close();
        }
    }
}