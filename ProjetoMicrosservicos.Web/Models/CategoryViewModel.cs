using System.ComponentModel.DataAnnotations;

namespace ProjetoMicrosservicos.Web.Models;

public class CategoryViewModel
{
    public int CategoryId { get; set; }
    public string? Name { get; set; }
}
