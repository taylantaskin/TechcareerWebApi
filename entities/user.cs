using Microsoft.AspNetCore.Identity;

namespace TechcareerWebApi.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string Name { get; set; }
        public virtual ICollection<Course> CreatedCourses { get; set; }
        // YENİ SATIR: Kullanıcının kayıt olduğu kursların listesi
        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}