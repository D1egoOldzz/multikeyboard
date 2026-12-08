# Segurança operacional

- O teclado principal deve ser identificado e protegido antes de qualquer sessão.
- A implementação atual não inicia captura seletiva: o botão da UI permanece bloqueado enquanto não houver backend validado.
- O atalho planejado de emergência é `Ctrl+Alt+F12`.
- Nunca instalar driver sem confirmar assinatura, compatibilidade com HVCI/Secure Boot e comportamento fail-open.
- Não usar `RIDEV_NOLEGACY` como se fosse bloqueio independente de um único teclado; a própria documentação do Windows descreve o escopo por classe/registro da aplicação.
