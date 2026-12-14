namespace DNMX_Man_Power_Control.Responses
{
    public class UserResponse
    {
        public int id_user { get; set; }
        public string? name { get; set; }
        public string? second_name { get; set; }
        public string? father_last_name { get; set; }
        public string? mother_last_name { get; set; }
        public string? position_name { get; set; }
        public int manger_id { get; set; }
        public int id_chief { get; set; }
        public int? id_tag { get; set; }
        public int id_proceso { get; set; }
    }
}