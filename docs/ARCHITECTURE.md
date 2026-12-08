# Arquitetura

O Core é independente de UI e drivers. Raw Input enumera teclados para diagnóstico. A captura seletiva é um contrato separado porque Raw Input sozinho não oferece uma garantia de bloqueio seletivo por dispositivo. O backend virtual também é separado e atualmente reporta indisponibilidade até que um driver validado seja instalado.
