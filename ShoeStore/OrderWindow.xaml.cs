using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace ShoeStore
{
    public class OrderView
    {
        public int number { get; set; }
        public string artikul { get; set; }
        public DateTime? dataZataza { get; set; }
        public DateTime? dataDostavki { get; set; }
        public int adres { get; set; }
        public string adresText { get; set; }   // НОВОЕ: текст адреса
        public string clientFIO { get; set; }
        public int code { get; set; }
        public string status { get; set; }
    }

    public partial class OrderWindow : Window
    {
        public OrderWindow()
        {
            InitializeComponent();
            AddOrderBtn.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoadOrders();
        }

        private void LoadOrders()
        {
            var list = new List<OrderView>();
            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                // JOIN с PunktyVydachi, чтобы получить текст адреса
                var cmd = new SqlCommand(@"
                    SELECT z.number, z.artikul, z.dataZataza, z.dataDostavki,
                           z.adres, z.clientFIO, z.code, z.status,
                           p.gorod, p.ulitsa, p.dom
                    FROM Zakaz z
                    LEFT JOIN PunktyVydachi p ON z.adres = p.id", conn);

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string gorod = r["gorod"] == DBNull.Value ? "" : r["gorod"].ToString().Trim();
                        string ulitsa = r["ulitsa"] == DBNull.Value ? "" : r["ulitsa"].ToString().Trim();
                        string dom = r["dom"] == DBNull.Value ? "" : r["dom"].ToString();
                        string adresText = $"{gorod}, {ulitsa}, д. {dom}".Trim(',', ' ');

                        list.Add(new OrderView
                        {
                            number = r["number"] == DBNull.Value ? 0 : Convert.ToInt32(r["number"]),
                            artikul = r["artikul"].ToString(),
                            dataZataza = r["dataZataza"] as DateTime?,
                            dataDostavki = r["dataDostavki"] as DateTime?,
                            adres = r["adres"] == DBNull.Value ? 0 : Convert.ToInt32(r["adres"]),
                            adresText = adresText,
                            clientFIO = r["clientFIO"].ToString(),
                            code = r["code"] == DBNull.Value ? 0 : Convert.ToInt32(r["code"]),
                            status = r["status"].ToString().Trim()
                        });
                    }
                }
            }
            OrdersList.ItemsSource = list;
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;
            var w = new AddEditOrderWindow(null);
            w.ShowDialog();
            LoadOrders();
        }

        private void OrdersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            // Защита от открытия второго окна
            foreach (Window w in Application.Current.Windows)
                if (w is AddEditOrderWindow) { w.Activate(); return; }

            if (OrdersList.SelectedItem is OrderView ov)
            {
                var w = new AddEditOrderWindow(ov.number);
                w.ShowDialog();
                LoadOrders();
            }
        }
    }
}