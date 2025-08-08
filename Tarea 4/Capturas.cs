using OpenQA.Selenium;
using System;
using System.IO;

namespace Tarea_4
{
    public class Capturas
    {
        public static void CapturarPantalla(IWebDriver driver, string testName)
        {
            try
            {

                string screenshotsDir = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
                Directory.CreateDirectory(screenshotsDir);
                string filePath = Path.Combine(screenshotsDir, testName + ".png");

                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

                screenshot.SaveAsFile(filePath);
                Console.WriteLine("Captura realizada correctamente" + filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al realizar captura" + ex.Message);
            }
        }
        /*
        //Obtener la direccion del directorio donde se va a guardar la imagen
        private static string DirectoyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        //Metodo para realizar captura con selenium
        //Retorna la direccion de la imagen que se capturo
        public static string CapturarPantalla(IWebDriver driver) 
        {
            long milisegundo = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;

            string imagePaht = DirectoyPath + "//img " + milisegundo + ".png";
            Screenshot imagen = ((ITakesScreenshot)driver).GetScreenshot();
            /*string carpetaCapturas = Path.Combine(Directory.GetCurrentDirectory(), "Capturas");
            Directory.CreateDirectory(carpetaCapturas);

            imagen.SaveAsFile(imagePaht);

            return imagePaht;*/

        /*public static class Capturar
        {
            public static void CapturarPantalla(IWebDriver driver, string testName)
            {
                try
                {

                    string screenshotsDir = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
                    Directory.CreateDirectory(screenshotsDir);
                    string filePath = Path.Combine(screenshotsDir, testName + ".png");

                    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

                    screenshot.SaveAsFile(filePath);
                    Console.WriteLine("Captura realizada correctamente" + filePath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al realizar captura" + ex.Message);
                }
            }
        }*/


    }

}
