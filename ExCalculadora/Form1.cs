namespace ExCalculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double numero1;
        double numero2;
        string operacao;

        private void btnVirgula_Click(object sender, EventArgs e)
        {
            txtTela.Text += ",";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            txtTela.Clear();
        }

        private void btnSete_Click(object sender, EventArgs e)
        {
            txtTela.Text += "7";
        }

        private void btnOito_Click(object sender, EventArgs e)
        {
            txtTela.Text += "8";
        }

        private void btnNove_Click(object sender, EventArgs e)
        {
            txtTela.Text += "9";
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {

            numero1 = Convert.ToDouble(txtTela.Text);
            operacao = "/";
            txtTela.Clear();
        }

        private void btnQuatro_Click(object sender, EventArgs e)
        {
            txtTela.Text += "4";
        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            txtTela.Text += "5";
        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            txtTela.Text += "6";
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtTela.Text);
            operacao = "*";
            txtTela.Clear();
        }

        private void btnUm_Click(object sender, EventArgs e)
        {
            txtTela.Text += "1";
        }

        private void btnDois_Click(object sender, EventArgs e)
        {
            txtTela.Text += "2";
        }

        private void btnTres_Click(object sender, EventArgs e)
        {
            txtTela.Text += "3";
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtTela.Text);
            operacao = "-";
            txtTela.Clear();
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            txtTela.Text += "0";
        }

        private void btnNegativo_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtTela.Text);
            operacao = "*";
            txtTela.Clear();
        }

        private void btnSomar_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtTela.Text);
            operacao = "+";
            txtTela.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            numero2 = Convert.ToDouble(txtTela.Text);

            if (operacao == "+")
            {
                txtTela.Text = (numero1 + numero2).ToString();
            }

            if (operacao == "-")
            {
                txtTela.Text = (numero1 - numero2).ToString();
            }

            if (operacao == "*")
            {
                txtTela.Text = (numero1 * numero2).ToString();
            }

            if (operacao == "/")
            {
                txtTela.Text = (numero1 / numero2).ToString();
            }
        }
    }
}
