using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System.IO;

namespace FindYours.Tests;

public class PruebasNavegacion
{
    private const string UrlBase = "http://localhost:5000";

    private static EdgeDriver CrearNavegador()
    {
        var opciones = new EdgeOptions();
        opciones.AddArgument("--window-size=1600,1200");

        var navegador = new EdgeDriver(opciones);
        navegador.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;

        return navegador;
    }

    private static WebDriverWait CrearEspera(IWebDriver navegador)
    {
        return new WebDriverWait(navegador, TimeSpan.FromSeconds(10));
    }

    private static void GuardarCaptura(IWebDriver navegador, string nombreArchivo)
    {
        var carpetaCapturas = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Evidencias",
                "Capturas"));

        Directory.CreateDirectory(carpetaCapturas);

        var captura = ((ITakesScreenshot)navegador).GetScreenshot();

        captura.SaveAsFile(
            Path.Combine(carpetaCapturas, $"{nombreArchivo}.png"));
    }


    [Fact]
    public void Directorio_DebeMostrarBuscadorYFiltro()
    {
        using var navegador = CrearNavegador();

        navegador.Navigate().GoToUrl(UrlBase);

        var espera = CrearEspera(navegador);

        var encabezado = espera.Until(
            d => d.FindElement(By.TagName("h1")));

        Assert.Contains("Encuentra y comparte información", encabezado.Text);
        Assert.True(navegador.FindElement(By.Id("buscar")).Displayed);
        Assert.True(navegador.FindElement(By.Id("provincia")).Displayed);

        GuardarCaptura(navegador, "CP-01-Directorio");
    }

    [Fact]
    public void InicioSesion_DebeMostrarFormulario()
    {
        using var navegador = CrearNavegador();

        navegador.Navigate().GoToUrl(
            $"{UrlBase}/Cuenta/IniciarSesion");

        var espera = CrearEspera(navegador);

        var encabezado = espera.Until(
            d => d.FindElement(By.TagName("h1")));

        Assert.Contains("Iniciar sesión", encabezado.Text);
        Assert.True(navegador.FindElement(By.Id("Correo")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Contrasena")).Displayed);

        GuardarCaptura(navegador, "CP-02-InicioSesion");
    }

    [Fact]
    public void Registro_DebeMostrarFormulario()
    {
        using var navegador = CrearNavegador();

        navegador.Navigate().GoToUrl(
            $"{UrlBase}/Cuenta/Registrar");

        var espera = CrearEspera(navegador);

        var encabezado = espera.Until(
            d => d.FindElement(By.TagName("h1")));

        Assert.Contains("Crear cuenta", encabezado.Text);

        Assert.True(navegador.FindElement(By.Id("NombreCompleto")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Correo")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Contrasena")).Displayed);

        GuardarCaptura(navegador, "CP-02-InicioSesion");
        Assert.True(navegador.FindElement(By.Id("ConfirmarContrasena")).Displayed);

        GuardarCaptura(navegador, "CP-03-Registro");
    }

    [Fact]
    public void CrearPublicacion_SinAutenticacion_DebeRedirigirAlLogin()
    {
        using var navegador = CrearNavegador();

        navegador.Navigate().GoToUrl(
            $"{UrlBase}/Casos/Crear");

        var espera = CrearEspera(navegador);

        espera.Until(d =>
            d.Url.Contains("/Cuenta/IniciarSesion"));

        GuardarCaptura(navegador, "CP-04-RedireccionLogin");

        Assert.Contains("/Cuenta/IniciarSesion", navegador.Url);
    }

    [Fact]
    public void FormularioCrearPublicacion_DebeMostrarCampos()
    {
        using var navegador = CrearNavegador();

        RegistrarUsuario(navegador);

        navegador.Navigate().GoToUrl(
            $"{UrlBase}/Casos/Crear");

        var espera = CrearEspera(navegador);

        var encabezado = espera.Until(
            d => d.FindElement(By.TagName("h1")));

        Assert.Contains("Publicar un caso", encabezado.Text);

        Assert.True(navegador.FindElement(By.Id("NombreCompleto")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Edad")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Sexo")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Provincia")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Municipio")).Displayed);
        Assert.True(navegador.FindElement(By.Id("ZonaAproximada")).Displayed);
        Assert.True(navegador.FindElement(By.Id("FechaUltimaVez")).Displayed);
        Assert.True(navegador.FindElement(By.Id("Descripcion")).Displayed);
        Assert.True(navegador.FindElement(By.Id("InformacionAdicional")).Displayed);

        GuardarCaptura(navegador, "CP-05-FormularioPublicacion");
    }

    [Fact]
    public void PublicacionPropia_DebePermitirCrearEditarYEliminar()
    {
        using var navegador = CrearNavegador();
        var espera = CrearEspera(navegador);

        var identificador = Guid.NewGuid().ToString("N")[..8];
        var nombreCaso = $"PRUEBA SELENIUM {identificador}";
        var descripcionInicial = "Descripción inicial de prueba automatizada.";
        var descripcionEditada = "Descripción modificada por Selenium.";

        RegistrarUsuario(navegador);

        // CREAR PUBLICACIÓN
        navegador.Navigate().GoToUrl($"{UrlBase}/Casos/Crear");

        espera.Until(d => d.FindElement(By.Id("NombreCompleto")).Displayed);

        navegador.FindElement(By.Id("NombreCompleto")).SendKeys(nombreCaso);
        navegador.FindElement(By.Id("Edad")).SendKeys("25");

        new SelectElement(navegador.FindElement(By.Id("Sexo")))
            .SelectByText("Femenino");

        navegador.FindElement(By.Id("Provincia")).SendKeys("Santo Domingo");
        navegador.FindElement(By.Id("Municipio")).SendKeys("Santo Domingo Este");
        navegador.FindElement(By.Id("ZonaAproximada")).SendKeys("Zona de prueba");

        var campoFecha = navegador.FindElement(By.Id("FechaUltimaVez"));
        var fechaPrueba = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");

        ((IJavaScriptExecutor)navegador).ExecuteScript(@"
            arguments[0].value = arguments[1];
            arguments[0].dispatchEvent(new Event('input', { bubbles: true }));
            arguments[0].dispatchEvent(new Event('change', { bubbles: true }));
        ", campoFecha, fechaPrueba);

        navegador.FindElement(By.Id("Descripcion")).SendKeys(descripcionInicial);
        navegador.FindElement(By.Id("InformacionAdicional"))
            .SendKeys("Información generada exclusivamente para pruebas.");

        var botonEnviar = navegador.FindElement(
            By.XPath("//button[contains(normalize-space(), 'Enviar para revisión')]"));

        ((IJavaScriptExecutor)navegador).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});",
            botonEnviar);

        espera.Until(d => Convert.ToBoolean(
            ((IJavaScriptExecutor)d).ExecuteScript(@"
                const r = arguments[0].getBoundingClientRect();
                return r.top >= 0 && r.bottom <= window.innerHeight;
            ", botonEnviar)));

        botonEnviar.Click();

        espera.Until(d => d.Url.Contains("/Casos/MisPublicaciones"));
        Assert.Contains(nombreCaso, navegador.PageSource);

        // EDITAR PUBLICACIÓN
        var fila = espera.Until(d => d.FindElement(By.XPath(
            $"//tr[td[contains(normalize-space(), '{nombreCaso}')]]")));

        fila.FindElement(By.LinkText("Editar")).Click();

        espera.Until(d => d.FindElement(By.Id("Descripcion")).Displayed);

        var campoDescripcion = navegador.FindElement(By.Id("Descripcion"));
        campoDescripcion.Clear();
        campoDescripcion.SendKeys(descripcionEditada);

        var botonGuardar = navegador.FindElement(
            By.XPath("//button[contains(normalize-space(), 'Guardar cambios')]"));

        ((IJavaScriptExecutor)navegador).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});",
            botonGuardar);

        espera.Until(d => Convert.ToBoolean(
            ((IJavaScriptExecutor)d).ExecuteScript(@"
                const r = arguments[0].getBoundingClientRect();
                return r.top >= 0 && r.bottom <= window.innerHeight;
            ", botonGuardar)));

        botonGuardar.Click();

        espera.Until(d => d.Url.Contains("/Casos/MisPublicaciones"));
        Assert.Contains(nombreCaso, navegador.PageSource);

        // VERIFICAR QUE LA EDICIÓN SE GUARDÓ
        fila = espera.Until(d => d.FindElement(By.XPath(
            $"//tr[td[contains(normalize-space(), '{nombreCaso}')]]")));

        fila.FindElement(By.LinkText("Editar")).Click();

        espera.Until(d => d.FindElement(By.Id("Descripcion")).Displayed);

        Assert.Equal(
            descripcionEditada,
            navegador.FindElement(By.Id("Descripcion")).GetAttribute("value"));

        // ELIMINAR PUBLICACIÓN
        navegador.Navigate().GoToUrl($"{UrlBase}/Casos/MisPublicaciones");

        fila = espera.Until(d => d.FindElement(By.XPath(
            $"//tr[td[contains(normalize-space(), '{nombreCaso}')]]")));

        fila.FindElement(By.LinkText("Eliminar")).Click();

        espera.Until(d =>
            d.FindElement(By.TagName("h1")).Text == "Eliminar publicación");

        Assert.Contains(nombreCaso, navegador.PageSource);

        var botonEliminar = navegador.FindElement(
            By.XPath("//button[contains(normalize-space(), 'Sí, eliminar publicación')]"));

        ((IJavaScriptExecutor)navegador).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});",
            botonEliminar);

        espera.Until(d => Convert.ToBoolean(
            ((IJavaScriptExecutor)d).ExecuteScript(@"
                const r = arguments[0].getBoundingClientRect();
                return r.top >= 0 && r.bottom <= window.innerHeight;
            ", botonEliminar)));

        botonEliminar.Click();

        espera.Until(d => d.Url.Contains("/Casos/MisPublicaciones"));
        espera.Until(d => !d.PageSource.Contains(nombreCaso));

        GuardarCaptura(navegador, "CP-06-GestionPublicacion");

        Assert.Contains(
            "Todavía no has enviado publicaciones",
            navegador.PageSource);
    }
    private static void RegistrarUsuario(IWebDriver navegador)
    {
        var identificador = Guid.NewGuid().ToString("N")[..10];

        navegador.Navigate().GoToUrl(
            $"{UrlBase}/Cuenta/Registrar");

        var espera = CrearEspera(navegador);

        espera.Until(d =>
            d.FindElement(By.Id("NombreCompleto")).Displayed);

        navegador.FindElement(By.Id("NombreCompleto"))
            .SendKeys($"Usuario Selenium {identificador}");

        navegador.FindElement(By.Id("Correo"))
            .SendKeys($"selenium.{identificador}@findyours.test");

        navegador.FindElement(By.Id("Contrasena"))
            .SendKeys("findyours2026");

        navegador.FindElement(By.Id("ConfirmarContrasena"))
            .SendKeys("findyours2026");

        var botonCrear = espera.Until(d =>
        {
            var boton = d.FindElement(
                By.XPath("//button[contains(normalize-space(), 'Crear cuenta')]"));

            return boton.Displayed && boton.Enabled ? boton : null;
        });

        ((IJavaScriptExecutor)navegador).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});",
            botonCrear);

        espera.Until(d =>
        {
            var rectangulo = ((IJavaScriptExecutor)d).ExecuteScript(@"
                const r = arguments[0].getBoundingClientRect();
                return r.top >= 0 &&
                       r.bottom <= window.innerHeight &&
                       r.left >= 0 &&
                       r.right <= window.innerWidth;
            ", botonCrear);

            return Convert.ToBoolean(rectangulo);
        });

        botonCrear.Click();


        espera.Until(d =>
            !d.Url.Contains("/Cuenta/Registrar"));
    }
}




















