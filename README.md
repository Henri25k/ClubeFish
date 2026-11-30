# ClubeFish

Protótipo para gestão de clubes, associados e atividades, baseado nos requisitos iniciais do projeto.

## Projetos
- `ClubeFish.Web`: painel administrativo em ASP.NET Core Razor Pages.
- `ClubeFish.Mobile`: app Android em .NET MAUI.

## Requisitos
- .NET SDK 10
- Para Android: workload Android do .NET, Android SDK, JDK 21 e um emulador ou dispositivo.

## Rodar o painel web
No terminal, na pasta do projeto:

```powershell
dotnet run --project .\ClubeFish.Web\ClubeFish.Web.csproj
```

Abra a URL exibida pelo ASP.NET Core.

## Rodar o app Android
Inicie um emulador Android e execute:

```powershell
dotnet build .\ClubeFish.Mobile\ClubeFish.Mobile.csproj -t:Run -f net10.0-android
```

## Funcionalidades demonstrativas
O painel apresenta visão geral, associados, eventos, mensalidades e reservas. Os dados demonstrativos ficam no `localStorage` do navegador. O app móvel tem abas para início, eventos, reservas, financeiro e perfil; é possível registrar interesse em eventos, criar pedidos de reserva, anotar pagamentos, cadastrar dependentes e salvar mensagens/reclamações.

Os dados criados no app móvel são salvos apenas no aparelho. O painel web usa armazenamento local do navegador. Ainda não há servidor, banco de dados, autenticação ou sincronização entre as duas aplicações. Os dados do painel são exemplos fictícios; não insira dados pessoais reais neste protótipo.

## Publicação
Não coloque senhas, tokens, chaves privadas, arquivos `.env`, dados de associados ou configurações com credenciais no repositório. Use um gestor de segredos para credenciais de ambientes reais.
