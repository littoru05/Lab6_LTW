using System.ComponentModel.DataAnnotations;

namespace Lab06_LTW.Models
{
    public class Category
    {
        [Required(ErrorMessage = "Bạn chưa nhập mã loại sản phẩm")]
        public int Id { get; set; }
        [Display(Name = "Tên danh mục")]
        [Required(ErrorMessage = "Bạn chưa nhập tên danh mục")]
        [StringLength(150, MinimumLength = 6, ErrorMessage = "Tên danh mục phải có từ 6-150 ký tự")]
        public string Name { get; set; }
    }
}
