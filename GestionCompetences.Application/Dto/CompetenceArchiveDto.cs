using GestionCompetences.API.Dto;
using GestionCompetences.Domain.Enum;
using GestionCompetences.Entitie.Competence;
using GestionCompetences.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionCompetences.Application.Dto
{
    public record CompetenceArchiveDto (CompetenceDto Competence, string? MotifArchivage,DateTime? DateArchivage)
    {
        public static CompetenceArchiveDto From(CompetenceUtilisateur competence)
            => new(
                CompetenceDto.From(competence),
                competence.MotifArchivage,
                competence.DateArchivage
            );
    }
}

