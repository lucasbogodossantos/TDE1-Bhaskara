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
            if (!float.TryParse(txA.Text, out float a) ||
                !float.TryParse(txB.Text, out float b) ||
                !float.TryParse(txC.Text, out float c))
            {
                txDelta.Text = "";
                txResultado.Text = "Preencha todos os campos corretamente";
                return;
            }

            if (a == 0)
            {
                txDelta.Text = "";
                txResultado.Text = "A não pode ser zero (não é do 2º grau)";
                return;
            }

            float fDelta = (b * b) - (4 * a * c);
            txDelta.Text = String.Format("{0:f2}", fDelta);

            if (fDelta < 0)
            {
                txResultado.Text = "A equação não possui raízes reais";
            }
            else if (fDelta == 0)
            {
                float fX = -b / (2 * a);
                txResultado.Text = String.Format("X = {0:f2}", fX);
            }
            else
            {
                float fRaizDelta = MathF.Sqrt(fDelta);
                float fX1 = (-b + fRaizDelta) / (2 * a);
                float fX2 = (-b - fRaizDelta) / (2 * a);
                txResultado.Text = String.Format("X1 = {0:f2}  |  X2 = {1:f2}", fX1, fX2);
            }
        }
    }
}