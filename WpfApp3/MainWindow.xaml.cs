using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private string filePath = "products.txt";
        public ObservableCollection<Product> Products { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Products = new ObservableCollection<Product>();

            LoadProductsFromFile();
            DataContext = this;
        }

        private void LoadProductsFromFile()
        {
            if (!File.Exists(filePath))
                return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    if (decimal.TryParse(parts[1], NumberStyles.Any, CultureInfo.GetCultureInfo("hu-HU"), out decimal price) &&
                        int.TryParse(parts[2], out int pieces))
                    {
                        Products.Add(new Product
                        {
                            Name = parts[0],
                            Price = price,
                            NumberOfPieces = pieces,
                            Details = parts[3]
                        });
                    }
                    else
                    {
                        Console.WriteLine($"Hibás számformátum a fájlban: {line}");
                    }
                }
                else
                {
                    Console.WriteLine($"Hibás formátumú sor a fájlban: {line}");
                }
            }
        }

        private void SaveProductsToFile()
        {
            var lines = Products.Select(p => $"{p.Name}|{p.Price}|{p.NumberOfPieces}|{p.Details}");
            File.WriteAllLines(filePath, lines);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var newProduct = new Product
            {
                Name = "New Product",
                Price = 0,
                NumberOfPieces = 0,
                Details = ""
            };
            Products.Add(newProduct);
            SaveProductsToFile();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridProducts.SelectedItem is Product selected)
            {
                Products.Remove(selected);
                SaveProductsToFile();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridProducts.SelectedItem is Product selected)
            {
                SaveProductsToFile();
            }
        }
    }
}