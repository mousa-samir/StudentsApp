using System.ComponentModel.DataAnnotations;

namespace StudentsApp.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "الاسم مطلوب")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "الاسم يجب أن يكون بين 3 و 100 حرف")]
    [Display(Name = "الاسم")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    [StringLength(150)]
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "العمر مطلوب")]
    [Range(16, 60, ErrorMessage = "العمر يجب أن يكون بين 16 و 60")]
    [Display(Name = "العمر")]
    public int Age { get; set; }

    [Required(ErrorMessage = "التخصص مطلوب")]
    [StringLength(100)]
    [Display(Name = "التخصص")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ التسجيل مطلوب")]
    [DataType(DataType.Date)]
    [Display(Name = "تاريخ التسجيل")]
    public DateTime EnrollmentDate { get; set; }
}
