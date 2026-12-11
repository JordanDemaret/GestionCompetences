using GestionCompetences.API.Dto;
using GestionCompetences.Application.Common.CommandQuerySeparation;
using GestionCompetences.Application.Competence.Commande;
using GestionCompetences.Application.Competence.Query;
using GestionCompetences.Application.Dto;

namespace GestionCompetences.Application.Competence.Repository
{
    /// <summary>
    /// Définit le contrat du référentiel pour la gestion des compétences utilisateurs (consultation, ajout, modification, suppression, repositionnement).
    /// </summary>
    public interface ICompetenceRepository :
        IQueryHandler<GetCompetenceUtilisateur,IEnumerable<CompetenceDto>>,
        ICommandeHandler<AddCompetence,CompetenceDto>,
        ICommandeHandler<ModifierCompetence>,
        ICommandeHandler<DeleteCompetence>,
        ICommandeHandler<MiseAJourPossition>,
        ICommandeHandler<MettreEnArchive>,
        IQueryHandler<GetCompetenceEnArchive, IEnumerable<CompetenceArchiveDto>>,
        ICommandeHandler<RestaurerCompetence>
    { 
    }

}
