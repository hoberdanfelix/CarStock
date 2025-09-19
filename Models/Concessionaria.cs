using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarStock.Models
{
    [Table("Concessionarias")]
    public class Concessionaria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ConcessionariaID { get; set; }

        [Required(ErrorMessage = "O nome da Concessionária é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome da concessionária deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(255)]
        [Required(ErrorMessage = "O endereço é obrigatório")]
        public string Endereco { get; set; } = string.Empty;

        [StringLength(50)]
        [Required(ErrorMessage = "A cidade é obrigatória")]
        public string Cidade { get; set; } = string.Empty;

        [StringLength(50)]
        [Required(ErrorMessage = "O estado é obrigatório")]
        public string Estado { get; set; } = string.Empty;

        [StringLength(10)]
        [Required(ErrorMessage = "O CEP é obrigatório")]
        public string CEP { get; set; } = string.Empty;

        [StringLength(15)]
        [Required(ErrorMessage = "O telefone é obrigatório")]
        [Phone(ErrorMessage = "O telefone informado não é válido")]
        public string Telefone { get; set; } = string.Empty;

        [StringLength(100)]
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "O email informado não é válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A capacidade máxima de veículos é obrigatória")]
        public int CapacidadeMaximaVeiculos { get; set; } = 0;

        // Relacionamento com Vendas
        public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    }
}