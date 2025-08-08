using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace Tarea_4
{
    [TestClass]
    public class UnitTest2
    {
        [TestMethod]
        public void Historia2()
        {
            //Prueba de Historia 2 Crear Publicacion - Camino feliz 

            //Instancias de selenium Web Driver
            IWebDriver driver = new ChromeDriver();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            Reporte.IniciarReporte2();
            Reporte.test = Reporte.extent.CreateTest("Prueba de Crear una publicacion en LinkedIn");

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
            Thread.Sleep(new Random().Next(2000, 5000));


            //Buscar boton de publicacion
            Capturas.CapturarPantalla(driver, "Crear una publicacion 01");
            IWebElement button = wait.Until(driver1 =>
            {
                var element = driver1.FindElement(By.CssSelector(".artdeco-button.artdeco-button--muted.artdeco-button--4.artdeco-button--tertiary.ember-view.MsaqebdkZsLUaBWmLVDMJSGNnzUhndCaJQk"));
                return (element != null && element.Enabled && element.Displayed) ? element : null;
            });
            button.Click();
            //Capturas.CapturarPantalla(driver, "Crear una publicacion 1");

            /*IWebElement btnPublicar = driver.FindElement(By.CssSelector(".artdeco-button.artdeco-button--muted.artdeco-button--4.artdeco-button--tertiary.ember-view.erTvtcHZnmIZxpHlvyzMNbVReMfRg"));
            Thread.Sleep(new Random().Next(1000, 2000));

            //Realizar click en el boton de publicar
           /* btnPublicar.Click();
            Thread.Sleep(new Random().Next(1000, 2000));*/


            //Escribir Publicacion
            IWebElement txtpublicar = wait.Until(driver2 =>
            { 
                var elemento = driver.FindElement(By.CssSelector(".ql-editor.ql-blank"));
                return (elemento != null && elemento.Enabled && elemento.Displayed) ? elemento : null;

            });
               // driver.FindElement(By.CssSelector(".ql-editor.ql-blank"));
            txtpublicar.SendKeys("Publicacion nueva probando");
            Thread.Sleep(new Random().Next(1000, 1000));
            //Capturas.CapturarPantalla(driver, "Crear una publicacion 2");

            //Buscar boton para publicar
            IWebElement btnpublico = driver.FindElement(By.CssSelector(".share-actions__primary-action.artdeco-button.artdeco-button--2.artdeco-button--primary.ember-view"));
             Thread.Sleep(new Random().Next(1000, 1000));
            //Capturas.CapturarPantalla(driver, "Crear una publicacion 3");

            //Realizar click en boton de publicar
            btnpublico.Click();
            Thread.Sleep(new Random().Next(1000, 3000));
            //Capturas.CapturarPantalla(driver, "Crear una publicacion 4");


            //Finalizar Reporte 
            //Capturas.CapturarPantalla(driver, "Crear una publicacion");
            Reporte.FinalizarReporte2();

        }
        [TestMethod]
        public void Historia22()
        {
            //Prueba de Historia 2 Crear Publicacion - Prueba Negativa
            //Instancias de selenium Web Driver
            IWebDriver driver = new ChromeDriver();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            Reporte.IniciarReporte44();
            Reporte.test = Reporte.extent.CreateTest("Prueba de Cancelar publicacion en LinkedIn");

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


            //Buscar elemento

            //Buscar boton de publicacion
            IWebElement buttonF = wait.Until(driver5 =>
            {
                var element = driver5.FindElement(By.CssSelector(".artdeco-button.artdeco-button--muted.artdeco-button--4.artdeco-button--tertiary.ember-view.MsaqebdkZsLUaBWmLVDMJSGNnzUhndCaJQk"));
                return (element != null && element.Enabled && element.Displayed) ? element : null;
            });
            buttonF.Click();
            Capturas.CapturarPantalla(driver, "Cancelar una publicacion 1");

            /*IWebElement cfalla = driver.FindElement(By.CssSelector(".artdeco-button.artdeco-button--muted.artdeco-button--4.artdeco-button--tertiary.ember-view.erTvtcHZnmIZxpHlvyzMNbVReMfRg"));
            cfalla.Click();
            Thread.Sleep(new Random().Next(1000, 3000));*/

            //Escribir en el texto
            IWebElement txtpublicarF = wait.Until(driver3 =>
            {
                var elemento = driver3.FindElement(By.CssSelector(".ql-editor.ql-blank"));
                return (elemento != null && elemento.Enabled && elemento.Displayed) ? elemento : null;

            });
            // driver.FindElement(By.CssSelector(".ql-editor.ql-blank"));
            txtpublicarF.SendKeys("Prueba de no publicar");
            Thread.Sleep(new Random().Next(1000, 1000));
            Capturas.CapturarPantalla(driver, "Cancelar una publicacion 2");

            /* IWebElement txtfalla = driver.FindElement(By.CssSelector(".ql-editor"));
             txtfalla.SendKeys("Prueba de no publicar");
             Thread.Sleep(new Random().Next(1000, 3000));*/

            //Buscar elemento cancelar
            IWebElement btncan = wait.Until(driver4 => 
            {
                var elemento = driver.FindElement(By.CssSelector(".artdeco-button.artdeco-button--circle.artdeco-button--muted.artdeco-button--2.artdeco-button--tertiary.ember-view.artdeco-modal__dismiss"));
                return (elemento != null && elemento.Enabled && elemento.Displayed) ? elemento : null;
            });
            btncan.Click();
            Thread.Sleep(new Random().Next(1000, 3000));
            Capturas.CapturarPantalla(driver, "Cancelar una publicacion 3");

            //Elemento descartar
            IWebElement btndesc = driver.FindElement(By.CssSelector(".artdeco-button.artdeco-button--2.artdeco-button--secondary.ember-view.artdeco-modal__confirm-dialog-btn"));
            //Capturas.CapturarPantalla(driver, "Cancelar una publicacion");
            btndesc.Click();
            Thread.Sleep(new Random().Next(1000, 3000));


            //Finalizar Reporte 
            //Capturas.CapturarPantalla(driver, "Cancelar una publicacion");
            Reporte.RegistrarFallo44("Reporte de Crear Publicacion Fallido");

        }
    }
}
