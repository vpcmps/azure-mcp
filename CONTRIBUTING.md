# Contributing

Contribuições são bem-vindas. Siga as diretrizes abaixo para manter o projeto consistente.

## Setup

```bash
git clone https://github.com/vpcmps/azure-mcp.git
cd azure-mcp/src
dotnet build
```

Para rodar localmente, autentique com `az login` e exporte a subscription:

```bash
export AZURE_SUBSCRIPTION_ID=<sua-subscription>
dotnet run
```

## Adicionando tools

Cada grupo de tools vive em `src/Tools/`. Para adicionar uma nova ferramenta:

1. Crie ou edite o arquivo de tools correspondente (`ApimTools.cs`, `AppInsightsTools.cs`, `WebAppTools.cs`)
2. Adicione o método com os atributos `[McpServerTool]` e `[Description("...")]`
3. Adicione o método correspondente na interface de serviço (`IApimService`, etc.) e implemente em `*Service.cs`
4. Registre em `Program.cs` se for uma tool class nova (`.WithTools<NovaTools>()`)

Padrão obrigatório para todo tool method:

```csharp
[McpServerTool]
[Description("Descrição clara do que o tool faz e quando usá-lo.")]
public async Task<string> NomeDoTool(
    [Description("Descrição do parâmetro")] string param,
    CancellationToken ct = default)
{
    try
    {
        var result = await _service.MetodoAsync(param, ct);
        return JsonSerializer.Serialize(result, JsonOptions);
    }
    catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
    catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
}
```

## Adicionando suporte a novos serviços Azure

1. Crie os models em `src/Models/<NomeServico>/` usando `record` com `[JsonPropertyName]`
2. Crie `INovoServico.cs` e `NovoServico.cs` em `src/Services/` — use o `HttpClient` nomeado `"Arm"` com a base URL do ARM REST API
3. Crie `NovoServicoTools.cs` em `src/Tools/`
4. Registre serviço e tools em `Program.cs`

## Convenções

- **Sem comentários** explicando o que o código faz — nomes claros são suficientes
- **`internal sealed`** em todas as classes não expostas publicamente
- **`record`** para modelos de dados, **`sealed class`** para serviços e tools
- **Retorno sempre `Task<string>`** nos tool methods — JSON serializado ou mensagem de erro em texto simples
- **Logs vão para stderr** — nunca escreva em stdout fora do protocolo MCP
- **`DefaultAzureCredential`** para autenticação — sem hardcode de secrets

## Pull Requests

- Descreva o que foi adicionado/corrigido e por quê
- O build deve passar sem warnings: `dotnet build`
- Prefira PRs pequenos e focados a grandes refatorações misturadas com features
