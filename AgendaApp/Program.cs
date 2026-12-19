using System;

namespace AgendaApp
{
    // SEMANA 4: Registro (record) inmutable para las categorías
    public record CategoriaRegistro(char Codigo, string Nombre);

    // SEMANA 4: Estructura (struct) por valor almacenada en la pila para el resumen estadístico
    public struct ResumenEstadistico
    {
        public int TotalContactos { get; }
        public int SumaEdades { get; }

        public ResumenEstadistico(int totalContactos, int sumaEdades)
        {
            TotalContactos = totalContactos;
            SumaEdades = sumaEdades;
        }

        // Conversión explícita (casting) de int a double para conservar decimales
        public double CalcularPromedioEdad()
        {
            if (TotalContactos == 0) return 0.0;
            return (double)SumaEdades / TotalContactos;
        }
    }

    // SEMANA 4: Clase 1 con encapsulamiento, propiedades con validación e interfaz IComparable
    public class Contacto : IComparable<Contacto>
    {
        private string nombres = "";
        private string telefono = "";
        private string correo = "";
        private CategoriaRegistro categoria = new CategoriaRegistro('O', "Otro");
        private int edad;
        private bool esFavorito;
        private char inicial;

        public string Nombres
        {
            get => nombres;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("El nombre no puede estar vacío ni compuesto solo por espacios.");
                nombres = value.Trim();
                inicial = char.ToUpper(nombres[0]);
            }
        }

        public string Telefono
        {
            get => telefono;
            set
            {
                string limpio = (value ?? "").Trim();
                if (limpio.Length != 10 || !long.TryParse(limpio, out _))
                    throw new Exception("El teléfono debe tener exactamente 10 dígitos numéricos.");
                telefono = limpio;
            }
        }

        public string Correo
        {
            get => correo;
            set
            {
                string limpio = (value ?? "").Trim();
                int arroba = limpio.IndexOf('@');
                int punto = limpio.LastIndexOf('.');
                if (string.IsNullOrWhiteSpace(limpio) || arroba <= 0 || punto <= arroba + 1 || punto == limpio.Length - 1)
                    throw new Exception("Ingrese un correo electrónico válido (ejemplo: usuario@dominio.com).");
                correo = limpio;
            }
        }

        public CategoriaRegistro Categoria
        {
            get => categoria;
            set => categoria = value ?? throw new Exception("La categoría no puede ser nula.");
        }

        public int Edad
        {
            get => edad;
            set
            {
                if (value < 1 || value > 120)
                    throw new Exception("La edad debe estar entre 1 y 120 años.");
                edad = value;
            }
        }

        public bool EsFavorito
        {
            get => esFavorito;
            set => esFavorito = value;
        }

        public char Inicial => inicial;

        public Contacto(string nombres, string telefono, string correo, CategoriaRegistro categoria, int edad, bool esFavorito)
        {
            Nombres = nombres;
            Telefono = telefono;
            Correo = correo;
            Categoria = categoria;
            Edad = edad;
            EsFavorito = esFavorito;
        }
        public void MostrarDetalle()
        {
            string favTexto = EsFavorito ? "Sí" : "No";
            Console.WriteLine($"[{Inicial}] {Nombres} | Tel: {Telefono} | Correo: {Correo} | Cat: {Categoria.Nombre} ({Categoria.Codigo}) | Edad: {Edad} | Fav: {favTexto}");
        }


        // SEMANA 3: Permite ordenar el vector con Array.Sort() alfabéticamente por nombre
        public int CompareTo(Contacto? otro)
        {
            if (otro == null) return 1;
            return string.Compare(this.nombres, otro.nombres, StringComparison.OrdinalIgnoreCase);
        }
    }

    // SEMANA 3 y 4: Clase 2 que encapsula el vector unidimensional y la matriz bidimensional
