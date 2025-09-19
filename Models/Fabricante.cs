using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarStock.Models
{
    [Table("Fabricantes")]
    public class Fabricante
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FabricanteID { get; set; }

        [StringLength(100, ErrorMessage = "O nome do fabricante deve ter no máximo 100 caracteres.")]
        [Required(ErrorMessage = "O nome do fabricante é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(50)]
        [Required(ErrorMessage = "O país de origem é obrigatório")]
        public string PaisOrigem { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ano de fundação é obrigatório")]
        public int AnoFundacao { get; set; }

        [StringLength(255)]
        [Required(ErrorMessage = "O website é obrigatório")]
        [Url(ErrorMessage = "A URL do website não é válida.")]
        public string Website { get; set; } = string.Empty;

        // Propriedade de navegação para Veiculos
        public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
    }
}