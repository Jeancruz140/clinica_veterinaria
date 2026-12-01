using clinica_veterinaria.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;

namespace clinica_veterinaria.Data
{
    public class ClinicaVeterinariaContext : DbContext
    {
        public ClinicaVeterinariaContext(DbContextOptions<ClinicaVeterinariaContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Propietario> Propietarios => Set<Propietario>();
        public DbSet<Mascota> Mascotas => Set<Mascota>();
        public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
        public DbSet<HorarioVeterinario> HorariosVeterinarios => Set<HorarioVeterinario>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
        public DbSet<Cita> Citas => Set<Cita>();
        public DbSet<MovimientoCita> MovimientosCitas => Set<MovimientoCita>();
        public DbSet<Atencion> Atenciones => Set<Atencion>();
        public DbSet<AtencionServicio> AtencionesServicios => Set<AtencionServicio>();
        public DbSet<Receta> Receta => Set<Receta>();
        public DbSet<Remision> Remision => Set<Remision>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var usuario = ConfigurarEntidad<Usuario>(modelBuilder, x => x.IdUsuario);
            usuario.Property(x => x.Correo).IsRequired();

            var propietario = ConfigurarEntidad<Propietario>(modelBuilder, x => x.IdPropietario);
            propietario.Property(x => x.Telefono).IsRequired();

            ConfigurarEntidad<Veterinario>(modelBuilder, x => x.IdVeterinario);
            ConfigurarEntidad<Medicamento>(modelBuilder, x => x.IdMedicamento);

            var mascota = ConfigurarEntidad<Mascota>(modelBuilder, x => x.IdMascota);
            mascota.HasOne<Propietario>().WithMany()
                .HasForeignKey(x => x.IdPropietario).OnDelete(DeleteBehavior.Restrict);

            var horario = ConfigurarEntidad<HorarioVeterinario>(modelBuilder, x => x.IdHorarioVeterinario);
            horario.HasOne<Veterinario>().WithMany()
                .HasForeignKey(x => x.VeterinarioId).OnDelete(DeleteBehavior.Restrict);

            var servicio = ConfigurarEntidad<Servicio>(modelBuilder, x => x.IdServicio);

            var cita = ConfigurarEntidad<Cita>(modelBuilder, x => x.IdCita);
            cita.HasOne<Mascota>().WithMany()
                .HasForeignKey(x => x.IdMascota).OnDelete(DeleteBehavior.Restrict);
            cita.HasOne<Veterinario>().WithMany()
                .HasForeignKey(x => x.IdVeterinario).OnDelete(DeleteBehavior.Restrict);
            cita.HasOne<Servicio>().WithMany()
                .HasForeignKey(x => x.IdServicio).OnDelete(DeleteBehavior.Restrict);

            var movimiento = ConfigurarEntidad<MovimientoCita>(modelBuilder, x => x.IdMovimientoCita);
            movimiento.HasOne<Cita>().WithMany()
                .HasForeignKey(x => x.IdCita).OnDelete(DeleteBehavior.Restrict);
            movimiento.HasOne<Veterinario>().WithMany()
                .HasForeignKey(x => x.VeterinarioAnteriorId).OnDelete(DeleteBehavior.Restrict);
            movimiento.HasOne<Veterinario>().WithMany()
                .HasForeignKey(x => x.VeterinarioNuevoId).OnDelete(DeleteBehavior.Restrict);

            var atencion = ConfigurarEntidad<Atencion>(modelBuilder, x => x.IdAtencion);
            atencion.HasOne<Cita>().WithOne()
                .HasForeignKey<Atencion>(x => x.IdCita).OnDelete(DeleteBehavior.Restrict);

            var atencionServicio = ConfigurarEntidad<AtencionServicio>(modelBuilder, x => x.IdAtencionServicio);
            atencionServicio.HasOne<Atencion>().WithMany()
                .HasForeignKey(x => x.IdAtencion).OnDelete(DeleteBehavior.Restrict);
            atencionServicio.HasOne<Servicio>().WithMany()
                .HasForeignKey(x => x.IdServicio).OnDelete(DeleteBehavior.Restrict);

            var receta = ConfigurarEntidad<Receta>(modelBuilder, x => x.IdReceta);
            receta.HasOne<Atencion>().WithMany()
                .HasForeignKey(x => x.IdAtencion).OnDelete(DeleteBehavior.Restrict);
            receta.HasOne<Medicamento>().WithMany()
                .HasForeignKey(x => x.IdMedicamento).OnDelete(DeleteBehavior.Restrict);

            var remisiones = ConfigurarEntidad<Remision>(modelBuilder, x => x.IdRemision);
            remisiones.HasOne<Atencion>().WithMany()
                .HasForeignKey(x => x.IdAtencion).OnDelete(DeleteBehavior.Restrict);

            usuario.HasOne<Propietario>().WithOne()
                .HasForeignKey<Usuario>(x => x.IdPropietario).OnDelete(DeleteBehavior.Restrict);
            usuario.HasOne<Veterinario>().WithOne()
                .HasForeignKey<Usuario>(x => x.IdVeterinario).OnDelete(DeleteBehavior.Restrict);
        }


        // Indica que todo registro relacionado a un usuario "credo o modificado por" restringue eliminar el usuario
        private static EntityTypeBuilder<T> ConfigurarEntidad<T>(ModelBuilder modelBuilder, Expression<Func<T, object?>> clave) where T : AuditoriaEntidad
        {
            var entidad = modelBuilder.Entity<T>();
            entidad.HasKey(clave);

            entidad.HasOne<Usuario>().WithMany()
                .HasForeignKey(x => x.UsuarioCreacionId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne<Usuario>().WithMany()
                .HasForeignKey(x => x.UsuarioModificacionId).OnDelete(DeleteBehavior.Restrict);

            return entidad;
        }
    }
}
