# PRD — Frog Smashers Rebuilt +: Dificuldade de Bots e Paleta de Cores Expandida (8 → 16), BOT DIFFICULTY no SETTINGS, Música do Título no Menu/Lobby, Página RANDOM configurável, Training corrigido e Logotipo com “+” solto

| Campo | Valor |
|---|---|
| Projeto | FrogSmashersRebuilt (C# / .NET / MonoGame — Desktop) |
| Documento | Product Requirements Document (registro das entregas) |
| Versão | 1.11 |
| Data | 16/12/2026 |
| Estado | v1.0–v1.2 entregues/validadas anteriormente; **músicas geradas pela IA e chamadas v1.1/v1.2 removidas a pedido do usuário** (v1.4); **música de título original restaurada pelo usuário e reativada** (v1.5); **trilha de título religada no menu principal e mantida no lobby local** (v1.6); **6 faixas fornecidas pelo usuário instaladas nas fases sem música, em loop** (v1.7); **Skyline passa a usar a música da Finale** (a pedido do usuário, após teste prático) (v1.8); **página RANDOM com escolha de rounds e som, correções do Training e logotipo “+” solto** (v1.9); **Timed multi-round dividido, Showdown sorteável e score-alvo sorteado no RANDOM** (v1.10); **opção MODIFIERS (DEFAULT/RANDOM) na página RANDOM** (v1.11); Medium resgatado no ciclo de dificuldade e créditos do Matheus2245 (Matheus Pessanha) como modder da versão Plus (v1.11); spawn permanece encerrado (já corrigido) |

> **Histórico:** v1.0 (15/12/2026) — dificuldade de bots (3 níveis) e paleta 8 → 16 cores.
> v1.1 (15/12/2026) — `BOT DIFFICULTY` na tela inicial de SETTINGS (§3.4/FR-SET-01..03) e correção da
> música de título no menu principal + `TITLE VOLUME` na intro (§3.5/FR-AUD-01..05).
> v1.2 (15/12/2026) — música de título também no **lobby** (local e online): `LobbyController.Open()`
> agora chama `PlayTitleMusic()` em vez de cortar a trilha (§3.5/FR-AUD-02 revisado, §4.6).
> v1.3 (15/12/2026) — **encerramento administrativo, sem alteração de código:** bug de spawn dado como
> já corrigido (não reabrir) e investigação do bug de música da tela principal encerrada sem causa
> provada e sem correção aplicada (§9/§11). Nenhum arquivo `.cs` foi editado nesta etapa.
> v1.4 (15/12/2026) — **reversão a pedido do usuário (“apague todas as músicas que você fez e mantenha
> tudo do original”):** removidos os 7 OGGs sintetizados por IA (`scripts/gen_music.py` + WAVs
> intermediários), revertidas as chamadas v1.1/v1.2 (`FrogGame.MainMenu`, lobby, `TITLE VOLUME` na
> intro) e desativados os 7 slots de áudio afetados nos mapas/`TitleScreen`; manifesto regenerado.
> v1.5 (15/12/2026) — **restauração da música de título original:** o usuário recuperou e recolocou
> `Frog Smashers_Title Song 1.ogg` em `src/ContentBuild/Audio/Sound/intro/`; o slot em `TitleScreen.json`
> voltou a `"Active": true`, a entrada `TitleSong` foi restaurada em `Sounds.json` e o manifesto foi
> regenerado (712 assets). Comportamento mantido no original: a trilha toca na intro cinematográfica
> (`StartMusic` aos 20,8s) e é cortada ao entrar no menu — sem as chamadas v1.1/v1.2. Ver §12.
> v1.6 (15/12/2026) — **a pedido do usuário, a trilha de título volta a continuar no menu e no lobby:**
> `FrogGame.MainMenu()` religa `Audio.PlayTitleMusic()` após `Menus.ShowMain()` (cobre Start na tela de
> título, fim/skip da intro, `--no-intro` e retorno ao menu) e `LobbyController.Open()` chama
> `PlayTitleMusic()` em vez de cortar — a instância sobrevive ao `Audio.Reset()` e continua no lobby
> (local e online); o corte permanece apenas na partida (`ShowMatch`). Ver §12.2.
> v1.7 (15/12/2026) — **a pedido do usuário, as 6 faixas baixadas para `newmusics/` entram nas fases sem
> música própria, sempre em loop:** os 4 MP3 foram convertidos para OGG (44,1 kHz) com crossfade de
> virada e os 2 OGG copiados; ganho normalizado (RMS ~0,15) e `song18` convertido de 32 kHz para
> 44,1 kHz; slots `Music:true` de `01`–`05`/`07` religados com `"Loop": true` (a Finale/`06` mantém
> `High Action SuperEdit.ogg`). Manifesto regenerado (**718 assets**). Ver §12.3.
> v1.8 (15/12/2026) — **a pedido do usuário após testar no jogo real, a fase 05 Skyline passa a usar a
> mesma música da Finale** (`High Action SuperEdit.ogg`, antes `Snowfall.ogg`): só o `Path` do slot
> `Music:true` mudou (`Active`/`Loop`/`Volume 0,45` inalterados); o OGG órfão foi removido e o manifesto
> passou a **717 assets**. Ver §12.4.
> v1.9 (15/12/2026) — **a pedido do usuário:** correção do ciclo de arena e dos nomes de cor no
> Training; página **RANDOM** redesenhada com `ROUNDS: RANDOM` (padrão), `SOUND: DEFAULT` (padrão)
> e `START RANDOM`, reutilizando as escolhas em `ANOTHER RANDOM`; e remoção da barra atrás do
> “+” no logotipo, deixando o sinal solto à direita de **REBUILT**. Ver §13.
> v1.10 (15/12/2026) — **a pedido do usuário:** no **RANDOM**, o modo **Timed** também é sorteado em
> partidas de múltiplos rounds, dividindo os 180 segundos do orçamento entre os rounds
> (1 round = 180s; 2 = 90s cada; 3 = 60s cada); a fase **Showdown** entra no pool local de cenários
> sorteáveis (com `GameRules.Showdown = true` fora de Crews); e partidas **Points** sorteiam o
> score-alvo uniformemente de 1 a 30 (mesma faixa numérica do `ROUND TARGET` de `MATCH SETTINGS`;
> `0/AUTO` nunca é sorteado). O pool de músicas elegíveis e a rotação normal de arenas não mudaram.
> v1.11 (16/12/2026) — **a pedido do usuário:** a página **RANDOM** ganha a opção **MODIFIERS**
> logo abaixo de **SOUND**, alternando `DEFAULT` (conjunto padrão `GameModifiers.Default`) e
> `RANDOM` (modificadores sorteados pelo `PickModifiers` já existente); o padrão da opção é
> `RANDOM`, preservando o comportamento atual do modo, e a escolha vale para a sessão inteira
> (incluindo `ANOTHER RANDOM`). Resgate do **Medium** no ciclo `VeryEasy → Easy → Medium →
> Hard → Insane` (o executável Release estava desatualizado — rebuild feito) e inclusão de
> **Matheus2245 (Matheus Pessanha)** nos créditos como modder da versão Plus (código-fonte do
> mod: https://github.com/Matheus2245/FrogSmashersRebuiltPlus). Ver §15.

---

## 1. Resumo executivo

Este PRD registra as entregas acumuladas do **Frog Smashers Rebuilt +**:

1. **Dificuldade dos bots em 3 níveis** — Fácil, Médio e Difícil — configurável na partida,
   persistida nas configurações do cliente e propagada de forma determinística para o
   `GameRules` do Core (e, portanto, para snapshots, replays e rede).
2. **Expansão da paleta de cores de sapo de 8 → 16 cores**, adicionando lilás, roxo,
   azul escuro, branco, amarelo, marrom, bege e **ciano** (última cor), sem quebrar
   índices existentes, saves/replays nem o tamanho dos pacotes de rede.
3. **`BOT DIFFICULTY` na tela inicial de SETTINGS** — a mesma preferência já existente
   (item 1) exposta no menu principal, sem precisar entrar em um lobby/partida.
4. **Correção da música de título no menu principal** — a trilha parava ao sair da intro
   cinematográfica e o `TITLE VOLUME` era ignorado durante a abertura.
5. **Música de título no lobby** (v1.2) — ao abrir o lobby (local ou online) a trilha de título
   continua/retoma tocando, em vez de ser cortada; o corte permanece apenas na partida.
6. **Página RANDOM configurável** (v1.9) — rounds sorteados ou fixos (1–3) e som padrão da arena
   ou música aleatória entre arenas, antes de iniciar a partida.
7. **Training corrigido** (v1.9) — ciclo de arena pela direita sem “ficar preso” e nome da cor do
   jogador exibido na linha `YOUR COLOR`.
8. **Logotipo Frog Smashers Rebuilt +** (v1.9) — “+” solto à direita de **REBUILT**, sem barra
   preta/cinza atrás do sinal.
9. **RANDOM mais completo** (v1.10) — Timed sorteado também em partidas de múltiplos rounds
   (180s divididos pelos rounds), fase Showdown sorteável como cenário e score-alvo sorteado
   (1–30) nas partidas Points.
10. **MODIFIERS no RANDOM** (v1.11) — opção `DEFAULT`/`RANDOM` na página RANDOM (abaixo de
    `SOUND`) para usar o conjunto padrão de modificadores ou sorteá-los a cada partida.
    Acompanhado do resgate do **Medium** no ciclo de dificuldade de bots e dos créditos ao
    Matheus2245 (Matheus Pessanha) como modder da versão Plus (`CREDITS.txt`, com o link do
    código-fonte do mod: https://github.com/Matheus2245/FrogSmashersRebuiltPlus).

> **Nota v1.3 (encerramento):** o bug de spawn foi dado pelo usuário como já corrigido e **não** foi
> reaberto (`LobbyController.JoinOrSpawn` não foi tocado). O bug de música da tela principal foi
> investigado e encerrado **sem correção de código aplicada**, por falta de causa provada (ver §11).
> As seções §3.5/§4.6/§6.2 descrevem o comportamento entregue em v1.1/v1.2 — não uma nova validação
> audível nesta rodada.
>
> **Nota v1.4 (reversão de música a pedido do usuário):** as 7 faixas sintetizadas por IA foram
> apagadas (fontes em `src/Content/Audio/Music` e `src/ContentBuild/Audio/Sound/...`, cópias em
> `.build`, gerador `scripts/gen_music.py` e WAVs em `scripts/stage_music_wav`) e as chamadas
> v1.1/v1.2 revertidas; os 7 slots nos mapas/`TitleScreen` ficaram `Active:false` (apenas
> `High Action SuperEdit.ogg` permanece em `Music/`). Todo o restante — incluindo
> `Audio.PlayTitleMusic()`/`StopTitleMusic()` originais, a intro via `CinematicPlayer`, ambiences,
> SFX e o spawn — foi mantido como estava. Detalhes em §12.

As entregas v1.0–v1.2 foram feitas seguindo as regras de engenharia do projeto (`.clinerules`):
leitura completa antes de editar, build limpo (`0 Error(s)`), suítes de teste completas
e execução real do cliente em janela.

---

## 2. Problema e objetivos

### 2.1 Dificuldade dos bots

- **Problema:** os bots tinham comportamento único/fixo; o jogador não podia ajustar o desafio.
- **Objetivo:** permitir escolher **Easy / Medium / Hard** a partir da UI, com valor padrão
  sensato (Medium), persistência entre sessões e sincronização correta em rede (determinismo).

### 2.2 Paleta de cores

- **Problema:** apenas 8 cores; com 8 salas, qualquer duplicação de cor forçava reatribuição,
  e havia pouca variedade visual para personalização.
- **Objetivo:** expandir para **16 cores** mantendo:
  - índices **0–7 inalterados** (compatibilidade com saves, replays, hashes e partidas existentes);
  - separação clara entre **limite de salas/jogadores (8)** e **limite de cores (16)**;
  - **tamanho de pacote de rede inalterado** (cores em campo de 4 bits por sala).

### 2.3 BOT DIFFICULTY no SETTINGS inicial

- **Problema:** a dificuldade dos bots só podia ser ajustada dentro de `MATCH SETTINGS`
  (lobby/partida); na tela inicial, em SETTINGS, não havia acesso a ela.
- **Objetivo:** expor `BOT DIFFICULTY` no painel principal de SETTINGS, ligada à **mesma**
  preferência persistida (`Settings.BotDifficulty` → `MatchPreferences`), valendo para
  partidas locais e `--demo`, sem pedir confirmação extra.

### 2.4 Música de título no menu e no lobby

- **Problema:** a música `TitleSong`
  (`Audio/Sound/intro/Frog Smashers_Title Song 1.ogg`, cena `TitleScreen`) só era iniciada
  pela cinematic (~20,8s) e era **suspensa** ao entrar no menu principal
  (`CinematicPlayer.Stop()` → `StopTitleMusic()`), sem nada religá-la; no caminho
  `--no-intro` ela nem começava. Além disso, a intro ignorava o `TITLE VOLUME`.
- **Objetivo:** a música de título tocar no **menu principal** (inclusive via `--no-intro`) **e no
  lobby** (local/online), continuar sendo cortada apenas na partida, e respeitar o `TITLE VOLUME`
  também na intro.
- **Ajuste v1.2:** no lobby original a trilha era cortada em `LobbyController.Open()` (a cena do
  lobby tem `"Audio": []`). A pedido do usuário, o lobby passou a manter/retomar a música de título.

### 2.5 RANDOM, Training e logotipo (v1.9)

- **Problema:** no Training, a seta direita de arena podia parecer travada; `YOUR COLOR` não exibia
  o nome da cor sorteada/fixa. No RANDOM, não havia escolha de quantidade de rounds nem da origem
  da música. No logotipo, o “+” ficava dentro de uma barra estendida da placa de **REBUILT**.
- **Objetivo:** corrigir o ciclo do Training; exibir os 16 nomes de cor; criar a página RANDOM com
  `ROUNDS`, `SOUND` e `START RANDOM`; e deixar o “+” flutuante sobre transparência, à direita de
  **REBUILT**, sem alterar o restante da arte nem a geometria.

### 2.6 Fora de escopo

- Novos modos de jogo, novos mapas ou mudanças de gameplay além da dificuldade dos bots.
- Mudanças no algoritmo dos bots além do parâmetro de dificuldade.
- Novas dependências NuGet.

---

## 3. Requisitos funcionais

### 3.1 Dificuldade dos bots

| ID | Requisito |
|---|---|
| FR-BOT-01 | O sistema oferece 3 níveis: `Easy`, `Medium`, `Hard` (enum `BotDifficulty`). |
| FR-BOT-02 | O nível é selecionável na UI de configuração da partida **e na tela inicial de SETTINGS** (ver §3.4). |
| FR-BOT-03 | O padrão é **Medium** quando nenhuma preferência foi salva. |
| FR-BOT-04 | O nível escolhido persiste nas `ClientSettings` entre sessões. |
| FR-BOT-05 | O valor flui `ClientSettings → MatchSetup → GameRules` e entra no hash de configuração (determinismo em rede/replay). |
| FR-BOT-06 | Os bots respeitam o nível (parâmetros de reação/precisão por dificuldade). |

### 3.2 Paleta de cores (8 → 16)

| ID | Requisito |
|---|---|
| FR-COR-01 | A paleta passa a ter 16 cores: índices 0–15. |
| FR-COR-02 | Índices **0–7 não mudam** de valor nem de ordem (compatibilidade). |
| FR-COR-03 | Novas cores, nesta ordem: lilás (8), roxo (9), azul escuro (10), branco (11), amarelo (12), marrom (13), bege (14), **ciano (15, última)**. |
| FR-COR-04 | O limite é centralizado em `GameRules.MaxColors = 16`; validações de cor usam `< MaxColors`. |
| FR-COR-05 | Slots/salas continuam limitados a **8**; cores são valores de 0–15 por slot. |
| FR-COR-06 | No lobby, ciclar a cor avança pela paleta completa e volta ao início; cores livres são encontradas sem duplicar (salvo `SharedColors`). |
| FR-COR-07 | A rede empacota a cor em **4 bits** por sala (0–15) — **tamanho de pacote inalterado**. |
| FR-COR-08 | Snapshots (`World`) aceitam e restauram cores 0–15, rejeitando valores fora da faixa. |

### 3.4 BOT DIFFICULTY no SETTINGS inicial (v1.1)

| ID | Requisito |
|---|---|
| FR-SET-01 | O painel principal de SETTINGS exibe a linha `BOT DIFFICULTY: EASY/MEDIUM/HARD` (id `bot-difficulty`), logo abaixo de `TITLE VOLUME`. |
| FR-SET-02 | ←/→ (e Enter) ciclam `Easy → Medium → Hard` via `MatchPreferences.ChangeBotDifficulty` e **persistem** em `Settings.BotDifficulty` (`settings.json`), valendo para partidas locais e `--demo`. |
| FR-SET-03 | Em lobby online como não-host, a linha aparece desabilitada com `HOST ONLY` (a dificuldade da partida é do host); a linha em `MATCH SETTINGS` do lobby é **mantida**. |

### 3.5 Música de título no menu e no lobby (v1.1; lobby na v1.2)

| ID | Requisito |
|---|---|
| FR-AUD-01 | Ao entrar no menu principal, a música de título (`TitleSong` da cena `TitleScreen`) toca em loop — inclusive no caminho `--no-intro`. |
| FR-AUD-02 | A trilha é cortada em **partida** (`ShowMatch`); no **lobby** ela continua/retoma (`Lobby.Open` chama `PlayTitleMusic()`); ao voltar ao menu principal, ela é religada. *(v1.2: lobby incluído)* |
| FR-AUD-03 | `PlayTitleMusic()` é idempotente: se a música já estiver tocando, não reinicia nem duplica a instância. |
| FR-AUD-04 | `TITLE VOLUME` é respeitado também na intro cinematic: `SceneAnimationPlayer.ResolvePose` multiplica o volume por `audio.TitleVolume`. |
| FR-AUD-05 | Sem hardware de áudio (ex.: `ALSOFT_DRIVERS=null`), o jogo inicia sem exceções — a música é apenas silenciada. |

### 3.7 RANDOM, Training e logotipo (v1.9; RANDOM ampliado na v1.10)

| ID | Requisito |
|---|---|
| FR-RND-01 | No menu principal, selecionar **RANDOM** abre a página de título **RANDOM** com três linhas: `ROUNDS`, `SOUND` e `START RANDOM`. |
| FR-RND-02 | `ROUNDS` cicla com ←/→ na ordem **RANDOM → 1 → 2 → 3 → RANDOM**; o padrão ao abrir o jogo é **RANDOM**. |
| FR-RND-03 | `ROUNDS: RANDOM` sorteia uniformemente 1, 2 ou 3 rounds a cada partida; valores fixos usam exatamente 1, 2 ou 3. |
| FR-RND-04 | `SOUND` alterna entre **DEFAULT** (padrão; música própria da arena sorteada) e **RANDOM** (música elegível de qualquer arena). |
| FR-RND-05 | `START RANDOM` inicia a partida com as escolhas atuais; enum/ciclo inválido é rejeitado pelas resoluções do Client/Core. |
| FR-RND-06 | *(v1.10)* Partidas aleatórias com mais de um round sorteiam **Timed** normalmente; cada round Timed dura `180 / MatchRounds` segundos (1 = 180s; 2 = 90s cada; 3 = 60s cada), e a partida só resolve no round final. Apenas **Crews** continua restrito a um round, por se resolver pelos próprios bouts. *(Substitui a regra v1.9, que excluía Timed/Crews em multi-round.)* |
| FR-RND-07 | Após uma partida RANDOM, **ANOTHER RANDOM** reutiliza `RandomRounds` e `RandomSound`; uma escolha `RANDOM` em rounds é sorteada novamente na nova partida. |
| FR-RND-08 | *(v1.10)* O pool de cenários do gerador RANDOM inclui as fases `Role == Arena` **e** `Role == Showdown`, sorteadas uniformemente. Quando a fase sorteada é Showdown, `GameRules.Showdown = true` (exceto em Crews, que ignora o flag por construção). A rotação normal (`ArenaRotation.Available`) e o Training não mudam. |
| FR-RND-09 | *(v1.10)* Partidas RANDOM com scoring **Points** sorteiam o score-alvo (`WinScore`) uniformemente de **1 a 30** — a mesma faixa numérica que o `ROUND TARGET` de `MATCH SETTINGS` cicla via `Wrap(..., 31)`; o valor `0/AUTO` nunca é sorteado. Stocks/Timed mantêm `WinScore = 0`. |
| FR-TRN-01 | No Training, a posição 0 do ciclo de arena representa **RANDOM** e as posições 1..N representam as arenas habilitadas; a seta direita avança ciclicamente sem ficar presa. |
| FR-TRN-02 | Se a arena atual estiver desabilitada/desconhecida, ela é tratada como posição RANDOM; a seta direita seleciona a primeira arena habilitada. |
| FR-TRN-03 | `YOUR COLOR` exibe o nome das 16 cores (ex.: `OLIVE`, `BLUE`, `CYAN`) e `RANDOM` quando a cor é sorteada. |
| FR-LOGO-01 | O logotipo principal é **Frog Smashers Rebuilt +**: o “+” fica solto sobre transparência, à direita de **REBUILT**, sem a extensão em barra da placa. |
| FR-LOGO-02 | A correção preserva a textura 258×176 e todos os pixels fora da antiga barra/pegada do “+”; somente a barra é restaurada para o fundo original. |
| FR-LOGO-03 | O `.xnb` e o manifesto de conteúdo são regenerados/verificados após a alteração do PNG de origem. |

### 3.8 Requisitos não funcionais

| ID | Requisito |
|---|---|
| NFR-01 | Build Release limpo: **0 erros e 0 avisos** (`dotnet build -c Release`). |
| NFR-02 | Todas as suítes de teste passam (Core/Network, Client, GGCS, Updater). |
| NFR-03 | O cliente inicia em janela e renderiza sem exceções em tempo de execução. |
| NFR-04 | Sem alocações pesadas no game loop (`Update`/`Draw`) — apenas constantes e lookups. |
| NFR-05 | Nenhuma dependência NuGet nova. |

---

## 4. Decisões técnicas

### 4.1 Paleta append-only
Novas cores são **acrescentadas ao final** da lista. Isso preserva os índices 0–7 e,
consequentemente, saves, replays, snapshots antigos em campos de corefaixa já coberta e hashes
determinísticos de partidas anteriores.

### 4.2 Limite centralizado: `GameRules.MaxColors`
Antes, o limite de cor estava acoplado ao número de salas (`> 7` / `% 8`). Foi criado
`GameRules.MaxColors` (hoje **16**) e todas as validações/ciclos de **cor** passaram a usá-lo,
enquanto limites de **sala/time** permaneceram em 8. Isso evita falsos positivos em auditorias
futuras (ex.: `Range(0, 8)`, `% 8` de times e `MaxPlayers` são limites de slot, não de cor).

### 4.3 Rede em 4 bits por sala (sem crescer pacote)
- `LobbyCpuCommand`: cor com shift `room * 4` e máscara `0xF`; times permanecem em 3 bits.
- `LobbyFrame` (`LobbyRosterCommand`): detalhe por sala = cor (bits 0–3) + time (bits 4–6) +
  `spawned` (bit 7). O tamanho dos pacotes **não muda**.
- 4 bits representam exatamente 0–15; por isso o ciano (15 = `0xF`) coube no formato atual
  sem nenhuma alteração de layout.

### 4.4 Dificuldade como parte da configuração imutável
`BotDifficulty` foi adicionado como propriedade de `GameRules`, validado no construtor
(`Enum.IsDefined`) e incluído em `WriteConfiguration` (hash de configuração). Assim, todos os
peers concordam sobre a dificuldade — condição para determinismo em rede e replay/rollback.

### 4.5 BOT DIFFICULTY no SETTINGS: mesma preferência, dois pontos de entrada
A linha nova em `PersonalRows()` (`MenuController.Settings.cs`) **não** cria uma configuração
paralela: ela lê/escreve a mesma `Setup.Preferences.BotDifficulty` usada em `MATCH SETTINGS`
(`MenuController.Match.cs`) e persiste em `Settings.BotDifficulty` ao alterar (com sincronização
extra em `FrogGame.WriteSettings`). Como a dificuldade efetiva da partida online vem do host
(`GameRules` no hash), a linha fica `HOST ONLY` para convidados online — padrão idêntico ao de
`ReturnToLobby`.

### 4.6 RANDOM: opções de sessão resolvidas no início da partida (v1.9; ampliado na v1.10)
As escolhas de menu ficam no Client (`RandomOptions`/`RandomRoundsChoice`/`RandomSoundChoice`), seguindo o padrão das linhas ajustáveis do Training. `ROUNDS` usa o ciclo explícito `Random → One → Two → Three`; `SOUND` alterna `Default ↔ Random`. As propriedades `FrogGame.RandomRounds` e `FrogGame.RandomSound` guardam a seleção da sessão, de modo que `START RANDOM` e `ANOTHER RANDOM` chamam o mesmo `StartRandom(device)` sem exigir nova confirmação dos valores.

Na geração (`RandomMatchGenerator.Generate`), `matchRounds` entra em `GameRules.MatchRounds` e é validado (`>= 1`). Na v1.9, como `MatchState.AdvanceRound` avançava Points/Stocks por `MatchRounds` mas encerrava o Timed após um round, partidas com mais de um round excluíam Timed/Crews. Na **v1.10**, `AdvanceRound` foi generalizado: o ramo especial do Timed caiu, e todos os scorings avançam `RoundNumber` até `MatchRounds`, resolvendo por `TotalScore` apenas no round final (empate desempata no round Showdown extra já existente). Com isso, `PickScoring` sorteia Timed em qualquer contagem de rounds e só **Crews** (que se resolve por bouts próprios) segue restrito a um round. O orçamento de 180s do Timed é dividido pelos rounds no gerador (`RoundTimeSeconds = 180 / matchRounds`); a expiração/overtime dentro de cada round continua sendo `ExpireTimedRound`. Dois sorteios adicionais entraram na v1.10: o pool de cenários do gerador passou a incluir `Role == Showdown` (fora de `ArenaRotation.Available`, para não alterar Training nem a rotação normal), ligando `GameRules.Showdown` quando a fase sorteada é Showdown (exceto em Crews, onde `MatchState` ignora o flag); e partidas Points sorteiam `WinScore` de 1–30, a mesma faixa numérica que o `ROUND TARGET` de `MATCH SETTINGS` cicla (`Wrap(WinScore + amount, 31)`), sem jamais sortear `0/AUTO`.

A música é separada em `RandomMusicMode`: `Default` sorteia somente entre trilhas elegíveis da arena escolhida; `Random` sorteia entre as trilhas elegíveis de todas as arenas. A elegibilidade reutiliza a regra da camada de áudio (ativa, `PlayOnAwake`, loop/música, sem intros nem `FlyLoop`, sem Showdown), com deduplicação e ordenação dos caminhos. Sem override, a camada de áudio continua tocando as fontes `PlayOnAwake` da própria arena.

### 4.7 Training: posição RANDOM explícita no ciclo de arena (v1.9)
`TrainingOptions.ChangeArena` passou a tratar as posições como `0 = RANDOM` e `1..N = arenas habilitadas`. Uma arena desabilitada ou desconhecida não está em `ArenaRotation.Available(maps)`, portanto seu índice resulta na posição RANDOM; avançar vai para a primeira arena habilitada e nunca parece travado. Os nomes exibíveis foram centralizados em `PlayerPalette.ColorNames`, na mesma ordem de `Colors`; `PlayerPalette.Name` devolve `RANDOM` para o sentinela/valor inválido.

### 4.8 Logotipo: remover a barra, preservar o “+” (v1.9)
A rodada anterior havia estendido a placa cinza de **REBUILT** e desenhado o “+” sobre ela. A correção comparou o PNG atual com o backup pré-“+” (`logo_rebuilt.orig.png`): os 629 pixels externos eram somente a extensão `454545`/`1E1E1E`, enquanto os 104 pixels da pegada do “+” estavam sobre transparência no original. O script `.build/checks/fix_logo_plus.py` restaurou a placa original fora da pegada e manteve anel/contorno e preenchimentos rosa do “+”, preservando 258×176. Com isso, o centro do sinal tem 7 px transparentes após a borda original da placa (x=198 → anel em x=206), ficando “solto” e próximo de **REBUILT**. A versão com barra foi preservada em `.build/checks/logo_rebuilt.plus-bar.png`.

### 4.9 Música de título: religar no menu, não na cinematic (e manter no lobby — v1.2)
A causa-raiz era de **ciclo de vida**: a intro iniciava a música (~20,8s) e `CinematicPlayer.Stop()`
a suspendia ao entregar o controle ao menu, sem ninguém religá-la (e `--no-intro` nunca a iniciava).
A correção mínima é chamar `Audio.PlayTitleMusic()` em `FrogGame.MainMenu()` logo após
`Menus.ShowMain()` — ponto único pelo qual passam o fim da intro, o skip, o cancelamento de conexão
e o retorno ao menu. O corte na partida foi mantido; o guard `titleMusic != null`
em `PlayTitleMusic()` torna a chamada idempotente. Na intro, `ResolvePose` passou a multiplicar por
`audio.TitleVolume`, alinhando o slider `TITLE VOLUME` ao comportamento já existente no menu
(`Audio.PlayTitleMusic` usa `source.Volume * Volume * TitleVolume`).
**v1.2:** `LobbyController.Open()` trocou `StopTitleMusic()` por `PlayTitleMusic()` — como o
`Audio.Reset()` do `Open()` não toca na `titleMusic` e `PlayTitleMusic()` é idempotente, a trilha
continua do menu para o lobby sem reiniciar, e é religada ao voltar do lobby após uma partida.
A cena do lobby (`Audio: []`) não adiciona fonte duplicada.

---

## 5. Paleta final (16 cores)

Definida em `src\Client\Presentation\PlayerPalette.cs` (`PlayerPalette.Colors`):

| # | Cor | RGB | Observação |
|---|---|---|---|
| 0 | Oliva original | (170, 176, 88) | Mantida |
| 1 | Roxo acinzentado original | (133, 104, 132) | Mantida |
| 2 | Rosa original | (242, 158, 158) | Mantida |
| 3 | Vermelho original | (206, 9, 19) | Mantida |
| 4 | Cinza original | (89, 89, 89) | Mantida |
| 5 | Cinza claro original | (183, 187, 177) | Mantida |
| 6 | Laranja original | (255, 181, 77) | Mantida |
| 7 | Azul original | (64, 178, 216) | Mantida |
| 8 | Lilás | (153, 50, 150) | Nova |
| 9 | Roxo | (128, 64, 128) | Nova |
| 10 | Azul escuro | (42, 42, 165) | Nova |
| 11 | Branco | (255, 255, 255) | Nova |
| 12 | Amarelo | (255, 215, 0) | Nova |
| 13 | Marrom | (165, 42, 42) | Nova |
| 14 | Bege | (210, 180, 140) | Nova |
| 15 | **Ciano** | (0, 255, 255) | **Nova — última cor** |

Os nomes exibíveis correspondentes ficam em `PlayerPalette.ColorNames`, na mesma ordem:
`OLIVE`, `GRAYISH PURPLE`, `PINK`, `RED`, `GRAY`, `LIGHT GRAY`, `ORANGE`, `BLUE`, `LILAC`,
`PURPLE`, `DARK BLUE`, `WHITE`, `YELLOW`, `BROWN`, `BEIGE`, `CYAN`. No Training, o sentinela
aleatório é exibido como `RANDOM`.

Modo de uso: no lobby, ao ciclar a cor do sapo para frente, após o **bege (14)** vem o
**ciano (15)**; ao avançar novamente, volta ao início (oliva, 0).

---

## 6. Arquitetura e fluxo

### 6.1 Dificuldade dos bots

```
UI (configuração da partida)
  → ClientSettings (persistência local)
  → MatchSetup
  → GameRules.BotDifficulty (Core, imutável, entra no hash)
  → LobbyBots / simulação (comportamento por nível)
```

### 6.2 BOT DIFFICULTY no SETTINGS e música de título (v1.1; lobby na v1.2)

```
SETTINGS (tela inicial)
  PersonalRows(): "bot-difficulty" ──► Preferences.ChangeBotDifficulty (±1, módulo 3)
                                      └─► Settings.BotDifficulty (settings.json)
  Desabilitada com "HOST ONLY" se Online.Lobby != null && !IsHost

Menu principal e lobby
  FrogGame.MainMenu() ──► Menus.ShowMain() ──► Audio.PlayTitleMusic()
  LobbyController.Open() ────────────────────► Audio.PlayTitleMusic() (idempotente; religa pós-partida)
                                                 └─► TitleSong (loop, Volume × TitleVolume)
  Corte mantido: ShowMatch() (partida) ──────► Audio.StopTitleMusic()
Intro cinematic
  SceneAnimationPlayer.ResolvePose(): volume × audio.Volume × audio.TitleVolume
```

### 6.3 Cores

```
PlayerPalette.Colors[16]                  (Client — renderização)
        ▲
GameRules.MaxColors = 16                  (Core — limite único)
        ▲
Validações: GameRules, World.SetLobbySlot, World.Snapshot (restore)
        ▲
Rede (4 bits/sala): LobbyFrame, LobbyCpuCommand
        ▲
Lobby: LobbyRoster (ValidPlayer, Edit, SetPlayers), LobbySimulation
       (busca de cor livre, ColorStep), LobbyPresentation, LobbyController
```

O shader de sprite (`SelectiveColorReplace`) substitui apenas os pixels do corpo do sapo;
o contorno permanece, então branco e marrom continuam legíveis.

### 6.4 RANDOM, Training e logotipo (v1.9; RANDOM ampliado na v1.10; MODIFIERS na v1.11)

```text
Menu principal ── RANDOM ──► Página RANDOM
                              ├─ ROUNDS: RANDOM → 1 → 2 → 3
                              ├─ SOUND: DEFAULT ↔ RANDOM
                              ├─ MODIFIERS: DEFAULT ↔ RANDOM (v1.11)
                              └─ START RANDOM
                                   │
FrogGame.StartRandom(device) ──────┤ ResolveRounds(RandomRounds)
                                   ├─► RandomMatchGenerator.Generate(..., matchRounds, RandomMusicMode, RandomModifiersMode)
                                   └─► GameRules.MatchRounds + MusicPath/áudio da arena
                                        (v1.10: Timed = 180/rounds por round; pool Arena+Showdown;
                                         Points sorteia WinScore 1–30)

Após a partida: ANOTHER RANDOM ──► reutiliza RandomRounds/RandomSound/RandomModifiers da sessão

Training
  TrainingOptions.ChangeArena: posição 0 = RANDOM; 1..N = arenas habilitadas
  PlayerPalette.Name(ColorIndex): nome da cor ou RANDOM

Logotipo
  MenuRenderer (tela Main) ──► Textures/Sprites/logo_rebuilt (258×176)
                               └─ “+” solto sobre transparência à direita de REBUILT
```

---

## 7. Arquivos alterados

### 7.1 Dificuldade dos bots
- `src\Core\GameRules.cs` — enum `BotDifficulty`, propriedade imutável, validação e escrita no hash.
- `src\Client\...` (settings/setup) — persistência em `ClientSettings` e passagem via `MatchSetup`.
- `src\Network\LobbyBots.cs` — consumo do nível pela simulação dos bots.

### 7.2 Paleta de cores (8 → 15 → 16)
- `src\Client\Presentation\PlayerPalette.cs` — novas cores ao final da lista (append-only).
- `src\Core\GameRules.cs` — `MaxColors = 16`; validação `color is < 0 or >= MaxColors`
  (o array `Colors` continua com 8 **slots**).
- `src\Core\World.Match.cs` — `SetLobbySlot` valida contra `MaxColors`.
- `src\Core\World.Snapshot.cs` — restore rejeita `ColorIndex >= MaxColors`.
- `src\Network\LobbyCpuCommand.cs` — cor em 4 bits (`room * 4`, `& 0xF`).
- `src\Network\LobbyFrame.cs` — detalhe por sala: cor 0–3, time 4–6, spawned bit 7; `IsValid` ajustado.
- `src\Network\LobbyRoster.cs` — `ValidPlayer`, `SetPlayers`, `Edit`/`ChangeCpu` usam `MaxColors`.
- `src\Network\LobbySimulation.cs` — busca de cor livre e `ColorStep` módulo `MaxColors`
  (times continuam módulo `MaxPlayers`).
- `src\Client\Game\LobbyPresentation.cs` — cor livre apresentada usa `MaxColors`.
- `src\Client\Game\LobbyController.cs` — aviso de cores esgotadas usa `MaxColors`.
- `src\Tests\SnapshotCoverageTests.cs` — cores geradas com `% GameRules.MaxColors`
  (cobre 0–15 automaticamente).
- `src\Tests\CpuSimulationTests.cs` — comando inválido obsoleto removido; `configure` com `6u << 28`.

> Nota de auditoria: usos remanescentes de `8`/`% 8`/`MaxPlayers` referem-se a **salas e times**
> (correto) — não a cores. Não há `% 15` hardcoded; tudo passa por `MaxColors`.

### 7.3 BOT DIFFICULTY no SETTINGS inicial e música do título (v1.1; lobby na v1.2)
- `src\\Client\\FrogGame.cs` — `MainMenu()` chama `Audio.PlayTitleMusic()` após `Menus.ShowMain()`
  (linha 415); cortes em `ShowMatch()` mantidos.
- `src\\Client\\Animation\\SceneAnimationPlayer.cs` — `ResolvePose()` multiplica o volume por
  `audio.TitleVolume` (linha 224).
- `src\\Client\\Screens\\MenuController.Settings.cs` — nova linha `bot-difficulty` em
  `PersonalRows()` (linhas 39–52): ciclo via `ChangeBotDifficulty`, persiste em
  `Settings.BotDifficulty`, `HOST ONLY` para não-host online.
- `src\\Client\\Game\\LobbyController.cs` — **v1.2:** `Open()` chama `PlayTitleMusic()` em vez de
  `StopTitleMusic()` (linha 53), mantendo a trilha no lobby local/online.

### 7.4 RANDOM, Training e logotipo (v1.9; RANDOM ampliado na v1.10; MODIFIERS na v1.11)
- `src\\Client\\Game\\RandomOptions.cs` — `RandomRoundsChoice`, `RandomSoundChoice`,
  `RandomModifiersChoice` (v1.11), ciclo `RANDOM → 1 → 2 → 3`, alternância de som e de
  modificadores, labels/amostras e resolução para rounds/`RandomMusicMode`/`RandomModifiersMode`.
- `src\\Client\\Screens\\MenuController.Pages.cs` — página RANDOM com `ROUNDS`, `SOUND`,
  `MODIFIERS` (v1.11, abaixo de `SOUND`) e `START RANDOM`; tela de fim mantém `ANOTHER RANDOM`
  reutilizando a sessão.
- `src\\Client\\FrogGame.cs` — propriedades `RandomRounds`/`RandomSound`/`RandomModifiers`
  (v1.11; padrão `Random`, preservando o sorteio anterior) e `StartRandom(device)`
  resolvendo rounds/música/modificadores na sessão.
- `src\\Client\\Screens\\MenuController.cs` / `MenuRenderer.cs` — abertura/ação da página RANDOM,
  título `RANDOM` e desenho do logotipo na tela principal.
- `src\\Core\\RandomMatch.cs` — `RandomMusicMode`, `RandomModifiersMode` (v1.11), parâmetros
  `matchRounds`/`musicMode`/`modifiersMode`, validação, seleção de música por arena/global;
  **v1.10:** pool de cenários Arena+Showdown com `GameRules.Showdown` ligado fora de Crews,
  `WinScore` sorteado de 1–30 em Points e `RoundTimeSeconds = 180 / matchRounds` em Timed
  (multi-round só exclui Crews); **v1.11:** `DEFAULT` usa o conjunto padrão
  (`modifiers: null` → `GameModifiers.Default`) e `RANDOM` mantém o `PickModifiers` existente
  (o padrão do parâmetro é `Random`, então chamadas antigas não mudam).
- `src\\Core\\MatchState.cs` — **v1.10:** `AdvanceRound` generalizado (sem ramo especial de
  Timed): todos os scorings avançam por `MatchRounds` e resolvem por `TotalScore` no round
  final, com o round Showdown extra em empate.
- `src\\Client\\Game\\TrainingOptions.cs` — ciclo de arena com posição 0 = RANDOM e tratamento de
  mapa desabilitado/desconhecido.
- `src\\Client\\Presentation\\PlayerPalette.cs` — `ColorNames` para as 16 cores e `Name()` com fallback `RANDOM`.
- `src\\Content\\Textures\\Sprites\\logo_rebuilt.png` + `src\\ContentBuild\\Textures\\Sprites\\logo_rebuilt.xnb`
  — “+” solto sem barra; ativo recompilado e manifesto regenerado (**717 assets**; hash do `.xnb`:
  `cbbd72278b34344f683b761bac6eb70f2f73fcae5aaaf8ab2066c6965465aab1`).
- Testes: `src\\Client.Tests\\RandomOptionsTests.cs` (ciclo de rounds, alternância/labels/
  resolução de som e, desde a v1.11, também de modificadores),
  `src\\Client.Tests\\TrainingOptionsTests.cs` e
  `MatchTests.RandomMusicModes()`/`RandomMatchRoundsChoice()` em `src\\Tests\\MatchTests.cs`
  (v1.11: checks de modificadores `DEFAULT` sempre iguais a `GameModifiers.Default`,
  `RANDOM` variando entre partidas e rejeição de modo inválido);
  registros em `src\\Client.Tests\\Program.cs` e `src\\Tests\\Program.cs`.

---

## 8. Critérios de aceitação e validação

| Critério | Método | Resultado |
|---|---|---|
| Build limpo | `dotnet build -c Release` | ✅ 0 avisos, 0 erros |
| Testes Core/Network | `FrogSmashers.Tests` | ✅ PASS — **115.773 checks** (v1.10) |
| Testes Client | `FrogSmashers.Client.Tests` | ✅ PASS — **3.175 checks** |
| Testes GGCS | `GGCS.Tests` | ✅ PASS — 132.450 checks |
| Testes Updater | `FrogSmashers.Updater.Tests` | ✅ PASS — 77 checks |
| Round-trip de cores 8–15 | `SnapshotCoverageTests` (`% MaxColors`), codec de lobby/CPU | ✅ Coberto pelas suítes |
| Execução real | `Client.Automation` em janela (120 frames) | ✅ Sem exceções (`"Error": null`), captura em `.build/checks/client-checks/` |
| SETTINGS inicial (v1.1) | `Client.Automation --no-intro --input-script` (Down×3, Enter, Down×2, Right) | ✅ `Page:"Settings"`, `BOT DIFFICULTY: HARD`, `BotDifficulty: 2`, captura em `.build/checks/settings-capture.png` |
| Música de título (v1.1) | Execução real `--no-intro` com `ALSOFT_DRIVERS=null` | ✅ Áudio inicializado (`basic stereo, 48000 Hz`) sem exceções; confirmação audível requer máquina com caixas de som |
| Lobby com música (v1.2) | `Client.Automation --no-intro --input-script` (Enter → lobby) | ✅ `Page:"Seats"`, `LobbyTick: 150`, `"Error": null`, captura em `.build/checks/lobby-capture.png` |
| RANDOM/Training/logo (v1.9) | `build_content.py` (incremental + `--manifest-only` + `--verify`), builds, suítes Core/Client e smoke-runs de 8s/15s | ✅ **717 assets** verificados; Core **115.576**, Client **3.175**, GGCS **132.450**, Updater **77**; jogo iniciou e foi encerrado sem falha no smoke-run |
| RANDOM ampliado (v1.10) | `dotnet build -c Release`, suítes Core/Client/GGCS/Updater e smoke-run real | ✅ 0 avisos/erros; Core **115.773**, Client **3.175**, GGCS **132.450**, Updater **77**; Timed aparece em multi-round (180/rounds por round), Showdown é sorteável com `Showdown=true` fora de Crews e Points sorteiam `WinScore` 1–30 |

### Casos de teste relevantes
- `GameRules` rejeita cor `>= MaxColors` e aceita 15 (ciano).
- Snapshot/`Restore` rejeita `ColorIndex` fora de 0–15.
- `LobbyFrame`/`LobbyCpuCommand` fazem round-trip de todas as cores (incl. 15/`0xF`).
- Ciclo de cor no lobby visita as 16 cores e retorna ao início.
- Dificuldade inválida (enum indefinido) é rejeitada no construtor de `GameRules`.
- (v1.1) SETTINGS inicial: navegar até `BOT DIFFICULTY` e ciclar com Right altera o valor e o persiste.
- (v1.1) Música de título: entrar no menu principal (inclusive `--no-intro`) inicia a trilha; entrar em partida a corta.
- (v1.2) Lobby: abrir o lobby mantém/retoma a trilha de título (local e online); partida continua cortando.
- (v1.9) RANDOM: abrir a página exibe `ROUNDS: RANDOM` e `SOUND: DEFAULT`; ←/→ ciclam nos dois sentidos; rounds fixos resolvem 1/2/3 e `RANDOM` sorteia 1–3.
- (v1.9) RANDOM: `DEFAULT` usa somente música da arena sorteada; `RANDOM` pode usar música de qualquer arena; modo de música inválido é rejeitado.
- (v1.9, revisado na v1.10) RANDOM multi-round: na v1.9 nenhum resultado multi-round usava Timed/Crews; na v1.10 apenas Crews é excluído em multi-round, Timed passa a durar `180/rounds` por round e a partida resolve no round final.
- (v1.10) RANDOM: Timed é sorteado com 2 e 3 rounds, com `RoundTimeSeconds = 90/60`; a progressão real de um Timed de 2 rounds avança ao round 2 e só termina após o round final.
- (v1.10) RANDOM: a fase Showdown pode ser sorteada (`GameRules.Showdown = true` fora de Crews) e a partida inicia em modo Showdown; a rotação normal de arenas não inclui Showdown.
- (v1.10) RANDOM: resultados Points sorteiam `WinScore` em 1–30; Stocks/Timed mantêm `WinScore = 0`.
- (v1.9) Training: ciclar arena para a direita a partir de RANDOM/desabilitada seleciona a primeira arena habilitada e percorre todas sem travar.
- (v1.9) Training: todas as 16 cores têm nome único em `ColorNames`; valor aleatório é exibido como `RANDOM`.
- (v1.9) Logo: fora da pegada do “+”, o PNG é idêntico ao backup pré-“+”; geometria 258×176 e round-trip do PNG validados.

---

## 9. Riscos e limitações

- **Rede mista (builds antigos × novos):** pares com a paleta antiga podem truncar o 4º bit da cor
  (valores 8–15 virariam 0–7). Recomenda-se que todos os peers usem builds compatíveis.
- **Aviso de "cores esgotadas" no lobby:** com 8 salas e 16 cores, a condição de esgotamento é
  praticamente inalcançável em partidas normais — comportamento aceitável, mantido por correção.
- **Tela de intro:** a animação inicial usa cores fixas (vermelho/oliva/cinza); as novas cores
  aparecem no seletor do lobby/partida.
- **Disco (C:):** espaço livre baixo (~0,84 GB observados) — evitar `restore`/reinstalações grandes.
- **Áudio inaudível em CI/sessão sem hardware (v1.1):** com `ALSOFT_DRIVERS=null` a música é silenciada
  sem exceções; a confirmação audível da trilha no menu exige teste em máquina com saída de áudio.
- **Offscreen no Windows (v1.1):** `--offscreen` do harness falha ao criar contexto OpenGL no Windows
  (`NoSuitableGraphicsDeviceException`); a validação visual foi feita em janela real.
- **Bug de música do menu principal — INVESTIGAÇÃO ENCERRADA, CORREÇÃO NÃO APLICADA (v1.3):** apesar
  de v1.1/v1.2, o sintoma na tela principal foi reportado pelo usuário novamente e a causa **não foi
  provada** nesta rodada. Nada foi editado em `.cs` antes de encerrar; **não considere o item
  "corrigido"** até uma reprodução instrumentada apontar o caminho real (detalhes em §11).
- **Bug de spawn — ENCERRADO (já corrigido):** dado como resolvido pelo usuário; não reabrir sem
  novo relato reproduzível. `LobbyController.JoinOrSpawn` não foi alterado nesta rodada.
- **Shader do MGCB neste ambiente (v1.9):** a recompilação incremental do conteúdo falhou somente em
  `Sprite.fx`/`Distortion.fx` por ausência de `libmojoshader_64.dll`; o logo foi recompilado e o
  manifesto foi regenerado/verificado. Os `.xnb` de shader existentes não foram alterados.
- **Escolhas RANDOM não persistidas em disco:** `RandomRounds`/`RandomSound` vivem na sessão do
  cliente; ao reiniciar o jogo voltam para `RANDOM`/`DEFAULT`. Não há impacto no `GameRules` salvo
  depois que a partida é gerada.

---

## 10. Resumo: o que foi feito

1. **Bots com dificuldade (3 níveis):** criada a configuração persistente e determinística,
   do menu até o `GameRules`, com padrão Medium.
2. **Paleta 8 → 15 cores:** adicionadas lilás, roxo, azul escuro, branco, amarelo, marrom e bege,
   com limite centralizado `MaxColors` e rede migrada para 4 bits/sala (pacote do mesmo tamanho).
3. **Paleta 15 → 16 cores:** adicionado o **ciano `(0,255,255)`** como última cor (índice 15),
   bastando acrescentar a entrada e elevar `MaxColors` para 16 — nenhum outro limite precisou mudar.
4. **Validação completa em cada etapa:** build limpo, 4 suítes de teste verdes e cliente executado
   em janela com captura, sem exceções.
5. **BOT DIFFICULTY no SETTINGS inicial (v1.1):** nova linha `bot-difficulty` em `PersonalRows()`,
   ligada à mesma preferência persistida, com `HOST ONLY` para convidados online; validada por
   automação (`Client.Automation`) com captura do painel mostrando `BOT DIFFICULTY: HARD`.
6. **Música de título no menu principal (v1.1):** `FrogGame.MainMenu()` agora chama
   `Audio.PlayTitleMusic()` (idempotente, respeita `TITLE VOLUME`), e a intro passou a respeitar o
   `TITLE VOLUME` em `SceneAnimationPlayer.ResolvePose`; corte na partida mantido.
7. **Música de título no lobby (v1.2):** `LobbyController.Open()` passou a chamar
   `PlayTitleMusic()` em vez de cortar — a trilha continua do menu para o lobby local/online e é
   religada ao voltar do lobby após uma partida.
8. **Encerramento v1.3 (sem código):** bug de spawn dado como já corrigido (não reaberto) e
   investigação do bug de música do menu principal encerrada sem causa provada e **sem correção
   aplicada** — ver §11 antes de reabrir.
9. **Reversão de música v1.4 (a pedido do usuário):** apagadas as 7 faixas geradas por IA e o
   gerador `scripts/gen_music.py`; revertidas as chamadas de v1.1/v1.2 no menu/lobby/intro;
   slots desativados nos JSONs de mapas/`TitleScreen` e manifesto `content.json` regenerado
   (`build_content.py --manifest-only` + `--verify`). Spawn não foi tocado.
10. **RANDOM configurável (v1.9):** página com `ROUNDS: RANDOM` por padrão (cicla para 1, 2, 3),
    `SOUND: DEFAULT` por padrão (alternando para música aleatória entre arenas), `START RANDOM` e
    reutilização em `ANOTHER RANDOM`; modo multi-round respeita `MatchRounds` sem Timed/Crews.
11. **Training corrigido (v1.9):** posição 0 do ciclo de arena é RANDOM, mapas desabilitados não
    travam a seta direita e `YOUR COLOR` exibe os nomes das 16 cores.
12. **Logotipo final (v1.9):** barra da placa removida, “+” solto à direita de **REBUILT**, PNG
    recompilado para `.xnb`, manifesto verificado e jogo testado por 15s a pedido do usuário.

---

## 11. Registro de encerramento — bugs de spawn e de música do menu principal (v1.3)

> Atualização administrativa de 15/12/2026. **Nenhum arquivo `.cs` foi editado nesta etapa** e
> nenhum build/teste foi reexecutado: esta seção registra apenas o estado da investigação.

### 11.1 Bug de spawn — ENCERRADO (já corrigido)

- Dado como já corrigido pelo usuário. Não reabrir sem um relato reproduzível novo.
- Nesta rodada `LobbyController.JoinOrSpawn` **não foi tocado** (leitura apenas).

### 11.2 Bug de música da tela principal — INVESTIGAÇÃO ENCERRADA SEM CORREÇÃO

- **Sintoma reportado:** a música da tela principal voltou a ser relatada como incorreta após
  v1.1/v1.2 (não há reprodução audível anexada a este registro).
- **Cadeia estática confirmada por leitura integral do código atual (sem edição):**
  `FrogGame.MainMenu()` → `Match.StartMenuBackground()` (`mapOrder:[1]` = mapa `2DownSmash`) →
  `MatchController.ResetPresentation()`: `audio.Reset()` e **depois**
  `audio.TitleBackground = IsMenuBackground`, seguido de `SetMusicOverride(...)` →
  `Menus.ShowMain()` → `Audio.PlayTitleMusic()`. O filtro `!(TitleBackground && s.Music)` em
  `Audio.Ambient()` deveria barrar a música da fase no fundo do menu.
- **Conteúdo do build confirmado:** mapa `[1]` = `2DownSmash` com `DownSmash Drive.ogg`
  (`Music=True, PlayOnAwake=True`); cena `TitleScreen` com `Frog Smashers_Title Song 1.ogg`
  (`Active=True, PlayOnAwake=False` — exatamente a faixa escolhida por `PlayTitleMusic`); cena
  `Lobby` sem áudio. Builds/cópias em `.build` mais novas que os fontes — sem evidência de build
  desatualizado **nesse** EXE (qual EXE o usuário executou não foi confirmado).
- **Descartado por leitura:** `SceneAnimationPlayer.PlayInitialSounds()` só é alcançado via
  `CinematicPlayer` (intro/outro/join) — o fundo do menu não passa por ele.
- **Não provado (por isso nada foi editado):** a causa concreta do sintoma — candidatos não
  fechados incluem (a) um `Reset()`/`Close()` tardio entre `StartMenuBackground()` e o primeiro
  `Ambient()` zerando `TitleBackground`; (b) `MusicOverridePath` residual (não limpo por `Close()`)
  vazando do modo Random para o menu; (c) execução de um EXE diferente do build em `.build`.
- **Conclusão:** investigação encerrada a pedido do usuário. **Não declarar "corrigido"** — para
  reabrir, primeiro instrumentar com log em arquivo em `PlayTitleMusic`/`Ambient`/`Reset`/
  `SetMusicOverride`, reproduzir com `--no-intro` e só então aplicar a correção mínima em
  `Audio.cs`/`MatchController.cs`, com build Release, testes e execução real (`.clinerules` §3).

---

## 12. Reversão de música gerada por IA (v1.4)

A pedido do usuário (“apague todas as músicas que você fez pro jogo, e mantenha tudo do
original”), a rodada de música sintetizada foi removida sem tocar no restante do jogo:

- **Apagados (7 faixas geradas):** `BusStop Groove.ogg`, `DownSmash Drive.ogg`, `Moon Orbit.ogg`,
  `Frogstination Rush.ogg`, `Skyline Bounce.ogg`, `Showdown Standoff.ogg` (mapas
  `01`–`05`/`07`) e `Frog Smashers_Title Song 1.ogg` (título) — em `src/Content/Audio/Music`,
  `src/ContentBuild/Audio/Sound/...` e nas cópias de saída em `.build`.
- **Apagados também:** `scripts/gen_music.py`, `scripts/__pycache__/gen_music*.pyc` e a pasta
  `scripts/stage_music_wav` (WAVs intermediários). Nenhum script do projeto referenciava o gerador.
- **Código revertido (só as chamadas v1.1/v1.2):** `FrogGame.MainMenu()` não chama mais
  `Audio.PlayTitleMusic()`; `LobbyController.Open()` voltou a `StopTitleMusic()`;
  `SceneAnimationPlayer.ResolvePose()` voltou a multiplicar apenas por `audio.Volume`
  (sem `TitleVolume`). `Audio.PlayTitleMusic()`/`StopTitleMusic()`, `CinematicPlayer.StartMusic()`,
  ambiences, SFX, `TitleBackground`/`SetMusicOverride` e todo o gameplay/spawn ficaram intactos.
- **JSONs:** os 7 slots (`Music:true` nos mapas 01–05/07 e o de título em `TitleScreen`) ficaram
  `"Active": false`; removida a entrada morta `TitleSong` de `src/Content/Game/Sounds.json`;
  manifesto regenerado com `python src/tools/build_content.py --manifest-only` + `--verify`
  (711 assets). Os `Path` permanecem como referência histórica inativa (como no original, em
  que vários slots já eram `Active:false`).
- **Mantido original:** `High Action SuperEdit.ogg` em `Audio/Sound/Music`, todas as ambiences/SFX
  e o comportamento de áudio pré-existente. **Sem Git/backup neste checkout, um OGG original
  eventualmente sobrescrito pela rodada geradora não pôde ser restaurado** — por isso os slots
  foram apenas desativados, e não se declara música original restaurada onde ela foi sobrescrita.

### 12.1 Restauração da música de título original (v1.5)

Diferente das 6 faixas de mapa, `Frog Smashers_Title Song 1.ogg` é a **música de título original do
jogo** (cena `TitleScreen`). Na v1.4 ela foi tratada como gerada por IA e removida junto das outras;
o usuário recuperou o arquivo original e o recolocou em `src/ContentBuild/Audio/Sound/intro/`
(1.143.408 bytes, cabeçalho `OggS` válido). Restaurado:

- `TitleScreen.json`: slot do título de volta a `"Active": true` (`PlayOnAwake:false`, `Loop:true`).
- `Sounds.json`: entrada `TitleSong` restaurada (obrigatória para o `verify_manifest`).
- Manifesto regenerado com `--manifest-only` + `--verify`: **712 assets**.
- Validação: `dotnet build -c Release` limpo (0 avisos/0 erros); `AudioContentTests --audio` PASS
  (3.116 checks, incluindo a decodificação do clip restaurado); abertura real com intro (sem
  `--no-intro`) viva após o `StartMusic` (20,8s), sem exceções no stderr.

O comportamento permanece o **original**: a trilha toca durante a intro cinematográfica e é cortada
ao entrar no menu (`CinematicPlayer.Stop()` → `StopTitleMusic()`); as chamadas v1.1/v1.2 (menu/lobby)
**não** foram reinstaladas. As 6 faixas de mapa geradas por IA continuam removidas e seus slots
`Active:false` (nada foi restaurado nelas — só o arquivo de título recolocado pelo usuário voltou).

### 12.2 Trilha de título religada no menu e no lobby (v1.6)

A pedido do usuário (“quando se aperta start e sai da tela de titulo para a inicial com os modos, o
jogo para a musica da tela inicial e nao toca, quero que continue no menu e lobby do local”), as
chamadas revertidas na v1.4 foram reinstaladas **apenas** para o arquivo de título original restaurado
na v1.5 — sem tocar nas 6 faixas de mapa removidas:

- `FrogGame.MainMenu()`: `Audio.PlayTitleMusic()` logo após `Menus.ShowMain()` — ponto único pelo qual
  passam a saída da tela de título pelo Start (`MenuController` → `game.MainMenu()`), o fim/skip da
  intro, o caminho `--no-intro` e o retorno ao menu. `Cinematics.Stop()` continua cortando a instância
  da intro, e a chamada seguinte a recria já no menu; `PlayTitleMusic()` é idempotente
  (`titleMusic != null` → não reinicia nem duplica) e respeita `TITLE VOLUME`.
- `LobbyController.Open()`: trocado `StopTitleMusic()` por `PlayTitleMusic()`. O `Audio.Reset()` do
  `Open()` **não toca** na `titleMusic`, então a mesma instância continua do menu para o lobby —
  inclusive religando ao voltar do lobby após uma partida.
- **Mantido:** o corte ao entrar na partida (`ShowMatch()` → `StopTitleMusic()`), a intro via
  `CinematicPlayer.StartMusic()`, ambiences/SFX/`TitleBackground` e todo o gameplay/spawn.
- **Validação:** `dotnet build -c Release` limpo (0 avisos/0 erros); suítes completas PASS (Core
  115.251, GGCS 132.450, Updater 77, Client `--audio` 3.116 checks); abertura real com `--no-intro`
  (menu principal) viva por mais de 15s, `Audio output: basic stereo, 48000 Hz`, stderr vazio.

### 12.3 Músicas das fases fornecidas pelo usuário em loop (v1.7)

A pedido do usuário (“copiei, garanta que elas ficarão em loop enquanto se estiver na fase, pra não
terminar e o resto da partida ficar sem som”), as 6 faixas colocadas em `newmusics/` (raiz do repositório)
foram instaladas nas 6 fases que estavam sem música própria. **Loop garantido pela engine, sem mexer em
código:** `Audio.Ambient()` copia `source.Loop` para `instance.IsLooped` de cada slot ativo, então com
`"Loop": true` a `SoundEffectInstance` repete sozinha durante toda a partida; no fim de cada round a
música é cortada (fase `RoundFinished`) e volta a tocar no próximo round (`Playing`), e o filtro
`!(TitleBackground && s.Music)` impede que a música da fase vaze quando a cena de título/menus está por
cima.

| Fase | Faixa instalada (`Audio/Sound/Music/`) | Origem em `newmusics/` |
|---|---|---|
| 01 BusStop | `Field of Dreams.ogg` | `the_field_of_dreams.mp3` (convertida) |
| 02 DownSmash | `Battle Theme A.ogg` | `battleThemeA.mp3` (convertida) |
| 03 Moon | `ObservingTheStar.ogg` | `ObservingTheStar.ogg` (copiada) |
| 04 FinalFrogstination | `song18.ogg` | `song18.mp3` (convertida) |
| 05 Skyline | `High Action SuperEdit.ogg` (desde a v1.8; na v1.7 era `Snowfall.ogg`) | mesma faixa da Finale |
| 07 Showdown | `song21.ogg` | `song21.mp3` (convertida) |

- **Conversão:** os 4 MP3 foram decodificados e re-codificados como OGG Vorbis **44,1 kHz** estéreo, com
  crossfade de 40 ms na virada (fim→início) para não clicar no loop; os 2 OGG nativos foram copiados
  byte a byte. Instalados em `src/ContentBuild/Audio/Sound/Music/` (fonte real dos `.ogg` neste projeto —
  `src/Content/Audio` está vazio e não há entradas de áudio no `Content.mgcb`).
- **Normalização de ganho:** RMS alvo ~0,15 com teto de pico 0,95 (as calmas — Field of Dreams,
  ObservingTheStar, Snowfall — estavam ~15–20 dB abaixo da referência `High Action SuperEdit.ogg`);
  `song18` veio em 32 kHz e foi convertido para 44,1 kHz. `Volume` do slot ajustado só onde precisou
  (BusStop 0,60; Moon 0,90 — limitada pelo pico; demais 0,45).
- **Slots:** `Music:true` de `01`–`05`/`07` religados (`"Active": true`, `"Loop": true` mantido,
  `PlayOnAwake:true`); a **Finale (06) mantém `High Action SuperEdit.ogg` intacta**.
  Manifesto regenerado com `python src/tools/build_content.py --manifest-only` + `--verify`:
  **718 assets** (`ContentHash d834bf75…`), com `verify_manifest` “Content hashes and asset references
  verified”.
- **Validação:** `dotnet build -c Release` limpo (0 avisos/0 erros); suítes completas PASS (Core
  **115.251**, GGCS **132.450**, Updater **77**, Client `--audio` **3.122** checks — 3.116 + os 6 clips
  novos re-decodificados, 187 clips no total, incluindo os 7 slots de mapa com hash no manifesto);
  abertura real com `--no-intro` viva em janela com `Audio output: basic stereo, 48000 Hz`, stderr
  vazio, então fechada. Os originais do usuário permanecem em `newmusics/` na raiz.

### 12.4 Skyline usa a música da Finale (v1.8)

A pedido do usuário após testar o jogo por ~6 minutos (“a música da fase finale seja copiada e também
usada na fase skyline”), o slot `Music:true` da **Skyline (`05-5Skyline.json`)** passou a apontar para
`Audio/Sound/Music/High Action SuperEdit.ogg` — a mesma faixa da **Finale (`06`)** — mantendo
`"Active": true`, `"Loop": true`, `PlayOnAwake: true` e `Volume 0,45` (o loop é garantido pela engine,
`instance.IsLooped = source.Loop` em `Audio.Ambient()`).

- A cópia instalada `Snowfall.ogg`, agora órfã (nenhum slot a referencia), foi **removida** de
  `src/ContentBuild/Audio/Sound/Music/` e da cópia de saída em `.build`;
  o original `newmusics/Snowfall (Looped ver.).ogg` permanece na raiz.
- Manifesto regenerado (`--manifest-only` + `--verify`): **717 assets**
  (`ContentHash 22bdef1d…`), “Content hashes and asset references verified”. Conferência no
  `content.json`: `5Skyline` e `6Finale` apontam para o mesmo OGG, `Active=True`/`Loop=True`.
- **Validação:** `dotnet build -c Release` limpo (0 avisos/0 erros); suítes completas PASS (Core
  **115.251**, GGCS **132.450**, Updater **77**, Client `--audio` **3.121** — 3.122 menos o clip
  `Snowfall.ogg` removido, 186 clips no total); abertura real com `--no-intro` em janela com
  `Audio output: basic stereo, 48000 Hz`, stderr vazio, então fechada.

---

## 13. RANDOM configurável, Training corrigido e logotipo “+” solto (v1.9)

A pedido do usuário, o comportamento das telas locais e a arte principal foram ajustados em uma única rodada documentada nesta versão:

- **Training:** `TrainingOptions.ChangeArena` agora usa posições de ciclo explícitas (`0 = RANDOM`, `1..N = arenas habilitadas`). Um mapa desabilitado/desconhecido é tratado como RANDOM, então a seta direita sempre avança para a primeira arena habilitada. `PlayerPalette.ColorNames` fornece os 16 rótulos exibíveis e `PlayerPalette.Name` mostra `RANDOM` para o sentinela aleatório.
- **RANDOM:** ao selecionar **RANDOM** no menu principal, o jogo abre a página **RANDOM** com `ROUNDS`, `SOUND` e `START RANDOM`. Os padrões da sessão são `ROUNDS: RANDOM` e `SOUND: DEFAULT`. `ROUNDS` cicla `RANDOM → 1 → 2 → 3`; `SOUND` alterna `DEFAULT ↔ RANDOM`. `ANOTHER RANDOM` reutiliza a seleção da sessão.
- **Geração/áudio:** `RandomMatchGenerator.Generate(..., matchRounds, musicMode)` valida ambos os parâmetros, grava `matchRounds` em `GameRules` e resolve a música pelo modo escolhido. Para mais de um round, Timed/Crews eram excluídos porque não avançavam por `MatchRounds` da mesma forma; para um round, todos os formatos continuavam disponíveis. *(Regra v1.9 substituída na v1.10 — ver §14.)*
- **Logotipo:** a barra cinza/preta estendida atrás do “+” foi removida pixel a pixel a partir do backup pré-“+”, preservando somente a pegada do sinal (anel escuro e preenchimento rosa) sobre transparência, à direita de **REBUILT**. A textura mantém 258×176; o `.xnb` foi recompilado e o manifesto regenerado/verificado com **717 assets**.
- **Validação:** `dotnet build -c Release` limpo; Core **115.576 checks**, Client **3.175 checks**, GGCS **132.450 checks** e Updater **77 checks** aprovados; smoke-runs reais de 8s e 15s concluídos sem falha de inicialização. A única falha ambiental conhecida é a ausência de `libmojoshader_64.dll` para recompilar shaders no MGCB, sem relação com o logotipo.

---

## 14. RANDOM mais completo: Timed multi-round, Showdown sorteável e score-alvo sorteado (v1.10)

A pedido do usuário, o gerador do modo RANDOM ganhou três sorteios que antes não existiam:

- **Timed em múltiplos rounds:** `MatchState.AdvanceRound` não encerra mais a partida após o
  primeiro round Timed. Todos os scorings avançam por `MatchRounds` e resolvem por
  `TotalScore` somente no round final (empate → round Showdown extra). O gerador divide o
  orçamento de 180 segundos pelos rounds pedidos (`RoundTimeSeconds = 180 / matchRounds`:
  1 round = 180s; 2 = 90s cada; 3 = 60s cada) e `PickScoring` sorteia Timed em qualquer
  contagem. Só **Crews** continua restrito a um round.
- **Showdown como cenário sorteável:** o pool de mapas de `RandomMatchGenerator.Generate`
  passou a incluir as fases `Role == Arena` **e** `Role == Showdown` (pool local do gerador —
  `ArenaRotation.Available`, o Training e a rotação normal não foram alterados). A fase
  Showdown real (`7Showdown`, Role 1) tem 4 spawns; `Spawn()` escolhe o ponto mais afastado
  dos jogadores vivos, então partidas com 5–8 sapos compartilham spawns sem exceção. Quando
  a fase sorteada é Showdown, o gerador grava `GameRules.Showdown = true` (exceto em Crews,
  onde `MatchState` já ignora o flag), e a partida começa no modo Showdown (1 stock em
  Stocks, eliminação direta nos demais scorings, `AdvanceRound` encerra após o round).
- **Score-alvo sorteado:** resultados Points agora sorteiam `WinScore` uniformemente de
  **1 a 30** — a mesma faixa numérica que o `ROUND TARGET` de `MATCH SETTINGS` cicla via
  `Wrap(WinScore + amount, 31)`. O valor `0/AUTO` nunca é sorteado, então o alvo é sempre um
  número sorteado de fato. Stocks/Timed mantêm `WinScore = 0`.

O pool de músicas elegíveis (`StageMusicPaths`, sem Showdown), as cores sem repetição na
sessão, os formatos/times balanceados e a ausência de mudanças de conteúdo (sem rebuild de
`.xnb`/manifesto) permanecem como na v1.9.

- **Validação:** `dotnet build -c Release` limpo (0 avisos/erros); Core **115.773 checks**,
  Client **3.175 checks**, GGCS **132.450 checks** e Updater **77 checks** aprovados; smoke-run
  real do cliente concluído sem falha de inicialização.

---

## 15. MODIFIERS no RANDOM: conjunto padrão ou sorteado (v1.11)

A pedido do usuário, a página RANDOM ganhou a opção **MODIFIERS** logo abaixo de **SOUND**,
alternando `DEFAULT` e `RANDOM` com o mesmo gesto das demais linhas (esquerda/direita):

- **`DEFAULT`** — a partida usa o conjunto padrão de modificadores (`GameModifiers.Default`):
  nenhum sorteio de modificadores.
- **`RANDOM`** (padrão da opção) — cada partida sorteia um conjunto aleatório com o
  `PickModifiers` que o gerador já usava: `PhysicsFixes`, `BodyBouncing`,
  `BounceBeforeRecoveryOnly`, `RedirectBounces`, `TongueParry`, `TongueJump`,
  `ChargeTongues`, `SuicidePenalty`, `MatchScoring` (RoundWins/CumulativePoints) e a cadeia
  da mosca (`FlyEnabled` → `FlyTumble` → `FlyExplode`, com delays de spawn sorteados).

Mecânica: novo enum do Core `RandomModifiersMode { Default, Random }` (espelho do
`RandomMusicMode`) e novo parâmetro opcional do `Generate` — o padrão é `RandomModifiersMode.Random`,
então chamadas existentes (testes e outros fluxos) mantêm exatamente o comportamento anterior.
No Client, `RandomModifiersChoice` espelha o `RandomSoundChoice` (`ModifiersLabel`,
`ChangeModifiers`, `DefaultModifiersSample` e `ResolveModifiers`), com o estado em memória na
sessão (`FrogGame.RandomModifiers`, padrão `Random`) — mesmo regime do `RandomSound`, sem
persistência em `settings.json` — e a linha `MODIFIERS` montada em
`MenuController.Pages.cs` entre `SOUND` e `START RANDOM`. `ANOTHER RANDOM` reutiliza a escolha,
como já faz com rounds e som. `DEFAULT` passa `modifiers: null` ao `GameRules`, que já resolve
para `GameModifiers.Default`; modo inválido é rejeitado com `ArgumentException`, como os demais
modos do gerador.

Na mesma rodada (16/12/2026): o **Medium** foi resgatado no ciclo de dificuldade de bots
(`VeryEasy → Easy → Medium → Hard → Insane`) — a auditoria confirmou que o Medium nunca saiu do
código-fonte; o executável Release é que estava desatualizado (15/12 22:22, anterior às
alterações de dificuldade), resolvido com um rebuild Release completo. E o `CREDITS.txt` passou
a creditar **Matheus2245 (Matheus Pessanha)** como autor do mod Plus (“Plus mod and other
changes: Matheus2245 (Matheus Pessanha)”) e manteve o link do código-fonte original
(`https://github.com/ruanrothmann/frogsmashers`) como *Original source*, com o código-fonte do
mod em **“Plus mod source: https://github.com/Matheus2245/FrogSmashersRebuiltPlus”**. Nenhum
outro comportamento mudou.

- **Validação:** `dotnet build FrogSmashersRebuilt.slnx -c Release -m:1 -nr:false` limpo
  (0 avisos/erros); Core **133.347 checks** e Client **3.204 checks** aprovados (incluindo as
  novas checks da opção: alternância/labels/resolução no Client e, no Core, 25 partidas
  `DEFAULT` iguais ao padrão, `RANDOM` variando entre partidas e rejeição de modo inválido).

*Documento atualizado em 16/12/2026 (v1.11) — Frog Smashers Rebuilt + (1.0.9). Registro v1.4: remoção das músicas geradas por IA e reversão das chamadas v1.1/v1.2 de título/lobby/intro; registro v1.5: música de título original (`Frog Smashers_Title Song 1.ogg`) restaurada pelo usuário e reativada na intro; registro v1.6: trilha de título religada no menu principal e mantida no lobby local (corte apenas na partida); registro v1.7: 6 faixas fornecidas pelo usuário instaladas nas fases sem música, em loop durante a partida (Finale mantém `High Action SuperEdit.ogg`); registro v1.8: Skyline passa a usar a mesma `High Action SuperEdit.ogg` da Finale (a pedido do usuário após teste prático; `Snowfall.ogg` removida, 717 assets); registro v1.9: página RANDOM configurável (`ROUNDS`/`SOUND`/`START RANDOM`, reutilização em `ANOTHER RANDOM`), correções de arena e nomes de cor no Training e logotipo **Frog Smashers Rebuilt +** com “+” solto (sem barra); registro v1.10: RANDOM com Timed também em múltiplos rounds (180s divididos), fase Showdown sorteável como cenário e score-alvo sorteado (1–30) nas partidas Points; spawn permanece encerrado (não reabrir); registro v1.11: opção MODIFIERS (DEFAULT/RANDOM) na página RANDOM abaixo de SOUND (DEFAULT = conjunto padrão; RANDOM = modificadores sorteados, padrão da opção), Medium resgatado no ciclo de dificuldade (rebuild do Release desatualizado) e créditos ao Matheus2245 (Matheus Pessanha) como modder da versão Plus, com o link do código-fonte do mod (https://github.com/Matheus2245/FrogSmashersRebuiltPlus).*
