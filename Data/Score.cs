using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS.Data
{
    public class Score
    {
        [Key]
        public int Id { get; set; }

        // Liên kết với Sinh viên (Bảng AspNetUsers)
        [Required]
        public string StudentId { get; set; }

        [ForeignKey("StudentId")]
        public virtual ApplicationUser? Student { get; set; } // Dấu ? để tránh lỗi validate khi scaffold

        // Liên kết với Khóa học (Bảng Courses)
        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; } // Dấu ? để tránh lỗi validate

        [Range(0, 10)]
        public double Midterm { get; set; } // Điểm giữa kỳ

        [Range(0, 10)]
        public double Final { get; set; }   // Điểm cuối kỳ

        // Thuộc tính tính toán (không lưu vào DB nhưng dùng để hiển thị)
        [NotMapped]
        public double TotalScore => (Midterm * 0.4) + (Final * 0.6);
    }
}