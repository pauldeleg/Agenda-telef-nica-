
System.Console.WriteLine("Universidad Estatal Amazónica!");
System.Console.WriteLine();
System.Console.WriteLine("Agenda Telefonica - Practico Experimental 1");
System.Console.WriteLine();

GestorAgenda agenda = new GestorAgenda();
int opcion = 0;

do
{
    System.Console.WriteLine();
    System.Console.WriteLine("--- MENU PRINCIPAL ---");
    System.Console.WriteLine("1. Registrar contacto");
    System.Console.WriteLine("2. Visualizar contactos");
    System.Console.WriteLine("3. Consultar por categoria");
    System.Console.WriteLine("4. Mostrar reporte resumen y promedio de edad");
    System.Console.WriteLine("5. Salir");
    System.Console.Write("Seleccione una opcion: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        System.Console.WriteLine("Error: Debe ingresar un numero del 1 al 5.");
        continue;
    }

    System.Console.WriteLine();

    try
    {
        switch (opcion)
        {
            case 1:
                agenda.RegistrarContacto();
                break;
            case 2:
                agenda.VisualizarContactos();
                break;
            case 3:
                agenda.ConsultarPorCategoria();
                break;
            case 4:
                agenda.MostrarReporteMatriz();
                break;
            case 5:
                System.Console.WriteLine("Saliendo del sistema...");
                break;
            default:
                System.Console.WriteLine("Opcion no valida. Intente nuevamente.");
                break;
        }
    }
    catch (Exception ex)
    {
        System.Console.WriteLine("Error de validacion: " + ex.Message);
    }

} while (opcion != 5);