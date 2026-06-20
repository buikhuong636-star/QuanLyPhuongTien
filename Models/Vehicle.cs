using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyPhuongTien_CK.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Biển số xe không được để trống")]
        [RegularExpression(@"^\d{2}[A-Za-z]\d-\d{5}$", ErrorMessage = "Biển số xe phải tuân theo định dạng [CC][L][Y]-[XXXXX]. Ví dụ: 54P6-13844, 59C1-12345.")]
        [Display(Name = "Biển số xe")]
        public string BienSoXe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thời gian vi phạm không được để trống")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Thời gian vi phạm")]
        public DateTime ThoiGianViPham { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Nội dung vi phạm không được để trống")]
        [Display(Name = "Nội dung vi phạm")]
        public string NoiDung { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại phương tiện")]
        [Display(Name = "Loại phương tiện")]
        public int VehicleTypeId { get; set; }

        [Display(Name = "Loại phương tiện")]
        public VehicleType? VehicleType { get; set; }

        [Display(Name = "Hình ảnh minh chứng")]
        public string? HinhAnh { get; set; }

        [Display(Name = "Trạng thái xử lý")]
        public bool TrangThai { get; set; } = false; // Mặc định là false (Chưa xử lý)
    }
}
