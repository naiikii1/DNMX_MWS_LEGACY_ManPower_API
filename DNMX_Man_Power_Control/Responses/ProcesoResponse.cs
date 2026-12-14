namespace DNMX_Man_Power_Control.Responses
{
    public class ProcesoResponse
    {
        public int id_proceso { get; set; }
        public string? nombre_proceso { get; set; }
        public int no_proceso { get; set; }
        public int id_linea { get; set; }
        public string? noSerie_Beacon { get; set; }
        public string? nomPlanta { get; set; }
        public string? nomDepartamento { get; set; }
        public string? nomArea { get; set; }
        public string? nomLinea { get; set; }
    }
}