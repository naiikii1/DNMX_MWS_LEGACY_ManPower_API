namespace DNMX_Man_Power_Control.Responses
{
    public class TurnoResponse
    {
        public int id_turno { get; set; }
        public string? nomTurno { get; set; }
        public string? alias { get; set; }
        public string? horaInicio { get; set; }
        public string? horaFin { get; set; }
        public int id_planta { get; set; }
    }
}