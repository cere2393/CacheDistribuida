using CacheDistribuida.Entidades;

namespace CacheDistribuida.Datos
{
    public class ProvinciaRepo : IProvinciaRepo
    {
        public List<Provincia> ObtenerTodas()
        {
            return [
                new Provincia {Id = 1,Nombre ="ESmeraldas"},
                new Provincia {Id = 2,Nombre ="Manabi"},
                new Provincia {Id = 3,Nombre ="Los Rios"},
                new Provincia {Id = 4,Nombre ="Guayas"},
                new Provincia {Id = 5,Nombre ="Santa Elena"},
                new Provincia {Id = 6,Nombre ="El Oro"}
                ];
        }
    }
}