public class GestorAgenda
{
    private Contacto[] vectorContactos;       // Vector unidimensional (Semana 3)
    private int[,] matrizResumen;             // Matriz bidimensional [filas, columnas] (Semana 3)
    private CategoriaRegistro[] categorias;   // Vector de records (Semana 3 y 4)
    private int totalRegistrados;
    private const int CAPACIDAD = 50;

    public GestorAgenda()
    {
        vectorContactos = new Contacto[CAPACIDAD];
        matrizResumen = new int[3, 2]; // Filas: 0=Familia, 1=Trabajo, 2=Otro | Columnas: 0=Favorito, 1=No Favorito
        totalRegistrados = 0;

        categorias = new CategoriaRegistro[]
        {
            new CategoriaRegistro('F', "Familia"),
            new CategoriaRegistro('T', "Trabajo"),
            new CategoriaRegistro('O', "Otro")
        };
    }

    public void RegistrarContacto()
    {
        if (totalRegistrados >= vectorContactos.Length)
        {
            Console.WriteLine("\n[Aviso] La agenda alcanzó su capacidad máxima de 50 contactos.");
            return;
        }

        try
        {
            Console.WriteLine("\n--- REGISTRAR NUEVO CONTACTO ---");
            Console.Write("Nombres completos: ");
            string nombres = Console.ReadLine() ?? "";

            Console.Write("Número telefónico (10 dígitos): ");
            string telefono = Console.ReadLine() ?? "";

            Console.Write("Correo electrónico: ");
            string correo = Console.ReadLine() ?? "";

            Console.WriteLine("Categorías: [F] Familia | [T] Trabajo | [O] Otro");
            Console.Write("Seleccione código de categoría (F, T, O): ");
            string catInput = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (catInput.Length != 1)
                throw new Exception("Debe ingresar un único carácter (F, T u O) para la categoría.");

            char codigoCat = catInput[0]; // Acceso a carácter individual (Semana 2)
            CategoriaRegistro? catElegida = null;

                // SEMANA 3: Recorrido con foreach
            foreach (CategoriaRegistro cat in categorias)
            {
                if (cat.Codigo == codigoCat)
                {
                    catElegida = cat;
                    break;
                }
            }

            if (catElegida == null)
                throw new Exception("Código de categoría inválido. Solo se permite F, T u O.");

            Console.Write("Edad (1 - 120): ");
            if (!int.TryParse(Console.ReadLine(), out int edad))
                throw new Exception("La edad debe ser un número entero válido.");

            Console.Write("¿Es contacto favorito? (S/N): ");
            string favInput = (Console.ReadLine() ?? "").Trim().ToUpper();
            bool esFavorito;
            if (favInput == "S") esFavorito = true;
            else if (favInput == "N") esFavorito = false;
            else throw new Exception("Para favorito debe ingresar únicamente S o N.");
                // Instanciación del objeto (si un dato falla, el set lanza Exception y cae al catch)
            Contacto nuevo = new Contacto(nombres, telefono, correo, catElegida, edad, esFavorito);
            vectorContactos[totalRegistrados] = nuevo;
            totalRegistrados++;

                // SEMANA 3: Ordenamiento del tramo activo del vector usando Array.Sort
            Array.Sort(vectorContactos, 0, totalRegistrados);

            Console.WriteLine("\n[Éxito] Contacto registrado y ordenado alfabéticamente en el vector.");
        }
        catch (Exception ex)
        {
                // SEMANA 1 y 2: Captura y muestra el mensaje de la excepción controlada
            Console.WriteLine($"\n[Validación / Error]: {ex.Message}");
        }
    }

    public void VisualizarContactos()
    {
        Console.WriteLine("\n--- LISTA DE CONTACTOS (ORDENADA EN VECTOR) ---");
        if (totalRegistrados == 0)
        {
            Console.WriteLine("No hay contactos registrados en la agenda.");
            return;
        }

            // SEMANA 3: Iteración sobre el array mediante índice
        for (int i = 0; i < totalRegistrados; i++)
        {
            Console.Write($"{i + 1}. ");
            vectorContactos[i].MostrarDetalle();
        }
    }

