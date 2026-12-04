using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace NET_Final_Project.Validators
{
    public class ChiTietNhapDong : BaseViewModel
    {
        public string MaNL
        {
            get; set;
        }
        public string TenNL
        {
            get; set;
        }
        public string DVT
        {
            get; set;
        }

        private double _soLuong;
        public double SoLuong
        {
            get
            {
                return _soLuong;
            }
            set
            {
                _soLuong = value; OnPropertyChanged("SoLuong"); OnPropertyChanged("ThanhTien");
            }
        }

        private decimal _donGia;
        public decimal DonGia
        {
            get
            {
                return _donGia;
            }
            set
            {
                _donGia = value; OnPropertyChanged("DonGia"); OnPropertyChanged("ThanhTien");
            }
        }

        public decimal ThanhTien => (decimal)SoLuong * DonGia;
    }

    public class PhieuNhapInput : BaseViewModel   // ← đổi tên từ PhieuNhapInputViewModel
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

        private string _maPN;
        public string MaPN
        {
            get
            {
                return _maPN;
            }
            set
            {
                _maPN = value; OnPropertyChanged("MaPN");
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
                _maNV = value; OnPropertyChanged("MaNV");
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

        private DateTime? _ngayNhap;
        public DateTime? NgayNhap
        {
            get
            {
                return _ngayNhap;
            }
            set
            {
                _ngayNhap = value; OnPropertyChanged("NgayNhap");
            }
        }

        private ObservableCollection<ChiTietNhapDong> _danhSachChiTiet;
        public ObservableCollection<ChiTietNhapDong> DanhSachChiTiet
        {
            get
            {
                return _danhSachChiTiet;
            }
            set
            {
                _danhSachChiTiet = value; OnPropertyChanged("DanhSachChiTiet");
            }
        }

        private NGUYENLIEU _selectedNguyenLieu;
        public NGUYENLIEU SelectedNguyenLieu
        {
            get
            {
                return _selectedNguyenLieu;
            }
            set
            {
                _selectedNguyenLieu = value; OnPropertyChanged("SelectedNguyenLieu");
            }
        }

        private double _soLuongNhap;
        public double SoLuongNhap
        {
            get
            {
                return _soLuongNhap;
            }
            set
            {
                _soLuongNhap = value; OnPropertyChanged("SoLuongNhap");
            }
        }

        private decimal _donGiaNhap;
        public decimal DonGiaNhap
        {
            get
            {
                return _donGiaNhap;
            }
            set
            {
                _donGiaNhap = value; OnPropertyChanged("DonGiaNhap");
            }
        }

        public decimal TongTien
        {
            get
            {
                if (DanhSachChiTiet == null) return 0;
                return DanhSachChiTiet.Sum(d => d.ThanhTien);
            }
        }

        // ✅ Thêm method này để ViewModel bên ngoài có thể notify
        public void NotifyTongTien()
        {
            OnPropertyChanged("TongTien");
        }

        public PhieuNhapInput()
        {
            DanhSachChiTiet = new ObservableCollection<ChiTietNhapDong>();
            NgayNhap = DateTime.Now;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(MaPN)
                && !string.IsNullOrWhiteSpace(MaNV);
        }
    }
}