# Solução de problemas

## O build diz que não há SDK

Instale o .NET 8 SDK x64 e confirme `dotnet --list-sdks`. O runtime sozinho não compila.

## Nenhum controle virtual aparece

O backend ViGEm deste repositório é deliberadamente indisponível até a instalação e validação de um driver suportado. O ViGEmBus upstream está aposentado; não desative proteções do Windows para contornar isso.

## A CLI lista nomes HID, mas não diferencia fisicamente dois teclados

Raw Input fornece o caminho/handle do dispositivo para diagnóstico. A correlação persistente e o bloqueio seletivo exigem um backend dedicado e um assistente físico de identificação; não derive identidade apenas de VID/PID.
