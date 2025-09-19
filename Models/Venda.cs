using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarStock.Models
{
    [Table("Vendas")]
    public class Venda
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VendaID { get; set; }

        [Required(ErrorMessage = "A data da venda é obrigatória")]
        public DateTime DataVenda { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required(ErrorMessage = "O preço de venda é obrigatório")]
        public decimal PrecoVenda { get; set; }

        [StringLength(20)]
        public string ProtocoloVenda { get; set; } = string.Empty;

        // Chaves estrangeiras
        [Required(ErrorMessage = "O veículo é obrigatório")]
        public int VeiculoID { get; set; }
        public Veiculo? Veiculo { get; set; }

        [Required(ErrorMessage = "A concessionária é obrigatória")]
        public int ConcessionariaID { get; set; }
        public Concessionaria? Concessionaria { get; set; }

        [Required(ErrorMessage = "O cliente é obrigatório")]
        public int ClienteID { get; set; }
        public Cliente? Cliente { get; set; }

        [Required(ErrorMessage = "O vendedor é obrigatório")]
        public int UsuarioID { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
