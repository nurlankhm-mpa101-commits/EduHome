using System.ComponentModel.DataAnnotations;

namespace EduHome.Models
{
    public class Teacher
    {
        [Key] 
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите полное имя")]
        [StringLength(100, MinimumLength = 3)]
        [Display(Name = "ФИО Преподавателя")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Укажите должность")]
        [StringLength(100)]
        [Display(Name = "Должность")]
        public string Rank { get; set; }

        [Required(ErrorMessage = "Введите название файла картинки")]
        [Display(Name = "Изображение (напр. teacher1.jpg)")]
        public string ImageUrl { get; set; }
    }
}