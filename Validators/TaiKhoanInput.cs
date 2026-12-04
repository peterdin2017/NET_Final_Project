using System.ComponentModel;

namespace NET_Final_Project.Validators
{
    public class TaiKhoanInput : INotifyPropertyChanged
    {
        // true = đang sửa tài khoản (TENTK không cho sửa), false = thêm mới
        private bool _isEdit;
        public bool IsEdit
        {
            get => _isEdit;
            set
            {
                _isEdit = value; OnPropertyChanged(nameof(IsEdit));
            }
        }

        private string _tenTK;
        public string TenTK
        {
            get => _tenTK;
            set
            {
                _tenTK = value; OnPropertyChanged(nameof(TenTK));
            }
        }

        private string _matKhau;
        public string MatKhau
        {
            get => _matKhau;
            set
            {
                _matKhau = value; OnPropertyChanged(nameof(MatKhau));
            }
        }

        private string _xacNhanMatKhau;
        public string XacNhanMatKhau
        {
            get => _xacNhanMatKhau;
            set
            {
                _xacNhanMatKhau = value; OnPropertyChanged(nameof(XacNhanMatKhau));
            }
        }

        // Mã nhân viên được gắn tài khoản (chọn từ danh sách nhân viên chưa có tài khoản)
        private string _maNV;
        public string MaNV
        {
            get => _maNV;
            set
            {
                _maNV = value; OnPropertyChanged(nameof(MaNV));
            }
        }

        // Tên hiển thị của nhân viên (chỉ để show, không lưu DB)
        private string _hoTenNV;
        public string HoTenNV
        {
            get => _hoTenNV;
            set
            {
                _hoTenNV = value; OnPropertyChanged(nameof(HoTenNV));
            }
        }

        private string _quyen;
        public string Quyen
        {
            get => _quyen;
            set
            {
                _quyen = value; OnPropertyChanged(nameof(Quyen));
            }
        }

        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(TenTK)) return false;
            if (string.IsNullOrWhiteSpace(MatKhau)) return false;

            // Khi thêm mới bắt buộc xác nhận mật khẩu khớp
            if (!IsEdit)
            {
                if (string.IsNullOrWhiteSpace(XacNhanMatKhau)) return false;
                if (MatKhau != XacNhanMatKhau) return false;
            }
            else
            {
                // Khi sửa, nếu có nhập mật khẩu mới thì phải khớp xác nhận
                if (!string.IsNullOrWhiteSpace(MatKhau) || !string.IsNullOrWhiteSpace(XacNhanMatKhau))
                {
                    if (MatKhau != XacNhanMatKhau) return false;
                }
            }

            if (string.IsNullOrWhiteSpace(Quyen)) return false;

            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}