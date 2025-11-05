using System.ComponentModel.DataAnnotations;

namespace ControleMercadinho.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; }
        [Display(Name = "Preço (R$)")]
        
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        [Display(Name = "Fornecedor")]
        public int FornecedorId { get; set; }
        public Fornecedor? Fornecedor { get; set; }


    }
}
