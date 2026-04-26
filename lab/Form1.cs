namespace lab
{
    public partial class frmOlympic : Form
    {
        public frmOlympic()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void AddCountryButton_Click(object sender, EventArgs e)
        {
            CountryMedal country = null;

            if (CountryBox.Text == "")
            {
                MessageBox.Show("Будь ласка, введіть назву країни!");
                return; 
            }

            int athletes = 0;
            int g = 0, s = 0, b = 0;

            int.TryParse(AthletesBox.Text, out athletes);
            int.TryParse(GoldBox.Text, out g);
            int.TryParse(SilverBox.Text, out s);
            int.TryParse(BronzeBox.Text, out b);

            if (GoldBox.Text != "" || SilverBox.Text != "" || BronzeBox.Text != "")
            {
                country = new CountryMedal(CountryBox.Text, athletes, g, s, b);
            }
            else if (AthletesBox.Text != "")
            {
                country = new CountryMedal(CountryBox.Text, athletes);
            }
            else
            {
                country = new CountryMedal(CountryBox.Text);
            }

            ResultBox.Text += country.GetInformation();
        }
    }
}
