using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlan
    {
        string id;
        Position currentPosition;
        Position finalPosition;
        double velocidad;

        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
        }

        public void SetVelocidad(double velocidad)
        {
            this.velocidad = velocidad;
        }

        public void Mover(double tiempo)
        {
            double distancia = tiempo * this.velocidad / 60;

            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));

            if (hipotenusa > 0)
            {
                double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
                double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

                double x = currentPosition.GetX() + distancia * coseno;
                double y = currentPosition.GetY() + distancia * seno;

                Position nextPosition = new Position(x, y);

                if (currentPosition.Distancia(nextPosition) < hipotenusa)
                    currentPosition = nextPosition;
                else
                    currentPosition = finalPosition;
            }
        }

        public bool Destino()
        {
            bool resultado = false;
            if (currentPosition.GetX() == finalPosition.GetX() && currentPosition.GetY() == finalPosition.GetY())
                resultado = true;
            return resultado;
        }

        public bool Conflicto(FlightPlan b, double distanciaSeguridad)
        {
            bool hayConflicto = false;

            if (this.currentPosition.Distancia(b.currentPosition) < distanciaSeguridad)
                hayConflicto = true;

            return hayConflicto;
        }

        public Position GetCurrentPosition()
        {
            return currentPosition;
        }

        public string GetId()
        {
            return id;
        }

        public Position GetFinalPosition()
        {
            return finalPosition;
        }

        public double GetVelocidad()
        {
            return velocidad;
        }

        public string GetDatos()
        {
            return $"ID: {this.id}\nPosición: ({this.currentPosition.GetX():F2}, {this.currentPosition.GetY():F2})\nVelocidad: {this.velocidad:F2}";
        }

        public void EscribeConsola()
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2};{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.Destino())
                Console.WriteLine("El vuelo ha llegado a su destino");
            Console.WriteLine("******************************");
        }
    }
}