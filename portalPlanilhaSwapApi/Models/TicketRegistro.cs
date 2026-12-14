//Perguntar o que a linha debaixo faz
using System.ComponentModel.DataAnnotations;

namespace portalPlanilhaSwapApi.Models;

public class TicketRegistro
{
    [Key]
    public int Id {get; set;}
    public DateTime DataImportacao { get; set; } = DateTime.Now;
    public string? FaixaDeTempo {get; set;}
    public string? Tempo {get; set;}
    public string Ticket {get; set;} = string.Empty;
    public string TicketRaiz {get; set;} = string.Empty;
    public string TicketUltimoRaiz {get; set;} = string.Empty;
    public string OperadoraProvedor {get; set;} = string.Empty;
    public string ProvedorTicket {get; set;} = string.Empty;
    public string Host {get; set;} = string.Empty;
    public string Site {get; set;} = string.Empty;
    public string SitesUF {get; set;} = string.Empty;
    public string Status {get; set;} = string.Empty;
    public string Regional {get; set;} = string.Empty;
    public string UF {get; set;} = string.Empty;
    public string Localidade {get; set;} = string.Empty;
    public string UFB {get; set;} = string.Empty;
    public string LocalidadeB {get; set;} = string.Empty;
    public string RedeSWAP {get; set;} = string.Empty;
    public string GrupoResponsavelRaiz {get; set;} = string.Empty;
    public DateTime? DataCriacao {get; set;}
    public string Faixa {get; set;} = string.Empty;
    public string Idade {get; set; } = string.Empty;
    public string SLAHora {get; set;} = string.Empty;
    public string ClassificacaoTipoRede {get; set;} = string.Empty;
}