# K.U.R.T. — Website

Site oficial do livro **K.U.R.T. — A Folha de Papiro**  
Projeto PAP · Curso Técnico de Design e Comunicação Gráfica · AE Dona Maria II · Braga · 2025

---

## Estrutura do Projeto

```
kurt-website/
├── wwwroot/                ← Frontend (HTML + CSS + JS)
│   ├── index.html
│   ├── css/style.css
│   └── js/main.js
├── Controllers/
│   └── ContactController.cs   ← API REST POST /api/contact
├── Models/
│   └── ContactRequest.cs      ← Modelo de dados + validação
├── Services/
│   └── EmailService.cs        ← Envio de email com MailKit
├── Program.cs                 ← Entry point ASP.NET Core
├── appsettings.json           ← Configuração (SMTP, etc.)
└── KurtWebsite.csproj
```

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Configuração do Email (Gmail)

1. Vai à tua conta Google → **Segurança** → **Verificação em dois passos** (ativa se não estiver)
2. Em **Senhas de app**, cria uma nova senha para "Mail" / "Windows Computer"
3. Copia a senha gerada (16 caracteres)
4. Edita `appsettings.json`:

```json
"Smtp": {
  "Host":     "smtp.gmail.com",
  "Port":     587,
  "User":     "o.teu.email@gmail.com",
  "Password": "abcd efgh ijkl mnop",   ← senha de app (sem espaços)
  "FromName": "K.U.R.T. Website",
  "ToEmail":  "o.teu.email@gmail.com"
}
```

> ⚠️ **Nunca** coloques a password diretamente no código ou no Git.  
> Em produção, usa variáveis de ambiente ou `appsettings.Production.json` (no .gitignore).

---

## Executar localmente

```bash
# Entra na pasta do projeto
cd kurt-website

# Restaura pacotes e corre
dotnet run
```

O site abre em: **http://localhost:5000**  
A API está em: **POST http://localhost:5000/api/contact**

---

## Testar a API (curl)

```bash
curl -X POST http://localhost:5000/api/contact \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "Teste",
    "email": "teste@exemplo.com",
    "mensagem": "Olá!",
    "newsletter": true
  }'
```

Resposta esperada:
```json
{ "success": true, "message": "Mensagem enviada com sucesso." }
```

---

## Payload da API

| Campo        | Tipo    | Obrigatório | Descrição                            |
|--------------|---------|-------------|--------------------------------------|
| `nome`       | string  | ✓           | Nome do utilizador (máx. 120 chars)  |
| `email`      | string  | ✓           | Email válido (máx. 254 chars)        |
| `mensagem`   | string  | ✗           | Mensagem livre (máx. 2000 chars)     |
| `newsletter` | boolean | ✗           | `true` para subscrever notificação   |

---

## O que acontece quando o formulário é submetido

1. O JS valida os campos no frontend
2. Faz `POST /api/contact` com JSON
3. O `ContactController` valida novamente no servidor
4. O `EmailService` envia **dois emails** via SMTP:
   - **Para ti**: notificação com os dados do utilizador
   - **Para o utilizador**: confirmação de receção
5. O JS mostra mensagem de sucesso ou erro

---

## Publicar em produção (exemplo: servidor com IIS ou Linux)

```bash
dotnet publish -c Release -o ./publish
```

Para proteger a password em produção:
```bash
# Variável de ambiente (Linux/Mac)
export Smtp__Password="a_tua_app_password"

# Windows PowerShell
$env:Smtp__Password = "a_tua_app_password"
```

---

## Tecnologias

| Camada    | Tecnologia                        |
|-----------|-----------------------------------|
| Frontend  | HTML5 · CSS3 · JavaScript (Vanilla) |
| Backend   | ASP.NET Core 8 · C#               |
| Email     | MailKit 4.4                       |
| Fontes    | Cinzel · Cormorant Garamond · Inconsolata (Google Fonts) |
