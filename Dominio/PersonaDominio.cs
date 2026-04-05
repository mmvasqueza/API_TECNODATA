using TECNODATA_API.Controllers;

namespace TECNODATA_API.Dominio
{
    public class PersonaDominio : IPeopleDominio
    {
        //Metodo que implementa el como se validan los objetos
        public bool Validate(Personas persona)
        {
            if(string.IsNullOrEmpty(persona.Nombre))
            {
                return false;
            }
            return true;
        }

        public List<Personas> BuscarXNombre(string parametro) 
        {
            if (!string.IsNullOrEmpty(parametro))
            {
                return Repository.ListaPersonas.Where(p => p.Nombre.ToUpper().Contains(parametro.ToUpper())).ToList();
            }
            return null;
        }


        public List<Personas> All()
        {
            return Repository.ListaPersonas.ToList();
        }
    }
}
