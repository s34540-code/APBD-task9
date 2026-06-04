namespace WebApplication1.ViewModels;


using System.ComponentModel.DataAnnotations;

public class CreateNoteViewModel
{
    [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";
}