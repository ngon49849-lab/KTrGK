using DAL;
using System.Collections.Generic;
using System.Linq;

namespace BUS
{
    public class TrangThaiService
    {
        private static TrangThaiService _instance;
        public static TrangThaiService gI
        {
            get
            {
                if (_instance == null) _instance = new TrangThaiService();
                return _instance;
            }
        }

        // Lấy tất cả trạng thái để đổ vào ComboBox
        public List<TrangThai> GetAll()
        {
            using (var db = new Model1())
            {
                return db.TrangThais.ToList();
            }
        }
    }
}   