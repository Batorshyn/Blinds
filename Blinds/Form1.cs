namespace Blinds
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double.TryParse(txtWidth.Text, out double width);
            double.TryParse(txtHeight.Text, out double height);

            double widthMeters = width / 100.0;
            double heightMeters = height / 100.0;

            double area = widthMeters * heightMeters;

            double pricePerSquareMeter = 0;

            if (radAluminum.Checked)
            {
                pricePerSquareMeter = 400.0;
            }
            else if (radPlastic.Checked)
            {
                pricePerSquareMeter = 190.0;
            }

            double totalCost = area * pricePerSquareMeter;

            lblCost.Text = totalCost.ToString("F2");
        }
    }
}
