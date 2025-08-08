using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Threading;

namespace Tarea_4
{
    [TestClass]
    public class UnitTest1
    {
        /* [TestMethod]
         public void TestMethod1()
         {   }*/

        [TestMethod]
        public void Historia1() 
        {
            //Prueba de Historia 1 Login - Camino feliz 

            //Instancias de selenium Web Driver
            IWebDriver driver = new ChromeDriver();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            Reporte.IniciarReporte();
            Reporte.test = Reporte.extent.CreateTest("Prueba de Login en LinkedIn");

            //Metodo navegar y pasarle la URL
            driver.Navigate().GoToUrl("https://do.linkedin.com/");

            //maximizar pantalla
            driver.Manage().Window.Maximize();

            //Buscar boton login dentro del sistema
            IWebElement Login = driver.FindElement(By.LinkText("Iniciar sesión con el email"));
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 1");

            // Realizar click en el boton login
            Login.Click();
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 2");

            //Buscar campo de texto user
            IWebElement txtuser = wait.Until(d => d.FindElement(By.Name("session_key")));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 3");

            // Escribir en los campos de texto User
            txtuser.SendKeys("mirocasi561@gmail.com");
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 4");

            //Buscar campo de texto Password
            IWebElement txtpass = wait.Until(d => d.FindElement(By.Name("session_password")));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 5");

            // Escribir en los campos de texto Password
            txtpass.SendKeys("ProbandoLinkel16**");
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 6");

            ////Buscar boton Iniciar sesion dentro del sistema
            IWebElement Iniciar = driver.FindElement(By.CssSelector("button.btn__primary--large.from__button--floating"));
            Thread.Sleep(new Random().Next(1000, 3000));

            Capturas.CapturarPantalla(driver, "Iniciar Sesion 6");

            // Realizar click en el boton Iniciar
            Iniciar.Submit();
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Iniciar Sesion 8");

            //Finalizar Reporte 
           // Capturas.CapturarPantalla(driver, "Iniciar Sesion");
            Reporte.FinalizarReporte();


           
            
        }

        [TestMethod]
        public void Historia11()
        {
            //Prueba de Historia 1 Login - Prueba negativa

            //Instancia de selenium Web Driver
            IWebDriver driver = new ChromeDriver();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            Reporte.IniciarReporte11();
            Reporte.test = Reporte.extent.CreateTest("Prueba de Login fallida en LinkedIn");

            //Metodo navegar y pasarle la URL
            driver.Navigate().GoToUrl("https://do.linkedin.com/");

            //maximizar pantalla
            driver.Manage().Window.Maximize();

            //Buscar boton login dentro del sistema
            IWebElement Login = driver.FindElement(By.LinkText("Iniciar sesión con el email"));
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Login Fallido 1");

            // Realizar click en el boton login
            Login.Click();
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Login Fallido 2");

            //Buscar campo de texto user
            IWebElement txtuser = wait.Until(d => d.FindElement(By.Name("session_key")));
            Capturas.CapturarPantalla(driver, "Login Fallido 3");

            // Escribir en los campos de texto User
            txtuser.SendKeys("1255546@gmail.com");
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Login Fallido 4");

            //Buscar campo de texto Password
            IWebElement txtpass = wait.Until(d => d.FindElement(By.Name("session_password")));
            Capturas.CapturarPantalla(driver, "Login Fallido 5");

            // Escribir en los campos de texto Password
            txtpass.SendKeys("Prueba12345688");
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Login Fallido 5");


            ////Buscar boton Iniciar sesion dentro del sistema
            /*IWebElement Iniciar = driver.FindElement(By.ClassName("btn__primary--large from__button--floating"));*/
            IWebElement Iniciar = driver.FindElement(By.CssSelector("button.btn__primary--large.from__button--floating"));

            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Login Fallido 6");

            // Realizar click en el boton Iniciar
            Iniciar.Submit();
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Login Fallido 7");

            //Finalizar Reporte 
            //Capturas.CapturarPantalla(driver, "Login Fallido");
            Reporte.RegistrarFallo("Reporte de Login Fallido");
            
        }


    }
}
