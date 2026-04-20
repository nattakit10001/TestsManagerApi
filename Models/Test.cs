using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Test
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [StringLength(200)]
    public string Question { get; set; }
    
    [StringLength(200)]
    public string Choice1 { get; set; }

    [StringLength(200)]
    public string Choice2 { get; set; }
    
    [StringLength(200)]
    public string Choice3 { get; set; }
    
    [StringLength(200)]
    public string Choice4 { get; set; }

}