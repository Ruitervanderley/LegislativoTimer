# O que mais podemos melhorar

Lista objetiva de melhorias por prioridade. O projeto já está funcional (licença, login, cronômetro, sons, vencimento, instalador).

---

## Prioridade alta

### 1. Tela de Configurações (admin)
Hoje o botão **Configurações** só mostra uma mensagem dizendo que virá em versão futura. Implementar uma tela onde o admin possa:
- **Tema padrão** – escuro/claro (já existe no cronômetro, falta persistir como padrão global).
- **Tempo padrão** – duração inicial do cronômetro (ex.: 5, 10, 15 min).
- **Sons** – habilitar/desabilitar ou escolher arquivos para início e fim (opcional).
- **Escala** – tamanho dos elementos no cronômetro (já salvo em `timer_prefs.json`, expor na UI).

Os dados já são salvos em `config/timer_prefs.json` pelo `TimerPrefsService`; falta a **SettingsView** + **SettingsViewModel** e abrir essa tela em vez do MessageBox.

### 2. Log de erros
O Serilog está configurado no `App.xaml.cs` e usado no `SupabaseAuthService`, mas a maioria dos `catch` no projeto **não registra** a exceção. Melhorar:
- Em `DatabaseService`, `AudioService`, `ActivationViewModel`, `SupabaseLicenseService` etc., usar `Log.Error(ex, "mensagem")` (ou `Log.Warning`) em vez de engolir o erro.
- Assim fica possível diagnosticar falhas em produção (pasta `logs/`).

### 3. Backup do banco de dados
Não existe rotina de **backup** do `database.db`. Sugestão:
- Opção no menu (admin): **“Fazer backup do banco”** → salva cópia com data no nome (ex.: `database_backup_2026-02-14.db`) em pasta escolhida ou em `config/backups/`.
- Ou documentar no manual como o cliente pode copiar `database.db` periodicamente.

---

## Prioridade média

### 4. Tratamento de erros de rede (licença / login)
Quando o Supabase está inacessível (rede fora, firewall), o usuário pode ver mensagens genéricas. Melhorar:
- Na ativação e na revalidação da licença: distinguir “chave inválida” de “erro de conexão” e exibir mensagens claras (“Sem conexão. Tente novamente mais tarde.”).
- No login com Supabase: mesma ideia (erro de rede vs credenciais inválidas).

### 5. Aviso de vencimento próximo
- **Software:** se `softwareExpirationDate` estiver a X dias (ex.: 30), mostrar um aviso no menu ou no login: “Seu contrato vence em DD/MM/AAAA. Entre em contato para renovar.”
- **Usuário:** se o perfil/local tiver `valid_until` próximo, avisar no login ou no menu (opcional).

### 6. Atalhos de teclado na tela do cronômetro
Documentar (e, se faltar, exibir na dica): Espaço = Iniciar/Pausar, R = Reset, S = Parar, etc. O `ShowShortcutsCommand` já existe; garantir que a janela de atalhos esteja clara e visível.

### 7. Ícone do aplicativo
O instalador e a doc já esperam `assets/app.ico`. Criar o `.ico` (a partir do `logo.png`) e adicionar ao repositório para o app e o instalador exibirem o ícone corretamente.

---

## Prioridade baixa / desejável

### 8. Testes automatizados
Não há testes unitários nem de UI. Para maior segurança em mudanças futuras:
- Testes unitários para `SupabaseLicenseService` (com mocks), `UpdateCheckService`, `TimerPrefsService`, lógica de vencimento em `MainWindowViewModel`.
- Opcional: teste de integração do login local (SQLite).

### 9. Acessibilidade
Revisar contraste, tamanho de fonte e suporte a leitores de tela nas telas principais (Login, Menu, Cronômetro), principalmente para uso em plenário.

### 10. Exportar dados (opcional)
Se a Câmara precisar de relatório de uso (quem usou o cronômetro, quando):
- Exportar lista de sessões/eventos para CSV ou PDF (ex.: apenas para admin).
- Depende de passar a **registrar** uso (quem, quando, duração) em alguma tabela; hoje o cronômetro não persiste histórico.

### 11. Atualização automática
O app já tem “Verificar atualizações” e abre o link do instalador. Opcional: baixar o instalador em segundo plano e sugerir “Reiniciar para instalar” (exige mais cuidado com assinatura e UX).

### 12. Documentação para o usuário final
Um **manual do usuário** (PDF ou página web) para a Câmara: como ativar, como fazer login, como usar o cronômetro, como fazer backup do banco, contato para suporte/renovação.

---

## Resumo rápido

| Prioridade | Item principal |
|------------|----------------|
| **Alta**   | Tela de Configurações (tema, tempo, sons, escala) |
| **Alta**   | Log de erros nos catch (Serilog) |
| **Alta**   | Backup do banco (menu ou doc) |
| **Média**  | Mensagens claras para erro de rede (licença/login) |
| **Média**  | Aviso de vencimento próximo (software/usuário) |
| **Média**  | Ícone app.ico |
| **Baixa**  | Testes, acessibilidade, export, atualização automática, manual do usuário |

Implementar na ordem que fizer mais sentido para você (ex.: primeiro Configurações e log, depois backup e mensagens de rede).
