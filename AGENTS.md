# MultiKeyboard — instruções de desenvolvimento

## Segurança

- Nunca bloquear o teclado protegido ou todos os teclados.
- Toda sessão de captura exige consentimento explícito.
- O atalho de emergência padrão é Ctrl+Alt+F12.
- Não instalar drivers, alterar boot, registro ou configurações de segurança automaticamente.
- Não registrar texto digitado nem enviar dados pela rede.

## Arquitetura

`MultiKeyboard.Core` contém modelos, mapeamento e contratos. `MultiKeyboard.Input.Windows` contém P/Invoke e descoberta Raw Input. Drivers de captura seletiva e de gamepad são adaptadores substituíveis; sua ausência deve resultar em estado indisponível, nunca em dados simulados na produção. A UI WPF consome apenas os contratos do Core.

## Comandos

```powershell
dotnet restore
dotnet build -c Release
dotnet test -c Release
.
\scripts\check-environment.ps1
```

O SDK não faz parte do repositório. Use um SDK x64 compatível com `global.json`.

## Critério de conclusão

Não declarar a solução como validada enquanto os testes físicos de dois teclados, bloqueio seletivo, controle virtual e PlateUp! não tiverem sido executados e registrados.
