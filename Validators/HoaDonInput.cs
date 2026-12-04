using NET_Final_Project.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Validators.HoaDon
{
    public class HoaDonInput : BaseViewModel
    {
        private bool _isEdit;
        public bool IsEdit
        {
            get => _isEdit;
            set
            {
                _isEdit = value; OnPropertyChanged("IsEdit");
            }
        }

        // Mã hóa đơn
        private string _maHD;
        public string MaHD
        {
            get => _maHD;
            set
            {
                _maHD = value; OnPropertyChanged("MaHD");
            }
        }

        // Ngày lập
        private DateTime? _ngayLap;
        public DateTime? NgayLap
        {
            get => _ngayLap;
            set
            {
                _ngayLap = value; OnPropertyChanged("NgayLap");
            }
        }

        // Mã nhân viên
        private string _maNV;
        public string MaNV
        {
            get => _maNV;
            set
            {
                _maNV = value; OnPropertyChanged("MaNV");
            }
        }

        // Mã bàn
        private string _maBan;
        public string MaBan
        {
            get => _maBan;
            set
            {
                _maBan = value; OnPropertyChanged("MaBan");
            }
        }

        // Mã khách hàng
        private string _maKH;
        public string MaKH
        {
            get => _maKH;
            set
            {
                _maKH = value; OnPropertyChanged("MaKH");
            }
        }

        // Tổng tiền
        private decimal _tongTien;
        public decimal TongTien
        {
            get => _tongTien;
            set
            {
                _tongTien = value; OnPropertyChanged("TongTien");
            }
        }

        // Giảm giá
        private decimal _giamGia;
        public decimal GiamGia
        {
            get => _giamGia;
            set
            {
                _giamGia = value; OnPropertyChanged("GiamGia");
            }
        }

        // Trạng thái
        private string _trangThai;
        public string TrangThai
        {
            get => _trangThai;
            set
            {
                _trangThai = value; OnPropertyChanged("TrangThai");
            }
        }

        // Validation cơ bản
        public string this[string columnName]
        {
            get
            {
                if (columnName == "MaHD" && string.IsNullOrWhiteSpace(MaHD))
                    return "Mã hóa đơn không được để trống.";
                if (columnName == "TongTien" && TongTien < 0)
                    return "Tổng tiền phải >= 0.";
                if (columnName == "GiamGia" && GiamGia < 0)
                    return "Giảm giá phải >= 0.";
                return null;
            }
        }

        public string Error => "";

        public bool IsValid()
        {
            return string.IsNullOrEmpty(this["MaHD"]) &&
                   string.IsNullOrEmpty(this["TongTien"]) &&
                   string.IsNullOrEmpty(this["GiamGia"]);
        }
    }

}
