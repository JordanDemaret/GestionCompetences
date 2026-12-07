using GestionCompetences.Application.Common.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionCompetences.Application.Competence.Commande
{
    public record MettreEnArchivre(Guid id, Guid utilisateurId , string motif) : ICommandDefinition
    {

    }
}
