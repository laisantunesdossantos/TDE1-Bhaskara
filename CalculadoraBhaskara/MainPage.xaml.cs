namespace CalculadoraBhaskara
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            txDelta.Text = "";
            txRaizX1.Text = "";
            txRaizX2.Text = "";
            lbMensagem.Text = "";

            if (txCoefA.Text == "" || txCoefB.Text == "" || txCoefC.Text == "")
            {
                lbMensagem.Text = "Preencha todos os campos!";
                return;
            }

            float fCoefA = Convert.ToSingle(txCoefA.Text);
            float fCoefB = Convert.ToSingle(txCoefB.Text);
            float fCoefC = Convert.ToSingle(txCoefC.Text);

            if (fCoefA == 0)
            {
                lbMensagem.Text = "O valor de A não pode ser zero!";
                return;
            }

            float fDelta = fCoefB * fCoefB - 4 * fCoefA * fCoefC;
            txDelta.Text = fDelta.ToString("f2");

            if (fDelta < 0)
            {
                lbMensagem.Text = "A equação não possui raízes reais.";
            }
            else if (fDelta == 0)
            {
                float fRaiz = (-fCoefB) / (2 * fCoefA);
                txRaizX1.Text = fRaiz.ToString("f2");
                txRaizX2.Text = "-";
            }
            else
            {
                float fRaizDelta = (float)Math.Sqrt(fDelta);

                float fRaizX1 = (-fCoefB + fRaizDelta) / (2 * fCoefA);
                float fRaizX2 = (-fCoefB - fRaizDelta) / (2 * fCoefA);

                txRaizX1.Text = fRaizX1.ToString("f2");
                txRaizX2.Text = fRaizX2.ToString("f2");
            }
        }
    }
}