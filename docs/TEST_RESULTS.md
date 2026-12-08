# Resultados

## Driver instalado e integração XInput — 08/12/2026

- ViGEmBus setup 1.22.0: instalado após autorização explícita, exit code 0, sem reinicialização.
- Origem: release oficial nefarius/ViGEmBus v1.22.0. Authenticode válido, Nefarius Software Solutions e.U.
- SHA256 do instalador conferido com manifesto Microsoft winget: 89220A7865076B342892F98865F3499FB7C4CFD673159E89D352C360FD014C6A.
- Teste real: `dotnet run --project tools/MultiKeyboard.DriverCheck -c Release -- --test-virtual-pads`.
- Aprovado: dois novos slots XInput; eixo X + botão A no primeiro, eixo Y + botão X no segundo; leitura independente pela API XInput.
- Aprovado: retorno ao neutro dos dois controles confirmado por XInput.
- Aprovado: desconexão limpa dos dois controles confirmada por XInput.
- Captura física simultânea WASD/setinhas e PlateUp!: ainda não executados.
- Interception não foi instalado: autorização desta etapa foi somente para ViGEmBus.

Os registros de driver ausente abaixo descrevem o estado anterior à instalação.

## Versão 0.2 — 08/12/2026

- Build Release: aprovado, 0 avisos/erros.
- Testes Core: 8 aprovados, 0 falhas; inclui WASD/setinhas independentes, normalização, remapeamento e repetição.
- Janela WPF e botão Verificar requisitos: aprovados em execução real.
- ViGEm: tentativa real bloqueada por VigemBusNotFoundException.
- Interception, criação XInput e teste PlateUp!: não executados; requerem drivers e hardware.
- Detalhes e limitações em RELEASE-0.2.md. Os resultados abaixo são da versão inicial.

| Teste | Estado | Observação |
|---|---|---|
| Ambiente local | Aprovado | Windows 10 x64; Git disponível; apenas runtime .NET 8 |
| SDK .NET | Aprovado | .NET SDK 8.0.428 instalado |
| Build Release | Aprovado | `dotnet build .\MultiKeyboard.sln -c Release --no-restore`, 0 erros/avisos |
| Testes Core | Aprovado | 3 aprovados, 0 falhas |
| CLI Raw Input | Aprovado | 3 dispositivos Raw Input enumerados nesta máquina |
| Publicação win-x64 | Aprovado | `artifacts/publish/win-x64/MultiKeyboard.exe` gerado |
| Dois teclados físicos | Não executado | Requer hardware/interação |
| Controle virtual | Bloqueado | ViGEmBus não detectado e projeto aposentado |
| Bloqueio seletivo | Bloqueado | Backend Interception não instalado/validado |
| PlateUp! | Não executado | Depende dos testes anteriores |
