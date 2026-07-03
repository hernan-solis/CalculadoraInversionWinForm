using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraInversion
{
    public class Rendimiento
    {
        private string banco;
        private string tipo;
        private double capitalInicial;
        private double tasa;
        private int iteraciones;
        private double rendimientoTotal;

        // YA AL CREAR EL OBJETO, CALCULO EL RENDIMIENTO
        public Rendimiento(string banco, string tipo, double capitalInicial, double tasa, int iteraciones)
        {
            this.banco = banco;
            this.tipo = tipo;
            this.capitalInicial = capitalInicial;
            this.tasa = tasa;
            this.iteraciones = iteraciones;
            this.rendimientoTotal = calcularRendimiento(capitalInicial, tasa, iteraciones);
        }



        // CREO LOS GETTERS, LOS SETTERS NO HACEN FALTA
        public string Banco { get { return banco; } }
        public string Tipo { get { return tipo; } }
        public double CapitalInicial { get { return capitalInicial; } }
        public double Tasa { get { return tasa; } }
        public int Iteraciones { get { return iteraciones; } }
        public double RendimientoTotal { get { return rendimientoTotal; } }


        // FUNCION QUE CALCULA EL RENDIMIENTO
        private double calcularRendimiento(double capitalInicial, double tasa, int iteraciones)
        {
            double rendimiento = 0;
            double capitalFinal = capitalInicial;

            for (int i = 0; i < iteraciones; i++)
            {
                capitalFinal += capitalFinal * (tasa / 100);
            }

            rendimiento = capitalFinal - capitalInicial;

            return rendimiento;
        }

        public static Rendimiento buscarMaximoRendimiento(List<Rendimiento> rendimientos)
        {
            Rendimiento maxRendimiento = rendimientos[0];
            foreach (Rendimiento r in rendimientos)
            {
                if (r.RendimientoTotal > maxRendimiento.RendimientoTotal)
                {
                    maxRendimiento = r;
                }
            }
            return maxRendimiento;
        }

    } 
}

