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
    public partial class ClientControl : UserControl
    {
        private Client client;
        private ClientForm clientForm;
        private DemkaPepeContext db;
        public ClientControl(Client _client, ClientForm _form)
        {
            InitializeComponent();
            this.client = _client;
            this.clientForm = _form;
            if (client.PhotoPath != "" && client.PhotoPath != null)
            {
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory +
                        @"\images\clients\" + client.PhotoPath);
            }
            label1.Text = client.FirstName;
            label2.Text = client.LastName;
            label3.Text = client.Patronymic;
            label4.Text = client.Birthday.ToString();
            label5.Text = client.Email;
            label6.Text = client.Phone;
            if (client.GenderCode == "1")
            {
                label7.Text = "Пол: Мужской";
            }
            else
            {
                label7.Text = "Пол: Женский";
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (DemkaPepeContext db = new DemkaPepeContext())
            {
                Client clientFind = db.Clients.FirstOrDefault(p => p.Id == client.Id)!;
                if (clientFind != null)
                {
                    db.Clients.Remove(clientFind);
                    db.SaveChanges();
                    db.Clients.Update(client);
                    List<Client> list = db.Clients.ToList();
                    clientForm.UpdateForm(list);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClientEditForm form = new ClientEditForm(client.Id,clientForm);
            form.Show();
        }
    }
}
