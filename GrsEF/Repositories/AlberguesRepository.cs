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

            if (hayOcupaciones && !forzarBorrado)
            {
                int numOcupaciones = albergue.Ocupaciones.Count();
                int numPersonas = albergue.Ocupaciones.Sum(o => o.CantPersonas);

                return (409, $"ERROR: Hay {numOcupaciones} reservas activas y {numPersonas} personas alojadas.");
            }

            if (forzarBorrado)
            {
                List<string> dnisAfectados = albergue.Ocupaciones.Select(o => o.Dni).Distinct().ToList();

                int numOcupacionesBorradas = albergue.Ocupaciones.Count;
                _bdGrsContext.Ocupaciones.RemoveRange(albergue.Ocupaciones);

                if (numOcupacionesBorradas > 0)
                {
                    mensaje += $"Se han eliminado {numOcupacionesBorradas} ocupaciones.";
                }
                else
                {
                    mensaje += "El albergue no tenía ocupaciones.";
                }

                List<string> eliminados = [];

                foreach (string dni in dnisAfectados)
                {
                    if (!(_bdGrsContext.Ocupaciones.Any(o => o.Dni == dni && o.IdAlbergue != albergue.Id)))
                    {
                        Cliente? cliente = _bdGrsContext.Clientes.SingleOrDefault(c => c.Dni == dni);
                        if (cliente != null)
                        {
                            _bdGrsContext.Clientes.Remove(cliente);
                        }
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

            mensaje += $" El albergue {albergue.Id} - {albergue.Nombre} ha sido cerrado con éxito.";
            albergue.Cerrado = true;
            _bdGrsContext.SaveChanges();

            return (200, mensaje);
        }
    }
}
