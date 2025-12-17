using DAL; // Import DAL
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations; // Để dùng AddOrUpdate nếu cần
using System.Linq;

namespace BUS
{
    public class DiaPhuongService
    {
        private static DiaPhuongService _instance;
        public static DiaPhuongService gI
        {
            get
            {
                if (_instance == null) _instance = new DiaPhuongService();
                return _instance;
            }
        }

        // Lấy danh sách địa phương (kèm thông tin Trạng thái)
        public List<DiaPhuong> GetAll()
        {
            using (var db = new Model1())
            {
                return db.DiaPhuongs.Include("TrangThai").ToList();
            }
        }

        public DiaPhuong FindById(string maDP)
        {
            using (var db = new Model1())
            {
                return db.DiaPhuongs.Include("TrangThai").FirstOrDefault(p => p.MaDP == maDP);
            }
        }

        // Thêm hoặc Cập nhật
        public void AddOrUpdate(DiaPhuong dp)
        {
            using (var db = new Model1())
            {
                db.DiaPhuongs.AddOrUpdate(dp);
                db.SaveChanges();
            }
        }
    }
}