using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Maquina;
using ALMACEN_V01.Models.Dto.Response.Maquina;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryMaquina
    {

        private readonly AlmacenSistemaContext _context;
        public RepositoryMaquina(AlmacenSistemaContext context)
        {
            _context = context;
        }


        //traemos los datos de la base de datos
        public async Task<List<DtoMaquina>> GetMaquina()
        {
            return await _context.Maquina.Select(m=> new DtoMaquina
            {
                Id=m.Id,
                Modelo=m.Modelo,
                NoEconomico=m.NoEconomico,
                Maquina= $"{m.Modelo}-{m.NoEconomico}",
                Serie=m.Serie??"Sin serie",
                Activa=m.Activa,
                

            }).ToListAsync();
        }


        //Guardamos 
        public async Task SaveMaquina(Maquina maquina)
        {
            _context.Add(maquina);
            await _context.SaveChangesAsync();
        }

        //Guardamos cambios
        public async Task<bool> UpdateMaquina(MaquinaRequest maquinaRequest)
        {
            var MaquinaId= await _context.Maquina.FirstOrDefaultAsync(m=> m.Id==maquinaRequest.Id);
            if(MaquinaId== null)
            {
                return false;
            }

            MaquinaId.NoEconomico= maquinaRequest.NoEconomico;
            MaquinaId.Modelo= maquinaRequest.Modelo;    
            MaquinaId.Serie= maquinaRequest.Serie;
            MaquinaId.Activa= maquinaRequest.Activa;
            MaquinaId.Usuario_modificacion_id = 1;
            MaquinaId.Fecha_modificacion=DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
