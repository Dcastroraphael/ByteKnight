<p align="center">
  <img src="logo-byteknight.png" alt="ByteKnight: A Lenda do Código" width="520">
</p>

<h1 align="center">ByteKnight: A Lenda do Código</h1>
<p align="center"><em>Cinco reinos. Um último cavaleiro. Uma lenda.</em></p>
<p align="center">
  <img alt="Versão 2.5.1 Escolar" src="https://img.shields.io/badge/vers%C3%A3o-2.5.1%20Escolar-3B0C5A">
  <img alt="C sharp" src="https://img.shields.io/badge/C%23-3B0C5A">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-0D1B3D">
  <img alt="Windows Forms" src="https://img.shields.io/badge/Windows-Forms-8B0F2C">
</p>

## Sobre o jogo

ByteKnight é um jogo de plataforma 2D, ação e aventura, com estética pixel art e fantasia medieval. Iniciado como projeto escolar na ETEC de Taboão da Serra, evoluiu para uma campanha com cinco reinos, combate, progressão, narrativa e salvamento local.

Esta é a **edição escolar 2.5.1**. O lançamento independente será desenvolvido separadamente.

## A história

Cinco reinos prosperavam graças a uma energia ancestral conhecida como BITS. Quando uma corrupção desconhecida atingiu o Núcleo, as terras perderam sua luz e os antigos guardiões sucumbiram. Um último cavaleiro parte em busca da origem da tragédia.

| Capítulo | Reino |
| --- | --- |
| I | A Floresta Esquecida |
| II | As Cavernas de Cristal |
| III | A Vila Corrompida |
| IV | A Fortaleza Sombria |
| V | O Núcleo da Corrupção |

## Jogabilidade

- Campanha com cinco fases, plataformas, abismos, armadilhas e rotas opcionais.
- Combate com disparos bidirecionais, espada e dash.
- Inimigos normais, rápidos, resistentes e atiradores, além do Guardião do Núcleo.
- Checkpoints, santuários de melhorias, BITS, pontuação e recorde pessoal.
- Cutscenes de abertura, transição e encerramento, com mapa de progressão.
- Menu principal, pausa, configurações, Game Over, vitória e reinício.
- Salvamento local, tela cheia, música e efeitos sonoros.
- Modos de renderização de 30 e 60 FPS, com medidor de FPS/UPS.

## Controles

| Tecla | Ação |
| --- | --- |
| A / D ou ← / → | Movimentação horizontal |
| W ou ↑ | Pular |
| Espaço | Atirar; avançar cutscene |
| Shift | Dash |
| F | Ataque de espada |
| E | Abrir loja perto do checkpoint ativo |
| Esc | Pausar; pular cutscene |
| F2 | Alternar meta de 30/60 FPS |
| F3 | Mostrar ou ocultar FPS/UPS |
| F11 | Alternar tela cheia |
| M | Alternar efeitos sonoros |

## Como executar

**Requisitos:** Windows, SDK .NET 10 e Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET** e suporte a soluções `.slnx`.

1. Baixe o repositório pelo botão **Code → Download ZIP**.
2. Extraia o arquivo em uma pasta nova.
3. Abra `ByteKnight.slnx` no Visual Studio.
4. Compile com `Ctrl + Shift + B` e execute com `F5`.
5. Selecione Nova partida no menu.

O progresso, as preferências e o recorde são armazenados em `%LOCALAPPDATA%\ByteKnight\save.json`. A narração gravada é opcional e não está incluída nesta edição; instruções em [assets/narration/LEIA.txt](ByteKnight/assets/narration/LEIA.txt).

## Estrutura técnica

| Arquivo | Responsabilidade |
| --- | --- |
| `Game.cs` | Ciclo do jogo, física, colisões, HUD, combate e transições |
| `Player.cs` e `Bullet.cs` | Personagem e projéteis |
| `Enemy.cs` e `EnemyRapido.cs` | Entidades inimigas e comportamentos |
| `LevelData.cs` | Geometria, obstáculos e entidades das fases |
| `WorldPanel.cs`, `Assets.cs`, `BossBar.cs` | Renderização, cache de recursos e barra do chefe |
| `Cutscene.cs` | Apresentação narrativa e mapa dos reinos |
| `Progress.cs` | Salvamento, preferências e recordes |
| `AudioManager.cs` | Música, efeitos e suporte a narração |
| `Form1.cs`, `TelaPausa.cs`, `GameOver.cs`, `Vitoria.cs` | Telas e menus |

A implementação utiliza C#, Windows Forms e renderização com cache de recursos, mantendo a estrutura do projeto original. A física opera com passos fixos de 16 ms. A taxa real de renderização depende do equipamento.

## Estado da edição

A edição escolar inclui o chefe com 15 HP, abertura automática da loja na primeira ativação de cada santuário e alternância de tela cheia. A estrutura e os recursos do pacote foram revisados; a compilação da edição escolar e a validação final de todas as funcionalidades no Windows ainda devem ser confirmadas. A versão pública é um objetivo futuro, não um lançamento já disponível.

## Créditos

**Desenvolvimento:** Raphael de Castro Diniz e Gustavo Liberato Martins  
**Instituição:** ETEC de Taboão da Serra – Desenvolvimento de Sistemas  
**Ano:** 2026

As faixas incluídas são sintetizadas. Antes de redistribuir publicamente os recursos do jogo, é necessário conferir as respectivas licenças. Nenhuma licença geral de redistribuição é declarada aqui.

---
<p align="center"><em>Toda lenda começa com uma linha de código.</em></p>
