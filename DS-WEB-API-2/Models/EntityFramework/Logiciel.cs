using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DS_WEB_API_2.Models.EntityFramework;

[Table("T_E_LOGICIEL_LOG")]
public class Logiciel
{
    [Key]
    [Column("LOG_ID")]
    public int Id { get; set; } // Clé primaire auto-incrémentée (Identity/Serial)

    [Required]
    [Column("LOG_CODE")]
    [StringLength(5, MinimumLength = 5, ErrorMessage = "Le code doit contenir exactement 5 caractères.")]
    public string Code { get; set; } = null!; // Toujours 5 caractères

    [Required]
    [Column("LOG_NOM")]
    public string Nom { get; set; } = null!;

    [Required]
    [Column("LOG_DATEEDITION")]
    public DateOnly DateEdition { get; set; }

    [Required]
    [Column("LOG_EDITEUR")]
    public string Editeur { get; set; } = null!;

    [Column("LOG_OPENSOURCE")]
    public bool OpenSource { get; set; } = false; // Valeur par défaut false

    [Required]
    [Column("LOG_PRIXVENTE")]
    [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être positif.")]
    public decimal PrixVente { get; set; }
}

