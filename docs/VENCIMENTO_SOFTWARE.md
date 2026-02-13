# Vencimento do software (data de expiração)

Você pode definir uma **data de vencimento do software** para o cliente. Após essa data, o sistema não abre: o usuário vê a tela **"Sistema vencido"** com mensagem clara e a única ação é fechar o aplicativo.

Use isso quando o **contrato de prestação de serviços** com o cliente (ex.: Câmara) terminar e você não quiser que continuem usando o software sem renovação.  
O **vencimento por usuário** (até quando cada pessoa pode logar) é outro mecanismo — ver **ATIVACAO_E_VENCIMENTO.md** para a diferença entre vencimento do software e vencimento do usuário.

## Como configurar

No arquivo **config/supabase.json** (na pasta do executável), adicione a chave **softwareExpirationDate** no formato **yyyy-MM-dd**:

```json
{
  "supabaseUrl": "https://xxx.supabase.co",
  "supabaseAnonKey": "sua-chave-anon",
  "softwareExpirationDate": "2025-12-31"
}
```

- **softwareExpirationDate** (opcional): data do último dia de uso permitido. A partir do dia seguinte (00:00 UTC), o app exibe "Sistema vencido" e bloqueia o uso.
- Se não informar essa chave, não há vencimento por data (só a validação normal de licença no Supabase).

## O que o usuário vê quando vence

1. Ao abrir o aplicativo, em vez do login ou da ativação, aparece a tela de bloqueio com:
   - **Título:** "Sistema vencido"
   - **Mensagem:** informando que o período de uso encerrou na data configurada e que o contrato com o fornecedor não está mais vigente.
   - **Rodapé:** orientação para entrar em contato com o fornecedor para renovação do contrato.
2. Único botão: **Fechar** (encerra o aplicativo).

A verificação é feita na abertura do app, antes da checagem de licença no Supabase. Ou seja, mesmo que a licença no banco ainda esteja ativa, se a data do sistema passou da **softwareExpirationDate**, o uso fica bloqueado.

## Exemplo de datas

| softwareExpirationDate | Último dia de uso | Bloqueado a partir de   |
|------------------------|-------------------|--------------------------|
| `"2025-12-31"`         | 31/12/2025        | 01/01/2026 (00:00 UTC)   |
| `"2026-06-30"`         | 30/06/2026        | 01/07/2026 (00:00 UTC)   |

## Resumo

1. Defina a data de fim do contrato em **config/supabase.json** → **softwareExpirationDate** (yyyy-MM-dd).
2. Até o último dia (inclusive), o app funciona normalmente.
3. A partir do dia seguinte, o app mostra "Sistema vencido" e só permite fechar.
4. Para liberar de novo, remova a chave **softwareExpirationDate** ou altere para uma data futura e redistribua o config (ou faça uma atualização que entregue o novo config).
