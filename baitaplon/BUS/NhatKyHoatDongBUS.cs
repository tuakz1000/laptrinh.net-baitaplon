using System;
using System.Collections.Generic;
using System.Data;
using baitaplon.DAL;
using baitaplon.Models;

namespace baitaplon.BUS
{
    /// <summary>
    /// Nghiệp vụ nhật ký hoạt động / hiệu năng.
    /// </summary>
    public class NhatKyHoatDongBUS
    {
        private readonly NhatKyHoatDongDAL _dal = new NhatKyHoatDongDAL();

        public bool Ghi(NhatKyHoatDong nk)
        {
            return _dal.Ghi(nk);
        }

        public List<NhatKyHoatDong> GetAll(DateTime? tuNgay, DateTime? denNgay, string tuKhoa)
        {
            return _dal.GetAll(tuNgay, denNgay, tuKhoa);
        }

        public DataTable GetHieuSuat(DateTime? tuNgay, DateTime? denNgay)
        {
            return _dal.GetHieuSuat(tuNgay, denNgay);
        }
    }
}
