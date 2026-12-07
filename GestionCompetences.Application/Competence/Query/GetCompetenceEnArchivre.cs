using GestionCompetences.API.Dto;
using GestionCompetences.Application.Common.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionCompetences.Application.Competence.Query
{
    public record GetCompetenceEnArchivre(Guid utilisateurId) : IQueryDefinition<IEnumerable<CompetenceDto>>
    {
    }
}
