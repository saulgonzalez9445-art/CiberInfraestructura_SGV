using System.Text.RegularExpressions;

namespace ACT1_CIBERINFRAESTRUCTURA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public bool ValidatePasswordComplexity(string password)
        {
            // Regex: 
            // (?=.*[a-z]) : Al menos una minúscula
            // (?=.*[A-Z]) : Al menos una mayúscula
            // (?=.*\d)    : Al menos un número
            // (?=.*[^\da-zA-Z]) : Al menos un símbolo (no alfanumérico)
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).+$";
            return Regex.IsMatch(password, pattern);
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtPassword1.Text) || string.IsNullOrEmpty(txtPassword2.Text))
            {
                MessageBox.Show(
                   "Por favor, complete ambos campos antes de continuar.",
                   "Campos vacíos",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning
               );
                return; // Detener ejecución si hay campos vacíos
            }

            string contraseña1 = txtPassword1.Text;
            string contraseña2 = txtPassword2.Text;

            if (contraseña1.Length < 4 || contraseña2.Length < 4)
            {
                MessageBox.Show(
                   "La contraseña debe contener minimo 4 campos",
                   "Longitud incorrecta",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning
               );
                return;
            }

            if (!contraseña1.Equals(contraseña2))
            {
                MessageBox.Show(
                   "Por favor, confirma que las contraseñas son iguales",
                   "Contraseña no coincide",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning
               );
                txtPassword1.Clear();
                txtPassword2.Clear();
                txtPassword1.Focus();
                return;
            }

            if (ValidatePasswordComplexity(contraseña1) == true)
            {
                MessageBox.Show(
                "La contraseña ha sido validada",
                "✅ Correcta",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    "La contraseña no cumple los requisitos de seguridad.\n\n" +
                    "Debe contener:\n" +
                    "  ✗  Al menos una letra MAYÚSCULA (A-Z)\n" +
                    "  ✗  Al menos una letra minúscula (a-z)\n" +
                    "  ✗  Al menos un número (0-9)\n" +
                    "  ✗  Al menos un símbolo especial (!@#$%...)\n",
                    "Contraseña inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                txtPassword1.Clear();
                txtPassword2.Clear();
                txtPassword1.Focus(); // Devolver foco al primer campo
                return;
            }

        }
    }
}
