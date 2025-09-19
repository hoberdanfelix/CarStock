using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarStock.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClienteID { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "O nome do cliente é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(11)]
        [Required(ErrorMessage = "O CPF do cliente é obrigatório")]
        public string CPF { get; set; } = string.Empty;

        [StringLength(15)]
        [Required(ErrorMessage = "O telefone do cliente é obrigatório")]
        [Phone(ErrorMessage = "O telefone informado não é válido")]
        public string Telefone { get; set; } = string.Empty;

        // Relacionamento com Vendas
        public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    }
}