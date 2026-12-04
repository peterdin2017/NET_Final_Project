using NET_Final_Project.Helpers;

namespace NET_Final_Project.Validators
{
    public class NhaCungCapInput : BaseViewModel
    {
        private bool _isEdit;
        public bool IsEdit
        {
            get
            {
                return _isEdit;
            }
            set
            {
                _isEdit = value; OnPropertyChanged("IsEdit");
            }
        }

        private string _maNCC;
        public string MaNCC
        {
            get
            {
                return _maNCC;
            }
            set
            {
                _maNCC = value; OnPropertyChanged("MaNCC");
            }
        }

        private string _tenNCC;
        public string TenNCC
        {
            get
            {
                return _tenNCC;
            }
            set
            {
                _tenNCC = value; OnPropertyChanged("TenNCC");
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
                _sdt = value; OnPropertyChanged("SDT");
            }
        }

        private string _diaChi;
        public string DiaChi
        {
            get
            {
                return _diaChi;
            }
            set
            {
                _diaChi = value; OnPropertyChanged("DiaChi");
            }
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(MaNCC)
                && !string.IsNullOrWhiteSpace(TenNCC);
        }
    }
}