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
    public partial class ClientEditForm : Form
    {
        public string FilePath;
        public string FileName;
        private Client client;
        private ClientForm clientForm=new();
        private List<Client> list;
        public ClientEditForm(int id,ClientForm _clientForm)
        {
            InitializeComponent();
            clientForm = _clientForm;
            using (DemkaPepeContext db = new DemkaPepeContext())
            {
                client = db.Clients.FirstOrDefault(p => p.Id == id)!;
                textBox1.Text = client.FirstName;
                textBox2.Text = client.LastName;
                textBox3.Text = client.Patronymic;
                dateTimePicker1.DataContext = client.Birthday;
                textBox4.Text = client.Email;
                maskedTextBox1.Text = client.Phone;
                FilePath = client.PhotoPath!;
                if (client.GenderCode == "1")
                {
                    comboBox1.Text = "Мужской";
                }
                else comboBox1.Text = "Женский";
                if (client.PhotoPath != "" && client.PhotoPath != null)
                {
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory +
                            @"\images\clients\" + client.PhotoPath);
                }

            }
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
                if (FilePath != "" && FilePath != client.PhotoPath)
                {
                    FileInfo file = new FileInfo(FilePath);
                    file.CopyTo(Environment.CurrentDirectory +
                        @"\images\clients\" + FileName, true);
                    client.PhotoPath = FileName;
                }
                db.Clients.Update(client);
                db.SaveChanges();
                List<Client> list = db.Clients.ToList();
                clientForm.UpdateForm(list);
            }
            
            this.Close();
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
    }
}
