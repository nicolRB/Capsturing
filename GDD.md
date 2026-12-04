# Game Design Document (GDD)

# Capsturing

**Aluno:** Nicolas Robert de Oliveira Borges  
**E-mail:** nicolas.borges@catolicasc.edu.br

**Status do Projeto:**
Produção — finalização da demo jogável.

**Versão de Documento:** v0.9 <br>
**Última Atualização:** 03/12/2026

# 1. Visão Geral

## Elevator Pitch

Um jogo 3D de captura de monstros em que um aprendiz de mago usa feitiços e habilidade rítmica para capturar rúnicos e lutar ao lado deles.

## Gênero
- Captura de monstro
- Exploração
- Ação
- Ritmo

## Público-Alvo

Jogadores entre 16 e 35 anos que gostam de exploração, captura de criaturas e desafios que recompensam habilidade e precisão.

## Plataformas

- PC

## Premissa narrativa

O protagonista é um aprendiz de magia que se especializa em monsturgia, uma prática arriscada e pouco desenvolvida de capturar e treinar criaturas mágicas chamadas rúnicos. Orientado por seu mestre, ele busca provar sua aptidão domando um rúnico extraordinário. A demo apresenta o início dessa jornada por meio de um tutorial.

# 2. Acesso ao Projeto

| Item | Link |
|-----|-----|
| Build jogável | Itch.io |
| Repositório | [GitHub — nicolRB/Capsturing](https://github.com/nicolRB/Capsturing) |
| Vídeo gameplay | YouTube |

# 3. Pesquisa e Referências

## Jogos de Referência

- Pokemon
<img src="images/pokemon.jpg" width="300" Height="600">
- Palworld
<img src="images/palworld.jpg" width="300" Height="600">
- Osu
<img src="images/osu.jpg" width="300" Height="600">

## Análise das Referências

Pokémon e Palworld são referências para o gênero de captura de criaturas: o primeiro inspira a identidade e a variedade dos rúnicos, enquanto o segundo inspira o combate compartilhado com aliados. osu! inspira os desafios rítmicos da conjuração, em que precisão e timing dão ao jogador influência sobre o resultado.

# 4. Hipóteses de Design

| Hipótese | Como será testada | Resultado do playtest de 26/10/2026 |
|-----|-----|-----|
| Jogadores preferem mecânicas que testem sua habilidade à chance aleatória | Comparar a captura rítmica com uma alternativa puramente aleatória | Inconclusiva: os participantes gostaram das mecânicas, mas o teste não comparou os dois modelos |
| Jogadores conseguem aprender a captura rítmica sem tutorial longo | Observar o aprendizado sem explicar os controles previamente | Não avaliada: os comandos e a mecânica foram explicados antes da sessão, e o trecho de tutorial ainda não funcionava |
| Rúnicos incentivam a exploração do mapa | Observar a exploração em uma área jogável com habilidades de rúnicos | Não avaliada: a sessão ocorreu principalmente em salas de teste mecânico |
| A participação do jogador junto de um rúnico aliado torna o combate mais interessante | Observar o combate e comparar com uma situação sem aliado | Evidência qualitativa favorável: houve interesse no combate com aliado, mas não foi feita uma comparação controlada |

## Pilares do jogo
- **Habilidade acima de sorte**: a captura e o combate recompensam precisão e timing do jogador, não apenas estatísticas ou chance pura.
- **Combate compartilhado**: o jogador participa ativamente do combate ao lado do rúnico aliado, em vez de apenas observar ou comandar de longe.
- **Exploração motivada por rúnicos**: encontrar e capturar novos rúnicos é o principal motor que leva o jogador a explorar o mapa.
- **Progressão através de vínculo**: capturar não é o fim — treinar e desenvolver os rúnicos capturados é parte central da progressão do jogador.

# 5. Gameplay

## Core Loop

Loop planejado para o jogo completo; a demo do TCC apresenta uma parte dele por meio do tutorial.

Explorar -> Encontrar rúnicos -> Combater ou preparar uma captura -> Capturar e organizar rúnicos -> Convocar e comandar um aliado -> Continuar explorando

## Loops Secundários
- **Loop de captura**: mirar em um rúnico capturável → completar a etapa de preparação → completar o canal de captura rítmica → a precisão influencia a chance final → em caso de sucesso, o rúnico entra na coleção; em caso de falha, permanece no mundo.
- **Loop de combate**: reconhecer a ameaça → atacar ou desviar com o personagem → convocar e comandar o rúnico aliado → administrar a sobrevivência do grupo.
- **Loop de coleção**: consultar os rúnicos capturados → organizar o grupo e o armazenamento → escolher qual aliado convocar.

## Mecânicas Principais

| Mecânica | Descrição |
|-----|-----|
| Movimentação | Exploração em terceira pessoa, caminhada, corrida, pulo e dash |
| Câmera | Câmera em terceira pessoa com mira/zoom e ajuste de enquadramento |
| Feitiços | Seleção e conjuração de feitiços; inclui projétil, invocação e captura |
| Captura | Canal de preparação seguido de um canal rítmico; precisão, estado do alvo e modificadores influenciam a chance |
| Combate | O jogador pode agir diretamente e lutar junto de um rúnico convocado, com habilidades e comandos |
| Rúnicos | Criaturas com estados selvagem/domado/morto, atributos, elementos, habilidades e comportamentos configuráveis |
| Coleção e salvamento | Organização de grupo e armazenamento, com dados persistidos em arquivos locais de save |

## Câmera
Câmera em terceira pessoa sobre o ombro (shoulder camera), com pivot que segue a posição do jogador sem herdar sua rotação. O jogador pode alternar o lado do ombro (tecla Q) e ajustar o campo de visão via zoom (botão direito do mouse ou durante a mira de feitiços), que aproxima suavemente a câmera. A câmera possui detecção de colisão via sphere cast contra o cenário, ajustando a distância automaticamente para evitar clipping.

## Sistemas

**Vitória**

Na demo, concluir a sequência de tutorial. Capturar um rúnico extraordinário é o objetivo de longo prazo do jogo completo, não uma condição implementada nesta entrega.

**Derrota**

O HP do jogador chega a zero.

**Progressão**

Na demo, o jogador aprende os sistemas, aprende um novo feitiço, captura rúnicos e organiza seu grupo. Treinamento aprofundado e desbloqueio de melhorias pertencem à expansão futura do jogo.

# 6. Escopo do Projeto

## Escopo da entrega

- Uma demo jogável centrada no tutorial, distribuída pelas cenas `Patio`, `TowerInside` e `TowerTop`, com eventos de introdução e encerramento.
- Movimentação e câmera em terceira pessoa.
- Conjuração de feitiços, minigame rítmico de captura e combate.
- Rúnicos com espécies, atributos, elementos, habilidades e comportamentos.
- HUD, menus, seleção de feitiços e rúnicos, gerenciamento de grupo e armazenamento.
- Salvamento local em JSON.
- Trilha sonora por cena, efeitos sonoros de gameplay e controles de volume nas configurações.
- Direção visual definida para o conteúdo incluído na demo.

O banco de dados atual contém quatro espécies de rúnicos. A demo do TCC não pretende representar todo o elenco ou todas as regiões planejadas para o jogo completo.

## O jogo não inclui

- Crafting
- Multiplayer
- Geração procedural
- Mecânicas de sobrevivência.
- Árvore de habilidades, dungeons com puzzles, quests ou NPCs.
 
# 7. Prototipagem

| Protótipo | Objetivo | Resultado |
| Movimento Básico | Validar Controle | Satisfatório |
| Minigame de ritmo | Testar timing | Satisfatório |
| Entidade Seguidora do Player | Testar pathfinding | Satisfatório |

## Enredo Base
O personagem jogável, um frágil praticante de magia que visa se tornar um verdadeiro mago, se especializa na arte arriscada e pouco desenvolvida de monsturgia, uma arte de domar e trabalhar com monstros mágicos, chamados rúnicos em seu mundo, que existem fora da lei natural dos animais com habilidades e características sobrenaturais. 

Para que o protagonista se torne um verdadeiro mago, ele precisa demonstrar um nível de aptidão em sua área de estudo através de algum feito considerável relacionado a sua área, e como foi instruído por seu mestre mago, para isto, ele precisará demonstrar que pode domar e treinar algum tipo de rúnico extraordinário, que apenas um professional poderia, como demonstração de estar pronto para estar intitulado de mago.

## Mecânicas do Jogo (RF)
* Movimentação: O jogador corre, pula através de um mundo 3D aberto para se navegar pelo mapa.
* Combate: O jogador pode ser atacado por, ou atacar, um rúnico, no qual caso sua opção principal sera comandar um rúnico próprio para lutar. O jogador pode tanto desviar para evitar ataques quanto comandar seu rúnico aliado a desviar, comandá-lo a atacar diretamente ou manter-se na defensiva, e pode comandar o rúnico aliado a usar alguma habilidade disponível.
* Captura: O jogador pode capturar um rúnico ao utilizar um feitiço de captura, oque inicia um mini-jogo de ritmo com em que se deve seguir comandos demonstrados de cliques com mouse e tecla sensiveis a timing e, para o mouse, posicionamento, com a precisão no mini-jogo adicionando à probabilidade de o feitiço de captura ter sucesso. Por padrão, durante o combate isto deixa o jogador seguro a ataques de outros rúnicos que estejam em combate com o player ao pausar o combate. Nas configurações pode-se escolher entre (A) o combate continuar sem pausa, (B) o combate pausar durante a conjuração do feitiço de captura ou (C) o combate pausar durante a conjuração de qualquer feitiço.

# 8. Interface (UI/UX)
## HUD
- Barra de Vida de Player
- Barra de Vida de Rúnico
- Habilidades de Rúnico
- Seletor de Feitiço
- Seletor de Rúnico
- Minigame de Conjuração

## Menus
- Menu Principal
- Pause
- Game Over
- Configurações
- Inventário
- Menu de Rúnicos
- Menu de Feitiços

## Flow de menus
<img src="images/Diagrama de Menus.png" width="300" Height="600">

## Controles
<img src="images/keyboard-layout.png" width="300" Height="600">

# 9. Direção Visual

## Direção de Arte
Estilo Fantasia e Cartoon / Anime

<img src="images/chapel3d.png" width="300" Height="600">

<img src="images/water cat.jpg" width="300" Height="600">

---

## Referências Visuais
<img src="images/maga.png" width="300" Height="600">
<img src="images/monstro genshin.jpg" width="300" Height="600">

---

# 10. Áudio

| Áudio | Uso/configuração | Loop | Descrição |
|-----|-----|-----|-----|
| Música de fundo | Trilhas configuradas para `MainMenu`, `Patio`, `TowerInside` e `TowerTop` | Sim | `SoundtrackPlayer` persiste entre cenas e seleciona a trilha associada à cena |
| Efeitos sonoros 2D | Interface, feitiços, interações e eventos | Não | `SFXPlayer` reproduz efeitos sem posicionamento espacial |
| Efeitos sonoros espacializados | Combate, rúnicos e ações do jogador | Não | Reproduzidos na posição da origem para manter a percepção de distância |
| Sons de rúnicos | Captura, vínculo, dano e derrota | Não | Efeitos de feedback associados aos estados e ações dos rúnicos |
| Voz | Não utilizado na demo | — | Não há conteúdo de voz implementado |

O menu de configurações oferece volumes de **Master**, **Música** e **SFX**, com prévia imediata e persistência ao salvar. Os valores variam de 0 a 100: Master controla o volume global, Música ajusta a trilha e SFX escala os efeitos integrados ao sistema. O controle de Voz fica reservado para conteúdo futuro. O áudio é configurado por código, sem um `AudioMixer` dedicado.

---

# 11. Animação

| Animação | Onde é usada | Loop | Descrição |
|-----|-----|-----|-----|
| Andar e correr | Personagem do jogador | Sim | Locomoção no cenário |
| Conjuração | Personagem do jogador | Não | Ação durante o uso de feitiços |

---

# 12. Arquitetura de Software

O código está organizado em sistemas que trabalham juntos na cena:

- **Jogador e câmera:** `PlayerController` e `CameraController` tratam movimentação, estados de conjuração e câmera.
- **Feitiços e minigame:** `SpellcastingCoordinator`, `ChannelingGameCoordinator` e `TargetMapPlayer` coordenam a conjuração e os mapas de alvos. Os mapas e dados de feitiço são assets do Unity.
- **Rúnicos:** `Runic` mantém estado e dados da instância; componentes como `RunicMovement`, `RunicCombat`, `RunicSenses` e `RunicWildAI` implementam responsabilidades de movimento, combate, percepção e comportamento. `RunicSpecies`, elementos e habilidades fornecem dados reutilizáveis.
- **Coleção e persistência:** `RunicStorageManager` é a fonte de estado em runtime para grupo e armazenamento. `SaveManager` serializa e carrega arquivos JSON locais, incluindo dados do jogador, rúnicos, feitiços, eventos, respawn e aparições do mundo.
- **Fluxo de jogo e tutorial:** `GameFlowManager`, `SceneChanger` e o sistema de eventos (`EventDirector`, `GameEvent`) organizam carregamento de cenas e sequências guiadas.
- **Interface:** menus, HUD e componentes de feedback apresentam o estado dos sistemas ao jogador.
- **Áudio:** `SoundtrackPlayer` mantém a música entre cenas e seleciona a trilha pelo nome da cena; `SFXPlayer` oferece reprodução 2D e espacializada. `SettingsManager` aplica os volumes Master, Música e SFX e persiste as configurações.

Os comportamentos dos rúnicos usam estados e parâmetros configuráveis para representar situações como exploração, investigação, combate, perseguição e fuga. A arquitetura continua em evolução; esta seção descreve a organização atual, não uma garantia de que todos os subsistemas estejam finalizados ou balanceados.

---

## Tecnologias Utilizadas

| Categoria | Ferramenta |
|-----|-----|
| Engine | Unity |
| Linguagem | C# |
| Versionamento | Git + GitHub |
| Assets | Asset Store |

---

# 13. Testes e Playtests

## Playtests

O playtest aconteceu em 26/10/2026, na faculdade, em um notebook pessoal, com 7 participantes: 4 colegas de turma e 3 pessoas de fora da faculdade. Cada participante jogou por cerca de 5 a 10 minutos. A versão testada era anterior à demo atual: apenas o início do tutorial estava presente e ainda não funcionava como tutorial jogável. O menu **Novo Jogo** mostrava principalmente o visual do jogo, enquanto as mecânicas eram experimentadas separadamente nas salas de teste. Antes de jogar, os participantes receberam explicações sobre os comandos e a magia.

Por isso, os resultados abaixo descrevem a recepção das mecânicas e do visual naquela versão, não a usabilidade do tutorial atual.

| Data | Participantes | Principais problemas observados |
|-----|-----|-----|
| 26/10/2026 | 7 | Virote de Fogo considerado rápido/difícil (5 relatos); falta de tutorial mencionada por 2 participantes; retorno ao menu impedia iniciar outro jogo (7 relatos); save/load carregava em local incorreto (1 relato); era possível pular na área de morte (1 relato). |

### Principais resultados

- **Visual:** todos os 7 participantes deram nota 5/5 para o visual.
- **Interesse nas mecânicas:** todos os 7 deram nota 5/5 para as mecânicas.
- **Diversão:** 6 participantes deram nota 5/5 e 1 deu nota 4/5.
- **Virote de Fogo:** o ritmo foi apontado como acelerado; 5 participantes foram registrados com dificuldade nesse feitiço.
- **Tutorial:** 2 participantes apontaram falta de instrução e confusão sobre como jogar. Como os comandos foram explicados antes e o tutorial ainda não funcionava, a sessão não permite avaliar se o tutorial atual ensina as mecânicas adequadamente.
- **Combate com aliado:** a observação registrou interesse dos participantes em lutar ao lado de um rúnico; não houve comparação controlada com combate sem aliado.

### Melhorias priorizadas após a sessão

- Ajustar a dificuldade/velocidade do Virote de Fogo.
- Corrigir os problemas de save/load e de retorno ao menu para iniciar outro jogo.
- Concluir o tutorial para apresentar as mecânicas dentro do jogo.

---
# 14. Cronograma

- Criar os rúnicos e seus comportamentos
- Finalizar sistema de captura
- Criar menu de rúnicos
- Criar sistema de luta entre rúnicos
- Criar sistema de feitiços
- Aplicar audio ao jogo
- Criar mapa

---
# 15. Riscos do Projeto

| Risco | Impacto | Mitigação |
|-----|-----|-----|
| performance baixa | experiência ruim | otimizar ou separar o mapa em áreas separadas |
| choque entre o estilo visual dos rúnicos e o mundo ou personagem jogável | quebra de imersão | adaptar o estilo dos rúnicos para uma mesclagem de fantasia e estilo anime |
| Faltar tempo | Necessidade de cortar conteúdo planejado | Simplificar o visual para dar mais tempo às mecânicas |

---

# 16. Limitações Conhecidas

Por mais que deseje fazer um jogo mais complexo e completo, algumas adições não poderão ser implementadas por falta de tempo:
- sistema de árvore de habilidades
- dungeons com puzzles
- quests e NPCs
- mundo aberto amplo
- montaria

---

# 17. Decisões Importantes

Registro de mudanças relevantes durante o projeto.

| Data | Decisão | Motivo |
|-----|-----|-----|
| março | remover sistema de crafting | escopo muito grande |
| abril | adicionar dash | melhorar mobilidade |
| maio | adicionar sistema de zoom | melhora precisão para conjuração e dar comandos a rúnicos aliados |
| junho | trocar mapas dos minigames de arquivos json para ScriptableObject do Unity | facilita e deixa mais flexível a adição e edição de mapas |
| junho | pausar os rúnicos durante a canalização do jogador | evita que a captura seja interrompida por ataques enquanto o jogador executa o desafio rítmico |
| junho | definida FSM como padrão para comportamento de rúnicos | permite escalar os 12+ tipos de rúnicos com parâmetros variáveis sem duplicar lógica de decisão |
| agosto | consolidar estado e dados da criatura em `Runic`, mantendo movimento, combate, percepção e comportamento em componentes especializados | permitir que uma instância de rúnico transite entre estados sem duplicar seus dados e responsabilidades |
| agosto | implementar persistência local em JSON e gerenciamento de rúnicos capturados | fechar o ciclo de captura e permitir retomar a coleção entre sessões |
| agosto | registrar e corrigir uma configuração inválida de estado/AI de rúnico detectada durante testes | evitar que componentes ou referências ausentes deixem o comportamento da criatura inativo sem diagnóstico |
| setembro | criar `RunicStorageManager` como fonte de verdade de grupo e armazenamento em runtime, separada do `SaveManager` | manter alterações de coleção em memória até o jogador salvar explicitamente |
| outubro | substituir o sistema de cameras pelo sistema de cinemachines do Unity | isto permite transição suave entre pontos de vista, dando abertura para um sistema de cinemática versátil |
| novembro | delimitar a entrega do TCC à demo jogável com tutorial e adiar a expansão de conteúdo | concluir e validar um recorte demonstrável dentro do prazo de entrega |
| dezembro | implementar trilha sonora por cena, efeitos sonoros e controles de volume | dar ambientação e feedback às ações, permitindo ao jogador ajustar os volumes da demo |

---

# 18. Créditos

Liste assets externos utilizados.

| Recurso | Fonte | Licença |
|-----|-----|-----|
| sprites | AssetStore | EULA |
| efeitos sonoros | pixabay | CC0 |
| fontes | Eleanora Font (3IP) | EULA de uso pessoal |

---

# 19. Reflexão Final
Muito pôde ser aprendido ao longo da produção deste projeto. Foi uma experiência nova e divertida que da uma grande sensação criativa de liberdade e expressão. Houveram muitas dificuldades, incluindo aprender a usar Unity e Blender para a criação do jogo e modelagem de assets 3D. Em certo momento notei que a ideia era consideravelmente mais ambiciosa do que talvez fosse sensato, ainda assim, pode-se dizer que houve valor no desafio e está decidido que o projeto continuará anvançando mesmo após a entrega.