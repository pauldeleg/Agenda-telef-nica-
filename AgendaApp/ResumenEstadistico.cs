public struct ResumenEstadistico
{
    public int TotalContactos {get;}
    public int SumaEdades {get; }

    public ResumenEstadistico(int totalContactos, int sumaEdades)
    {
        TotalContactos = totalContactos;
        SumaEdades = sumaEdades;
    }

    public double CalcularPromedioEdad()
    {
        if (TotalContactos == 0)
        {
            return 0;
        }
        return (double)SumaEdades / TotalContactos;
    }
}