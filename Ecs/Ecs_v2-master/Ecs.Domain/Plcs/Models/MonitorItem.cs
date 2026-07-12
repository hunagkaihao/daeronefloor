namespace Ecs.Domain.Plcs.Models
{
    public class MonitorItem
    {
        public int Id { get; set; }

        public string? PlcName { get; set; }

        public string? TagName { get; set; }

        public string? MonitorName { get; set; }

        public string? Describe { get; set; }
    }
}
