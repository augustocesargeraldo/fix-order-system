## FixOrderSystem – OrderGenerator & OrderAccumulator

Sistema composto por duas aplicações em C# que se comunicam via FIX 4.4 (QuickFIX/n) para gerar ordens e acumular exposição financeira por símbolo.

### Quickstart

```bash
dotnet restore
dotnet run --project src/OrderAccumulator/OrderAccumulator.csproj
dotnet run --project src/OrderGenerator/OrderGenerator.csproj
```

- Swagger OrderGenerator: `http://localhost:5053/swagger`
- Swagger OrderAccumulator: `http://localhost:5033/swagger`

### Tecnologias utilizadas

- **Linguagem**: C# / .NET 9 (ASP.NET Core)
- **Comunicação FIX**: QuickFIX/n (FIX 4.4)
- **APIs**: Controllers com Swagger (Swashbuckle)
- **Validação**: FluentValidation
- **Testes**: xUnit, FluentValidation.TestHelper

### Arquitetura do sistema

- **OrderGenerator** (`src/OrderGenerator`):
  - Disponibiliza um endpoint HTTP para criação de ordens (`POST /orders`).
  - Valida os campos:
    - **Symbol**: `PETR4`, `VALE3`, `VIIA4`.
    - **Side**: `Buy` (compra) ou `Sell` (venda).
    - **Quantity**: inteiro positivo entre **1** e **100.000** (inclusive).
    - **Price**: decimal positivo entre **0.01** e **1.000** (inclusive), múltiplo de **0.01**.
  - Constrói uma mensagem `NewOrderSingle` (FIX 4.4) e envia ao servidor FIX via QuickFIX/n.
  - Recebe e **loga** `ExecutionReport` com tipos `NEW` e `TRADE`, registrando a aceitação e as execuções (quantidade e preço negociados) no lado do gerador.

- **OrderAccumulator** (`src/OrderAccumulator`):
  - Recebe mensagens FIX de execução e atualiza a exposição financeira por símbolo.
  - Exposição financeira por símbolo:
    - \[Exposição\] = Σ (preço × quantidade executada de **compra**) − Σ (preço × quantidade executada de **venda**)
  - Fornece endpoints HTTP para leitura:
    - `GET /exposures` – todas as exposições.
    - `GET /exposures/{symbol}` – exposição de um símbolo específico.
  - Atua como contraparte FIX do gerador, enviando `ExecutionReport` de `NEW` e `TRADE` em resposta às ordens recebidas e alimentando o cálculo de exposição.

### Pré-requisitos

- .NET SDK 9 ou superior instalado
- (Opcional) Ajustar a configuração de ambiente para QuickFIX/n, caso precise alterar hosts/portas/identificadores de sessão (arquivos `.cfg` em `Fix/`).

### Configuração dos serviços FIX

Os arquivos de configuração do QuickFIX/n estão na pasta `src`:

- `src/OrderGenerator/Fix/initiator.cfg` – configuração do Initiator (OrderGenerator).
- `src/OrderAccumulator/Fix/acceptor.cfg` – configuração do Acceptor (OrderAccumulator).

Ajuste, se necessário:

- Endereços/portas de conexão (host, port)
- Identificadores de sessão (`SenderCompID`, `TargetCompID`)

### Como executar o projeto

No diretório raiz do repositório (`fix-order-system`):

1. **Restaurar dependências**

   ```bash
   dotnet restore
   ```

2. **Subir o OrderAccumulator (Acceptor FIX + API de exposições)**

   ```bash
   dotnet run --project src/OrderAccumulator/OrderAccumulator.csproj
   ```

   A API ficará disponível em `http://localhost:5033` (conforme `launchSettings.json`).

3. **Subir o OrderGenerator (Initiator FIX + API de ordens)**

   ```bash
   dotnet run --project src/OrderGenerator/OrderGenerator.csproj
   ```

   A API ficará disponível em `http://localhost:5053` (conforme `launchSettings.json`).

4. **Acessar o “frontend” via Swagger**

- OrderGenerator: acesse `http://localhost:5053/swagger` e use o endpoint `POST /orders` para enviar novas ordens.
- OrderAccumulator: acesse `http://localhost:5033/swagger` e use `GET /exposures` ou `GET /exposures/{symbol}` para consultar a exposição.

### Executando os testes

No diretório raiz do repositório (`fix-order-system`):

1. **Executar todos os testes da solução**

   ```bash
   dotnet test
   ```

2. **Executar apenas os testes do OrderGenerator**

   ```bash
   dotnet test tests/OrderGenerator.Tests/OrderGenerator.Tests.csproj
   ```

3. **Executar apenas os testes do OrderAccumulator**

   ```bash
   dotnet test tests/OrderAccumulator.Tests/OrderAccumulator.Tests.csproj
   ```

Os projetos de teste estão na pasta `tests`:

- `tests/OrderGenerator.Tests`
- `tests/OrderAccumulator.Tests`

### Git e .gitignore

O repositório já contém um `.gitignore` adequado para projetos .NET. Ajuste se necessário para o seu ambiente (por exemplo, para ignorar configurações de IDE específicas).

### Challenge

> This is a challenge by [Coodesh](https://coodesh.com/)
