using demkaPepe.models;
using Microsoft.Data.SqlClient;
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
    public partial class ClientForm : Form
    {
        private List<Client> list;
        private DemkaPepeContext db;
        public ClientForm()
        {
            InitializeComponent();
            db = new DemkaPepeContext();
            list = db.Clients.ToList();
            UpdateForm(list);
        }
        public void UpdateForm(List<Client> list)
        {
            //обновление формы
            panel1.Controls.Clear();
            int y = 0;
            foreach (Client client in list)
            {
                ClientControl uc = new ClientControl(client, this);
                uc.Top = y;
                panel1.Controls.Add(uc);
                y += uc.Height;
            }

        }


        private void button1_Click(object sender, EventArgs e)
        {
            ClientAddForm form = new ClientAddForm(this);
            form.Show();
        }
    }
}
