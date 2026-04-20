using System.ComponentModel.DataAnnotations;

namespace SoftoriaTask.Domain
{
    public class Token
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Symbol { get; set; } = null!;

        public decimal Price { get; set; }

        public decimal MarketCap { get; set; }

        public decimal Volume24h { get; set; }

        public decimal ChangePercent1h { get; set; }
    }
}
