# Estudo de Caso – Sistema para Consultório Médico

Nov 29, 2026 · @João

## Descrição do projeto

**Problema:** o consultório médico da minha família usa um sistema que não atende bem à rotina. Os pagamentos não são controlados pelo sistema, a confirmação das consultas é feita manualmente e não há integração com e-mail nem WhatsApp para falar com os pacientes. Isso gera retrabalho e erros.

**Solução:** desenvolver o backend de um sistema de gestão para o consultório, cobrindo agendamento, atendimento e pagamentos, com regras definidas a partir da rotina real. Como diferencial, uma assistente com inteligência artificial conversa com os pacientes pelo WhatsApp para confirmar, cancelar e remarcar consultas, reduzindo o trabalho manual da secretária.

## Escopo

**Interno (o que a aplicação faz):**

- Cadastro de pacientes, médicos e convênios
- Agenda: marcar, remarcar, confirmar e cancelar consultas
- Prontuário simplificado: antecedentes do paciente e registro de cada consulta
- Registro de pagamentos
- Controle de acesso por perfil
- Assistente de agendamento com IA: interpreta as respostas dos pacientes, confirma, cancela ou oferece novos horários e aponta pacientes com histórico de faltas

**Externo (fica fora da aplicação):**

- Envio das mensagens de lembrete: feito por um serviço de notificação (WhatsApp, SMS ou e-mail)
- Interpretação das mensagens dos pacientes: feita por um serviço de IA externo (modelo de linguagem); a aplicação decide e executa as ações
- Cobrança com cartão ou Pix: feita fora do sistema (maquininha), que só registra o pagamento
- Assinatura digital do prontuário (certificado ICP-Brasil) e certificação SBIS-CFM: necessárias para um prontuário 100% digital, ficam para uma versão futura
- Faturamento de convênios e emissão de nota fiscal
- Interface gráfica (este trabalho cobre só o backend)

## Regras de negócio

1. **RN01:** um médico não pode ter duas consultas no mesmo horário.
2. **RN02:** só é possível agendar consulta para paciente cadastrado e dentro do horário de atendimento do médico.
3. **RN03:** a consulta segue o ciclo agendada → confirmada → realizada. Antes de realizada, pode ser cancelada. Se o paciente não comparece, é registrada como falta.
4. **RN04:** cancelamento com menos de \[24 horas\] de antecedência é registrado como falta.
5. **RN05:** retorno em até \[30 dias\] após a consulta não é cobrado.
6. **RN06:** consulta por convênio exige convênio aceito pelo consultório e número da carteirinha. Consulta particular é cobrada pelo valor de tabela.
7. **RN07:** o paciente recebe um lembrete \[24 horas\] antes da consulta.
8. **RN08:** somente o médico lê e escreve no prontuário. Todo acesso ou alteração fica registrado (quem e quando).
9. **RN09:** depois de finalizado, o registro de uma consulta não pode ser apagado nem alterado, só complementado por um adendo datado.
10. **RN10:** o prontuário não pode ser excluído antes de 20 anos do último registro.
11. **RN11:** a assistente de IA só executa ações permitidas pelas regras da agenda (RN01 a RN04). Quando a resposta do paciente é ambígua ou pede algo fora dessas regras, a conversa é encaminhada para a secretária.
12. **RN12:** a assistente só oferece horários livres e dentro do horário de atendimento do médico.
13. **RN13:** o serviço de IA recebe apenas dados de agendamento (nome do paciente, médico, data e horário). Dados do prontuário nunca são enviados a ele.
14. **RN14:** toda ação feita pela assistente fica registrada e pode ser revista ou desfeita pela secretária.

