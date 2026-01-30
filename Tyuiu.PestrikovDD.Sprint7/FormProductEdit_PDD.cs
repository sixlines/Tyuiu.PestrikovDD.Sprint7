using System;
using System.Windows.Forms;
using Tyuiu.PestrikovDD.Sprint7.Lib;

namespace Tyuiu.PestrikovDD.Sprint7
{
    public partial class FormProductEdit_PDD : Form
    {
        private DataService.Product_PDD product;
        private TextBox textBoxCode;
        private TextBox textBoxName;
        private TextBox textBoxQuantity;
        private TextBox textBoxPrice;
        private TextBox textBoxDescription;
        private Button buttonOK;
        private Button buttonCancel;

        public FormProductEdit_PDD(DataService.Product_PDD? existingProduct = null)
        {
            InitializeComponent();

            if (existingProduct != null)
            {
                product = existingProduct;
                LoadProductData();
            }
            else
            {
                product = new DataService.Product_PDD();
            }
        }

        private void InitializeComponent()
        {
            this.textBoxCode = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxQuantity = new System.Windows.Forms.TextBox();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Labels
            var labelCode = new Label { Text = "Код:", Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(80, 25) };
            var labelName = new Label { Text = "Название:", Location = new System.Drawing.Point(20, 60), Size = new System.Drawing.Size(80, 25) };
            var labelQuantity = new Label { Text = "Количество:", Location = new System.Drawing.Point(20, 100), Size = new System.Drawing.Size(80, 25) };
            var labelPrice = new Label { Text = "Цена:", Location = new System.Drawing.Point(20, 140), Size = new System.Drawing.Size(80, 25) };
            var labelDescription = new Label { Text = "Описание:", Location = new System.Drawing.Point(20, 180), Size = new System.Drawing.Size(80, 25) };

            // TextBoxes
            this.textBoxCode.Location = new System.Drawing.Point(120, 20);
            this.textBoxCode.Size = new System.Drawing.Size(200, 25);
            this.textBoxCode.Name = "textBoxCode";

            this.textBoxName.Location = new System.Drawing.Point(120, 60);
            this.textBoxName.Size = new System.Drawing.Size(200, 25);
            this.textBoxName.Name = "textBoxName";

            this.textBoxQuantity.Location = new System.Drawing.Point(120, 100);
            this.textBoxQuantity.Size = new System.Drawing.Size(200, 25);
            this.textBoxQuantity.Name = "textBoxQuantity";

            this.textBoxPrice.Location = new System.Drawing.Point(120, 140);
            this.textBoxPrice.Size = new System.Drawing.Size(200, 25);
            this.textBoxPrice.Name = "textBoxPrice";

            this.textBoxDescription.Location = new System.Drawing.Point(120, 180);
            this.textBoxDescription.Size = new System.Drawing.Size(200, 60);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";

            // Buttons
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(120, 260);
            this.buttonOK.Size = new System.Drawing.Size(75, 30);
            this.buttonOK.DialogResult = DialogResult.OK;
            this.buttonOK.Click += ButtonOK_Click;

            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Location = new System.Drawing.Point(210, 260);
            this.buttonCancel.Size = new System.Drawing.Size(75, 30);
            this.buttonCancel.DialogResult = DialogResult.Cancel;

            // Form
            this.Text = "Редактирование товара";
            this.ClientSize = new System.Drawing.Size(350, 310);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Add controls
            this.Controls.Add(labelCode);
            this.Controls.Add(this.textBoxCode);
            this.Controls.Add(labelName);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(labelQuantity);
            this.Controls.Add(this.textBoxQuantity);
            this.Controls.Add(labelPrice);
            this.Controls.Add(this.textBoxPrice);
            this.Controls.Add(labelDescription);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonCancel);

            this.ResumeLayout(false);
        }

        private void LoadProductData()
        {
            textBoxCode.Text = product.ProductCode.ToString();
            textBoxName.Text = product.ProductName ?? "";
            textBoxQuantity.Text = product.QuantityInStock.ToString();
            textBoxPrice.Text = product.UnitPrice.ToString();
            textBoxDescription.Text = product.Description ?? "";
        }

        public DataService.Product_PDD GetProduct()
        {
            if (int.TryParse(textBoxCode.Text, out int code))
                product.ProductCode = code;

            product.ProductName = textBoxName.Text;

            if (int.TryParse(textBoxQuantity.Text, out int quantity))
                product.QuantityInStock = quantity;

            if (decimal.TryParse(textBoxPrice.Text, out decimal price))
                product.UnitPrice = price;

            product.Description = textBoxDescription.Text;

            return product;
        }

        private void ButtonOK_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool ValidateInput()
        {
            if (!int.TryParse(textBoxCode.Text, out int code) || code <= 0)
            {
                MessageBox.Show("Введите корректный код товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(textBoxQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(textBoxPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}