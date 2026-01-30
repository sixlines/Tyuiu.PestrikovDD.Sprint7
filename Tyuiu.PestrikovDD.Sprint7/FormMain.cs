using System;
using System.Windows.Forms;
using System.Linq;
using Tyuiu.PestrikovDD.Sprint7.Lib;

namespace Tyuiu.PestrikovDD.Sprint7
{
    public partial class FormMain : Form
    {
        private DataService? dataService;

        public FormMain()
        {
            InitializeComponent();
            dataService = new DataService();
            LoadSampleData();
            UpdateStatusBar();
        }

        private void LoadSampleData()
        {
            if (dataService == null) return;

            var p1 = new DataService.Product_PDD
            {
                ProductCode = 1001,
                ProductName = "Монитор 27\"",
                QuantityInStock = 15,
                UnitPrice = 24999.99m,
                Description = "Игровой монитор 144 Гц"
            };
            dataService.AddProduct(p1);

            var p2 = new DataService.Product_PDD
            {
                ProductCode = 1002,
                ProductName = "Клавиатура",
                QuantityInStock = 42,
                UnitPrice = 3499.50m,
                Description = "Механическая, RGB"
            };
            dataService.AddProduct(p2);

            var p3 = new DataService.Product_PDD
            {
                ProductCode = 1003,
                ProductName = "Мышь",
                QuantityInStock = 38,
                UnitPrice = 2199.00m,
                Description = "Беспроводная, 16000 DPI"
            };
            dataService.AddProduct(p3);

            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            if (dataService == null || dataGridViewProducts_PDD == null) return;

            dataGridViewProducts_PDD.Rows.Clear();

            foreach (var product in dataService.GetAllProducts())
            {
                dataGridViewProducts_PDD.Rows.Add(
                    product.ProductCode,
                    product.ProductName,
                    product.QuantityInStock,
                    product.UnitPrice.ToString("C"),
                    product.Description
                );
            }

            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            if (dataService == null || statusLabelStats == null) return;

            var products = dataService.GetAllProducts();
            int count = products.Count;
            decimal total = products.Sum(p => p.QuantityInStock * p.UnitPrice);
            statusLabelStats.Text = $"Товаров: {count} | Общая стоимость: {total:C}";
        }

