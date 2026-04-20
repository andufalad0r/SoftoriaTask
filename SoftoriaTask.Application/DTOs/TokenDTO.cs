namespace SoftoriaTask.Application.DTOs
{
    public record TokenDTO
    {
        public string? Name { get; set; }

        public string? Symbol { get; set; }

        public decimal Price { get; set; }

        public decimal MarketCap { get; set; }

        public decimal Volume24h { get; set; }

        public decimal ChangePercent1h { get; set; }
    }
}
