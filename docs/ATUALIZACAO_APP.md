# Atualização do aplicativo

O app tem um botão **"Verificar atualizações"** no menu principal. Quando o usuário clica, o app consulta uma URL configurada e, se houver uma versão mais nova, mostra um aviso com link para download.

## Configuração

### 1. URL do JSON de atualização

No arquivo **config/supabase.json** (na pasta do executável), adicione a chave **updateCheckUrl** com a URL de um arquivo JSON:

```json
{
  "supabaseUrl": "https://xxx.supabase.co",
  "supabaseAnonKey": "sua-chave-anon",
  "updateCheckUrl": "https://seu-dominio.com/legislativo-timer-update.json"
}
```

Se **updateCheckUrl** não existir ou estiver vazio, o botão "Verificar atualizações" continua visível; ao clicar, o app informa que já está na versão mais recente (não faz checagem).

### 2. Formato do JSON

O arquivo na URL deve ser um JSON com:

| Campo         | Obrigatório | Descrição |
|---------------|-------------|-----------|
| **version**   | Sim         | Versão mais recente (ex.: `"1.0.1"`). Comparação por major.minor.patch. |
| **downloadUrl** | Não       | Link para baixar o instalador ou o .zip da nova versão. |
| **releaseNotes** | Não     | Texto ou resumo das mudanças (exibido no aviso). |

Exemplo:

```json
{
  "version": "1.0.1",
  "downloadUrl": "https://exemplo.com/downloads/LegislativoTimer-1.0.1.zip",
  "releaseNotes": "Correções e melhorias de estabilidade."
}
```

### 3. Onde hospedar o JSON

- **Supabase Storage**: crie um bucket público, envie o arquivo (ex.: `update.json`) e use a URL pública do arquivo em **updateCheckUrl**.
- **GitHub/GitLab**: use a URL raw do arquivo (ex.: `https://raw.githubusercontent.com/seu-repo/main/update.json`).
- **Seu site**: qualquer URL que retorne o JSON acima.

### 3.1 Configurar com Supabase Storage (passo a passo)

O projeto já inclui o arquivo **`release/update.json`**. Use-o assim:

1. No Supabase: **Storage** → **New bucket**.
2. Nome do bucket: ex. **releases** (ou **public**).
3. Marque **Public bucket** (para o app conseguir baixar o JSON sem autenticação).
4. Crie o bucket.
5. Abra o bucket → **Upload file** → escolha o arquivo **`release/update.json`** do seu projeto (ou arraste).
6. Após o upload, clique no arquivo **update.json** e copie a **URL pública** (ex.: `https://bkrzceraqesbsptqerdx.supabase.co/storage/v1/object/public/releases/update.json`).
7. No **config/supabase.json** do app (pasta do executável), adicione:
   ```json
   "updateCheckUrl": "https://bkrzceraqesbsptqerdx.supabase.co/storage/v1/object/public/releases/update.json"
   ```
   (use a URL que aparecer no Storage ao clicar no arquivo; o nome do bucket pode ser outro se você tiver criado com outro nome).

Quando quiser lançar uma nova versão: edite **release/update.json** (version, downloadUrl, releaseNotes), faça upload de novo no mesmo bucket (substituindo o arquivo) e opcionalmente coloque o instalador/.zip em outro arquivo no Storage ou em outro servidor e use esse link em **downloadUrl**.

### 4. Versão do app

A versão atual do app está no **.csproj**:

- `<Version>1.0.0</Version>`
- `<InformationalVersion>1.0.0</InformationalVersion>`

Ao publicar uma nova versão, altere esses valores (ex.: para `1.0.1`) e coloque a mesma versão no JSON em **version**. Só versões **maiores** que a instalada disparam o aviso (ex.: instalado 1.0.0, JSON com 1.0.1 → mostra atualização).

## Fluxo para o usuário

1. Usuário clica em **"Verificar atualizações"** no menu.
2. O app baixa o JSON da **updateCheckUrl** e compara **version** com a versão instalada.
3. Se for mais nova: mostra mensagem com a versão, as **releaseNotes** (se houver) e pergunta se deseja abrir o link para baixar.
4. Se for igual ou mais antiga: mostra "Você já está com a versão mais recente."

## Publicando uma nova versão

1. Atualize a versão no **LegislativoTimer.Wpf.csproj** (Version e InformationalVersion).
2. Faça o build e publique o instalador ou .zip (ex.: `dotnet publish -c Release`).
3. Coloque o instalador/.zip no link que será usado em **downloadUrl**.
4. Atualize o JSON na **updateCheckUrl**: **version** com a nova versão, **downloadUrl** com o link do arquivo, e **releaseNotes** com o que mudou.
