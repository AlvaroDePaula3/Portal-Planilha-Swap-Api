//Perguntar o que a linha debaixo faz
using System.ComponentModel.DataAnnotations;

namespace portalPlanilhaSwapApi.Models;

public class TicketRegistro
{
    [Key]
    public int Id { get; set; }
    public DateTime DataImportacao { get; set; } = DateTime.Now;

    public string? FaixaDeTempo { get; set; }
    public string? Tempo { get; set; }
    public string Ticket { get; set; } = string.Empty;
    public string CategoriaDWDM { get; set; } = string.Empty;
    public string LinhaTA { get; set; } = string.Empty;
    public string DWDMLinha { get; set; } = string.Empty;
    public string Trecho { get; set; } = string.Empty;
    public string OperadoraProvedor { get; set; } = string.Empty;
    public string ChamadoABR { get; set; } = string.Empty;
    public string TipoAlarme { get; set; } = string.Empty;
    public string TipoFalha { get; set; } = string.Empty;
    public string TipoBilhete { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string UF { get; set; } = string.Empty;
    public string Localidade { get; set; } = string.Empty;
    public string Regional { get; set; } = string.Empty;
    public string UFB { get; set; } = string.Empty;
    public string LocalidadeB { get; set; } = string.Empty;
    public string RegDestino { get; set; } = string.Empty;
    public string Sites { get; set; } = string.Empty;
    public string GrupoRespDWDMLinha { get; set; } = string.Empty;
    public string TicketRaiz { get; set; } = string.Empty;
    public string TicketUltimoRaiz { get; set; } = string.Empty;
    public string TicketReferencia { get; set; } = string.Empty;
    public DateTime? DataCriacao { get; set; }
    public DateTime? DataApresentacao { get; set; }
    public string Faixa { get; set; } = string.Empty;
    public string Idade { get; set; } = string.Empty;
    public string SLAHora { get; set; } = string.Empty;
}