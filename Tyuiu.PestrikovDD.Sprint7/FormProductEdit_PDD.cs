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
        private Button buttonOK_PDD;
        private Label labelCode;
        private Label labelName;
        private Label labelQuantity;
        private Label labelPrice;
        private Label labelDescription;
        private Button buttonCancel_PDD;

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
            textBoxCode = new TextBox();
            textBoxName = new TextBox();
            textBoxQuantity = new TextBox();
            textBoxPrice = new TextBox();
            textBoxDescription = new TextBox();
            buttonOK_PDD = new Button();
            buttonCancel_PDD = new Button();
            labelCode = new Label();
            labelName = new Label();
            labelQuantity = new Label();
            labelPrice = new Label();
            labelDescription = new Label();
            SuspendLayout();
            // 
            // textBoxCode
            // 
            textBoxCode.Location = new Point(120, 20);
            textBoxCode.Name = "textBoxCode";
            textBoxCode.Size = new Size(200, 27);
            textBoxCode.TabIndex = 1;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(120, 60);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(200, 27);
            textBoxName.TabIndex = 3;
            // 
            // textBoxQuantity
            // 
            textBoxQuantity.Location = new Point(120, 100);
            textBoxQuantity.Name = "textBoxQuantity";
            textBoxQuantity.Size = new Size(200, 27);
            textBoxQuantity.TabIndex = 5;
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(120, 140);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(200, 27);
            textBoxPrice.TabIndex = 7;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(120, 180);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(200, 60);
            textBoxDescription.TabIndex = 9;
            // 
            // buttonOK_PDD
            // 
            buttonOK_PDD.DialogResult = DialogResult.OK;
            buttonOK_PDD.FlatStyle = FlatStyle.System;
            buttonOK_PDD.Location = new Point(120, 260);
            buttonOK_PDD.Name = "buttonOK_PDD";
            buttonOK_PDD.Size = new Size(75, 30);
            buttonOK_PDD.TabIndex = 10;
            buttonOK_PDD.Text = "OK";
            buttonOK_PDD.Click += ButtonOK_Click;
            // 
            // buttonCancel_PDD
            // 
            buttonCancel_PDD.DialogResult = DialogResult.Cancel;
            buttonCancel_PDD.Location = new Point(210, 260);
            buttonCancel_PDD.Name = "buttonCancel_PDD";
            buttonCancel_PDD.Size = new Size(75, 30);
            buttonCancel_PDD.TabIndex = 11;
            buttonCancel_PDD.Text = "Отмена";
            // 
            // labelCode
            // 
            labelCode.Location = new Point(0, 0);
            labelCode.Name = "labelCode";
            labelCode.Size = new Size(100, 23);
            labelCode.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.Location = new Point(0, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(100, 23);
            labelName.TabIndex = 2;
            // 
            // labelQuantity
            // 
            labelQuantity.Location = new Point(0, 0);
            labelQuantity.Name = "labelQuantity";
            labelQuantity.Size = new Size(100, 23);
            labelQuantity.TabIndex = 4;
            // 
            // labelPrice
            // 
            labelPrice.Location = new Point(0, 0);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(100, 23);
            labelPrice.TabIndex = 6;
            // 
            // labelDescription
            // 
            labelDescription.Location = new Point(0, 0);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(100, 23);
            labelDescription.TabIndex = 8;
            // 
            // FormProductEdit_PDD
            // 
            ClientSize = new Size(350, 310);
            Controls.Add(labelCode);
            Controls.Add(textBoxCode);
            Controls.Add(labelName);
            Controls.Add(textBoxName);
            Controls.Add(labelQuantity);
            Controls.Add(textBoxQuantity);
            Controls.Add(labelPrice);
            Controls.Add(textBoxPrice);
            Controls.Add(labelDescription);
            Controls.Add(textBoxDescription);
            Controls.Add(buttonOK_PDD);
            Controls.Add(buttonCancel_PDD);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProductEdit_PDD";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование товара";
            ResumeLayout(false);
            PerformLayout();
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