using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System.Threading.Tasks;
using System.IO;

namespace Tarea_4
{
    public class Reporte
    {
        //Reporte para la historia 1
        public static ExtentReports extent;
        public static ExtentTest test;

        public static void IniciarReporte()
        {
            string rutaReporte = Path.Combine(Directory.GetCurrentDirectory(), "Reporte", "Reporte de Login.html");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaReporte));

            var htmlReporter = new ExtentSparkReporter(rutaReporte);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);

        }

        public static void FinalizarReporte()
        { 
            extent.Flush();
        }

        //Reporte de la historia 11
        public static ExtentReports extent11;
        public static ExtentTest test11;

        public static void IniciarReporte11()
        {
            string rutaReporte = Path.Combine(Directory.GetCurrentDirectory(), "Reporte", "Reporte de Login Fallido.html");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaReporte));

            var htmlReporter = new ExtentSparkReporter(rutaReporte);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);

            

        }

        public static void RegistrarFallo(string mensajeError) 
        {
            test.Fail("La prueba fallo" + mensajeError);
            extent.Flush();
        }

    

        //Reporte de la historia 2
        public static ExtentReports extent1;
        public static ExtentTest test1;

        public static void IniciarReporte2()
        {
            string rutaReporte = Path.Combine(Directory.GetCurrentDirectory(), "Reporte", "Reporte de Crear una Publicacion.html");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaReporte));

            var htmlReporter = new ExtentSparkReporter(rutaReporte);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);

        }

        public static void FinalizarReporte2()
        {
            extent.Flush();
        }


        //Reporte de la historia 4
        public static ExtentReports extent4;
        public static ExtentTest test4;

        public static void IniciarReporte4()
        {
            string rutaReporte = Path.Combine(Directory.GetCurrentDirectory(), "Reporte", "Reporte barra de busquedad.html");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaReporte));

            var htmlReporter = new ExtentSparkReporter(rutaReporte);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);

        }

        public static void FinalizarReporte4()
        {
            
            extent.Flush();
        }


        public static void IniciarReporte44()
        {
            string rutaReporte = Path.Combine(Directory.GetCurrentDirectory(), "Reporte", "Reporte de Crear Publicacion Fallido.html");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaReporte));

            var htmlReporter = new ExtentSparkReporter(rutaReporte);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);



        }

        public static void RegistrarFallo44(string mensajeError)
        {
            test.Fail("La prueba fallo" + mensajeError);
            extent.Flush();
        }





    }
}
