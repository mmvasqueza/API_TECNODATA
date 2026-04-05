using TECNODATA_API.Dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

//La responsabilidad del controlador es resolver las request (peticiones) del navegador (Cliente)
//Tipos de respuestas que podemos hacer desde el backend
//Este controller tiene varias responsabilidades necesario implementar arquitectura
namespace TECNODATA_API.Controllers
{
    //SOLID: es una lista de principios o buenas practicas de programacion
    //que nos orienta a escribir codigo mas testeable, mantenible, escalable 
    // D: significa principio inversion de dependencia (inyexion de dependencia)
    // El codigo debe depender de abstracciones y no de implementaciones

    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        //Instanciamos la interfaz de tipo privada 
        //Se denomina clase abstracta(Interfaces) la cual es una entidad
        //que define las reglas sobre lo que se puede hacer pero no como se hacen.
        private IPeopleDominio _peopleDominio;

        //private IProductoDominio _productoDominio;

        //V1: IMPLEMENTANDO la clase abstracta IPeopleDominio en el constructor.
        //Creamos el constructor, este se tiene que llamar igual que el nombre del controllercon esto podemos
        //crear un objeto de la interfaz IPeopleDominio utilizando la clase PersonaDominio
        //OJO: Este codigo deberia esta en una clase central por futuros cambios por que implementamos por cada controlador

        //public PeopelController() 
        //{ 
        //    //Aqui estamos implementando desde el constructor del Controlador
        //    _peopleDominio = new PersonaDominio();
        //}

        //V2: Inyeccion de dependencia 
        // Dentro del constructor 2 cosas a solucionar, no depender de la implementacion
        // y tener acceso a esas implementaciones de la interfaz cuando necesitemos utilizarlas.
        public PeopleController(IPeopleDominio peopleDominio)
        {
            //Aqui estamos inyectando desde el constructor del Controlador
            _peopleDominio = peopleDominio;
            //_productoDominio = productoDominio;
        }



        // postmant por medio de la petición http
        // Aqui retornamos la información registradas en la lista de Personas
        [HttpGet("all")]
        public ActionResult<List<Personas>> GetPersonas()
        {

            //var personas = Repository.ListaPersonas.ToList();
            var personas = _peopleDominio.All();

            //Iniciamos validando cada uno de los escenarios posibles
            //Verificamos que el objeto venga nulo y le retornamos una respuesta 404
            if (personas == null)
            {
                return NotFound();// Respuesta http 404
            }
            return Ok(personas); // Respuesta http 200

        }

       

        // Aqui retornamos la información registradas en la lista de Personas por el parametro id
        // V1. Tiene un problema si filtramos un id que no existe se rompe el codigo
        //[HttpGet("{ id }")]
        //public Personas Get( int id) => Repository.ListaPersonas.First(p => p.Id == id);


        // Retorna la información registradas en la lista de Personas por el parametro id
        //Cambiamos el metodo anterior por el tipo ActionResult<Personas> para Validar los elementos Objeto Persona'
        [HttpGet("{id}")]
        public ActionResult<Personas> Get(int id)
        {
            //Representa el recurso que obtemos del Repositorio 
            //Vamos a cambiar la funcion First por FirstOrDefault por que esta funcion retorna un null
            //si no encuentra nada dentro del objeto Persona.
            var peopel = Repository.ListaPersonas.FirstOrDefault(p => p.Id == id);

            //Iniciamos validando cada uno de los escenarios posibles
            //Verificamos que el objeto venga nulo y le retornamos una respuesta 404
            if (peopel == null)
            {
                return NotFound();// Respuesta http 404
            }
            return Ok(peopel); // Respuesta http 200

        }



