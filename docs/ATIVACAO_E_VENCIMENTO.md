# Ativação e vencimento – visão geral

O sistema tem **dois eixos** independentes:

1. **Chave de ativação** → autoriza **esta instalação (este computador)** para o **cliente correto** (tenant).
2. **Vencimento** → pode ser do **software/contrato** (bloqueia todo o app) ou do **usuário** (bloqueia só aquele usuário).

---

## 1. Chave de ativação (acesso ao “computador/cliente correto”)

**O que é:** A chave que o cliente digita na tela **Ativação** (ex.: `legislativo-timer-ouvidor-2025`).

**Para que serve:**  
Vincular **esta instalação** ao **cliente certo** (Câmara X, Câmara Y, etc.). Ou seja:

- **Este computador** está autorizado a usar o sistema **para aquele tenant** (organização).
- A validação é feita no Supabase (tabela `tenants`): existe a chave, o tenant está ativo (`is_active`) e dentro da validade do **tenant** (`valid_until` da tabela tenants).
- Depois de ativar, o app guarda o tenant no cache local (`config/license.json`). No login, só “conversa” com usuários desse mesmo tenant.

**Resumo:** Ativação = **“este PC pode usar o sistema para a Câmara X”**. Não controla usuário por usuário; isso fica para o vencimento do usuário.

---

## 2. Vencimento (quem pode usar até quando)

Há **dois tipos** de vencimento:

### 2.1 Vencimento do software (fim do contrato)

- **Onde:** `config/supabase.json` → chave **`softwareExpirationDate`** (yyyy-MM-dd).
- **Efeito:** A partir do dia seguinte a essa data, o app **não abre**: mostra a tela **“Sistema vencido”** e só permite fechar.
- **Uso:** Fim do **contrato de prestação de serviços** com o cliente (ex.: Câmara). Você não quer que continuem usando sem renovar o contrato.

Ou seja: **vencimento do software = vencimento do contrato (sistema inteiro)**.

### 2.2 Vencimento do usuário

- **Onde:**  
  - **Com Supabase:** campo **`valid_until`** do perfil do usuário na tabela `profiles`.  
  - **Só local:** campo **`data_expiracao`** na tabela local `usuarios`.
- **Efeito:** Na hora do **login**, se a data de hoje for **depois** da validade daquele usuário → mensagem **“Licença do usuário expirada”** (ou “Licenca expirada.” no modo local). Só aquele usuário fica bloqueado; outros usuários do mesmo tenant podem continuar entrando.
- **Uso:** Controlar até quando **cada usuário** pode acessar (ex.: servidor que saiu, estagiário com acesso temporário).

Ou seja: **vencimento do usuário = até quando aquele usuário pode logar**.

---

## Ordem das verificações na abertura do app

1. **softwareExpirationDate** (se configurada e já passou) → **“Sistema vencido”** (bloqueia tudo).
2. **Chave de ativação** (tenant) → se não houver ativação válida, mostra tela de **Ativação** ou **Bloqueio** (conforme licença no Supabase).
3. **Login** → usuário e senha; aí entra a checagem do **vencimento do usuário** (perfil ou `data_expiracao`).

---

## Tabela resumo

| Conceito              | O que controla           | Onde configurar                          | Quando bloqueia                    |
|-----------------------|--------------------------|------------------------------------------|------------------------------------|
| **Chave de ativação** | Este PC + cliente (tenant) | Supabase: tabela `tenants`               | Sem chave válida → Ativação/Bloqueio |
| **Venc. do software** | Contrato (sistema todo)  | `config/supabase.json` → `softwareExpirationDate` | Após a data → “Sistema vencido”   |
| **Venc. do usuário**  | Acesso daquele usuário   | Supabase: `profiles.valid_until` ou local: `usuarios.data_expiracao` | No login → “Licença do usuário expirada” |

Assim: **ativação** define **quem é o cliente (qual computador/instalação)**; **vencimento do software** encerra o uso quando acaba o contrato; **vencimento do usuário** encerra o uso **por pessoa**, na data que você definir.
