using System.ComponentModel.DataAnnotations;

namespace Lab06_LTW.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "Tên sản phẩm")]
        [Required(ErrorMessage = "Bạn chưa nhập tên sản phẩm")]
        [StringLength(150, MinimumLength = 6, ErrorMessage = "Tên sản phẩm phải có từ 6-150 ký tự")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Phải chọn ảnh sản phẩm")]
        public string Image { get; set; }
        [Display(Name = "Giá sản phẩm")]
        [Required(ErrorMessage = "Bạn chưa nhập giá sản phẩm")]
        [Range(100000, double.MaxValue, ErrorMessage = "Giá sản phẩm phải từ 100.000 trở lên")]
        public float Price { get; set; }
        [Display(Name = "Giá khuyến mãi")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá khuyến mãi không âm")]
        public float SalePrice { get; set; }
        [Display(Name = "Mô tả sản phẩm")]
        [Required(ErrorMessage = "Bạn chưa nhập mô tả sản phẩm")]
        [MaxLength(1500, ErrorMessage = "Mô tả sản phẩm tối đa 1500 ký tự")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Phải chọn danh mục")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

    }
}