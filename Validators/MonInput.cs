using NET_Final_Project.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_Final_Project.Validators
{
    public class MonInput : BaseViewModel, IDataErrorInfo
    {
        #region Properties

        // Cờ phân biệt đang Thêm mới (false) hay Sửa (true)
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

        // Mã món — khóa chính, chỉ cho nhập khi Thêm mới; readonly khi Sửa
        private string _maMon;
        public string MaMon
        {
            get
            {
                return _maMon;
            }
            set
            {
                if (_maMon != value)
                {
                    _maMon = value;
                    OnPropertyChanged("MaMon");
                }
            }
        }

        // Tên món hiển thị trên thực đơn
        private string _tenMon;
        public string TenMon
        {
            get
            {
                return _tenMon;
            }
            set
            {
                if (_tenMon != value)
                {
                    _tenMon = value;
                    OnPropertyChanged("TenMon");
                }
            }
        }

        // Đơn giá — decimal? để có thể để trống khi chưa nhập
        private decimal? _donGia;
        public decimal? DonGia
        {
            get
            {
                return _donGia;
            }
            set
            {
                if (_donGia != value)
                {
                    _donGia = value;
                    OnPropertyChanged("DonGia");
                }
            }
        }

        // Mã loại món — khóa ngoại tham chiếu bảng LOAIMON, chọn từ ComboBox
        private string _maLoai;
        public string MaLoai
        {
            get
            {
                return _maLoai;
            }
            set
            {
                if (_maLoai != value)
                {
                    _maLoai = value;
                    OnPropertyChanged("MaLoai");
                }
            }
        }

        // Trạng thái: "Đang bán" hoặc "Ngưng bán"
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

        #endregion

        #region Validation

        // IDataErrorInfo yêu cầu property Error — trả rỗng vì validate từng field riêng bên dưới
        public string Error
        {
            get
            {
                return string.Empty;
            }
        }

        // WPF tự gọi indexer này cho từng field khi binding có ValidatesOnDataErrors=True
        public string this[string columnName]
        {
            get
            {
                if (columnName == "MaMon")
                {
                    if (string.IsNullOrWhiteSpace(MaMon))
                        return "Mã món không được để trống.";

                    if (MaMon.Length > 10)
                        return "Mã món tối đa 10 ký tự.";
                }

                if (columnName == "TenMon")
                {
                    if (string.IsNullOrWhiteSpace(TenMon))
                        return "Tên món không được để trống.";

                    if (TenMon.Length > 100)
                        return "Tên món tối đa 100 ký tự.";
                }

                if (columnName == "DonGia")
                {
                    if (DonGia == null)
                        return "Đơn giá không được để trống.";

                    if (DonGia <= 0)
                        return "Đơn giá phải lớn hơn 0.";
                }

                if (columnName == "MaLoai")
                {
                    if (string.IsNullOrWhiteSpace(MaLoai))
                        return "Vui lòng chọn loại món.";
                }

                if (columnName == "TrangThai")
                {
                    if (string.IsNullOrWhiteSpace(TrangThai))
                        return "Vui lòng chọn trạng thái.";
                }

                return null;
            }
        }

        // Gọi trước khi Add/Update — trả true nếu tất cả field đều hợp lệ
        public bool IsValid()
        {
            return string.IsNullOrEmpty(this["MaMon"]) &&
                   string.IsNullOrEmpty(this["TenMon"]) &&
                   string.IsNullOrEmpty(this["DonGia"]) &&
                   string.IsNullOrEmpty(this["MaLoai"]) &&
                   string.IsNullOrEmpty(this["TrangThai"]);
        }

        #endregion
    }
}

