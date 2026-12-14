# Constituição do Projeto: MedFacil

MedFacil é um sistema para consultório médico.

Regras que valem para todo o código e para toda especificação. Nenhuma especificação, plano ou código gerado (por pessoa ou por IA) pode violá-las. Se uma regra precisar mudar, este documento muda primeiro.

## 1. Stack

- .NET 10, C# 14
- ASP.NET Core Web API
- Entity Framework Core com SQLite
- xUnit para testes
- `TimeProvider` para tudo que depende de data e hora (nunca `DateTime.Now` direto), para que as regras de prazo sejam testáveis

## 2. Arquitetura em camadas

```
MedFacil.slnx
src/
  MedFacil.Domain/          entidades, estados, regras, interfaces (portas)
  MedFacil.Application/     casos de uso, DTOs de entrada e saída
  MedFacil.Infrastructure/  EF Core + SQLite, repositórios, adaptadores externos
  MedFacil.API/             endpoints HTTP, injeção de dependência
tests/
  MedFacil.Domain.Tests/
  MedFacil.Application.Tests/
  MedFacil.API.Tests/
```

Os namespaces seguem os nomes dos projetos (`MedFacil.Domain.Consultas`, `MedFacil.Application.Agendamento`).

Regras de dependência:

- `Domain` não depende de nenhum outro projeto nem de framework (nada de EF Core, ASP.NET ou atributos de persistência).
- `Application` depende só de `Domain`.
- `Infrastructure` implementa as interfaces de `Domain` e `Application`.
- `API` só orquestra: recebe a requisição, chama um caso de uso, devolve a resposta. Nenhuma regra de negócio em controllers ou endpoints.
- Integrações externas (WhatsApp, e-mail, serviço de IA) ficam atrás de interfaces do domínio e são implementadas por adaptadores em `Infrastructure`.
- A autorização por perfil (quem pode chamar cada operação) fica na `API`, em políticas aplicadas aos grupos de rotas. Regras que dependem de quem é o usuário e dos dados do negócio (o médico só realiza as próprias consultas, RN36) ficam no domínio, e o usuário autenticado chega aos casos de uso por uma interface da aplicação (`IUsuarioAtual`).

O domínio segue DDD tático com modelo rico: linguagem ubíqua, agregados, objetos de valor, serviços e eventos de domínio. 
## 3. Clean Code (critérios da rubrica, obrigatórios)

1. **Nomes**, seguindo as convenções do C# (PascalCase para tipos e métodos, camelCase para variáveis e parâmetros), sem abreviações (`cons`, `dt`, `med`):
    - **Conceitos do negócio em português**, vindos do glossário: `Consulta`, `Prontuario`, `Confirmar()`, `RegistrarFalta()`, `horarioInicio`.
    - **Conceitos técnicos e de arquitetura em inglês**: camadas (`Domain`, `Application`, `Infrastructure`, `API`) e os sufixos e prefixos dos blocos técnicos (`Repository`, `Service`, `UseCase`, `Handler`, `Dispatcher`, `Exception`, `Factory`, `State`, `Strategy`, `Adapter`, `Tests`).
    - Combinados assim: `IConsultaRepository`, `AgendarConsultaUseCase`, `HorarioIndisponivelException`.
    - **Papel no padrão GoF em inglês, no fim do nome**, com os termos do cartão de referência (`designpatternscard.pdf`): a abstração recebe o papel (`ICobrancaStrategy`, `SituacaoConsultaState`) e cada implementação recebe `Concrete` + papel (`CobrancaConvenioConcreteStrategy`, `SituacaoAgendadaConcreteState`).
    - Vale para as classes que existem por causa do padrão. Entidades (`Consulta`), serviços, repositórios e classes de apoio (`SituacoesConsulta`, `ConsultaFactoryResolver`) que só participam dele mantêm o próprio nome: a `Consulta`, por exemplo, participa de quatro padrões com papéis diferentes.
2. **Funções pequenas** que fazem uma coisa só. Referência: até cerca de 15 linhas. Passou disso, extrair.
3. **No máximo 2 parâmetros por função**, inclusive construtores de casos de uso e métodos públicos. Mais dados = objeto de parâmetro (`DadosAgendamento`, `PeriodoConsulta`).
4. **Sem duplicação.** Extrair só quando houver repetição real.
5. **No máximo 1 nível de aninhamento.** Preferir guard clauses e retornos antecipados. `if` ou `switch` sobre tipo ou status é sinal de que falta um padrão (State, Strategy, polimorfismo).
6. **Sem comentários**, exceto quando indispensável. O nome deve explicar.
7. **Formatação consistente:** um tipo por arquivo, linha em branco entre métodos, membros relacionados próximos, `dotnet format` antes de cada commit.

## 4. SOLID

Princípios que o projeto deve demonstrar e explicar na entrega (mínimo exigido: 2):

- **SRP:** cada classe tem um motivo para mudar (um caso de uso por classe, um estado por classe).
- **OCP:** novos estados, formas de cobrança, canais de notificação e provedores de IA entram como novas classes, sem alterar as existentes.
- **DIP:** domínio e aplicação dependem de interfaces (`IConsultaRepository`, `ICanalNotificacaoAdapter`), nunca de implementações concretas.
- **ISP** (desejável): interfaces pequenas e específicas, sem métodos que o cliente não usa.

## 5. Padrões de projeto planejados

| Categoria | Padrão | Onde |
|---|---|---|
| Comportamental | State | Ciclo da consulta ; situação do lembrete; situação do atendimento ; etapa da conversa|
| Comportamental | Template Method | Casos de uso de alteração da consulta e criação pelas factories; alteração do atendimento|
| Comportamental | Strategy | Cálculo da cobrança: particular, convênio, retorno gratuito ; tratamento de cada intenção do paciente|
| Comportamental | Observer | Eventos de consulta disparando lembretes e notificações|
| Comportamental | Command | Ações da assistente registradas e desfeitas pela secretária |
| Estrutural | Adapter | Canais WhatsApp e e-mail ; serviço de IA |
| Estrutural | Decorator | Auditoria de acesso ao prontuário|
| Criacional | Factory Method | Criação da consulta conforme o tipo: primeira consulta ou retorno|
| Arquitetural | Repository | Persistência isolada do domínio |

Cada padrão só entra se resolver um problema descrito numa especificação. A especificação deve dizer qual problema é esse.

## 6. Testes

- Toda regra de negócio tem pelo menos um teste de unidade no domínio.
- Nome do teste começa pela regra: `RN01_NaoPermiteDuasConsultasNoMesmoHorario`.
- Todo critério de aceite (Dado/Quando/Então) de uma especificação vira um teste.
- Endpoints com teste de integração para o caminho feliz e os principais erros.


## 7. Definição de pronto

Uma funcionalidade está pronta quando:

- todos os critérios de aceite têm teste passando;
- nenhuma regra da seção 3 é violada;
- as dependências entre camadas respeitam a seção 2;