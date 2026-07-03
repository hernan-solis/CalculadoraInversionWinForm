using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraInversion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //OBTENGO VALORES INGRESADOS POR EL USUARIO
            double capital = (double)nupCap.Value;
            double bp1 = (double)nupProv1.Value;
            double bp2 = (double)nupProv2.Value;
            double bp3 = (double)nupProv3.Value;
            double bn1 = (double)nupNac1.Value;
            double bn2 = (double)nupNac2.Value;
            double bn3 = (double)nupNac3.Value;
            double bh1 = (double)nupHip1.Value;
            double bh2 = (double)nupHip2.Value;
            double bh3 = (double)nupHip3.Value;

            // CALCULO TASAS TOTALES
            double bpTasaTotal = bp1 + bp2 + bp3;
            double bnTasaTotal = bn1 + bn2 + bn3;
            double bhTasaTotal = bh1 + bh2 + bh3;
            
            // CALCULO TASAS PROM ANUAL
            double bpTasaPromAnual = bpTasaTotal / 3;
            double bnTasaPromAnual = bnTasaTotal / 3;
            double bhTasaPromAnual = bhTasaTotal / 3;

            // CALCULO TASAS PROM TRIMESTRAL
            double bpTasaPromTrimestral = bpTasaPromAnual / 4;  
            double bnTasaPromTrimestral = bnTasaPromAnual / 4;
            double bhTasaPromTrimestral = bhTasaPromAnual / 4;

            // CALCULO TASAS PROM MENSUAL
            double bpTasaPromMensual = bpTasaPromAnual / 12;
            double bnTasaPromMensual = bnTasaPromAnual / 12;
            double bhTasaPromMensual = bhTasaPromAnual / 12;

            // CREO LOS RENDIMIENTOS 
            Rendimiento rBpAnual = new Rendimiento("PROVINCIA", "ANUAL", capital, bpTasaPromAnual, 1);
            Rendimiento rBnAnual = new Rendimiento("NACIÓN", "ANUAL", capital, bnTasaPromAnual, 1);
            Rendimiento rBhAnual = new Rendimiento("HIPOTECARIO", "ANUAL", capital, bhTasaPromAnual, 1);
            Rendimiento rBpTrimestral = new Rendimiento("PROVINCIA", "TRIMESTRAL", capital, bpTasaPromTrimestral, 4);
            Rendimiento rBnTrimestral = new Rendimiento("NACIÓN", "TRIMESTRAL", capital, bnTasaPromTrimestral, 4);
            Rendimiento rBhTrimestral = new Rendimiento("HIPOTECARIO", "TRIMESTRAL", capital, bhTasaPromTrimestral, 4);
            Rendimiento rBpMensual = new Rendimiento("PROVINCIA", "MENSUAL", capital, bpTasaPromMensual, 12);
            Rendimiento rBnMensual = new Rendimiento("NACIÓN", "MENSUAL", capital, bnTasaPromMensual, 12);
            Rendimiento rBhMensual = new Rendimiento("HIPOTECARIO", "MENSUAL", capital, bhTasaPromMensual, 12);

            // LOS AGREGO A UNA LISTA
            List<Rendimiento> rendimientos = new List<Rendimiento>
            {
                rBpAnual, rBnAnual, rBhAnual,
                rBpTrimestral, rBnTrimestral, rBhTrimestral,
                rBpMensual, rBnMensual, rBhMensual
            };

            // ME QUEDO CON EL MEJOR RENDIMIENTO Y LA INFO
            Rendimiento rendimientoMax = Rendimiento.buscarMaximoRendimiento(rendimientos); ;


            // MUESTRA EL RESULTADO Y LA INFO EN EL LABEL CALCULO
            lblCalculo.Text =
                  $"BANCO: {rendimientoMax.Banco}\n" +
                  $"TIPO: {rendimientoMax.Tipo}\n" +
                  $"RENDIMIENTO: {rendimientoMax.RendimientoTotal:C}";

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //seteo inicial
            nupCap.Value = 850000;
           
        }

        
    }
}