    public void ConsultarPorCategoria()
    {
        Console.WriteLine("\n--- CONSULTA POR CATEGORÍA ---");
        if (totalRegistrados == 0)
        {
            Console.WriteLine("No hay contactos registrados para consultar.");
            return;
        }

        Console.Write("Ingrese la categoría a buscar (Familia, Trabajo u Otro): ");
        string criterio = (Console.ReadLine() ?? "").Trim();
        bool encontrado = false;

        for (int i = 0; i < totalRegistrados; i++)
        {
            if (vectorContactos[i].Categoria.Nombre.Equals(criterio, StringComparison.OrdinalIgnoreCase))
            {
                vectorContactos[i].MostrarDetalle();
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine($"No se encontraron contactos en la categoría '{criterio}'.");
            }
        }

        // SEMANA 3 y 4: Llena y muestra la matriz bidimensional [3x2] y el promedio de edad con struct
        public void MostrarReporteMatriz()
        {
            Console.WriteLine("\n--- REPORTE RESUMEN (MATRIZ BIDIMENSIONAL Y ESTADÍSTICAS) ---");
            if (totalRegistrados == 0)
            {
                Console.WriteLine("No hay contactos registrados para generar el reporte.");
                return;
            }

            Array.Clear(matrizResumen, 0, matrizResumen.Length);
            int sumaEdades = 0;

            for (int i = 0; i < totalRegistrados; i++)
            {
                Contacto c = vectorContactos[i];
                sumaEdades += c.Edad;

                int fila = c.Categoria.Codigo switch
                {
                    'F' => 0,
                    'T' => 1,
                    _ => 2
                };

                int columna = c.EsFavorito ? 0 : 1;
                matrizResumen[fila, columna]++;
            }

            Console.WriteLine("\nCategoría\t| Favoritos\t| No Favoritos\t| Total");
            Console.WriteLine("--------------------------------------------------------");
            for (int f = 0; f < matrizResumen.GetLength(0); f++)
            {
                int fav = matrizResumen[f, 0];
                int noFav = matrizResumen[f, 1];
                Console.WriteLine($"{categorias[f].Nombre,-10}\t| {fav,-9}\t| {noFav,-12}\t| {fav + noFav}");
            }

            ResumenEstadistico resumen = new ResumenEstadistico(totalRegistrados, sumaEdades);
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine($"Total de contactos registrados: {resumen.TotalContactos}");
            Console.WriteLine($"Promedio de edad: {resumen.CalcularPromedioEdad():F2} años");
        }
    }

    // SEMANA 4: Clase principal con el menú interactivo de consola
    public class Program
    {
        public static void Main()
        {
            GestorAgenda agenda = new GestorAgenda();
            bool salir = false;

            while (!salir)
            {
                try
                {
                    Console.WriteLine("\n==========================================");
                    Console.WriteLine("      AGENDA TELEFÓNICA EN CONSOLA        ");
                    Console.WriteLine("==========================================");
                    Console.WriteLine("1. Registrar contacto");
                    Console.WriteLine("2. Visualizar todos los contactos");
                    Console.WriteLine("3. Consultar contactos por categoría");
                    Console.WriteLine("4. Mostrar reporte resumen (Matriz y edad)");
                    Console.WriteLine("5. Salir del sistema");
                    Console.Write("Seleccione una opción (1-5): ");

                    if (!int.TryParse(Console.ReadLine(), out int opcion))
                    {
                        Console.WriteLine("\n[Error] Debe ingresar un número entero entre 1 y 5.");
                        continue;
                    }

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
                        salir = true;
                            Console.WriteLine("\nSaliendo del sistema...");
                            break;
                        default:
                            Console.WriteLine("\n[Aviso] Opción no válida. Elija del 1 al 5.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error inesperado]: {ex.Message}");
                }
            }
        }
    }
}
