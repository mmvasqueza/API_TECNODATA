using TECNODATA_API.Controllers;

namespace TECNODATA_API.Dominio
{
    public interface IPeopleDominio
    {
        //Esto indica que va a existir un metodo: Validate como regla 
        //de lo que se puede hacer con el objeto Persona
        //este metodo retorna una respuesta: true o false de toda clase
        //que se implemente en esta interfaz IPeopleDominio
        bool Validate(Personas persona);


        List<Personas> BuscarXNombre(string parametro);

        List<Personas> All();
    }
}
