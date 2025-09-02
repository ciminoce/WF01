namespace WF.Windows
{
    public partial class frmSumar : Form
    {
        public frmSumar()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                double numero1 = double.Parse(txtNumero1.Text);
                double numero2 = double.Parse(txtNumero2.Text);
                double suma = numero1 + numero2;
                MessageBox.Show($"La suma es {suma}", "Resultado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                InicializarControles();

            }
        }

        private bool ValidarDatos()
        {
            bool valido = true;
            errorProvider1.Clear();
            if(!double.TryParse(txtNumero1.Text, out _))
            {
                valido = false;
                errorProvider1.SetError(txtNumero1, "Número mal ingresado");
            }
            if (!double.TryParse(txtNumero2.Text, out _))
            {
                valido = false;
                errorProvider1.SetError(txtNumero2, "Número mal ingresado");
            }
            return valido;
        }

        private void frmSumar_Load(object sender, EventArgs e)
        {


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            InicializarControles();
        }

        private void InicializarControles()
        {
            txtNumero1.Clear();
            txtNumero2.Clear();
            txtNumero1.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult dr=MessageBox.Show("¿Desea salir?","Confirmar Salida",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (dr==DialogResult.Yes)
            {
                Application.Exit();

            }
        }

    }
}
