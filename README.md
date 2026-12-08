# MultiKeyboard 🎮⌨️

Oi! Esse é o **MultiKeyboard**, um projeto feito para Windows que transforma teclas do teclado em **controles virtuais de Xbox 360**.

A ideia surgiu de um problema bem prático: querer jogar coop local no PC (por exemplo, no **PlateUp!**) sem ter dois controles físicos sobrando. Com ele dá para dividir um único teclado entre duas pessoas ou ligar um segundo teclado USB e fazer o jogo enxergar ele como um controle de Xbox.

---

## Como funciona na prática

O app tem dois modos principais:

### 1. Um teclado para duas pessoas (modo compartilhado)
Todo mundo joga no mesmo teclado, mas o programa separa os comandos em **dois controles virtuais de Xbox 360**:

| Jogador | Movimento | Botão A | Botão X | Start |
|---|---|---|---|---|
| Jogador 1 | `W A S D` | `F` | `G` | `1` |
| Jogador 2 | `Setinhas` | `O` | `P` | `Enter` |

- Precisa apenas do driver **ViGEmBus** instalado.

### 2. Dois teclados separados
Se você tiver dois teclados conectados no PC:
- O **teclado principal** continua funcionando como teclado normal.
- O **teclado secundário** é convertido em um controle Xbox 360 virtual (`W A S D` para andar, `O` = A, `P` = X, `Enter` = Start).
- Nesse modo, além do **ViGEmBus**, é necessário ter o driver **Interception** instalado e a `interception.dll` (x64) junto do executável, porque o Windows sozinho não deixa bloquear apenas um teclado específico pelo Raw Input padrão.

### Atalho de emergência 🚨
Deu algum problema ou quer parar tudo rápido?
Aperte **`Ctrl + Alt + F12`** a qualquer momento que a captura é desligada na hora e os controles virtuais são zerados.

---

## Estrutura do projeto

Tentei deixar o código separado em camadas para não misturar regra de negócio com tela ou API do Windows:

- `src/MultiKeyboard.Core` — coração do projeto: modelos, perfis, regras de segurança e motor de mapeamento de teclas.
- `src/MultiKeyboard.Input.Windows` — integração com Raw Input, hook de teclado e bindings do Interception.
- `src/MultiKeyboard.Gamepad.ViGEm` — comunicação com o ViGEmBus para criar os controles virtuais de Xbox 360.
- `src/MultiKeyboard.Infrastructure` — leitura e gravação de perfis em JSON.
- `src/MultiKeyboard.App` — interface gráfica em WPF.
- `src/MultiKeyboard.Cli` — utilitário de linha de comando para listar dispositivos e testar perfis.
- `profiles/` — perfis prontos (como o `plateup.json`).
- `tests/` — testes unitários do motor de mapeamento e do modo compartilhado.
- `docs/` — anotações mais técnicas sobre arquitetura, drivers, plano de testes e limitações.

---

## Pré-requisitos

- **Windows x64**
- **.NET 8 SDK** (compatível com o `global.json`)
- **ViGEmBus** instalado na máquina (necessário para emular os controles Xbox 360 — o repositório não distribui o instalador; veja `THIRD_PARTY_NOTICES.md` e `docs/DRIVER_SETUP.md`)
- **Interception** (opcional, apenas para o modo de dois teclados separados)

---

## Como rodar e testar

Na pasta raiz do projeto, usando PowerShell:

```powershell
# Restaurar pacotes e compilar
dotnet restore
dotnet build -c Release

# Rodar os testes unitários
dotnet test -c Release
```

Também dá para testar via linha de comando (CLI):

```powershell
# Listar teclados detectados pelo Windows
dotnet run --project src/MultiKeyboard.Cli -- devices

# Ver o perfil configurado para o PlateUp!
dotnet run --project src/MultiKeyboard.Cli -- profile show profiles/plateup.json
```

Se quiser checar rapidamente o ambiente antes de começar:

```powershell
.\scripts\check-environment.ps1
```

---

## Status atual (com transparência!)

- A base do projeto, a interface WPF, a CLI e os testes unitários do mapeamento estão rodando e passando no build `Release`.
- O app já abre, lista dispositivos via Raw Input e verifica se o driver ViGEmBus está presente.
- **O que ainda falta validar na prática:** os testes físicos com dois teclados plugados, bloqueio seletivo real com o driver instalado e o teste jogando *PlateUp!* de verdade.

Se quiser se aprofundar nos detalhes, limites conhecidos e próximos passos, dá uma olhada nos arquivos dentro da pasta `docs/` (principalmente `docs/RELEASE-0.2.md` e `docs/TEST_PLAN.md`).
