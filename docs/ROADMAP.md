# Roadmap

Plano de evolucao do LegislativoTimer com foco em Windows e ambiente legislativo.

## Fase 1 (curto prazo)
1. Organizar estrutura e documentacao.
2. Corrigir encoding e consistencia visual no Python/Flet.
3. Estabilizar timers e audio.
4. Revisar seguranca de credenciais.

## Fase 2 (migracao WPF)
1. Base WPF com cronometro e audio. (feito)
2. Login conectado ao SQLite. (feito)
3. Tela dedicada espelhada para operacao em sessao. (feito)
4. Menu e usuarios na nova interface. (feito)
5. Configuracoes na nova interface. (pendente)
6. Refino visual e padrao de UX para operacao em plenaria. (feito)
7. Tema dinamico no cronometro com suporte ao modo minimalista. (feito)

## Fase 3 (operacao)
1. Piloto em ambiente real da camara.
2. Ajustes de UX com equipe de operacao.
3. Empacotamento e instalacao padrao.
4. Plano de rollback para versao Python.

## Criterios de sucesso
- Estabilidade de cronometro em sessoes longas.
- Audio consistente em inicio e fim.
- Rotina de manutencao simples e documentada.
- Processo de release repetivel.
