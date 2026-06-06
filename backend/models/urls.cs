using System.ComponentModel.DataAnnotations;

namespace backend;

public class urls
{
    [Key]
    public int Id {get;set;}
    public string? url {get;set;}
    public string? shortcode {get;set;}
    public DateTime? updated_at {get;set;}
    public DateTime? created_at {get;set;}

    public uint accesscount {get;set;}
}
