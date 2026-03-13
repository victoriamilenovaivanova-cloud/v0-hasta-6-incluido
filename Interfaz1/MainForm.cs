using FlightLib;
using System;
using System.Windows.Forms;

namespace Interfaz1
{
    public partial class MainForm : Form
    {
        FlightPlan planA;
        FlightPlan planB;
        double distanciaSeguridad;
        double tiempoCiclo;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void introducirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlightDataForm ventana = new FlightDataForm();
            ventana.ShowDialog();

            planA = ventana.planA;
            planB = ventana.planB;
        }

        private void introducirConfiguraciónToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ConfigForm ventana = new ConfigForm();
            ventana.ShowDialog();

            distanciaSeguridad = ventana.distanciaSeguridad;
            tiempoCiclo = ventana.tiempoCiclo;
        }

        private void iniciarSimulaciónToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (planA == null || planB == null)
            {
                MessageBox.Show("Primero debes introducir los planes de vuelo.");
                return;
            }

            SimulationForm ventana = new SimulationForm(planA, planB,tiempoCiclo);
            ventana.ShowDialog();
        }
    }
}
