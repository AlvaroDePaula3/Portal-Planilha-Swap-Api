using System.Globalization;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portalPlanilhaSwapApi.Data;
using portalPlanilhaSwapApi.Models;

namespace portalPlanilhaSwapApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TicketsController(AppDbContext contexto)
    {
        _context = contexto;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadPlanilha(IFormFile arquivo)
    {
        if (arquivo == null || arquivo.Length == 0)
        {
            return BadRequest("Nenhum arquivo foi enviado.");
        }

        var extensao = Path.GetExtension(arquivo.FileName).ToLower();
        if (extensao != ".xlsx")
        {
            return BadRequest("Formato de arquivo inválido. Por favor, envie um arquivo Excel (.xlsx).");
        }

        var listaNovosTickets = new List<TicketRegistro>();
        var dataCargaAtual = DateTime.Now;
        var culturaPtBr = new CultureInfo("pt-BR");

        using var stream = new MemoryStream();
        await arquivo.CopyToAsync(stream);
        using var workbook = new XLWorkbook(stream);

        var planilha = workbook.Worksheets.FirstOrDefault(aba =>
            aba.Name.Trim().Equals("ANAL. VIVO FIBRA DOADORA", StringComparison.OrdinalIgnoreCase));

        if (planilha == null)
        {
            return BadRequest("A planilha não contém a aba 'ANAL. VIVO FIBRA DOADORA'.");
        }

        // Pula a linha 1 (cabeçalho) e lê a partir da linha 2
        var linhas = planilha.RowsUsed().Skip(1);

        foreach (var linha in linhas)
        {
            string ticketValor = LerTextoCelula(linha.Cell(3));
            if (string.IsNullOrWhiteSpace(ticketValor))
            {
                continue;
            }

            string rawDataCriacao = LerTextoCelula(linha.Cell(26));
            string rawDataApresentacao = LerTextoCelula(linha.Cell(27));

            bool okCriacao = DateTime.TryParse(rawDataCriacao, culturaPtBr, DateTimeStyles.None, out var dataCriacaoParsed)
                          || DateTime.TryParse(rawDataCriacao, CultureInfo.InvariantCulture, DateTimeStyles.None, out dataCriacaoParsed);

            bool okApresentacao = DateTime.TryParse(rawDataApresentacao, culturaPtBr, DateTimeStyles.None, out var dataApresentacaoParsed)
                               || DateTime.TryParse(rawDataApresentacao, CultureInfo.InvariantCulture, DateTimeStyles.None, out dataApresentacaoParsed);

            listaNovosTickets.Add(new TicketRegistro
            {
                DataImportacao = dataCargaAtual,
                FaixaDeTempo = LerTextoCelula(linha.Cell(1)),
                Tempo = FormatarDuracaoExcel(linha.Cell(2)),
                Ticket = ticketValor,
                CategoriaDWDM = LerTextoCelula(linha.Cell(4)),
                DWDMLinha = LerTextoCelula(linha.Cell(5)),
                LinhaTA = LerTextoCelula(linha.Cell(6)),
                Trecho = LerTextoCelula(linha.Cell(7)),
                OperadoraProvedor = LerTextoCelula(linha.Cell(8)),
                ChamadoABR = LerTextoCelula(linha.Cell(9)),
                TipoAlarme = LerTextoCelula(linha.Cell(10)),
                TipoFalha = LerTextoCelula(linha.Cell(11)),
                TipoBilhete = LerTextoCelula(linha.Cell(12)),
                Status = LerTextoCelula(linha.Cell(13)),
                UF = LerTextoCelula(linha.Cell(14)),
                Localidade = LerTextoCelula(linha.Cell(15)),
                Regional = LerTextoCelula(linha.Cell(16)),
                UFB = LerTextoCelula(linha.Cell(17)),
                LocalidadeB = LerTextoCelula(linha.Cell(18)),
                RegDestino = LerTextoCelula(linha.Cell(19)),
                Sites = LerTextoCelula(linha.Cell(20)),
                GrupoRespDWDMLinha = LerTextoCelula(linha.Cell(21)),
                PossuiDWDMLinha = LerTextoCelula(linha.Cell(22)),
                TicketRaiz = LerTextoCelula(linha.Cell(23)),
                TicketUltimoRaiz = LerTextoCelula(linha.Cell(24)),
                TicketReferencia = LerTextoCelula(linha.Cell(25)),
                DataCriacao = okCriacao ? dataCriacaoParsed : null,
                DataApresentacao = okApresentacao ? dataApresentacaoParsed : null,
                Faixa = LerTextoCelula(linha.Cell(28)),
                Idade = LerTextoCelula(linha.Cell(29)),
                SLAHora = LerTextoCelula(linha.Cell(30))
            });
        }

        if (listaNovosTickets.Count == 0)
        {
            return BadRequest("A planilha está vazia ou não possui linhas de dados.");
        }

        await _context.TicketRegistros.AddRangeAsync(listaNovosTickets);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = $"{listaNovosTickets.Count} registros importados com sucesso!",
            dados = listaNovosTickets
        });
    }

    // Busca tickets no banco com filtro de data (padrão: últimos 7 dias)
    [HttpGet]
    public async Task<IActionResult> ListarTickets([FromQuery] DateTime? dataInicio)
    {
        var dataCorte = dataInicio ?? DateTime.Now.AddDays(-7);

        var tickets = await _context.TicketRegistros
            .Where(ticket => ticket.DataImportacao >= dataCorte)
            .OrderByDescending(ticket => ticket.DataImportacao)
            .ToListAsync();

        return Ok(tickets);
    }

    [HttpGet("download")]
    public async Task<IActionResult> BaixarPlanilha([FromQuery] DateTime? dataInicio)
    {
        var dataCorte = dataInicio ?? DateTime.Now.AddDays(-7);

        var tickets = await _context.TicketRegistros
            .Where(ticket => ticket.DataImportacao >= dataCorte)
            .OrderByDescending(ticket => ticket.DataImportacao)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var planilha = workbook.Worksheets.Add("Tickets");

        string[] cabecalhos =
        {
            "FAIXA DE TEMPO", "TEMPO", "Ticket", "Categoria", "DWDM Linha",
            "TA DWDM Linha", "Trecho", "Operadora/Provedor", "Chamado ABR", "Tipo Alarme",
            "Tipo Falha", "Tipo Bilhete", "Status", "UF", "Localidade",
            "Regional", "UF B", "Localidade B", "Reg. Destino", "Sites",
            "Grupo Resp.", "DWDM Linha (Sim/Não)", "Ticket Raiz", "Ticket Último Raiz",
            "Ticket Referência", "Data Criação", "Data Apresentação", "Faixa", "Idade", "SLA Hora"
        };

        for (int col = 0; col < cabecalhos.Length; col++)
        {
            var celula = planilha.Cell(1, col + 1);
            celula.Value = cabecalhos[col];
            celula.Style.Font.Bold = true;
            celula.Style.Fill.BackgroundColor = XLColor.FromHtml("#471b53");
            celula.Style.Font.FontColor = XLColor.White;
        }

        for (int i = 0; i < tickets.Count; i++)
        {
            int linhaAtual = i + 2;
            var item = tickets[i];

            planilha.Cell(linhaAtual, 1).Value = item.FaixaDeTempo;
            planilha.Cell(linhaAtual, 2).Value = item.Tempo;
            planilha.Cell(linhaAtual, 3).Value = item.Ticket;
            planilha.Cell(linhaAtual, 4).Value = item.CategoriaDWDM;
            planilha.Cell(linhaAtual, 5).Value = item.DWDMLinha;
            planilha.Cell(linhaAtual, 6).Value = item.LinhaTA;
            planilha.Cell(linhaAtual, 7).Value = item.Trecho;
            planilha.Cell(linhaAtual, 8).Value = item.OperadoraProvedor;
            planilha.Cell(linhaAtual, 9).Value = item.ChamadoABR;
            planilha.Cell(linhaAtual, 10).Value = item.TipoAlarme;
            planilha.Cell(linhaAtual, 11).Value = item.TipoFalha;
            planilha.Cell(linhaAtual, 12).Value = item.TipoBilhete;
            planilha.Cell(linhaAtual, 13).Value = item.Status;
            planilha.Cell(linhaAtual, 14).Value = item.UF;
            planilha.Cell(linhaAtual, 15).Value = item.Localidade;
            planilha.Cell(linhaAtual, 16).Value = item.Regional;
            planilha.Cell(linhaAtual, 17).Value = item.UFB;
            planilha.Cell(linhaAtual, 18).Value = item.LocalidadeB;
            planilha.Cell(linhaAtual, 19).Value = item.RegDestino;
            planilha.Cell(linhaAtual, 20).Value = item.Sites;
            planilha.Cell(linhaAtual, 21).Value = item.GrupoRespDWDMLinha;
            planilha.Cell(linhaAtual, 22).Value = item.PossuiDWDMLinha;
            planilha.Cell(linhaAtual, 23).Value = item.TicketRaiz;
            planilha.Cell(linhaAtual, 24).Value = item.TicketUltimoRaiz;
            planilha.Cell(linhaAtual, 25).Value = item.TicketReferencia;
            planilha.Cell(linhaAtual, 26).Value = item.DataCriacao?.ToString("dd/MM/yyyy HH:mm:ss") ?? "";
            planilha.Cell(linhaAtual, 27).Value = item.DataApresentacao?.ToString("dd/MM/yyyy HH:mm:ss") ?? "";
            planilha.Cell(linhaAtual, 28).Value = item.Faixa;
            planilha.Cell(linhaAtual, 29).Value = item.Idade;
            planilha.Cell(linhaAtual, 30).Value = item.SLAHora;
        }

        planilha.Columns().AdjustToContents();

        using var streamSaida = new MemoryStream();
        workbook.SaveAs(streamSaida);
        var conteudoArquivo = streamSaida.ToArray();

        string nomeArquivo = $"Relatorio_Tickets_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(
            conteudoArquivo,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            nomeArquivo
        );
    }

    // Lê o valor salvo pelo Excel (CachedValue) sem forçar o ClosedXML a recalcular fórmulas
    private string LerTextoCelula(IXLCell celula)
    {
        var valorBruto = celula.HasFormula ? celula.CachedValue : celula.Value;

        if (valorBruto.IsBlank)
        {
            return string.Empty;
        }

        if (valorBruto.IsDateTime)
        {
            return valorBruto.GetDateTime().ToString("dd/MM/yyyy HH:mm:ss");
        }

        return valorBruto.ToString().Trim();
    }

    // Converte o número serial de duração do Excel (ex: 20.8646 dias) em HH:mm:ss (ex: 500:45:05)
    private string FormatarDuracaoExcel(IXLCell celula)
    {
        var valorBruto = celula.HasFormula ? celula.CachedValue : celula.Value;

        if (valorBruto.IsNumber)
        {
            var ts = TimeSpan.FromDays(valorBruto.GetNumber());
            int totalHoras = (int)ts.TotalHours;
            return $"{totalHoras:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        if (valorBruto.IsDateTime)
        {
            var dt = valorBruto.GetDateTime();
            var baseExcel = new DateTime(1899, 12, 30);
            var ts = dt >= baseExcel ? dt - baseExcel : dt.TimeOfDay;
            int totalHoras = (int)ts.TotalHours;
            return $"{totalHoras:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        string texto = valorBruto.ToString().Trim();
        if (double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out double dias))
        {
            var ts = TimeSpan.FromDays(dias);
            int totalHoras = (int)ts.TotalHours;
            return $"{totalHoras:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        return texto;
    }
}