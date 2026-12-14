using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class AdendoEmAtendimentoEmEdicaoException()
    : DomainException("O atendimento ainda está em edição; edite-o em vez de adicionar um adendo.");
