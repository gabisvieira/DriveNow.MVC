using System.ComponentModel.DataAnnotations;

namespace DriveNow.MVC.Models
{
    public class LocacaoViewModel
    {
        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int VeiculoId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DataRetirada { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DataDevolucao { get; set; }

        public List<ClienteViewModel> Clientes { get; set; } = new List<ClienteViewModel>();
        public List<VeiculoViewModel> Veiculos { get; set; } = new List<VeiculoViewModel>();

        public string? MensagemErro { get; set; }
        public string? MensagemSucesso { get; set; }
    }
}