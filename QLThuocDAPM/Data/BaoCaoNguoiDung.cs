using System;
using System.Collections.Generic;

namespace QLThuocDAPM.Data
{
    public partial class BaoCaoNguoiDung
    {
        public int MaBaoCao { get; set; }

        public int MaNguoiDung { get; set; }

        public string PhanHoi { get; set; }

        public DateTime? NgayTao { get; set; }

        public int? TrangThai { get; set; }

        // Ensure the navigation property refers to the correct foreign key
        public virtual NguoiDung NguoiDung { get; set; }

        public virtual ICollection<PhanHoiBaoCao> PhanHoiBaoCaos { get; set; } = new List<PhanHoiBaoCao>();
    }
}