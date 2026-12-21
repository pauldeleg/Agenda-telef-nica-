public class Contacto : IComparable<Contacto>
{
    // atributos privados
    private string nombres = "";
    private string telefono = "";
    private string correo = "";
    private char categoria;
    private int edad;
    private bool esFavorito;
    private char inicial;

    // propiedades con validacion
    public string Nombres
    {
        get { return nombres; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception("El nombre no puede estar vacio.");
            }
            nombres = value.Trim();
            inicial = char.ToUpper(nombres[0]);
        }
    }

    public string Telefono
    {
        get { return telefono; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 10 || !long.TryParse(value, out _))
            {
                throw new Exception("El telefono debe tener exactamente 10 digitos numericos.");
            }
            telefono = value;
        }
    }

    public string Correo
    {
        get { return correo; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@") || !value.Contains("."))
            {
                throw new Exception("Ingrese un correo valido (ejemplo@dominio.com).");
            }
            correo = value.Trim();
        }
    }

    public char Categoria
    {
        get { return categoria; }
        set
        {
            char cat = char.ToUpper(value);
            if (cat != 'F' && cat != 'T' && cat != 'O')
            {
                throw new Exception("La categoria debe ser F (Familia), T (Trabajo) u O (Otro).");
            }
            categoria = cat;
        }
    }

    public int Edad
    {
        get { return edad; }
        set
        {
            if (value < 1 || value > 120)
            {
                throw new Exception("La edad debe estar entre 1 y 120.");
            }
            edad = value;
        }
    }

    public bool EsFavorito
    {
        get { return esFavorito; }
        set { esFavorito = value; }
    }

    public char Inicial
    {
        get { return inicial; }
    }

    // constructor
    public Contacto()
    {
    }

    // metodos
    public int CompareTo(Contacto? otro)
    {
        if (otro == null) return 1;
        return string.Compare(this.Nombres, otro.Nombres, StringComparison.OrdinalIgnoreCase);
    }

    public void Imprimir()
    {
        string fav = EsFavorito ? "Si" : "No";
        System.Console.WriteLine("[" + Inicial + "] " + Nombres + " | Tel: " + Telefono + " | Correo: " + Correo + " | Cat: " + Categoria + " | Edad: " + Edad + " | Fav: " + fav);
    }
}