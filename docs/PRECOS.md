# Precificação – Legislativo Timer

Sugestão de valores anuais para uso do software. Ajuste conforme seu mercado e custos.

---

## O que costuma ser cobrado

- **Licença de uso anual** – direito de usar o sistema por 12 meses.
- **Suporte** – correção de falhas, dúvidas de uso (e-mail/WhatsApp).
- **Atualizações** – novas versões durante o período.
- **Instalação/treinamento** – pode ser inclusa ou cobrada à parte (uma vez ou por visita).

---

## Faixas sugeridas (valor anual por Câmara)

| Perfil da Câmara | População (referência) | Valor anual sugerido (R$) | Observação |
|------------------|------------------------|---------------------------|------------|
| **Pequena**      | Até ~15 mil hab.       | **1.200 – 2.000**         | Uso básico, suporte por e-mail |
| **Média**        | ~15 mil – 50 mil hab.  | **2.000 – 4.000**         | Suporte + atualizações inclusas |
| **Grande**       | Acima de ~50 mil hab.  | **4.000 – 7.000**         | Suporte prioritário, treinamento inclusivo |

- Valores são **por contrato anual**, não por usuário (todos os usuários daquela Câmara estão cobertos).
- Em licitações, câmaras costumam pagar de **R$ 2.000 a R$ 10.000/ano** por sistemas de plenário/votação; um cronômetro legislativo costuma ficar na faixa **R$ 1.500 – R$ 5.000/ano** dependendo do tamanho e do que for incluso.

---

## O que deixar claro no contrato

1. **Vigência** – 12 meses, renovável.
2. **Incluso** – uso do software, atualizações de versão, suporte (definir canal e prazo de resposta, ex.: 24h úteis).
3. **Não incluso** (opcional ou cobrado à parte) – instalação in loco, treinamento presencial, customizações, integrações com outros sistemas.
4. **Vencimento** – após o fim do contrato, o sistema exibe “Sistema vencido” até a renovação (configurar `softwareExpirationDate` no `config/supabase.json` para a data de fim do contrato).

---

## Exemplo de proposta (texto base)

> **Legislativo Timer – Licença de uso anual**  
> Valor: R$ _____________ (________________ reais) por ano.  
> Incluso: uso do software, atualizações e suporte por e-mail/WhatsApp (resposta em até 24h úteis).  
> Vigência: de ___/___/______ a ___/___/______.  
> Pagamento: à vista ou em até 2 parcelas (ajustar conforme sua política).

---

## Resumo rápido

- **Faixa geral sugerida:** R$ 1.200 a R$ 7.000/ano conforme tamanho da Câmara e nível de suporte.
- **Valor único simples:** se quiser um só preço para qualquer Câmara, algo em torno de **R$ 2.500 a R$ 3.500/ano** é um meio-termo razoável.
- Defina seu valor, preencha os campos acima e use no **config/supabase.json** a data de vencimento (`softwareExpirationDate`) igual ao fim do contrato.
