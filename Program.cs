using GymManagement.Data;
using GymManagement.Repositories;
using GymManagement.Services;
using GymManagement.Pantallas;

internal class Program
{
    private static void Main(string[] args)
    {
        using var context = new GymDbContext("miembros.db");

        // Crea la base de datos (si no existe) y siembra los datos iniciales,
        // igual que hacía la clase Database del proyecto original.
        context.InicializarYSembrar();

        Console.WriteLine("Conexión realizada correctamente.");

        // Iniciar sistema de gimnasio
        MemberRepository repository = new MemberRepository(context);

        MemberService servicio = new MemberService(repository);

        PantallaPrincipal pantalla = new PantallaPrincipal(servicio);

        pantalla.Mostrar();
    }
}
