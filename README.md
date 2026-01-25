# Calculadora Fiscal API (Reforma Tributária)

Este projeto foi desenvolvido para modernizar o cálculo de tributos no cenário da nova Reforma Tributária brasileira. A proposta é transformar o conhecimento adquirido em anos de manutenção de sistemas legados em uma solução escalável, precisa e totalmente containerizada.

O objetivo central é resolver a complexidade da transição para o modelo de **IBS (Estadual/Municipal)** e **CBS (Federal)**, onde o imposto passa a ser calculado no destino.

> **Status do Projeto:**
Fase 1 - Fundação, Arquitetura e Orquestração concluídas.

---

## Fluxo de Funcionamento (Lógica de Negócio)

```mermaid
graph TD
    Start([Início]) --> Input[Receber JSON com Dados]
    Input --> Validate{Validação de Dados}
    Validate -- Inválido --> Error[Retorna Erro 400]
    Validate -- Válido --> DB[(PostgreSQL)]
    DB --> Map[Mapeia Alíquotas]
    Map --> Calc[Motor de Cálculo]
    Calc --> Format[Gera Detalhamento Analítico]
    Format --> End([Retorno JSON 200])

    subgraph "Camada de Negócio (Service Layer)"
    Map
    Calc
    end
```

Nota: O diagrama acima utiliza Mermaid. O GitHub renderiza este bloco automaticamente como um gráfico visual.

# Arquitetura e Orquestração

A solução foi desenhada para ser agnóstica de ambiente. Utilizamos Docker Compose para garantir que a API e o banco de dados subam com as mesmas configurações em qualquer máquina.

## Diferenciais Técnicos

### Isolamento: A API e o PostgreSQL rodam em containers distintos

### Networking: Comunicação via rede interna do Docker (Bridge)

### Segurança: Gerenciamento de segredos via variáveis de ambiente (.env)

## Stack Tecnológica

* **Runtime:** .NET 10 (Bleeding Edge) com Minimal APIs.
  
* **Linguagem:** C# 14.
  
* **Banco de Dados:** PostgreSQL 17.
  
* **Persistência:** Entity Framework Core.
  
* **Documentação:** Swagger UI (especificação OpenAPI 3.0).
  
* **Containers:** Docker & Docker Compose.

# Requisitos e Critérios de Aceite (MVP)

## Requisitos Funcionais (RF) ##

* **RF01:** A API deve calcular os tributos previstos (IBS e CBS) de uma operação.

* **RF02:** O sistema deve permitir a parametrização de alíquotas via banco de dados.

* **RF03:** A API deve calcular a base tributária considerando Frete e Outras Despesas.

## Requisitos Não Funcionais (RNF)

* **Precisão:** Uso de tipos decimal (4 casas) para evitar erros de arredondamento fiscal.

* **Performance:** Uso de Records imutáveis e Injeção de Dependência nativa.

# Como Executar o Projeto

Você não precisa de nada instalado na sua máquina, exceto o Docker Desktop.

* Clone o repositório:

* Bash

```git clone [https://github.com/seu-usuario/CalculadoraFiscalAPI.git](https://github.com/seu-usuario/CalculadoraFiscalAPI.git)```

```cd CalculadoraFiscalAPI```

Configure o Ambiente: Crie um arquivo .env na raiz do projeto (use o .env.example como base):

* Bash

```cp .env.example .env```

Suba a Orquestração:

* Bash

```docker-compose up -d --build```

Acesse a API: A documentação interativa (Swagger) estará disponível em: <http://localhost:5007/swagger>
