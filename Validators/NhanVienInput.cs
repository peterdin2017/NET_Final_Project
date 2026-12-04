using NET_Final_Project.Helpers;
using System;
using System.ComponentModel;
using System.Linq;

namespace NET_Final_Project.Validators
{
    public class NhanVienInput : BaseViewModel, IDataErrorInfo
    {
        #region Properties

        private bool _isEdit;
        public bool IsEdit
        {
            get
            {
                return _isEdit;
            }
            set
            {
                if (_isEdit != value)
                {
                    _isEdit = value;
                    OnPropertyChanged("IsEdit");
                }
            }
        }

        private string _maNV;
        public string MaNV
        {
            get
            {
                return _maNV;
            }
            set
            {
                if (_maNV != value)
                {
                    _maNV = value;
                    OnPropertyChanged("MaNV");
                }
            }
        }

        private string _hoTen;
        public string HoTen
        {
            get
            {
                return _hoTen;
            }
            set
            {
                if (_hoTen != value)
                {
                    _hoTen = value;
                    OnPropertyChanged("HoTen");
                }
            }
        }

        private DateTime? _ngaySinh;
        public DateTime? NgaySinh
        {
            get
            {
                return _ngaySinh;
            }
            set
            {
                if (_ngaySinh != value)
                {
                    _ngaySinh = value;
                    OnPropertyChanged("NgaySinh");
                }
            }
        }

        private string _sdt;
        public string SDT
        {
            get
            {
                return _sdt;
            }
            set
            {
                if (_sdt != value)
                {
                    _sdt = value;
                    OnPropertyChanged("SDT");
                }
            }
        }

        private DateTime? _ngayVaoLam;
        public DateTime? NgayVaoLam
        {
            get
            {
                return _ngayVaoLam;
            }
            set
            {
                if (_ngayVaoLam != value)
                {
                    _ngayVaoLam = value;
                    OnPropertyChanged("NgayVaoLam");
                }
            }
        }

        private string _chucVu;
        public string ChucVu
        {
            get
            {
                return _chucVu;
            }
            set
            {
                if (_chucVu != value)
                {
                    _chucVu = value;
                    OnPropertyChanged("ChucVu");
                }
            }
        }

        private string _trangThai;
        public string TrangThai
        {
            get
            {
                return _trangThai;
            }
            set
            {
                if (_trangThai != value)
                {
                    _trangThai = value;
                    OnPropertyChanged("TrangThai");
                }
            }
        }

        private decimal? _luongCoBan;
        public decimal? LuongCoBan
        {
            get
            {
                return _luongCoBan;
            }
            set
            {
                if (_luongCoBan != value)
                {
                    _luongCoBan = value;
                    OnPropertyChanged("LuongCoBan");
                }
            }
        }

        private double? _heSoLuong;
        public double? HeSoLuong
        {
            get
            {
                return _heSoLuong;
            }
            set
            {
                if (_heSoLuong != value)
                {
                    _heSoLuong = value;
                    OnPropertyChanged("HeSoLuong");
                }
            }
        }

        private decimal? _phuCap;
        public decimal? PhuCap
        {
            get
            {
                return _phuCap;
            }
            set
            {
                if (_phuCap != value)
                {
                    _phuCap = value;
                    OnPropertyChanged("PhuCap");
                }
            }
        }

        private string _anhThe;
        public string AnhThe
        {
            get
            {
                return _anhThe;
            }
            set
            {
                if (_anhThe != value)
                {
                    _anhThe = value;
                    OnPropertyChanged("AnhThe");
                }
            }
        }

        #endregion

        #region Validation

        public string Error
        {
            get
            {
                return string.Empty;
            }
        }

        public string this[string columnName]
        {
            get
            {
                if (columnName == "MaNV")
                {
                    if (string.IsNullOrWhiteSpace(MaNV))
                        return "Mã nhân viên không được để trống.";

                    if (MaNV.Length > 10)
                        return "Mã nhân viên tối đa 10 ký tự.";
                }

                if (columnName == "HoTen")
                {
                    if (string.IsNullOrWhiteSpace(HoTen))
                        return "Họ tên không được để trống.";

                    if (HoTen.Length > 100)
                        return "Họ tên tối đa 100 ký tự.";
                }

                if (columnName == "NgaySinh")
                {
                    if (NgaySinh == null)
                        return "Vui lòng chọn ngày sinh.";

                    if (NgaySinh > DateTime.Now)
                        return "Ngày sinh không hợp lệ.";
                }

                if (columnName == "SDT")
                {
                    if (string.IsNullOrWhiteSpace(SDT))
                        return "Số điện thoại không được để trống.";

                    if (SDT.Length > 15)
                        return "Số điện thoại tối đa 15 ký tự.";

                    if (!SDT.All(char.IsDigit))
                        return "Số điện thoại chỉ được chứa số.";
                }

                if (columnName == "NgayVaoLam")
                {
                    if (NgayVaoLam == null)
                        return "Vui lòng chọn ngày vào làm.";

                    if (NgayVaoLam > DateTime.Now)
                        return "Ngày vào làm không hợp lệ.";

                    if (NgaySinh != null && NgayVaoLam < NgaySinh)
                        return "Ngày vào làm phải sau ngày sinh.";
                }

                if (columnName == "ChucVu")
                {
                    if (string.IsNullOrWhiteSpace(ChucVu))
                        return "Vui lòng chọn chức vụ.";
                }

                if (columnName == "TrangThai")
                {
                    if (string.IsNullOrWhiteSpace(TrangThai))
                        return "Vui lòng chọn trạng thái.";
                }

                if (columnName == "LuongCoBan")
                {
                    if (LuongCoBan != null && LuongCoBan < 0)
                        return "Lương cơ bản phải lớn hơn 0.";
                }

                if (columnName == "HeSoLuong")
                {
                    if (HeSoLuong != null && HeSoLuong <= 0)
                        return "Hệ số lương phải lớn hơn 0.";
                }

                if (columnName == "PhuCap")
                {
                    if (PhuCap != null && PhuCap < 0)
                        return "Phụ cấp không được âm.";
                }

                if (columnName == "AnhThe")
                {
                    if (string.IsNullOrWhiteSpace(AnhThe))
                        return "Vui lòng chọn ảnh thẻ.";
                }
                return null;
            }
        }

        public bool IsValid()
        {
            return string.IsNullOrEmpty(this["MaNV"]) &&
                   string.IsNullOrEmpty(this["HoTen"]) &&
                   string.IsNullOrEmpty(this["NgaySinh"]) &&
                   string.IsNullOrEmpty(this["SDT"]) &&
                   string.IsNullOrEmpty(this["NgayVaoLam"]) &&
                   string.IsNullOrEmpty(this["ChucVu"]) &&
                   string.IsNullOrEmpty(this["TrangThai"]) &&
                   string.IsNullOrEmpty(this["LuongCoBan"]) &&
                   string.IsNullOrEmpty(this["HeSoLuong"]) &&
                   string.IsNullOrEmpty(this["PhuCap"]) &&
                   string.IsNullOrEmpty(this["AnhThe"]);
        }

        #endregion
    }
}
