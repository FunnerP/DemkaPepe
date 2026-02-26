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
    public partial class ClientAddForm : Form
    {
        public string FilePath;
        public string FileName;
        private Client client;
        private ClientForm clientForm;
        private List<Client> list;
        public ClientAddForm(ClientForm _clientForm)
        {
            InitializeComponent();
            client = new Client();
            clientForm = _clientForm;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (DemkaPepeContext db = new DemkaPepeContext())
            {
                client.FirstName = textBox1.Text;
                client.LastName = textBox2.Text;
                client.Patronymic = textBox3.Text;
                client.Birthday = DateOnly.FromDateTime(dateTimePicker1.Value);
                client.Email = textBox4.Text;
                client.Phone = maskedTextBox1.Text;
                client.RegistrationDate = DateTime.Now;
                if (comboBox1.Text == "Мужской")
                {
                    client.GenderCode = "1";
                }
                else client.GenderCode = "0";
                if (FilePath != "")
                {
                    FileInfo file = new FileInfo(FilePath);
                    file.CopyTo(Environment.CurrentDirectory +
                        @"\images\clients\" + FileName, true);
                    client.PhotoPath = FileName;
                }
                db.Clients.Add(client);
                db.SaveChanges();
                clientForm.UpdateForm(db.Clients.ToList());
                List<Client> list = db.Clients.ToList();
                clientForm.UpdateForm(list);
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                FilePath = openFileDialog1.FileName;
                FileName = openFileDialog1.SafeFileName;
            }
        }

        private void ClientAddForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
