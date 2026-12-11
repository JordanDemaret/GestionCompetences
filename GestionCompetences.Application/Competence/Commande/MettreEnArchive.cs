using GestionCompetences.Application.Common.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionCompetences.Application.Competence.Commande
{
    public record MettreEnArchive(Guid id, Guid utilisateurId , string motif) : ICommandDefinition
    {

    }
}
