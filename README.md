# BYTEKNIGHT · A Lenda do Código
## Versão 2.5.1 Escolar — campanha, narrativa e polimento

Projeto C# / Windows Forms da ETEC de Taboão da Serra, baseado na versão 2.1.1 (correção do FPS sobre a 2.1). Não é um projeto novo: preserva a solução, as classes de aula, a física e as estatísticas originais. Dupla: Raphael de Castro Diniz e Gustavo Liberato Martins.

## Executar
1. Extraia o ZIP em uma pasta única, por exemplo `ByteKnight Escolar`. Não extraia por cima de uma versão anterior.
2. Abra `ByteKnight.slnx` no Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET** e SDK .NET 10 instalado (mesmo alvo da versão anterior).
3. Compile (`Ctrl+Shift+B`) e execute (`F5`). Não copie arquivos de outras versões para esta pasta.
4. Use o menu Nova partida; pressione Esc para pular uma cutscene, caso queira testar diretamente.

## Controles
| Tecla | Ação |
|---|---|
| A/D ou setas | Movimento horizontal |
| W ou seta para cima | Pulo |
| Espaço | Disparo contínuo; nas cutscenes, próxima página |
| Shift | Dash na direção em que olha |
| F | Ataque de espada (1 dano, intervalo de 450 ms) |
| E | Loja no santuário, depois de ativar o checkpoint e estando próximo |
| Esc | Pausa; nas cutscenes, pular |
| F2 | Alternar alvo de 30/60 FPS |
| F3 | Exibir/ocultar FPS e UPS no HUD (visível inicialmente) |
| M | Alternar efeitos sonoros |
| F11 | Alternar tela cheia |

## Novidades
- Cinco cenários pixel art procedurais, diferentes sprites para os cinco tipos de inimigo, caminhada em dois quadros, pulo e ataque com sprite próprio; os sprites originais continuam no pacote.
- Abertura em quatro quadros, texto narrativo, fade, mapa ilustrado de progressão na chegada a cada reino e epílogo ao vencer. As cutscenes são Forms, não vídeos; Espaço/clique avança e Esc pula.
- Armadilhas visíveis (espinhos), plataformas alternativas e dois BITS ocultos por proximidade em cada fase. O portal continua exigindo derrotar todos os inimigos. Não há necessidade de coletar todas as moedas ou comprar melhorias para concluir.
- Dash opcional: 8 passos a 17 px, intervalo base de 900 ms, sem invulnerabilidade adicional; mantém a gravidade. Espada opcional de curto alcance. Movimento normal 7 px/passo, impulso de pulo -20, gravidade 1, disparo base 280 ms, invulnerabilidade base 90 passos. Inimigos comuns mantêm as estatísticas da 2.1; o chefe foi ajustado para 15 HP, tiros mais lentos e maior intervalo. Melhorias só afetam o jogador quando compradas.
- Loja: abre automaticamente na primeira ativação do santuário; E reabre perto da bandeira. 6 BITS por nível de vida máxima (+1), 5 por nível de cooldown do tiro (-40 ms), 4 por nível de dash (-150 ms); dois níveis por melhoria. O saldo de BITS diminui, a pontuação já conquistada permanece.
- Santuários salvam os inimigos derrotados, moedas coletadas, pontuação, BITS e melhorias. Ativação por passagem horizontal, inclusive pulando. Cair consome uma vida e restaura o snapshot. Reiniciar após Game Over ou pela pausa recupera as vidas. Progresso não é salvo continuamente: sair e continuar retorna ao início da fase ou santuário salvo. HP parcial dos inimigos não é persistido.
- Menu principal com Nova partida, Continuar, Configurações, Créditos e Sair. Configurações também disponíveis na pausa. Recorde pessoal persistente; nova partida substitui o checkpoint, não o recorde. Vitória encerra o save da campanha, preservando recorde e conquista.
- Barra de HP do chefe, partículas opcionais, música sintetizada própria por reino e efeitos sonoros básicos. O áudio WAV não depende de bibliotecas de terceiros. Narração gravada é opcional: veja `assets/narration/LEIA.txt`. Não há gravação de voz inclusa.
- Renderização de superfície única e cache de cenário/sprites mantidos; textos de HUD só mudam quando os valores mudam; partículas com limite de 80 e descarte da região invisível; cenário anterior descartado na transição. Modo leve 30 FPS e efeitos extras desligados por padrão. O medidor mostra quadros pintados e atualizações de física por segundo (FPS/UPS), não apenas a meta. FPS real depende do computador. O jogo usa passos fixos de 16 ms como na 2.1.

