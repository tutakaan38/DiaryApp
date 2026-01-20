using System;
using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

//"Server=(localdb)\\MSSQLLocalDB;Database=TestDB;Integrated Security=True;Trust Server Certificate=False"

namespace DiaryApp.Models
{
    public class DiaryEntry
    {
        [Key]
        public int Id { get; set; }
        //[Required(ErrorMessage ="Please enter a title!")]
        //[StringLength(100,MinimumLength =3,ErrorMessage ="Title must be between 3 and 100")]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Content { get; set; } = string.Empty ;
        [Required]
        public DateTime CreationDate { get; set; } = DateTime.Now;
    }
}