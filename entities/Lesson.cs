using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema; // 1. YENİ EKLENDİ
using TechcareerWebApi.Entities.Base;

namespace TechcareerWebApi.Entities
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string VideoUrl { get; set; } = string.Empty;

        // İLİŞKİ KURMA BÖLÜMÜ
        [ForeignKey(nameof(Course))] // Bu satır CourseId'nin bir "Yabancı Anahtar" olduğunu söyler
        public Guid CourseId { get; set; }

        public virtual Course Course { get; set; } // Bu da o id'ye karşılık gelen Kurs nesnesidir
    }
}