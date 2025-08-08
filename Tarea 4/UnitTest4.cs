using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace Tarea_4
{
    [TestClass]
    public class UnitTest4
    {
        [TestMethod]
        public void Historia5()
        {
            //Instancias de selenium Web Driver
            IWebDriver driver = new ChromeDriver();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            Reporte.IniciarReporte4();
            Reporte.test = Reporte.extent.CreateTest("Prueba barra de busqueda");

            //Metodo navegar y pasarle la URL
            driver.Navigate().GoToUrl("https://do.linkedin.com/");

            //maximizar pantalla
            driver.Manage().Window.Maximize();

            //Buscar boton login dentro del sistema
            IWebElement Login = driver.FindElement(By.LinkText("Iniciar sesión con el email"));
            Thread.Sleep(new Random().Next(1000, 3000));

            // Realizar click en el boton login
            Login.Click();
            Thread.Sleep(new Random().Next(1000, 3000));

            //Buscar campo de texto user
            IWebElement txtuser = wait.Until(d => d.FindElement(By.Name("session_key")));

            // Escribir en los campos de texto User
            txtuser.SendKeys("mirocasi561@gmail.com");
            Thread.Sleep(new Random().Next(1000, 3000));

            //Buscar campo de texto Password
            IWebElement txtpass = wait.Until(d => d.FindElement(By.Name("session_password")));

            // Escribir en los campos de texto Password
            txtpass.SendKeys("ProbandoLinkel16**");
            Thread.Sleep(new Random().Next(1000, 3000));


            ////Buscar boton Iniciar sesion dentro del sistema
            IWebElement Iniciar = driver.FindElement(By.CssSelector("button.btn__primary--large.from__button--floating"));
            Thread.Sleep(new Random().Next(1000, 3000));


            // Realizar click en el boton Iniciar
            Iniciar.Submit();
            Thread.Sleep(new Random().Next(1000, 3000));



            //Buscar elemento de barra busqueda
            IWebElement busqueda = wait.Until(driver6 => 
            {
                var elemento = driver.FindElement(By.CssSelector(".basic-input.search-global-typeahead__input.search-global-typeahead__input--nile-background.search-global-typeahead__input--ellipsis"));
                return (elemento != null && elemento.Enabled && elemento.Displayed) ? elemento : null;
            });
            busqueda.SendKeys("software development services");
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Buscar Contenido en Barra de busqueda 1");

            //Realizar click en la barra de busqueda 
            busqueda.SendKeys(Keys.Return);
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Buscar Contenido en Barra de busqueda 2");

            //Finalizar Reporte
            //Capturas.CapturarPantalla(driver, "Buscar Contenido en Barra de busqueda");
            Reporte.FinalizarReporte4();
        }
    }
}
