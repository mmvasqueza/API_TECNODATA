using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TECNODATA_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : ControllerBase
    {
        #region Metodos del controlador Operation
        //Metodo del Controlador 
        [HttpGet]
        public decimal Get(decimal a, decimal b)
        {
            return a + b;

        }

        //Este metodo recibe como parametros las variables a las que tiene acceso desde el Header de navegador.
        [HttpPost]
        public decimal Add(decimal a, decimal b, Numbers number, [FromHeader] string host,
                        [FromHeader(Name = "Content-Length")] string ContentLength,
                        [FromHeader(Name = "X-Headers")] string nameApp,
                        [FromHeader(Name = "Connection")] string connection
                        //[FromHeader(Name = "Date")] string date
                        )         
        {
            Console.WriteLine("Parametro Conexion: " + connection);
            Console.WriteLine("Parametro Brand: " + nameApp);
            Console.WriteLine("Parametro Host: "+ host);
            Console.WriteLine("Parametro ContentLength : "+ ContentLength);
            
            return  number.A - number.B;

            //return a - b;
        }


        [HttpPut]
        public decimal Edit(decimal a, decimal b)
        {
            return a * b;

        }

        [HttpDelete]
        public decimal Delete(decimal a, decimal b)
        {
            return a / b;

        }

        #endregion
    }

    // Creamos una nueva clase para pasar parametros desde el body en la solicitud HTTP
    // Tipicamente se pasan parametros por el body solo al metodo ADD y EDIT
    public class Numbers
    {
        public decimal A { get; set; }
        public decimal B { get; set; }
    }
}
