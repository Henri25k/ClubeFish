# ClubeFish

Protótipo para gestão multiclubes baseado nos requisitos do projeto.

## Projetos
- `ClubeFish.Web`: painel administrativo Razor Pages e API local de desenvolvimento.
- `ClubeFish.Mobile`: app Android .NET MAUI para associados.

## Requisitos
- .NET SDK 10
- Android workload, Android SDK, JDK 21 e emulador para o app Android.

## Rodar o painel e a API
Abra a pasta no VS Code e rode:

```powershell
dotnet run --project .\ClubeFish.Web\ClubeFish.Web.csproj
```

Acesse `http://localhost:5147`. A API local usa `/api/state` e os dados do servidor ficam em `ClubeFish.Web/App_Data/clubefish.json`, arquivo ignorado pelo Git.

## Rodar o app Android
Com o emulador iniciado:

```powershell
dotnet build .\ClubeFish.Mobile\ClubeFish.Mobile.csproj -t:Run -f net10.0-android
```

## Módulos incluídos
- Vários clubes com ID, sigla, endereço, bairro, cidade, UF, contato, mensalidade e espaços.
- Associados com CPF, endereço, sexo, estado civil, cidade/UF, telefone, e-mail, nascimento, interesses, tipo, situação e indicação de direito a voto.
- Cadastro e consulta de dependentes.
- Eventos com data, horário, local, interesses e público (associados ou público geral).
- Mensalidades com geração por competência, valor e confirmação demonstrativa do pagamento.
- Reservas com data/hora inicial e final, agenda e validação de conflitos.
- Solicitações e reclamações registradas pelo app.
- Pedidos demonstrativos de aprovação de cadastro e de acesso administrativo.

## Limites desta versão
A API e o painel compartilham a base JSON local. O app Android ainda salva seus registros no aparelho e não sincroniza com o servidor. A conexão móvel precisa ser habilitada com HTTPS corretamente configurado antes da sincronização.

Os perfis de super admin, presidente, administrador e tesoureiro são apenas demonstrativos: não existe autenticação nem autorização real. A API demonstrativa é bloqueada fora do ambiente de desenvolvimento. Não publique o serviço como sistema de produção nem coloque dados pessoais reais neste protótipo.

Não coloque senhas, tokens, chaves privadas, arquivos `.env` ou dados pessoais no repositório. Para credenciais de produção, use um gestor de segredos.

