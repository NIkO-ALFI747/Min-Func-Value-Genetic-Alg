namespace Min_Func_Value_Genetic_Alg._1._0
{
    public partial class AlgResultsForm : Form
    {
        public AlgResultsForm()
        {
            InitializeComponent();
        }
        public void addTextTo_tB_startPopulation(string text)
        {
            tB_startPopulation.Text = text;
        }
        public void addTextTo_tB_resAlgorithm(string text)
        {
            tB_resAlgorithm.Text = text;
        }
        public void deleteAllTextInTextBoxes()
        {
            tB_startPopulation.Text = "";
            tB_resAlgorithm.Text = "";
        }
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            // отмена закрытия
            e.Cancel = true;
            // скрытие окна
            Hide();
        }
    }
}
