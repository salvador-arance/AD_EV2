using GrsEF.Data;
using GrsEF.Dtos;
using GrsEF.Models;
using Microsoft.EntityFrameworkCore;

namespace GrsEF.Repositories
{
    public class AlberguesRepository
    {
        private readonly BdGrsContext _bdGrsContext;
        public AlberguesRepository(BdGrsContext bdGrsContext)
        {
            _bdGrsContext = bdGrsContext;
        }

        public (int codigo, string mensaje) Delete(BorrarAlbergueDTO baD) 
        {
            string mensaje = "";
            Albergue? albergue = _bdGrsContext.Albergues
                                    .Include(a => a.Ocupaciones)
                                    .SingleOrDefault(a => a.Id.ToLower() == baD.IdAlbergue.ToLower());

            if (albergue == null) 
            { 
                return (404, $"ERROR: El albergue con ID {baD.IdAlbergue} no existe"); 
            }

            if (albergue.Cerrado)
            {
                return (409, $"ERROR: El albergue {albergue.Id} ya estaba cerrado.");
            }

            bool hayOcupaciones = albergue.Ocupaciones.Any();
            bool forzarBorrado = baD.ForzarBorrado;

            if (forzarBorrado)
            {
                List<string> dnisAfectados = albergue.Ocupaciones.Select(o => o.Dni).Distinct().ToList();

                int rows = _bdGrsContext.Ocupaciones
                    .Where(o => o.IdAlbergue == albergue.Id)
                    .ExecuteDelete();

                if (rows > 0)
                {
                    mensaje += $"Se han eliminado {rows} ocupaciones.";
                }
                else
                {
                    mensaje += "El albergue no tenía ocupaciones.";
                }

                List<string> eliminados = [];
                List<string> conservados = [];

                foreach (string dni in dnisAfectados)
                {
                    if (_bdGrsContext.Ocupaciones.Any(o => o.Dni == dni))
                    {
                        conservados.Add(dni);
                    }
                    else
                    {
                        _bdGrsContext.Clientes
                            .Where(c => c.Dni == dni)
                            .ExecuteDelete();
                        eliminados.Add(dni);
                    }
                }

                if (eliminados.Count > 0)
                {
                    mensaje += $" Se han eliminado {eliminados.Count} clientes por quedarse sin reservas.";
                }
                else
                {
                    mensaje += " No se han eliminado clientes.";
                }
            }
            else 
            {
                if (hayOcupaciones)
                {
                    int numOcupaciones = albergue.Ocupaciones.Count();
                    int numPersonas = albergue.Ocupaciones.Sum(o => o.CantPersonas);

                    return (409, $"ERROR: Hay {numOcupaciones} reservas activas y {numPersonas} personas alojadas.");
                }
            }

            mensaje += $" El albergue {albergue.Id} - {albergue.Nombre} ha sido cerrado con éxito.";
            albergue.Cerrado = true;
            _bdGrsContext.SaveChanges();

            return (200, mensaje);
        }
    }
}
