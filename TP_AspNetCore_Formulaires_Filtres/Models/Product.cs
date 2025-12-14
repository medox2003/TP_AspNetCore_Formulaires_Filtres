using System.ComponentModel.DataAnnotations;

namespace TP_AspNetCore_Formulaires_Filtres.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le libellé est obligatoire")]
        [RegularExpression(@"^[A-Za-z\s]{3,50}$",
            ErrorMessage = "Le libellé doit contenir uniquement des lettres (3-50 caractères)")]
        [Display(Name = "Libellé")]
        public string Libelle { get; set; } = "";

        [Required(ErrorMessage = "Le code est obligatoire")]
        [MinLength(3, ErrorMessage = "Le code doit contenir au minimum 3 caractères")]
        [Display(Name = "Code")]
        public string Code { get; set; } = "";

        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        [Display(Name = "Prix")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "Veuillez sélectionner une option de livraison")]
        [Display(Name = "Avec livraison")]
        public bool AvecLivraison { get; set; }

        [Display(Name = "Options de paiement")]
        public List<string> OptionsPaiement { get; set; } = new List<string>();
    }
}