## Dados locais
O jogo grava `save.json` em `%LOCALAPPDATA%\ByteKnight\` (fora do código-fonte), com gravação temporária e substituição. O arquivo contém opções, checkpoint, recorde e avanço máximo. Para manter backup, copie o save.json quando o jogo estiver fechado. Não inclua dados locais nem `bin`, `obj`, `.vs` no GitHub.

## Narração
Grave arquivos WAV PCM com os nomes `intro1.wav` até `intro4.wav`, `reino1.wav` até `reino5.wav` e `final.wav`. Coloque-os em `ByteKnight/assets/narration/` e compile. O jogo mantém a cena pelo tempo do áudio quando a reprodução informa sua duração; se o arquivo estiver ausente, usa o tempo padrão. O recurso pode ser desligado nas configurações. O áudio utiliza MCI/SoundPlayer do Windows; dispositivos sem suporte podem ficar silenciosos. As faixas inclusas são loops sintetizados, não uma orquestração final.

## Organização
- `Game.cs`: ciclo, física, combate, colisões, checkpoint, loja, HUD e transições.
- `Player.cs`, `Bullet.cs`, `Enemy.cs`, `EnemyRapido.cs`: classes preservadas, com sprites específicos para os inimigos.
- `LevelData.cs`: mapas, spawns, moedas e armadilhas.
- `WorldPanel.cs`, `Assets.cs`, `BossBar.cs`: superfície, cache gráfico, barra do chefe.
- `Cutscene.cs`: roteiro, apresentação e mapa dos reinos.
- `Progress.cs`: preferências, progresso e recordes JSON.
- `AudioManager.cs`: música, sons e narração.
- `Form1.cs`, `MenuExtras.cs`, `TelaPausa.cs`, `Telas.cs`, `GameOver.cs`, `Vitoria.cs`: formulários.
- `assets`: originais e novos fundos, sprites, ilustrações, música e efeitos.

## Testes no Windows (pendentes)
1. Compile e verifique ausência de WFO1000 e outros erros.
2. Teste Nova partida, abertura, pular e transição de reino.
3. Teste F2 e F3 (aguarde a primeira amostragem de aproximadamente 1 segundo), compare FPS/UPS e fluidez com efeitos desligados/ligados.
4. Teste A/D, W, Espaço, F e Shift, verifique que os inimigos morrem e o portal abre.
5. Ative um santuário, compre uma melhoria (E), saia pelo menu, abra Continuar e confirme saldo/melhoria/pontuação.
6. Caia num abismo, toque nos espinhos, perca todas as vidas, teste reinício e retorno ao menu. Confira que inimigos/moedas retornam ao estado salvo sem duplicação de pontuação.
7. Complete as cinco fases, teste o HP do chefe, o epílogo e a tela de vitória. Feche e reabra para verificar recorde e opções.
8. Teste som e música; opcionalmente grave uma narração curta para verificar o suporte.

## Verificações já realizadas
- A estrutura do ZIP, solução e XML do projeto foi validada.
- Os recursos PNG e WAV foram inspecionados quanto à integridade.
- Foram comparadas as classes de Player/Bullet/Enemy e os spawns da 2.1 para preservar as estatísticas originais.
- Uma simulação geométrica dos saltos (sem dash), com os parâmetros da física do jogo, encontrou acesso a todas as plataformas e moedas dos cinco mapas e aos pisos finais. Isso não substitui um playtest com inimigos, armadilhas e input real.
- Revisão estática dos vínculos entre classes, fluxo de telas, persistência e delimitadores C#.

**Limitação:** não há SDK .NET/Windows Forms no ambiente de preparação; não foi possível compilar, executar, ouvir ou medir FPS reais nesta versão. A gravação da aula também não foi verificada. A edição escolar 2.5.1 é uma versão candidata à entrega, não uma versão validada para lançamento público. Antes de publicar fora da escola, confira créditos da dupla e licença de uso dos sprites originais.

## Edição escolar 2.5.1
Inclui as correções de tela cheia (F11), abertura da loja na primeira ativação do santuário e chefe com 15 HP e disparos mais lentos. O menu contém um segredo original, acessível por três cliques no losango carmesim, sem mídia externa. Créditos atualizados para a dupla. Mantém o caminho de salvamento da versão 2.5. Esta edição ainda requer compilação e playtest no Windows.
