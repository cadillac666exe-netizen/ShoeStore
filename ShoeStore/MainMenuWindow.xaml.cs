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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.SqlClient;


namespace ShoeStore
{
    public partial class MainMenuWindow : Window
    {
        private List<TovarView> allTovars = new List<TovarView>();
        private bool sortAsc = true;          // текущее направление сортировки
        private bool isSortActive = false;    // включена ли сортировка

        public MainMenuWindow()
        {
            InitializeComponent();
            UserFIOTB.Text = CurrentUser.FIO;
            RoleTB.Text = CurrentUser.IsGuest ? "" : $"({GetRoleName(CurrentUser.RoleID)})";

            // Гостю фильтры недоступны
            FilterPanel.Visibility = CurrentUser.IsManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadTovars();
            LoadSuppliers();
        }

        private string GetRoleName(int id)
        {
            switch (id)
            {
                case 1: return "Администратор";
                case 2: return "Менеджер";
                case 3: return "Клиент";
                default: return "Гость";
            }
        }

        private void LoadTovars()
        {
            allTovars.Clear();
            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT artikul,nameOfTovar,edenitsaIzmereniya,price,postavshik,proizvoditel," +
                    "category,deystvuyudhaya,kolvoNaSklade,description,photo FROM Tovar", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        allTovars.Add(new TovarView
                        {
                            artikul = r["artikul"].ToString(),
                            nameOfTovar = r["nameOfTovar"].ToString(),
                            edenitsaIzmereniya = r["edenitsaIzmereniya"].ToString(),
                            price = r["price"] == DBNull.Value ? 0 : Convert.ToDecimal(r["price"]),
                            postavshik = r["postavshik"].ToString(),
                            proizvoditel = r["proizvoditel"].ToString(),
                            category = r["category"].ToString(),
                            deystvuyudhaya = r["deystvuyudhaya"] == DBNull.Value ? 0 : Convert.ToInt32(r["deystvuyudhaya"]),
                            kolvoNaSklade = r["kolvoNaSklade"] == DBNull.Value ? 0 : Convert.ToInt32(r["kolvoNaSklade"]),
                            description = r["description"].ToString(),
                            photo = r["photo"].ToString()
                        });
                    }
                }
            }
            Filtr();
        }

        private void LoadSuppliers()
        {
            SupplierCB.Items.Clear();
            SupplierCB.Items.Add("Все поставщики");
            var suppliers = allTovars.Select(t => t.postavshik).Where(s => !string.IsNullOrWhiteSpace(s))
                                     .Distinct().OrderBy(s => s);
            foreach (var s in suppliers) SupplierCB.Items.Add(s);
            SupplierCB.SelectedIndex = 0;
        }

        // === Совместный фильтр (поиск + фильтр по поставщику + сортировка) ===
        private void Filtr()
        {
            var result = allTovars.AsEnumerable();

            // 1. Фильтр по поставщику
            if (SupplierCB.SelectedIndex > 0)
            {
                string sup = SupplierCB.SelectedItem.ToString();
                result = result.Where(t => t.postavshik == sup);
            }

            // 2. Поиск по всем текстовым атрибутам
            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                string q = SearchTB.Text.ToLower();
                result = result.Where(t =>
                    (t.nameOfTovar ?? "").ToLower().Contains(q) ||
                    (t.artikul ?? "").ToLower().Contains(q) ||
                    (t.description ?? "").ToLower().Contains(q) ||
                    (t.proizvoditel ?? "").ToLower().Contains(q) ||
                    (t.postavshik ?? "").ToLower().Contains(q) ||
                    (t.category ?? "").ToLower().Contains(q) ||
                    (t.edenitsaIzmereniya ?? "").ToLower().Contains(q));
            }

            // 3. Сортировка (сохраняется при фильтрации)
            if (isSortActive)
                result = sortAsc
                    ? result.OrderBy(t => t.kolvoNaSklade)
                    : result.OrderByDescending(t => t.kolvoNaSklade);

            TovarsList.ItemsSource = result.ToList();
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e) => Filtr();
        private void SupplierCB_SelectionChanged(object sender, SelectionChangedEventArgs e) => Filtr();

        private void SortAsc_Click(object sender, RoutedEventArgs e)
        {
            isSortActive = true; sortAsc = true; Filtr();
        }

        private void SortDesc_Click(object sender, RoutedEventArgs e)
        {
            isSortActive = true; sortAsc = false; Filtr();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }

        // Открытие формы редактирования (админ, двойной клик)
        private void TovarsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            // Проверка, не открыто ли уже окно
            foreach (Window w in Application.Current.Windows)
                if (w is AddEditTovarWindow) { w.Activate(); return; }

            if (TovarsList.SelectedItem is TovarView tv)
            {
                var w = new AddEditTovarWindow(tv.artikul);
                w.ShowDialog();
                LoadTovars(); // обновление после редактирования
            }
        }
        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;
            var w = new AddEditTovarWindow(null);
            w.ShowDialog();
            LoadTovars();
        }
        
        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsManagerOrAdmin) return;
            new OrderWindow().ShowDialog();
        }
        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTB.Text = "";
            SupplierCB.SelectedIndex = 0; // "Все поставщики"
            isSortActive = false;         // отключаем сортировку
            Filtr();
        }
    }
}