15. **RN15:** não é possível agendar nem remarcar para um horário no passado.
16. **RN16:** consulta de retorno precisa indicar a consulta de origem, que deve estar realizada e ser do mesmo paciente.
17. **RN17:** só consulta realizada pode ser cobrada.
18. **RN18:** uma consulta tem no máximo um pagamento.
19. **RN19:** consulta sem valor a pagar (retorno gratuito) não recebe registro de pagamento.
20. **RN20:** consulta agendada com menos de 24 horas de antecedência tem o lembrete enviado no próximo envio.
21. **RN21:** ao remarcar a consulta, o lembrete pendente é cancelado e um novo é programado para o novo horário.
22. **RN22:** ao cancelar a consulta ou registrar falta, o lembrete pendente é cancelado.
23. **RN23:** o lembrete é enviado por todos os canais para os quais o paciente tem contato (WhatsApp, se tiver telefone; e-mail, se tiver e-mail).
24. **RN24:** um lembrete é enviado uma única vez.
25. **RN25:** a assistente atende a próxima consulta agendada ou confirmada do paciente, identificado pelo telefone; sem paciente ou sem consulta, a conversa é encaminhada para a secretária.
26. **RN26:** a assistente não cancela nem remarca consultas com menos de 24 horas de antecedência; esses pedidos são encaminhados para a secretária.
27. **RN27:** ao pedido de remarcação, a assistente oferece até 3 horários livres do mesmo médico nos próximos 7 dias.
28. **RN28:** se o serviço de IA estiver indisponível ou não souber responder, a conversa é encaminhada para a secretária.
29. **RN29:** depois de encaminhada, a conversa fica com a secretária: novas mensagens são registradas, mas a assistente não responde nem age.
30. **RN30:** paciente com 2 ou mais faltas nos últimos 12 meses é sinalizado nas conversas e na lista de alertas.
31. **RN31:** o acesso exige autenticação com login e senha. A sessão vale por \[8 horas\].
32. **RN32:** cada operação é permitida só aos perfis definidos para ela (secretária ou médico).
33. **RN33:** o CPF do paciente é válido (dígitos verificadores) e único no cadastro.
34. **RN34:** o paciente tem pelo menos um contato: telefone ou e-mail.
35. **RN35:** a carteirinha do paciente só pode ser de um convênio ativo.
36. **RN36:** o médico só marca como realizadas as próprias consultas.
37. **RN37:** o médico tem pelo menos um horário de atendimento, duração de consulta positiva e valor de consulta não negativo.
38. **RN38:** a entrada de mensagens da assistente só aceita chamadas com a chave de integração do serviço de mensagens.
39. **RN39:** o atendimento só pode ser registrado para uma consulta realizada, pelo médico que a realizou.
40. **RN40:** cada consulta tem no máximo um atendimento.
41. **RN41:** enquanto não finalizado, o atendimento pode ser editado ou excluído pelo médico que o registrou.
42. **RN42:** adendo só existe em atendimento finalizado. Enquanto o atendimento está em edição, o médico edita o próprio atendimento.

As regras a partir da RN15 surgiram ao detalhar as especificações.

Os valores entre colchetes serão confirmados com o consultório.

## Usuários

| Usuário | Tipo | O que faz no sistema |
| --- | --- | --- |
| Médico | Pessoa | Consulta a agenda, registra o atendimento e vê o histórico do paciente |
| Secretária | Pessoa | Cadastra pacientes, agenda, confirma e cancela consultas, registra pagamentos |
| Paciente | Pessoa | Conversa com a assistente pelo WhatsApp para confirmar, cancelar ou remarcar a consulta |
| Serviço de notificação | Sistema externo | Recebe os pedidos de envio de lembretes aos pacientes |
| Serviço de IA | Sistema externo | Interpreta as mensagens dos pacientes e indica a intenção (confirmar, cancelar ou remarcar) |

## Objetos de negócio

| Objeto | Descrição |
| --- | --- |
| Paciente | Pessoa atendida: dados pessoais, contato e convênio |
| Médico | Profissional que atende, com especialidade e horários de atendimento |
| Consulta | Encontro marcado entre paciente e médico: data, hora, tipo (primeira consulta ou retorno) e status |
| Prontuário | Histórico clínico do paciente: antecedentes (alergias, doenças, medicamentos) e todos os atendimentos |
| Atendimento | Registro de uma consulta dentro do prontuário: queixa, exame, hipótese diagnóstica e conduta |
| Convênio | Plano de saúde aceito pelo consultório |
| Pagamento | Valor, forma (dinheiro, cartão, Pix ou convênio) e situação |
| Conversa de agendamento | Mensagens trocadas entre o paciente e a assistente, a ação resultante e se foi preciso encaminhar para a secretária |
