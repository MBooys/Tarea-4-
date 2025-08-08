using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace Tarea_4
{
    [TestClass]
    public class UnitTest3
    {
        [TestMethod]
        public void Hisotria3()
        {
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


            //Entrar al pefil para editar
            IWebElement busqueda = driver.FindElement(By.CssSelector(".artdeco-card.XfoKcMBjKRVjXUBsCMceMlnSarjattUbnac.mb2.overflow-hidden.profile-card"));

            //Entrar al perfil
            busqueda.Click();

            //Buscar boton para editar publicacion
            IWebElement btneditar = driver.FindElement(By.CssSelector(".feed-shared-control-menu__trigger.artdeco-button.artdeco-button--tertiary.artdeco-button--muted.artdeco-button--1.artdeco-button--circle.artdeco-dropdown__trigger.artdeco-dropdown__trigger--placement-bottom.ember-view"));
            Thread.Sleep(new Random().Next(1000, 3000));
    
            //Realizar click en boton editar
            btneditar.Click();
            Thread.Sleep(new Random().Next(1000, 3000));


            /*//Complemento unido

          //Buscar boton menu para editar publicacion
          IWebElement btneditar = driver.FindElement(By.CssSelector(".feed-shared-control-menu__trigger.artdeco-button.artdeco-button--tertiary.artdeco-button--muted.artdeco-button--1.artdeco-button--circle.artdeco-dropdown__trigger.artdeco-dropdown__trigger--placement-bottom.ember-view"));
          Thread.Sleep(new Random().Next(1000, 3000));

          //Realizar click en boton editar
          btneditar.Click();
          Thread.Sleep(new Random().Next(1000, 3000));



          //Buscar boto edicion 
          IWebElement btnedita2 = driver.FindElement(By.CssSelector(".feed-share-control-menu__headline.t-15-t-black.t-bold"));
          Thread.Sleep(new Random().Next(1000, 3000));

          //Click en editar publicacion
          btnedita2.Click();
          Thread.Sleep(new Random().Next(1000, 3000));

          //Buscar formulario para editar
          IWebElement busfor = driver.FindElement(By.CssSelector(".ql-editor"));
          busfor.SendKeys("Mi primer cambio");
          Thread.Sleep(new Random().Next(1000, 3000));

          //Buscar boton guardar 
          IWebElement busG = driver.FindElement(By.CssSelector(".share-actions__primary-action.artdeco-button.artdeco-button--2.artdeco-button--primary.ember-view"));
          Thread.Sleep(new Random().Next(1000, 3000));

          //Realizar click en guardar
          busG.Click();*/
        }
    }
}
