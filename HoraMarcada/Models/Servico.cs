using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

// Serviço oferecido por um estabelecimento. Os valores e taxas ficam aqui;
// o Agendamento guarda só uma cópia do valor cobrado no momento da marcação.
public class Servico
{
    public int Id { get; set; }

    [Display(Name = "Estabelecimento")]
    public int EstabelecimentoId { get; set; }
    public Estabelecimento? Estabelecimento { get; set; }

    [Required(ErrorMessage = "Informe o nome do serviço.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Range(5, 1440, ErrorMessage = "A duração deve ficar entre 5 e 1440 minutos.")]
    [Display(Name = "Duração (minutos)")]
    public int DuracaoMinutos { get; set; } = 30;

    [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
    [Display(Name = "Preço")]
    public decimal Preco { get; set; }

    [Range(0, 100, ErrorMessage = "A taxa deve estar entre 0% e 100%.")]
    [Display(Name = "Taxa de reserva (%)")]
    public decimal TaxaReservaPercentual { get; set; }

    [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
    [Display(Name = "Taxa de cancelamento (R$)")]
    public decimal TaxaCancelamento { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
}
