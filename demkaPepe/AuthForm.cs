using demkaPepe.models;
using Microsoft.VisualBasic.ApplicationServices;

namespace demkaPepe
{
    public partial class AuthForm : Form
    {
        public static AuthForm Instance;
        
        public AuthForm()
        {
            InitializeComponent();
            Instance = this;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (DemkaPepeContext db = new DemkaPepeContext())
            {
                Auth auth = db.Auths.FirstOrDefault(p => p.Name == textBoxLogin.Text)!;
                if (auth != null)
                {
     
                    if (auth.Password == textBoxPassword.Text)
                    {
                        AuthUser.Name = auth.Name;
                        AuthUser.Role = auth.Role;
                        MainForm form = new MainForm(this);
                        form.Show();
                        this.Hide();
                    }
                }
                else MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void AuthForm_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
