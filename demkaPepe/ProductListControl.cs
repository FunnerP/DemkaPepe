using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using demkaPepe.models;

namespace demkaPepe
{
    public partial class ProductListControl : UserControl
    {
        private Product product;
        private ProductListForm productListForm;
        public ProductListControl(Product _product, ProductListForm _form)
        {
            InitializeComponent();
            this.product = _product;
            if (product.MainImagePath != "" && product.MainImagePath != null)
            {
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory +
                        @"\images\" + product.MainImagePath);
            }
            label1.Text = product.Title;
            label2.Text = "Производитель: " + product.ManufacturerName;
            if(product.IsActive == true)
            {
                label3.Text = "Доступен";
            }
            else
            {
                label3.Text = "Не доступен";
            }
            label4.Text = "Цена: " + product.Cost.ToString();
        }

        private void ProductListControl_Load(object sender, EventArgs e)
        {

        }
    }
}
