namespace Verifica_se_numero_primo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            int numero;
            if (int.TryParse(txtNumero.Text, out numero))
            {
                if (numero < 2)
                {
                    lblResultado.Text = "Não é primo.";
                    return;
                }

                bool ehPrimo = true;
                for (int i = 2; i <= Math.Sqrt(numero); i++)
                {
                    if (numero % i == 0)
                    {
                        ehPrimo = false;
                        break;
                    }
                }

                lblResultado.Text = ehPrimo ? "É primo!" : "Não é primo.";
            }
            else
            {
                lblResultado.Text = "Digite um número válido.";
            }
        }
    }
}
