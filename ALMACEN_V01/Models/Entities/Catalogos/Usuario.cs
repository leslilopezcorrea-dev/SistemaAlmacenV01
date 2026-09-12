using System;
using System.Collections.Generic;

namespace ALMACEN_V01.Models.Entities.Catalogos;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public int Rol_id { get; set; }

    public bool Activo { get; set; }

    public int? UsuarioCreacionId { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioModificacionId { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual Rol Rol { get; set; } = null!;
}
