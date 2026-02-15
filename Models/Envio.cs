namespace ApiDemo.Models
{
    public class Envio
    {
        // Propiedades de la tabla Envios

        // Id: Identificador único de cada envío (clave primaria)
        public int Id { get; set; }

        // NumeroSeguimiento: Código único para rastrear el envío
        public string NumeroSeguimiento { get; set; }

        // Cliente: Nombre de quién envía el paquete
        public string Cliente { get; set; }

        // Origen: Ciudad/País de dónde sale el envío
        public string Origen { get; set; }

        // Destino: Ciudad/País a dónde va el envío
        public string Destino { get; set; }

        // Peso: Peso del envío en kilogramos
        public decimal Peso { get; set; }

        // TipoTransporte: "Terrestre" o "Marítimo"
        public string TipoTransporte { get; set; }

        // Estado: "Pendiente", "En Tránsito", "Entregado", "Cancelado"
        public string Estado { get; set; }

        // FechaCreacion: Cuándo se registró el envío
        public DateTime FechaCreacion { get; set; }

        // FechaEntrega: Cuándo se entregó (puede ser null si aún no se entrega)
        public DateTime? FechaEntrega { get; set; }
    }
}
