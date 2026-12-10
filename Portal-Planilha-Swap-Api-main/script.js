//NÃO ESQUEÇA DE TROCAR A URL COM BASE NA API QUANDO DER dotnet run
const API_BASE_URL = "http://localhost:5000/api/tickets";


const COLUNAS_PLANILHA = [
    { chave: "faixaDeTempo", rotulo: "FAIXA DE TEMPO" },
    { chave: "tempo", rotulo: "TEMPO" },
    { chave: "ticket", rotulo: "Ticket" },
    { chave: "categoriaDWDM", rotulo: "Categoria DWDM" },
    { chave: "linhaTA", rotulo: "Linha TA" },
    { chave: "dwdmLinha", rotulo: "DWDM Linha" },
    { chave: "trecho", rotulo: "Trecho" },
    { chave: "operadoraProvedor", rotulo: "Operadora/Provedor" },
    { chave: "chamadoABR", rotulo: "Chamado ABR" },
    { chave: "tipoAlarme", rotulo: "Tipo Alarme" },
    { chave: "tipoFalha", rotulo: "Tipo Falha" },
    { chave: "tipoBilhete", rotulo: "Tipo Bilhete" },
    { chave: "status", rotulo: "Status" },
    { chave: "uf", rotulo: "UF" },
    { chave: "localidade", rotulo: "Localidade" },
    { chave: "regional", rotulo: "Regional" },
    { chave: "ufb", rotulo: "UF B" },
    { chave: "localidadeB", rotulo: "Localidade B" },
    { chave: "regDestino", rotulo: "Reg. Destino" },
    { chave: "sites", rotulo: "Sites" },
    { chave: "grupoRespDWDMLinha", rotulo: "Grupo Resp. DWDM Linha" },
    { chave: "ticketRaiz", rotulo: "Ticket Raiz" },
    { chave: "ticketUltimoRaiz", rotulo: "Ticket Último Raiz" },
    { chave: "ticketReferencia", rotulo: "Ticket Referência" },
    { chave: "dataCriacao", rotulo: "Data Criação", ehData: true },
    { chave: "dataApresentacao", rotulo: "Data Apresentação", ehData: true },
    { chave: "faixa", rotulo: "Faixa" },
    { chave: "idade", rotulo: "Idade" },
    { chave: "slaHora", rotulo: "SLA Hora" }
];


let ticketsAtuais = [];
let instanciaGraficoPizza = null;


