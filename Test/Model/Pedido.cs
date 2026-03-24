namespace PruebaDTI.Model
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int ClienteId { get; set; }
        public decimal Total { get; set; }

        public ICollection<PedidoItem> Items { get; set; } = new List<PedidoItem>();
    }
}
