using System;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace Interfaz1
{
    public partial class SimulationForm : Form
    {
        FlightPlan planA;
        FlightPlan planB;
        double tiempoCiclo;

        public SimulationForm(FlightPlan a, FlightPlan b, double t)
        {
            InitializeComponent();
            planA = a;
            planB = b;
            this.tiempoCiclo = t;
            this.Paint += SimulationForm_Paint;
        }

        private void SimulationForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.DrawRectangle(Pens.Black, 20, 20, 500, 400);

            Pen penTrayectoria = new Pen(Color.Gray, 1);
            penTrayectoria.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

            if (planA != null)
            {
                float origenAX = 20 + (float)planA.GetCurrentPosition().GetX();
                float origenAY = 20 + (float)planA.GetCurrentPosition().GetY();
                float destinoAX = 20 + (float)planA.GetFinalPosition().GetX();
                float destinoAY = 20 + (float)planA.GetFinalPosition().GetY();

                g.DrawLine(penTrayectoria, origenAX, origenAY, destinoAX, destinoAY);

                int x1 = 20 + (int)planA.GetCurrentPosition().GetX();
                int y1 = 20 + (int)planA.GetCurrentPosition().GetY();

                g.FillEllipse(Brushes.Blue, x1, y1, 10, 10);
                g.DrawString(planA.GetId(), this.Font, Brushes.Blue, x1 + 12, y1);
            }

            if (planB != null)
            {
                float origenBX = 20 + (float)planB.GetCurrentPosition().GetX();
                float origenBY = 20 + (float)planB.GetCurrentPosition().GetY();
                float destinoBX = 20 + (float)planB.GetFinalPosition().GetX();
                float destinoBY = 20 + (float)planB.GetFinalPosition().GetY();

                g.DrawLine(penTrayectoria, origenBX, origenBY, destinoBX, destinoBY);

                int x2 = 20 + (int)planB.GetCurrentPosition().GetX();
                int y2 = 20 + (int)planB.GetCurrentPosition().GetY();

                g.FillEllipse(Brushes.Red, x2, y2, 10, 10);
                g.DrawString(planB.GetId(), this.Font, Brushes.Red, x2 + 12, y2);
            }
        }

        private void btnAvanzar_Click(object sender, EventArgs e)
        {
            if (planA != null)
            {
                planA.Mover(tiempoCiclo);
            }

            if (planB != null)
            {
                planB.Mover(tiempoCiclo);
            }

            this.Invalidate();
        }

        private void SimulationForm_Load(object sender, EventArgs e)
        {
        }

        private void SimulationForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (planA != null)
            {
                double avionAX = 20 + planA.GetCurrentPosition().GetX();
                double avionAY = 20 + planA.GetCurrentPosition().GetY();

                double distanciaA = Math.Sqrt(Math.Pow(e.X - avionAX, 2) + Math.Pow(e.Y - avionAY, 2));

                if (distanciaA < 15)
                {
                    MessageBox.Show(planA.GetDatos(), "Información Avión A", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            if (planB != null)
            {
                double avionBX = 20 + planB.GetCurrentPosition().GetX();
                double avionBY = 20 + planB.GetCurrentPosition().GetY();

                double distanciaB = Math.Sqrt(Math.Pow(e.X - avionBX, 2) + Math.Pow(e.Y - avionBY, 2));

                if (distanciaB < 15)
                {
                    MessageBox.Show(planB.GetDatos(), "Información Avión B", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}