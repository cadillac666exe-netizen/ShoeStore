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
using System.IO;


namespace ShoeStore
{
    public partial class AddEditTovarWindow : Window
    {
        private string _artikul;           // null — добавление
        private string _photoFileName = ""; // имя файла изображения

        private readonly string ImagesDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public AddEditTovarWindow(string artikul)
        {
            InitializeComponent();
            _artikul = artikul;

            Directory.CreateDirectory(ImagesDir);
            LoadProducers();

            if (artikul == null)
            {
                Title = "Добавление товара";
                ArtikulTB.Text = GenerateArtikul();
                DeleteBtnVisible(false);
                PhotoIm.Source = LoadImageOrDefault("");
            }
            else
            {
                Title = "Редактирование товара";
                LoadTovar(artikul);
            }
        }

        private void DeleteBtnVisible(bool v)
        {
            foreach (var c in ((Grid)Content).Children)
                if (c is Button b && b.Content.ToString() == "Удалить") b.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        private string GenerateArtikul()
        {
            // Простой автоинкремент на основе максимума существующих числовых артикулов невозможен,
            // т.к. артикул — строковый. Сгенерируем "NEW" + timestamp.
            return "NEW" + DateTime.Now.Ticks.ToString().Substring(10);
        }

        private void LoadProducers()
        {
            ProducerCB.Items.Clear();
            ProducerCB.Items.Add("Rieker");
            ProducerCB.Items.Add("Marco Tozzi");
            ProducerCB.Items.Add("Alessio Nesca");
            ProducerCB.Items.Add("CROSBY");
            ProducerCB.Items.Add("Рос");
            ProducerCB.Items.Add("Kari");
        }

        private void LoadTovar(string art)
        {
            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Tovar WHERE artikul=@a", conn);
                cmd.Parameters.AddWithValue("@a", art);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        ArtikulTB.Text = r["artikul"].ToString();
                        NameTB.Text = r["nameOfTovar"].ToString();
                        CategoryCB.SelectedIndex = r["category"].ToString() == "Женская обувь" ? 0 : 1;
                        DescTB.Text = r["description"].ToString();
                        ProducerCB.SelectedItem = r["proizvoditel"].ToString();
                        SupplierTB.Text = r["postavshik"].ToString();
                        PriceTB.Text = r["price"].ToString();
                        UnitTB.Text = r["edenitsaIzmereniya"].ToString();
                        CountTB.Text = r["kolvoNaSklade"].ToString();
                        DiscountTB.Text = r["deystvuyudhaya"].ToString();
                        _photoFileName = r["photo"].ToString();
                        PhotoPathTB.Text = _photoFileName;
                        PhotoIm.Source = LoadImageOrDefault(_photoFileName);
                    }
                }
            }
        }

        private BitmapImage LoadImageOrDefault(string fileName)
        {
            string path = System.IO.Path.Combine(ImagesDir, string.IsNullOrWhiteSpace(fileName) ? "noimage.png" : fileName);
            if (!File.Exists(path)) path = System.IO.Path.Combine(ImagesDir, "noimage.png");
            if (!File.Exists(path)) return null;
            return new BitmapImage(new Uri(path));
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                // Ограничение размера 300x200
                var bmp = new BitmapImage(new Uri(dlg.FileName));
                var resized = ResizeImage(bmp, 300, 200);

                // Удаляем старое фото, если было
                if (!string.IsNullOrWhiteSpace(_photoFileName))
                {
                    string oldPath = System.IO.Path.Combine(ImagesDir, _photoFileName);
                    if (File.Exists(oldPath) && _photoFileName != "noimage.png")
                        File.Delete(oldPath);
                }

                string newName = Guid.NewGuid().ToString("N") + ".png";
                string newPath = System.IO.Path.Combine(ImagesDir, newName);

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(resized));
                using (var fs = File.Create(newPath)) encoder.Save(fs);

                _photoFileName = newName;
                PhotoPathTB.Text = newName;
                PhotoIm.Source = resized;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки изображения: " + ex.Message);
            }
        }

        private BitmapSource ResizeImage(BitmapImage src, int maxW, int maxH)
        {
            double scale = Math.Min((double)maxW / src.PixelWidth, (double)maxH / src.PixelHeight);
            var tb = new System.Windows.Media.Imaging.TransformedBitmap(src,
                new System.Windows.Media.ScaleTransform(scale, scale));
            return tb;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (!decimal.TryParse(PriceTB.Text, out decimal price) || price < 0)
            { MessageBox.Show("Цена должна быть неотрицательным числом."); return; }

            if (!int.TryParse(CountTB.Text, out int count) || count < 0)
            { MessageBox.Show("Количество не может быть отрицательным."); return; }

            if (!int.TryParse(DiscountTB.Text, out int discount) || discount < 0 || discount > 100)
            { MessageBox.Show("Скидка должна быть от 0 до 100."); return; }

            string art = ArtikulTB.Text;
            string name = NameTB.Text;
            string cat = ((ComboBoxItem)CategoryCB.SelectedItem)?.Content.ToString();
            string desc = DescTB.Text;
            string producer = ProducerCB.SelectedItem?.ToString();
            string supplier = SupplierTB.Text;
            string unit = UnitTB.Text;

            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();
                try
                {
                    if (_artikul == null)
                    {
                        // INSERT
                        var cmd = new SqlCommand(
                            "INSERT INTO Tovar(artikul,nameOfTovar,edenitsaIzmereniya,price,postavshik," +
                            "proizvoditel,category,deystvuyudhaya,kolvoNaSklade,description,photo) " +
                            "VALUES(@a,@n,@u,@p,@s,@pr,@c,@d,@k,@de,@ph)", conn);
                        AddParams(cmd, art, name, unit, price, supplier, producer, cat, discount, count, desc, _photoFileName);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Товар добавлен.");
                    }
                    else
                    {
                        // UPDATE
                        var cmd = new SqlCommand(
                            "UPDATE Tovar SET nameOfTovar=@n,edenitsaIzmereniya=@u,price=@p,postavshik=@s," +
                            "proizvoditel=@pr,category=@c,deystvuyudhaya=@d,kolvoNaSklade=@k," +
                            "description=@de,photo=@ph WHERE artikul=@a", conn);
                        AddParams(cmd, art, name, unit, price, supplier, producer, cat, discount, count, desc, _photoFileName);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Товар обновлён.");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
            DialogResult = true;
            Close();
        }

        private void AddParams(SqlCommand cmd, string art, string name, string unit, decimal price,
            string supplier, string producer, string cat, int discount, int count, string desc, string photo)
        {
            cmd.Parameters.AddWithValue("@a", art);
            cmd.Parameters.AddWithValue("@n", name ?? "");
            cmd.Parameters.AddWithValue("@u", unit ?? "");
            cmd.Parameters.AddWithValue("@p", price);
            cmd.Parameters.AddWithValue("@s", supplier ?? "");
            cmd.Parameters.AddWithValue("@pr", producer ?? "");
            cmd.Parameters.AddWithValue("@c", cat ?? "");
            cmd.Parameters.AddWithValue("@d", discount);
            cmd.Parameters.AddWithValue("@k", count);
            cmd.Parameters.AddWithValue("@de", desc ?? "");
            cmd.Parameters.AddWithValue("@ph", photo ?? "");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_artikul == null) return;
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using (var conn = AppConnect.GetConnection())
            {
                conn.Open();

                // Проверка: товар в заказе?
                var check = new SqlCommand("SELECT COUNT(*) FROM Zakaz WHERE artikul LIKE @a", conn);
                check.Parameters.AddWithValue("@a", "%" + _artikul + "%");
                int inOrders = (int)check.ExecuteScalar();
                if (inOrders > 0)
                {
                    MessageBox.Show("Нельзя удалить товар, который присутствует в заказе.");
                    return;
                }

                try
                {
                    var del = new SqlCommand("DELETE FROM Tovar WHERE artikul=@a", conn);
                    del.Parameters.AddWithValue("@a", _artikul);
                    del.ExecuteNonQuery();

                    // Удаляем фото
                    if (!string.IsNullOrWhiteSpace(_photoFileName) && _photoFileName != "noimage.png")
                    {
                        string p = System.IO.Path.Combine(ImagesDir, _photoFileName);
                        if (File.Exists(p)) File.Delete(p);
                    }
                    MessageBox.Show("Удалено.");
                    DialogResult = true;
                    Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}