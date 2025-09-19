using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarStock.Models
{
    public enum TipoVeiculo
    {
        Carro,
        Moto,
        Caminhao
    }
    
    [Table("Veiculos")]
    public class Veiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VeiculoID { get; set; }

        [StringLength(100, ErrorMessage = "O nome do modelo deve ter no máximo 100 caracteres.")]
        [Required(ErrorMessage = "O modelo do veículo é obrigatório")]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ano de fabricação é obrigatório")]
        public int AnoFabricacao { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required(ErrorMessage = "O preço do veículo é obrigatório")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "O tipo do veículo é obrigatório")]
        public TipoVeiculo TipoVeiculo { get; set; }

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        [Required(ErrorMessage = "A descrição do veículo é obrigatória")]
        public string Descricao { get; set; } = string.Empty;

        // Chave estrangeira para Fabricante
        [ForeignKey("Fabricante")]
        [Required(ErrorMessage = "O fabricante é obrigatório")]
        public int FabricanteID { get; set; }
        public Fabricante? Fabricante { get; set; }

        // Relacionamento com Vendas
        public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    }
}