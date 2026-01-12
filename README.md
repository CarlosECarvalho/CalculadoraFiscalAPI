# Calculadora Fiscal API
Este projeto foi desenvolvido para modernizar o cálculo de tributos no cenário da nova Reforma Tributária brasileira. A proposta é transformar o conhecimento adquirido em anos de manutenção de sistemas legados em uma solução escalável, precisa e isolada em .NET 8.

O objetivo central é resolver a complexidade da transição para o modelo de IBS (Estadual/Municipal) e CBS (Federal), onde o imposto passa a ser calculado no destino (local de entrega).

**Fluxo de Funcionamento (Diagrama de Processo)**
``` mermaid Snippet de código

graph TD
    Start([Início]) --> Input[Receber JSON com Dados]
    Input --> Validate{Validação de Dados}
    Validate -- Inválido --> Error[Retorna Erro 400]
    Validate -- Válido --> DB[(Banco de Dados)]
    DB --> Map[Mapeia Alíquotas]
    Map --> Calc[Motor de Cálculo]
    Calc --> Format[Gera Detalhamento Analítico]
    Format --> End([Retorno JSON 200])

    subgraph "Camada de Negócio"
    Map
    Calc
    end
```
Nota: O diagrama acima utiliza Mermaid. O GitHub renderiza este bloco automaticamente como um gráfico visual.

# Engenharia de Requisitos #

## 1. Mapeamento de Stakeholders e Dores ##

**Gestores Fiscais e Contábeis:** Sofrem com o risco de multas devido à volatilidade das alíquotas na transição.

**Desenvolvedores de ERPs Legados:** Precisam de um motor de cálculo externo para evitar o "passivo técnico" de reescrever sistemas antigos (VB6/C++).

**Empresas (Proprietários):** Necessitam de clareza sobre o impacto da reforma nos custos operacionais.

## 2. Histórias de Usuário (User Stories) ##
**Story:** "Como um Analista Fiscal, eu quero informar o CNPJ do emitente/destinatário, o NCM do item e o CEP de entrega para que o sistema calcule a previsão de IBS e CBS, garantindo que o faturamento esteja em conformidade com o princípio do destino."

## 3. Critérios de Aceite (MVP - Happy Path) ##
* O sistema deve validar se o NCM informado possui 8 dígitos.

* O sistema deve realizar o "de-para" do CEP para identificar a UF e o Município de destino.

* O cálculo deve ser baseado na combinação: NCM + Destino + cClassTrib.

* O retorno deve ser analítico, separando claramente as parcelas de CBS, IBS-UF e IBS-Municipal.

# Especificações do Sistema
## Requisitos Funcionais (RF) ##
* **RF01:** A API deve calcular os tributos previstos (IBS e CBS) de uma operação.

* **RF02:** O sistema deve permitir a parametrização de alíquotas via banco de dados.

* **RF03:** A API deve calcular a base tributária considerando Frete e Outras Despesas.

## Requisitos Não Funcionais (RNF) ##
* **Stack:** Desenvolvimento em .NET 8 utilizando Minimal APIs.

* **Persistência:** Banco de dados relacional (PostgreSQL/MySQL) com Entity Framework Core.

* **Ambiente:** Totalmente containerizado com Docker.

* **Precisão:** Uso de tipos decimal (4 casas) para evitar erros de arredondamento em cálculos fiscais.

# Tecnologias Utilizadas
* **Linguagem:** C# (.NET 8)

* **Infra:** Docker & Docker Compose

* **Documentação:** Swagger (OpenAPI)

* **Diagramação:** Mermaid.js
