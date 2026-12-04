using FinalProject.Validators.HoaDon;
using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace NET_Final_Project.ViewModels.HoaDon
{
    public class ChiTietHoaDonRow
    {
        public string TenMon
        {
            get; set;
        }
        public int SoLuong
        {
            get; set;
        }
        public decimal DonGia
        {
            get; set;
        }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public class DanhSachHoaDonViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // ─── Danh sách hóa đơn ───────────────────────────────────────────────
        private ObservableCollection<HoaDonDisplay> _danhSachHoaDon;
        public ObservableCollection<HoaDonDisplay> DanhSachHoaDon
        {
            get
            {
                return _danhSachHoaDon;
            }
            set
            {
                _danhSachHoaDon = value; OnPropertyChanged("DanhSachHoaDon");
            }
        }

        private HoaDonDisplay _selectedHoaDon;
        public HoaDonDisplay SelectedHoaDon
        {
            get
            {
                return _selectedHoaDon;
            }
            set
            {
                if (_selectedHoaDon != value)
                {
                    _selectedHoaDon = value;
                    OnPropertyChanged("SelectedHoaDon");
                    LoadChiTiet();
                }
            }
        }

        // ─── Tìm kiếm + lọc ngày ─────────────────────────────────────────────
        private string _searchText;
        public string SearchText
        {
            get
            {
                return _searchText;
            }
            set
            {
                _searchText = value; OnPropertyChanged("SearchText"); DanhSachView?.Refresh();
            }
        }

        private DateTime? _tuNgay;
        public DateTime? TuNgay
        {
            get
            {
                return _tuNgay;
            }
            set
            {
                _tuNgay = value; OnPropertyChanged("TuNgay"); DanhSachView?.Refresh();
            }
        }

        private DateTime? _denNgay;
        public DateTime? DenNgay
        {
            get
            {
                return _denNgay;
            }
            set
            {
                _denNgay = value; OnPropertyChanged("DenNgay"); DanhSachView?.Refresh();
            }
        }

        private ICollectionView _danhSachView;
        public ICollectionView DanhSachView
        {
            get
            {
                return _danhSachView;
            }
            set
            {
                _danhSachView = value; OnPropertyChanged("DanhSachView");
            }
        }

        // ─── Chi tiết hóa đơn ────────────────────────────────────────────────
        private ObservableCollection<ChiTietHoaDonRow> _chiTietList;
        public ObservableCollection<ChiTietHoaDonRow> ChiTietList
        {
            get
            {
                return _chiTietList;
            }
            set
            {
                _chiTietList = value; OnPropertyChanged("ChiTietList");
            }
        }

        private string _tenNhanVien;
        public string TenNhanVien
        {
            get
            {
                return _tenNhanVien;
            }
            set
            {
                _tenNhanVien = value; OnPropertyChanged("TenNhanVien");
            }
        }

        private decimal _tongTienThucTe;
        public decimal TongTienThucTe
        {
            get
            {
                return _tongTienThucTe;
            }
            set
            {
                _tongTienThucTe = value; OnPropertyChanged("TongTienThucTe");
            }
        }

        private Visibility _chiTietVisible = Visibility.Collapsed;
        public Visibility ChiTietVisible
        {
            get
            {
                return _chiTietVisible;
            }
            set
            {
                _chiTietVisible = value; OnPropertyChanged("ChiTietVisible");
            }
        }

        // ─── Form thêm/sửa ────────────────────────────────────────────────────
        private HoaDonInput _newHoaDon;
        public HoaDonInput NewHoaDon
        {
            get
            {
                return _newHoaDon;
            }
            set
            {
                _newHoaDon = value; OnPropertyChanged("NewHoaDon");
            }
        }

        private Visibility _isFormVisible = Visibility.Collapsed;
        public Visibility IsFormVisible
        {
            get
            {
                return _isFormVisible;
            }
            set
            {
                _isFormVisible = value; OnPropertyChanged("IsFormVisible");
            }
        }

        private string _formTitle;
        public string FormTitle
        {
            get
            {
                return _formTitle;
            }
            set
            {
                _formTitle = value; OnPropertyChanged("FormTitle");
            }
        }

        // ─── Commands ─────────────────────────────────────────────────────────
        public RelayCommand AddCommand
        {
            get; set;
        }
        public RelayCommand UpdateCommand
        {
            get; set;
        }
        public RelayCommand DeleteCommand
        {
            get; set;
        }
        public RelayCommand SaveCommand
        {
            get; set;
        }
        public RelayCommand CancelCommand
        {
            get; set;
        }
        public RelayCommand ResetFilterCommand
        {
            get; set;
        }

        // ─── Constructor ──────────────────────────────────────────────────────
        public DanhSachHoaDonViewModel()
        {
            NewHoaDon = new HoaDonInput();
            ChiTietList = new ObservableCollection<ChiTietHoaDonRow>();

            LoadData();

            AddCommand = new RelayCommand(obj => AddButton());
            UpdateCommand = new RelayCommand(obj => UpdateButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
            ResetFilterCommand = new RelayCommand(obj => ResetFilter());
        }

        // ─── Load dữ liệu bằng SP ─────────────────────────────────────────────
        private void LoadData()
        {
            db = new QuanLyCafeEntities();

            var ketQua = db.HOADONs
                .OrderByDescending(x => x.NGAYLAP)
                .Select(x => new HoaDonDisplay
                {
                    MAHD = x.MAHD,
                    NGAYLAP = x.NGAYLAP,
                    MANV = x.MANV,
                    MABAN = x.MABAN,
                    MAKH = x.MAKH,
                    TONGTIEN = x.TONGTIEN,
                    GIAMGIA = x.GIAMGIA,
                    TRANGTHAI = x.TRANGTHAI
                })
                .ToList();

            DanhSachHoaDon =
                new ObservableCollection<HoaDonDisplay>(ketQua);

            DanhSachView =
                CollectionViewSource.GetDefaultView(DanhSachHoaDon);

            DanhSachView.Filter = FilterHoaDon;
        }

        // ─── Filter ───────────────────────────────────────────────────────────
        private bool FilterHoaDon(object obj)
        {
            var hd = obj as HoaDonDisplay;

            if (hd == null)
                return false;

            if (TuNgay.HasValue &&
                hd.NGAYLAP.HasValue &&
                hd.NGAYLAP.Value.Date < TuNgay.Value.Date)
                return false;

            if (DenNgay.HasValue &&
                hd.NGAYLAP.HasValue &&
                hd.NGAYLAP.Value.Date > DenNgay.Value.Date)
                return false;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string kw = SearchText.Trim().ToLower();

                bool matchMaHD =
                    !string.IsNullOrEmpty(hd.MAHD) &&
                    hd.MAHD.ToLower().Contains(kw);

                bool matchMaNV =
                    !string.IsNullOrEmpty(hd.MANV) &&
                    hd.MANV.ToLower().Contains(kw);

                bool matchMaBan =
                    !string.IsNullOrEmpty(hd.MABAN) &&
                    hd.MABAN.ToLower().Contains(kw);

                if (!matchMaHD && !matchMaNV && !matchMaBan)
                    return false;
            }

            return true;
        }

        // ─── Load chi tiết hóa đơn được chọn ────────────────────────────────
        private void LoadChiTiet()
        {
            if (SelectedHoaDon == null || string.IsNullOrEmpty(SelectedHoaDon.MAHD))
            {
                ChiTietVisible = Visibility.Collapsed;
                return;
            }

            try
            {
                db = new QuanLyCafeEntities();

                var chiTiet = db.CHITIETHOADONs
                    .Include("MON")
                    .Where(ct => ct.MAHD == SelectedHoaDon.MAHD)
                    .ToList();

                ChiTietList = new ObservableCollection<ChiTietHoaDonRow>(
                    chiTiet.Select(ct => new ChiTietHoaDonRow
                    {
                        TenMon = ct.MON != null ? ct.MON.TENMON : ct.MAMON,
                        SoLuong = ct.SOLUONGMON,
                        DonGia = ct.DONGIA
                    })
                );

                var nv = db.NHANVIENs.FirstOrDefault(n => n.MANV == SelectedHoaDon.MANV);
                TenNhanVien = nv != null
                    ? $"{SelectedHoaDon.MANV} – {nv.HOTEN}"
                    : SelectedHoaDon.MANV;

                decimal tongTuMon = chiTiet.Sum(ct => (decimal)ct.SOLUONGMON * ct.DONGIA);
                decimal giam = SelectedHoaDon.GIAMGIA ?? 0;
                TongTienThucTe = tongTuMon - giam;

                ChiTietVisible = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetFilter()
        {
            TuNgay = null;
            DenNgay = null;
            SearchText = string.Empty;
        }

        // ─── CRUD ──────────────────────────────────────────────────────────────
        private void AddButton()
        {
            NewHoaDon = new HoaDonInput { IsEdit = false };
            IsFormVisible = Visibility.Visible;
            FormTitle = "Thêm hóa đơn";
        }

        private void UpdateButton()
        {
            if (SelectedHoaDon == null || string.IsNullOrEmpty(SelectedHoaDon.MAHD))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (SelectedHoaDon.TRANGTHAI == "Đã thanh toán")
            {
                MessageBox.Show("Không thể sửa hóa đơn đã thanh toán!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewHoaDon = new HoaDonInput
            {
                IsEdit = true,
                MaHD = SelectedHoaDon.MAHD,
                NgayLap = SelectedHoaDon.NGAYLAP,
                MaNV = SelectedHoaDon.MANV,
                MaBan = SelectedHoaDon.MABAN,
                MaKH = SelectedHoaDon.MAKH,
                GiamGia = SelectedHoaDon.GIAMGIA ?? 0,
                TrangThai = SelectedHoaDon.TRANGTHAI
            };
            IsFormVisible = Visibility.Visible;
            FormTitle = "Sửa hóa đơn";
        }

        private void DeleteButton()
        {
            if (SelectedHoaDon == null || string.IsNullOrEmpty(SelectedHoaDon.MAHD))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (SelectedHoaDon.TRANGTHAI == "Đã thanh toán")
            {
                MessageBox.Show("Không thể xóa hóa đơn đã thanh toán!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa hóa đơn {SelectedHoaDon.MAHD}?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                db = new QuanLyCafeEntities();
                var hd = db.HOADONs
                            .FirstOrDefault(x => x.MAHD == SelectedHoaDon.MAHD);

                if (hd != null)
                {
                    var ct = db.CHITIETHOADONs
                        .Where(x => x.MAHD == hd.MAHD)
                        .ToList();

                    db.CHITIETHOADONs.RemoveRange(ct);

                    db.HOADONs.Remove(hd);

                    db.SaveChanges();
                }

                ChiTietVisible = Visibility.Collapsed;
                LoadData();
                MessageBox.Show("Đã xóa hóa đơn!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton()
        {
            if (!NewHoaDon.IsValid())
            {
                MessageBox.Show("Dữ liệu không hợp lệ!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                db = new QuanLyCafeEntities();

                if (!NewHoaDon.IsEdit)
                {
                    // Kiểm tra trùng mã
                    bool trung = db.HOADONs.Any(hds => hds.MAHD == NewHoaDon.MaHD);
                    if (trung)
                    {
                        MessageBox.Show("Mã hóa đơn đã tồn tại!", "Thông báo",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Gọi SP thêm
                    HOADON hd = new HOADON
                    {
                        MAHD = NewHoaDon.MaHD,
                        MANV = NewHoaDon.MaNV,
                        MABAN = NewHoaDon.MaBan,
                        MAKH = string.IsNullOrWhiteSpace(NewHoaDon.MaKH)
                            ? null
                            : NewHoaDon.MaKH,

                        NGAYLAP = DateTime.Now,
                        GIAMGIA = NewHoaDon.GiamGia,
                        TONGTIEN = 0,
                        TRANGTHAI = "Chưa thanh toán"
                    };

                    db.HOADONs.Add(hd);

                    db.SaveChanges();
                }
                else
                {
                    // Gọi SP sửa
                    var hd = db.HOADONs
                                .FirstOrDefault(x => x.MAHD == NewHoaDon.MaHD);

                    if (hd != null)
                    {
                        hd.MABAN = NewHoaDon.MaBan;
                        hd.MAKH = NewHoaDon.MaKH;
                        hd.GIAMGIA = NewHoaDon.GiamGia;
                        hd.TRANGTHAI = NewHoaDon.TrangThai;

                        db.SaveChanges();
                    }
                }

                LoadData();
                IsFormVisible = Visibility.Collapsed;
                MessageBox.Show("Lưu thành công!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewHoaDon = new HoaDonInput();
            FormTitle = string.Empty;
        }
    }
}