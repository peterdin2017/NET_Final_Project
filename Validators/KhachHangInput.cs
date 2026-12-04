using NET_Final_Project.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_Final_Project.Validators
{
    public class KhachHangInput : BaseViewModel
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

        private string _maKH;
        public string MaKH
        {
            get => _maKH;
            set
            {
                _maKH = value; OnPropertyChanged("MaKH");
            }
        }

        private string _tenKH;
        public string TenKH
        {
            get => _tenKH;
            set
            {
                _tenKH = value; OnPropertyChanged("TenKH");
            }
        }

        private string _loaiKH = "Thường";
        public string LoaiKH
        {
            get => _loaiKH;
            set
            {
                _loaiKH = value; OnPropertyChanged("LoaiKH");
            }
        }

        private string _sdt;
        public string SDT
        {
            get => _sdt;
            set
            {
                _sdt = value; OnPropertyChanged("SDT");
            }
        }

        private string _diaChi;
        public string DiaChi
        {
            get => _diaChi;
            set
            {
                _diaChi = value; OnPropertyChanged("DiaChi");
            }
        }

        private int _diemTichLuy = 0;
        public int DiemTichLuy
        {
            get => _diemTichLuy;
            set
            {
                _diemTichLuy = value; OnPropertyChanged("DiemTichLuy");
            }
        }

        // Validation
        public string this[string columnName]
        {
            get
            {
                if (columnName == "MaKH")
                {
                    if (string.IsNullOrWhiteSpace(MaKH))
                        return "Mã khách hàng không được để trống.";
                    if (MaKH.Length > 10)
                        return "Mã khách hàng không được quá 10 ký tự.";
                }
                if (columnName == "TenKH")
                {
                    if (string.IsNullOrWhiteSpace(TenKH))
                        return "Tên khách hàng không được để trống.";
                }
                if (columnName == "SDT")
                {
                    if (string.IsNullOrWhiteSpace(SDT))
                        return "Số điện thoại không được để trống.";
                    if (SDT.Length > 15)
                        return "Số điện thoại không được quá 15 ký tự.";
                }
                return null;
            }
        }

        public string Error => "";

        public bool IsValid()
        {
            return string.IsNullOrEmpty(this["MaKH"])
                && string.IsNullOrEmpty(this["TenKH"])
                && string.IsNullOrEmpty(this["SDT"]);
        }
    }
}