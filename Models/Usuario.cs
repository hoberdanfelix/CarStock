using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarStock.Models
{
    public enum NivelAcesso
    {
        Administrador,
        Vendedor,
        Gerente
    }

    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UsuarioID { get; set; }

        [StringLength(50)]
        [Required(ErrorMessage = "O nome de usuário é obrigatório")]
        public string NomeUsuario { get; set; } = string.Empty;

        [StringLength(255)]
        [Required(ErrorMessage = "A senha é obrigatória")]
        public string Senha { get; set; } = string.Empty;

        [StringLength(100)]
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "O email informado não é válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nível de acesso é obrigatório")]
        public NivelAcesso NivelAcesso { get; set; }
    }
}