        //[HttpGet("{id}")]
        //public ActionResult<Productos> GetById(int id)
        //{
        //    //Representa el recurso que obtemos del Repositorio 
        //    //Vamos a cambiar la funcion First por FirstOrDefault por que esta funcion retorna un null
        //    //si no encuentra nada dentro del objeto Persona.
        //    var product = Repositorio.ListaProductos.FirstOrDefault(p => p.Id == id);
        //    //Iniciamos validando cada uno de los escenarios posibles
        //    //Verificamos que el objeto venga nulo y le retornamos una respuesta 404
        //    if (product == null)
        //    {
        //        return NotFound();// Respuesta http 404
        //    }
        //    return Ok(product); // Respuesta http 200

        //}

        // Aqui retornamos la información registradas en la lista de Personas por el parametro searchByName
        // Utilizamos ToUpper() para colocar todos los caracteres de la busqueda el mayusculas 
        // para que no importe como escribas el parametro (mayusculas/minusculas).
        //[HttpGet("search/{searchByName}")]
        //public List<Personas> Get(string searchByName) =>
        //    Repository.ListaPersonas.Where(p => p.Nombre.ToUpper().Contains(searchByName.ToUpper())).ToList();


        [HttpGet("search/{parametro}")]
        public ActionResult<List<Personas>> Get(string parametro)
        {
            var lista = _peopleDominio.BuscarXNombre(parametro).ToList();
            //Iniciamos validando cada uno de los escenarios posibles
            //Verificamos que el objeto venga nulo y le retornamos una respuesta 404
            if (lista == null)
            {
                return NotFound();// Respuesta http 404
            }
            return Ok(lista); // Respuesta http 200

        }



        //Insertamos nuevas personas
        [HttpPost]
        public IActionResult Add(Personas persona)
        {
            //V1:Verificamos si el string ingresado en el nombre de la persona este lleno
            //if(string.IsNullOrEmpty(persona.Nombre))
            //{
            //    return BadRequest(); // http 400
            //

            //V2:Verificamos si el string ingresado en el nombre de la persona este lleno
            //pero esta vez haciendo uso del metodo Validate que esta en la interfaz que 
            //implementamos a traves de la clase Persona
            if (!_peopleDominio.Validate(persona))
            {
                return BadRequest(); // http 400
            }

            //Esto se va a guardar en la memoria RAM
            Repository.ListaPersonas.Add(persona);

            return NoContent(); // http 204
        }

    }

    //Repositorio para obtener una lista de tipo Personas
    public class Repository 
    {
        //Aqui vamos a retornar la lista de tipo Personas
        public static List<Personas> ListaPersonas = new List<Personas>
        {
            new Personas() {
                Id = 1, Nombre = "Marcelo", FechaNacimiento = new DateTime(1999,11,22)
            },
            new Personas() {
                Id = 2,
                Nombre = "Juan",
                FechaNacimiento = new DateTime(1972,11,1)
            },
            new Personas() {
                Id = 3,
                Nombre = "Pedro",
                FechaNacimiento = new DateTime(1977,6,11)
            },
            new Personas() {
                Id = 4,
                Nombre = "Hercules",
                FechaNacimiento = new DateTime(1900,1,11)
            }
        };
    }



 

    //Repositorio para obtener una lista de tipo Personas
    //public class Repositorio
    //{
    //    private static readonly List<Productos> productos = new List<Productos>
    //    {
    //        new Productos() {
    //            Id = 1, Title = "laser",  Precio = 80.02M, Categoria = "Accesorios"
    //        },
    //        new Productos() {
    //            Id = 2, Title = "Espatulas", Precio = 50.02M, Categoria = "Utencilio"
    //        },
    //        new Productos() {
    //            Id = 3,Title = "Leche",   Precio = 20.02M, Categoria = "Especies",
    //        },
    //        new Productos() {
    //            Id = 4,Title = "batidora", Precio = 200.02M,Categoria = "Accesorios"
    //        }
    //    };

    //    //Aqui vamos a retornar la lista de tipo Personas
    //    public static List<Productos> ListaProductos = productos;
    //}
    //Vamos a crear una clase para simular una entidad del objeto llamado 'Personas'
    //Por fines de la clase se coloco aqui pero no es lo adecuado.
    public class Personas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
    }

    class Productos
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Precio { get; set; }
        public string Categoria { get; set; }
    }
}
