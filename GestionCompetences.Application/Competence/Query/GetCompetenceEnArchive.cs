using GestionCompetences.Application.Common.CommandQuerySeparation;
using GestionCompetences.Application.Dto;


namespace GestionCompetences.Application.Competence.Query
{
    public record GetCompetenceEnArchive(Guid utilisateurId) : IQueryDefinition<IEnumerable<CompetenceArchiveDto>>
    {
    }
}
