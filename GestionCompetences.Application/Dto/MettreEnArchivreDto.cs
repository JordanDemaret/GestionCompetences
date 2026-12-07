using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GestionCompetences.Application.Dto
{
    public class MettreEnArchivreDto
    {
        [Required]
        public Guid Id { get; set; }

        [MaxLength(250)]
        public string Motif { get; set; }   
    }
}
