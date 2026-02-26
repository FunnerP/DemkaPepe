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

namespace demkaPepe
{
    public partial class MainForm : Form
    {
        private AuthForm parent;
        public MainForm(AuthForm _parent)
        {
            InitializeComponent();
            parent = _parent;
            if (AuthUser.Role != "admin")
            {
                button2.Visible = false;
            }
            label1.Text = "Здравствуйте: " + AuthUser.Name;
            label2.Text = "Уровень доступа: " + AuthUser.Role;
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            parent.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductListForm form = new ProductListForm();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClientForm form = new ClientForm();
            form.Show();
        }
    }
}
