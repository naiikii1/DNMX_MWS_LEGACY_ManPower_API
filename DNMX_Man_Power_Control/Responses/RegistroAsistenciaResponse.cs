namespace DNMX_Man_Power_Control.Responses
{
    public class RegistroAsistenciaResponse
    {
        public int id_turno { get; set; }
        public int id_linea { get; set; }
        public string? nomTurno { get; set; }
        public string? nomPlanta { get; set; }
        public string? nomDepartamento { get; set; }
        public string? nomArea { get; set; }
        public string? nomLinea { get; set; }
    }
}