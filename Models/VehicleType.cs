using System.ComponentModel.DataAnnotations;

namespace QuanLyPhuongTien_CK.Models
{
    public class VehicleType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên loại phương tiện không được để trống")]
        [Display(Name = "Tên loại phương tiện")]
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Vehicle>? Vehicles { get; set; }
    }
}
