# MultiKeyboard 0.2 — dois modos de jogo

## Executável

`artifacts/publish/multikeyboard-v02/MultiKeyboard.exe`. Manter a pasta inteira.

## Um teclado para duas pessoas

Selecione o primeiro modo. Requer ViGEmBus e oferece dois Xbox 360 virtuais.

| Jogador | Movimento | Botão A | Botão X | Start |
|---|---|---|---|---|
| 1 | WASD | F | G | 1 |
| 2 | Setinhas | O | P | Enter |

As teclas mapeadas são consumidas pelo hook enquanto a sessão está ativa. Todos os teclados conectados entram no mesmo teclado lógico neste modo. Ctrl+Alt+F12 ou Parar libera a captura e neutraliza os controles. A criação dos controles precisa ter sucesso antes de instalar a captura.

Limites: ghosting/rollover do teclado; jogos que usam Raw Input podem ainda receber os comandos convencionais; aplicações elevadas e área de trabalho segura não são suportadas. O hook depende da fila de mensagens do aplicativo e pode ser removido pelo Windows em caso de timeout. Não há garantia de compatibilidade com PlateUp! antes do teste físico.

## Teclados separados

Requer ViGEmBus, Interception instalado e `interception.dll` x64 oficial ao lado do executável. Selecione o segundo modo e identifique principal/secundário pressionando uma letra em cada dispositivo. A identificação tem timeout de 15 segundos e encaminha todas as teclas. O principal continua convencional. O secundário usa WASD, O/P e Enter. Somente teclas mapeadas são consumidas.

IDs Interception não são persistidos. Alterações de teclado invalidam a identificação e encerram a sessão. O driver precisa de testes reais de encaminhamento, desconexão, crash e suspensão. Não há watchdog independente nesta versão.

## Implementação

- Cliente NuGet Nefarius.ViGEm.Client 1.21.256 com conexão real e relatórios explícitos.
- Interception: bindings cdecl baseados no header oficial, contexto, thread dedicada, espera com timeout, identificação e encaminhamento seletivo.
- Teclado compartilhado: WH_KEYBOARD_LL somente no modo agregado; sem alegar identificação física pelo hook.
- Fila limitada para processamento dos dois controles fora da thread gráfica; saturação encerra a sessão.
- Mapeamento respeita os bindings, neutraliza direções opostas, normaliza diagonais e suporta gatilhos.
- Atalho global registrado, parada no bloqueio/suspensão do Windows e notificações Raw Input de teclado.

## Validação realizada em 08/12/2026

Build Release: sem erros/avisos. Oito testes unitários aprovados, incluindo independência de WASD/setinhas, remapeamento, diagonais, repetição e reset.

Aplicativo publicado abriu e o botão Verificar requisitos foi exercitado. Resultado real: 3 endpoints Raw Input; `VigemBusNotFoundException`. Isso confirma que a DLL cliente carregou, mas o driver de barramento não foi encontrado.

Criação real dos controles, bloqueio físico, recuperação do driver e PlateUp!: bloqueados/não executados até instalação autorizada e participação física.

Ainda pendentes: editor visual de mapeamento e perfis na UI, importação/exportação na UI, bandeja, confirmação XInput programática e migração para .NET 10. A configuração de teclas da UI usa os dois presets apresentados acima.

## Fontes

- https://github.com/oblitum/Interception/blob/master/library/interception.h
- https://github.com/oblitum/Interception/blob/master/library/interception.c
- https://github.com/nefarius/ViGEm.NET
- https://www.nuget.org/packages/Nefarius.ViGEm.Client/1.21.256
- https://learn.microsoft.com/en-us/windows/win32/winmsg/lowlevelkeyboardproc
- https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0
