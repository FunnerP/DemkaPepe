using demkaPepe.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace demkaPepe
{
    public partial class ProductListForm : Form
    {
        private List<Product> list;
        private DemkaPepeContext db;
        public ProductListForm()
        {
            InitializeComponent();
            db = new DemkaPepeContext();
            list = db.Products.ToList();
            UpdateForm(list);
        }
        public void UpdateForm(List<Product> list)
        {
            //обновление формы
            panel1.Controls.Clear();
            int y = 0;
            foreach (Product product in list)
            {
                ProductListControl uc = new ProductListControl(product, this);
                uc.Top = y;
                panel1.Controls.Add(uc);
                y += uc.Height;
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