        // Обработчики меню
        private void MenuOpen_Click(object sender, EventArgs e)
        {
            if (dataService == null) return;

            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    dataService.LoadProductsFromCsv(dialog.FileName);
                    RefreshDataGrid();
                    if (statusLabelInfo != null)
                        statusLabelInfo.Text = $"Загружено: {dialog.FileName}";
                }
            }
        }

        private void MenuSave_Click(object sender, EventArgs e)
        {
            if (dataService == null) return;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    dataService.SaveProductsToCsv(dialog.FileName);
                    if (statusLabelInfo != null)
                        statusLabelInfo.Text = $"Сохранено: {dialog.FileName}";
                }
            }
        }

        private void MenuExit_Click(object sender, EventArgs e) => Application.Exit();
        private void MenuAdd_Click(object sender, EventArgs e) => ShowProductDialog(null);
        private void MenuEdit_Click(object sender, EventArgs e) => EditProduct();
        private void MenuDelete_Click(object sender, EventArgs e) => DeleteProduct();
        private void MenuSearch_Click(object sender, EventArgs e) => SearchProducts();
        private void MenuSort_Click(object sender, EventArgs e) => SortProducts();
        private void MenuStats_Click(object sender, EventArgs e) => ShowStats();
        private void MenuAbout_Click(object sender, EventArgs e) => new FormAbout_PDD().ShowDialog();

        private void MenuGuide_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Руководство пользователя:\n\n" +
                "1. Файл - открыть/сохранить CSV\n" +
                "2. Товары - управление товарами\n" +
                "3. Статистика - статистика\n" +
                "4. CSV формат: Код;Название;Количество;Цена;Описание",
                "Руководство",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Обработчики кнопок
        private void BtnOpen_Click(object sender, EventArgs e) => MenuOpen_Click(sender, e);
        private void BtnSave_Click(object sender, EventArgs e) => MenuSave_Click(sender, e);
        private void BtnAdd_Click(object sender, EventArgs e) => MenuAdd_Click(sender, e);
        private void BtnEdit_Click(object sender, EventArgs e) => MenuEdit_Click(sender, e);
        private void BtnDelete_Click(object sender, EventArgs e) => MenuDelete_Click(sender, e);
        private void BtnSearch_Click(object sender, EventArgs e) => MenuSearch_Click(sender, e);
        private void BtnSort_Click(object sender, EventArgs e) => MenuSort_Click(sender, e);
        private void BtnStats_Click(object sender, EventArgs e) => MenuStats_Click(sender, e);

        // Методы работы с товарами
        private void ShowProductDialog(DataService.Product_PDD? product = null, int index = -1)
        {
            if (dataService == null) return;

            using (var dialog = new FormProductEdit_PDD(product))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var newProduct = dialog.GetProduct();

                    if (dataService.ValidateProduct(newProduct, out string error))
                    {
                        if (product == null)
                        {
                            dataService.AddProduct(newProduct);
                            if (statusLabelInfo != null)
                                statusLabelInfo.Text = "Товар добавлен";
                        }
                        else
                        {
                            dataService.UpdateProduct(index, newProduct);
                            if (statusLabelInfo != null)
                                statusLabelInfo.Text = "Товар обновлен";
                        }
                        RefreshDataGrid();
                    }
                    else
                    {
                        MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EditProduct()
        {
            if (dataGridViewProducts_PDD == null || dataService == null) return;

            if (dataGridViewProducts_PDD.SelectedRows.Count > 0)
            {
                int index = dataGridViewProducts_PDD.SelectedRows[0].Index;
                var product = dataService.GetProduct(index);
                ShowProductDialog(product, index);
            }
            else
            {
                MessageBox.Show("Выберите товар", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteProduct()
        {
            if (dataGridViewProducts_PDD == null || dataService == null) return;

            if (dataGridViewProducts_PDD.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить товар?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int index = dataGridViewProducts_PDD.SelectedRows[0].Index;
                    dataService.DeleteProduct(index);
                    RefreshDataGrid();
                    if (statusLabelInfo != null)
                        statusLabelInfo.Text = "Товар удален";
                }
            }
            else
            {
                MessageBox.Show("Выберите товар", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SearchProducts()
        {
            if (dataService == null || dataGridViewProducts_PDD == null) return;

            string keyword = Microsoft.VisualBasic.Interaction.InputBox("Поиск товаров:", "Поиск", "");

            if (!string.IsNullOrEmpty(keyword))
            {
                var results = dataService.SearchProducts(keyword);
                dataGridViewProducts_PDD.Rows.Clear();

                foreach (var product in results)
                {
                    dataGridViewProducts_PDD.Rows.Add(
                        product.ProductCode,
                        product.ProductName,
                        product.QuantityInStock,
                        product.UnitPrice.ToString("C"),
                        product.Description
                    );
                }

                if (statusLabelInfo != null)
                    statusLabelInfo.Text = $"Найдено: {results.Count}";
            }
        }

        private void SortProducts()
        {
            if (dataService == null || dataGridViewProducts_PDD == null) return;

            var sorted = dataService.SortProducts(true);
            dataGridViewProducts_PDD.Rows.Clear();

            foreach (var product in sorted)
            {
                dataGridViewProducts_PDD.Rows.Add(
                    product.ProductCode,
                    product.ProductName,
                    product.QuantityInStock,
                    product.UnitPrice.ToString("C"),
                    product.Description
                );
            }

            if (statusLabelInfo != null)
                statusLabelInfo.Text = "Отсортировано по названию";
        }

        private void ShowStats()
        {
            if (dataService == null) return;

            var stats = dataService.GetStatistics();

            if (stats.Count == 0)
            {
                MessageBox.Show("Нет данных", "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string message = "Статистика товаров:\n\n";
            foreach (var stat in stats)
            {
                message += $"{stat.Key}: {stat.Value}\n";
            }

            MessageBox.Show(message, "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
