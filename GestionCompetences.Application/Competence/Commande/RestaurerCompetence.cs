using GestionCompetences.Application.Common.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionCompetences.Application.Competence.Commande
{
    public record RestaurerCompetence(Guid id, Guid utilisateur):  ICommandDefinition
    {
    }
}
