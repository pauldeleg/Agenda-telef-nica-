public class GestorAgenda
{
    private Contacto[] vectorContactos = new Contacto[50];
    private CategoriaRegistro[] catalogoCategorias = new CategoriaRegistro[3];
    private int[,] matrizResumen = new int[3, 2];
    private int totalRegistrados = 0;

    public GestorAgenda()
    {
        catalogoCategorias[0] = new CategoriaRegistro('F', "Familia");
        catalogoCategorias[1] = new CategoriaRegistro('T', "Trabajo");
        catalogoCategorias[2] = new CategoriaRegistro('O', "Otro");
    }

    public void RegistrarContacto()
    {
        if (totalRegistrados >= 50)
        {
            System.Console.WriteLine("La agenda esta llena (maximo 50 contactos).");
            return;
        }

        Contacto nuevo = new Contacto();

        System.Console.Write("Ingrese nombres: ");
        nuevo.Nombres = Console.ReadLine() ?? "";

        System.Console.Write("Ingrese telefono (10 digitos): ");
        nuevo.Telefono = Console.ReadLine() ?? "";

        System.Console.Write("Ingrese correo: ");
        nuevo.Correo = Console.ReadLine() ?? "";

        System.Console.Write("Ingrese categoria (F = Familia, T = Trabajo, O = Otro): ");
        string catInput = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(catInput) || catInput.Length != 1)
        {
            throw new Exception("Debe ingresar un unico caracter para la categoria (F, T u O).");
        }
        nuevo.Categoria = catInput[0];

        System.Console.Write("Ingrese edad (1 - 120): ");
        if (!int.TryParse(Console.ReadLine(), out int edadIngresada))
        {
            throw new Exception("La edad debe ser un numero entero valido.");
        }
        nuevo.Edad = edadIngresada;

        System.Console.Write("Es favorito? (S/N): ");
        string favInput = (Console.ReadLine() ?? "").Trim().ToUpper();
        if (favInput != "S" && favInput != "N")
        {
            throw new Exception("Debe responder unicamente con 'S' o 'N'.");
        }
        nuevo.EsFavorito = (favInput == "S");

        vectorContactos[totalRegistrados] = nuevo;
        totalRegistrados++;

        // Ordenar alfabeticamente el tramo ocupado del vector
        Array.Sort(vectorContactos, 0, totalRegistrados);
        ActualizarMatriz();

        System.Console.WriteLine("Contacto registrado y ordenado correctamente.");
    }

    public void VisualizarContactos()
    {
        if (totalRegistrados == 0)
        {
            System.Console.WriteLine("No hay contactos registrados en la agenda.");
            return;
        }

        System.Console.WriteLine("Listado de contactos (" + totalRegistrados + ")");
        System.Console.WriteLine("==========================================");
        for (int i = 0; i < totalRegistrados; i++)
        {
            vectorContactos[i].Imprimir();
        }
    }

    public void ConsultarPorCategoria()
    {
        if (totalRegistrados == 0)
        {
            System.Console.WriteLine("No hay contactos registrados.");
            return;
        }

        System.Console.Write("Ingrese categoria a buscar (F = Familia, T = Trabajo, O = Otro): ");
        string input = (Console.ReadLine() ?? "").Trim().ToUpper();
        if (input.Length != 1 || (input[0] != 'F' && input[0] != 'T' && input[0] != 'O'))
        {
            throw new Exception("Categoria no valida. Use F, T u O.");
        }

        char catBuscada = input[0];
        bool encontrado = false;

        System.Console.WriteLine("Contactos encontrados:");
        System.Console.WriteLine("======================");
        for (int i = 0; i < totalRegistrados; i++)
        {
            if (vectorContactos[i].Categoria == catBuscada)
            {
                vectorContactos[i].Imprimir();
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            System.Console.WriteLine("No existen contactos en esa categoria.");
        }
    }

    private void ActualizarMatriz()
    {
        for (int f = 0; f < matrizResumen.GetLength(0); f++)
        {
            for (int c = 0; c < matrizResumen.GetLength(1); c++)
            {
                matrizResumen[f, c] = 0;
            }
        }

        for (int i = 0; i < totalRegistrados; i++)
        {
            int fila = 0;
            if (vectorContactos[i].Categoria == 'F') fila = 0;
            else if (vectorContactos[i].Categoria == 'T') fila = 1;
            else if (vectorContactos[i].Categoria == 'O') fila = 2;

            int columna = vectorContactos[i].EsFavorito ? 0 : 1;
            matrizResumen[fila, columna]++;
        }
    }

    public void MostrarReporteMatriz()
    {
        ActualizarMatriz();
        int sumaEdades = 0;
        for (int i = 0; i < totalRegistrados; i++)
        {
            sumaEdades += vectorContactos[i].Edad;
        }

        ResumenEstadistico resumen = new ResumenEstadistico(totalRegistrados, sumaEdades);

        System.Console.WriteLine("Reporte resumen por categoria y favoritos");
        System.Console.WriteLine("=========================================");
        System.Console.WriteLine("Categoria\tFavoritos\tNo Favoritos");

        for (int f = 0; f < matrizResumen.GetLength(0); f++)
        {
            System.Console.WriteLine(catalogoCategorias[f].Nombre + " (" + catalogoCategorias[f].Codigo + ")\t" + matrizResumen[f, 0] + "\t\t" + matrizResumen[f, 1]);
        }

        System.Console.WriteLine("-----------------------------------------");
        System.Console.WriteLine("Total contactos: " + resumen.TotalContactos);
        System.Console.WriteLine("Promedio de edad: " + resumen.CalcularPromedioEdad().ToString("F2") + " años");
    }
}