document.addEventListener("DOMContentLoaded", () => {
    const filtroData = document.getElementById("filtroData");
    const inputExcel = document.getElementById("inputExcel");
    const btnCarregar = document.getElementById("btnCarregarArquivo");
    const btnBaixar = document.getElementById("btnBaixarArquivo");
    const btnAbrirDropdown = document.getElementById("btnAbrirDropdown");
    const listaCheckboxes = document.getElementById("listaCheckboxes");


    //As próximas 3 linhas vão definir a data padrão do input para 7 dias atrás
    const seteDiasAtras = new Date();
    seteDiasAtras.setDate(seteDiasAtras.getDate() - 7);
    filtroData.value = seteDiasAtras.toISOString().split("T")[0];


    //As 29 opções das colunas são criadas no dropdown automaticamente
    COLUNAS_PLANILHA.forEach((col) => {
        const label = document.createElement("label");
        const checkbox = document.createElement("input");
        checkbox.type = "checkbox";
        checkbox.value = col.chave;


        //A condicional abaixo vai marcar o gráfico para iniciar preenchido como "regional"
        if (col.chave === "regional") {
            checkbox.checked = true;
        }


        checkbox.addEventListener("change", atualizarGraficoPizza);


        label.appendChild(checkbox);
        label.appendChild(document.createTextNode(" " + col.rotulo));
        listaCheckboxes.appendChild(label);
    });


    //3. Abre e fecha o menu dos checkboxes
    btnAbrirDropdown.addEventListener("click", (evento) => {
        evento.stopPropagation();
        listaCheckboxes.classList.toggle("aberto");
    });


    document.addEventListener("click", (evento) => {
        if (!document.getElementById("dropdownColunas").contains(evento.target)) {
            listaCheckboxes.classList.remove("aberto");
        }
    });


    //Abaixo vai ter a função pra abrir o seletor no botão "Carregar arquivo". 
    // Aceita apenas arquivos .xlsx
    btnCarregar.addEventListener("click", () => {
        inputExcel.click();
    });


    //Abaixo vai enviar a planilha para o backend em C#
    inputExcel.addEventListener("change", async (evento) => {
        const arquivo = evento.target.files[0];
        if (!arquivo) {
            return;
        }


        const formData = new FormData();
        formData.append("arquivo", arquivo);


        try {
            btnCarregar.textContent = "Enviando...";
            btnCarregar.disabled = true;


            const resposta = await fetch(`${API_BASE_URL}/upload`, {
                method: "POST",
                body: formData
            });


            if (!resposta.ok) {
                const erroTexto = await resposta.text();
                alert("Erro ao importar: " + erroTexto);
                return;
            }


            const resultado = await resposta.json();
            alert(resultado.mensagem);


            //Recarrega a tabela e o gráfico com os dados salvos no banco
            await carregarDadosDoBanco();
        } catch (erro) {
            console.error("Erro na requisição de upload:", erro);
            alert("Não foi possível conectar na API C#. Verifique se ela está rodando.");
        } finally {
            btnCarregar.textContent = "Carregar arquivo";
            btnCarregar.disabled = false;
            inputExcel.value = "";
        }
    });


    btnBaixar.addEventListener("click", () => {
        const dataSelecionada = filtroData.value;
        const urlDownload = dataSelecionada
            ? `${API_BASE_URL}/download?dataInicio=${dataSelecionada}`
            : `${API_BASE_URL}/download`;


        window.location.href = urlDownload;
    });


    //A linha abaixo vai buscar novamente as informações no banco de dados 
    // quando o usuário mudar a data
    filtroData.addEventListener("change", carregarDadosDoBanco);


    carregarDadosDoBanco();


    //Busca os tickets no banco SQLite via API C#
    async function carregarDadosDoBanco() {
        const dataSelecionada = document.getElementById("filtroData").value;
        const url = dataSelecionada
            ? `${API_BASE_URL}?dataInicio=${dataSelecionada}`
            : API_BASE_URL;


        try {
            const respostaSQLite = await fetch(url);
            if (!respostaSQLite.ok) {
                throw new Error("Falha ao buscar dados.");
            }


            ticketsAtuais = await respostaSQLite.json();
            renderizarTabela(ticketsAtuais);
            atualizarGraficoPizza();
        } catch (erro) {
            console.error("Erro ao carregar tickets:", erro);
        }
    }


    //A função abaixo lê as propriedades sem sofrer com a diferença de maiúscula e minúscula 
    // em siglas (ex.: UFB, SLAHora)
    function lerPrioridade(objeto, chave) {
        if (objeto[chave] !== null && objeto[chave] !== undefined) {
            return objeto[chave];
        }
        const chaveMinuscula = chave.toLowerCase();
        const chaveReal = Object.keys(objeto).find(key => key.toLowerCase() === chaveMinuscula);
        return chaveReal && objeto[chaveReal] !== null ? objeto[chaveReal] : "";
    }


    function formatarDataBr(valorIso) {
        if (!valorIso) {
            return "";
        }
        const data = new Date(valorIso);
        if (isNaN(data.getTime())) return valorIso;
        return data.toLocaleString("pt-BR");
    }


    //Monta as linhas da tabela HTML
    function renderizarTabela(lista) {
        const corpoTabela = document.getElementById("corpoTabela");
        corpoTabela.innerHTML = "";


        if (lista.length === 0) {
            corpoTabela.innerHTML = `<tr><td colspan="${COLUNAS_PLANILHA.length}">Nenhum registro encontrado para o período selecionado</td></tr>`;
            return;
        }


        const fragmento = document.createDocumentFragment();


        lista.forEach((item) => {
            const tr = document.createElement("tr");


            COLUNAS_PLANILHA.forEach((col) => {
                const td = document.createElement("td");
                let valor = lerPrioridade(item, col.chave);


                if (col.ehData && valor) {
                    valor = formatarDataBr(valor);
                }


                td.textContent = valor;
                tr.appendChild(td);
            });


            fragmento.appendChild(tr);
        });


        corpoTabela.appendChild(fragmento);
    }


    //Agrupa os dados pelas colunas marcadas nos checkboxes e desenha o gráfico de pizza
    function atualizarGraficoPizza() {
        const checkboxesMarcados = Array.from(
            document.querySelectorAll("#listaCheckboxes input[type='checkbox']:checked")
        ).map(cb => cb.value);
        //cb é a abreviação de checkbox


        const contagemGrupos = {};


        if (checkboxesMarcados.length > 0 && ticketsAtuais.length > 0) {
            ticketsAtuais.forEach((item) => {
                const chaveGrupo = checkboxesMarcados.map(chave => {
                    const val = lerPrioridade(item, chave);
                    return val !== "" ? String(val) : "(Vazio)";
                }).join(" | ");


                contagemGrupos[chaveGrupo] = (contagemGrupos[chaveGrupo] || 0) + 1;
            });
        }


        const labels = Object.keys(contagemGrupos);
        const valores = Object.values(contagemGrupos);


        const cores = [
            "#471B53", "#00BFFF", "#00FA9A", "#FF69B4", "#FFB300",
            "#7E57C2", "#26A69A", "#EF5350", "#42A5F5", "#8D6E63"
        ];


        const ctx = document.getElementById("graficoPizza").getContext("2d");


        if (instanciaGraficoPizza) {
            instanciaGraficoPizza.destroy();
        }


        instanciaGraficoPizza = new Chart(ctx, {
            type: "pie",
            data: {
                labels: labels.length ? labels : ["Selecione ao menos 1 coluna"],
                datasets: [{
                    data: valores.length ? valores : [1],
                    backgroundColor: labels.length ? cores : ["#e2e8f0"]
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: "right"
                    }
                }
            }
        });
    }
});