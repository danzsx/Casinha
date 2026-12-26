# Documentação Permanente · Casinha

> **Casinha — "Um canto do seu jeito." / "Uma casa, ramo por ramo."**  
> Memória técnica, artística, criativa e de produção para conduzir o projeto da versão alfa interna (`v0.1.0`) até o padrão comercial de publicação na Steam.

---

## Como usar esta pasta em novas sessões

Antes de qualquer implementação, refatoração ou decisão de arte/design, leia os documentos na ordem abaixo:

| Documento | Papel | Quando consultar |
|---|---|---|
| [`CONTEXTO-PROJETO.md`](CONTEXTO-PROJETO.md) | **Fonte única de verdade (Single Source of Truth)** — visão, pilares, paleta oficial, tipografia, inventário técnico e regras de continuidade. | **Sempre**, no início de cada sessão de desenvolvimento. |
| [`DIAGNOSTICO-ALFA.md`](DIAGNOSTICO-ALFA.md) | Diagnóstico fundamentado da alfa `v0.1.0` nas 9 frentes de qualidade, catálogo de bugs confirmados (P0/P1) e matriz Preservar / Evoluir / Reformular / Substituir. | Ao avaliar o impacto de mudanças ou priorizar correções. |
| [`PLANO-DIRETOR-FASES.md`](PLANO-DIRETOR-FASES.md) | Benchmarks comerciais, roadmap completo em **7 fases (Fase 0 → Fase 6)**, critérios objetivos de qualidade (*Quality Gates*) e estratégia do Vertical Slice da Casa do Ipê. | Para saber o que entregar na fase atual e como validar a conclusão. |
| [`ARQUITETURA-ALVO.md`](ARQUITETURA-ALVO.md) | Arquitetura modular (`.asmdef`), grafo topológico de paredes, modelo de dados / Save Schema v2 com migração v1, pipeline híbrido de arte/shaders URP Forward+ e orçamentos quantitativos. | Ao criar novos scripts, shaders, assets, sistemas de persistência ou UI. |

---

## Estado Atual do Projeto

| Campo | Valor |
|---|---|
| **Versão atual** | `0.1.0-phase0` (Fundação modular concluída — Windows x64) |
| **Motor** | Unity `6000.7.1f1 (d6f3d73be958)` · URP `17.7.0` (Forward+, Linear) |
| **Fase atual** | **Fase 0 Concluída** → Pronto para **Fase 1 (Motor de Liberdade Arquitetônica)** |
| **Controle de versão** | Git + Git LFS ativos (`main`, tag `v0.1.0-baseline` preservada) |
| **Marco prioritário** | **Vertical Slice jogável da Casa do Ipê** (conclusão das Fases 0–3) |
| **Próximo passo recomendado** | Iniciar **Fase 1** — Grafo topológico real de paredes, aberturas livres, colocação contínua, fixação em paredes/tetos, gizmos 3D e telhados integrados |

---

## Referências Originais do Workspace

- [`../LEIA-ME.md`](../LEIA-ME.md) — Manual do jogador e notas da edição de desenvolvimento atual.
- [`../RECURSOS.md`](../RECURSOS.md) — Registro de origem de arte, fontes, áudio (inclui pendência de assets gerados por IA) e tecnologia.
- [`../Verificacao/RESULTADOS.md`](../Verificacao/RESULTADOS.md) — Relatório da revisão de escala e métricas de verificação da alfa (`play11.log`).
- [`../Casinha-Kit/Casinha/Casinha-Guia.pdf`](../Casinha-Kit/Casinha/Casinha-Guia.pdf) — **Manual Oficial de Identidade Visual** (estrela-guia de arte, UI, cores, tipografia e referências culturais).
- [`../Casinha-Kit/Casinha/Paleta.json`](../Casinha-Kit/Casinha/Paleta.json) — Os 8 valores hexadecimais oficiais da paleta do quintal.
- [`../Casinha-Kit/Casinha/Telas.html`](../Casinha-Kit/Casinha/Telas.html) — Estudos de tela em camadas HTML/CSS (referência direta para migração à UI Toolkit).

---

## Regras de Manutenção

1. **Nunca duplique verdades**: se uma medida, decisão de arquitetura ou budget mudar, atualize o documento canônico correspondente e registre no quadro acima.
2. **Não apague a linha de base**: mantenha `DIAGNOSTICO-ALFA.md` como registro histórico da versão `v0.1.0` para comparar avanços objetivos entre fases.
3. **Valide antes de promover de fase**: nenhuma fase deve ser marcada como concluída sem cumprir integralmente seus *Quality Gates* em `PLANO-DIRETOR-FASES.md`.
