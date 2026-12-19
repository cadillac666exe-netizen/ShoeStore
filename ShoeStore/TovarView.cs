using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ShoeStore
{
    public class TovarView
    {
        public string artikul { get; set; }
        public string nameOfTovar { get; set; }
        public string edenitsaIzmereniya { get; set; }
        public decimal price { get; set; }
        public string postavshik { get; set; }
        public string proizvoditel { get; set; }
        public string category { get; set; }
        public int deystvuyudhaya { get; set; }
        public int kolvoNaSklade { get; set; }
        public string description { get; set; }
        public string photo { get; set; }

        // Отображение
        public string DisplayName => $"{nameOfTovar} | {artikul}";
        public string ProducerText => $"Производитель: {proizvoditel}";
        public string SupplierText => $"Поставщик: {postavshik}";
        public string UnitText => $"Ед. изм.: {edenitsaIzmereniya} | На складе: {kolvoNaSklade}";
        public string StockText => $"Количество на складе: {kolvoNaSklade}";
        public string DiscountText => $"Скидка: {deystvuyudhaya}%";

        public decimal FinalPrice => price - price * deystvuyudhaya / 100m;

        public string ImagePath
        {
            get
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "Images", photo ?? "");
                if (!string.IsNullOrWhiteSpace(photo) && File.Exists(path))
                    return path;
                return Path.Combine(Directory.GetCurrentDirectory(), "Images", "noimage.png");
            }
        }

    }
}