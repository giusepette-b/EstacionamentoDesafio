using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesafioEstacionamento.Domains.Entities
{
    public class Administrador
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [StringLength(60)]
        public required string Nome { get; set; }
        
        [StringLength(100)] 
        public required string Email { get; set; }
        
        [StringLength(20)]
        public required string Senha { get; set; }
        
        [StringLength(20)]
        public string Perfil { get; set; } = default!;
    }
}