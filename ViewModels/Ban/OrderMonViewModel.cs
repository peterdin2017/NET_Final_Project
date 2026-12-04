using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.Ban
{
    // Lớp bổ trợ hiển thị thông tin từng dòng món ăn trong giỏ hàng hóa đơn
    public class GioHangItem
    {
        public string MAMON
        {
            get; set;
        }
        public string TENMON
        {
            get; set;
        }
        public int SOLUONG
        {
            get; set;
        }
        public decimal DONGIA
        {
            get; set;
        }
        public decimal THANHTIEN
        {
            get
            {
                return SOLUONG * DONGIA;
            }
        }
    }

    public class OrderMonViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();
        private QuanLyBanViewModel _banVM; // Giữ tham chiếu để quay lại màn hình chính

        public string MaHD
        {
            get; set;
        }
        public string TenBan
        {
            get; set;
        }

        private ObservableCollection<LOAIMON> _danhSachLoai;
        public ObservableCollection<LOAIMON> DanhSachLoai
        {
            get
            {
                return _danhSachLoai;
            }
            set
            {
                _danhSachLoai = value; OnPropertyChanged("DanhSachLoai");
            }
        }

        private LOAIMON _selectedLoai;
        public LOAIMON SelectedLoai
        {
            get
            {
                return _selectedLoai;
            }
            set
            {
                if (_selectedLoai != value)
                {
                    _selectedLoai = value;
                    OnPropertyChanged("SelectedLoai");
                    LocDanhSachMon();
                }
            }
        }

        private ObservableCollection<MON> _danhSachMon;
        public ObservableCollection<MON> DanhSachMon
        {
            get
            {
                return _danhSachMon;
            }
            set
            {
                _danhSachMon = value; OnPropertyChanged("DanhSachMon");
            }
        }

        private ObservableCollection<GioHangItem> _gioHang;
        public ObservableCollection<GioHangItem> GioHang
        {
            get
            {
                return _gioHang;
            }
            set
            {
                _gioHang = value; OnPropertyChanged("GioHang");
            }
        }

        private decimal _tongTien;
        public decimal TongTien
        {
            get
            {
                return _tongTien;
            }
            set
            {
                _tongTien = value; OnPropertyChanged("TongTien");
            }
        }

        private decimal _giamGia;
        public decimal GiamGia
        {
            get
            {
                return _giamGia;
            }
            set
            {
                if (_giamGia != value)
                {
                    _giamGia = value;
                    OnPropertyChanged("GiamGia");
                    TinhTongTien();
                }
            }
        }

        private decimal _thucThu;
        public decimal ThucThu
        {
            get
            {
                return _thucThu;
            }
            set
            {
                _thucThu = value; OnPropertyChanged("ThucThu");
            }
        }

        private string _sdtTimKiem;
        public string SdtTimKiem
        {
            get
            {
                return _sdtTimKiem;
            }
            set
            {
                _sdtTimKiem = value; OnPropertyChanged("SdtTimKiem");
            }
        }

        private string _thongTinKhach;
        public string ThongTinKhach
        {
            get
            {
                return _thongTinKhach;
            }
            set
            {
                _thongTinKhach = value; OnPropertyChanged("ThongTinKhach"); OnPropertyChanged("DaCoKhach");
            }
        }

        public string MaKhachHang
        {
            get; set;
        }
        public bool DaCoKhach => !string.IsNullOrEmpty(MaKhachHang);

        private System.Collections.Generic.List<MON> _tatCaMon;

        // Hệ thống nút bấm chức năng trên UI
        public RelayCommand ThemMonCommand
        {
            get; set;
        }
        public RelayCommand GiamMonCommand
        {
            get; set;
        }
        public RelayCommand XoaMonCommand
        {
            get; set;
        }
        public RelayCommand ThanhToanCommand
        {
            get; set;
        }
        public RelayCommand QuayLaiCommand
        {
            get; set;
        }
        public RelayCommand TimKhachCommand
        {
            get; set;
        }
        public RelayCommand XoaKhachCommand
        {
            get; set;
        }

        //Constructor nhận vào mã hóa đơn, tên
        public OrderMonViewModel(string maHD, string tenBan, QuanLyBanViewModel banVM)
        {
            _banVM = banVM;
            MaHD = maHD;
            TenBan = tenBan;

            DanhSachLoai = new ObservableCollection<LOAIMON>();
            DanhSachMon = new ObservableCollection<MON>();
            GioHang = new ObservableCollection<GioHangItem>();
            _tatCaMon = new System.Collections.Generic.List<MON>();

            ThemMonCommand = new RelayCommand(obj => ThemMon(obj));
            GiamMonCommand = new RelayCommand(obj => GiamMon(obj));
            XoaMonCommand = new RelayCommand(obj => XoaMon(obj));
            ThanhToanCommand = new RelayCommand(obj => ThanhToan());
            QuayLaiCommand = new RelayCommand(obj => QuayLai());
            TimKhachCommand = new RelayCommand(obj => TimKhach());
            XoaKhachCommand = new RelayCommand(obj => XoaKhach());
            LocMonCommand = new RelayCommand(obj => LocTheoLoai(obj));

            LoadDuLieuTuyenTinh();
        }

        private void LoadDuLieuTuyenTinh()
        {
            try
            {
                db = new QuanLyCafeEntities();

                // 1. Load danh sách loại món
                DanhSachLoai =
                    new ObservableCollection<LOAIMON>(
                        db.LOAIMONs.ToList()
                    );

                // 2. Load danh sách món đang bán
                _tatCaMon = db.MONs
                    .Where(x => x.TRANGTHAI == "Đang bán")
                    .ToList();

                DanhSachMon =
                    new ObservableCollection<MON>(_tatCaMon);

                // 3. Load giỏ hàng
                LoadGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải thực đơn: " + ex.Message,
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        private void LoadGioHang()
        {
            GioHang.Clear();

            var data = db.CHITIETHOADONs
                .Where(x => x.MAHD == MaHD)
                .ToList();

            foreach (var item in data)
            {
                MON mon = db.MONs
                    .FirstOrDefault(x => x.MAMON == item.MAMON);

                GioHang.Add(new GioHangItem
                {
                    MAMON = item.MAMON,
                    TENMON = mon?.TENMON,
                    SOLUONG = item.SOLUONGMON,
                    DONGIA = item.DONGIA
                });
            }

            TinhTongTien();
        }

        private void LocDanhSachMon()
        {
            if (SelectedLoai == null)
                DanhSachMon = new ObservableCollection<MON>(_tatCaMon);
            else
                DanhSachMon = new ObservableCollection<MON>(_tatCaMon.Where(m => m.MALOAI == SelectedLoai.MALOAI));
        }

        private void ThemMon(object obj)
        {
            if (!(obj is MON mon))
                return;

            CHITIETHOADON ct =
                db.CHITIETHOADONs.FirstOrDefault(
                    x => x.MAHD == MaHD &&
                         x.MAMON == mon.MAMON);

            if (ct == null)
            {
                ct = new CHITIETHOADON
                {
                    MAHD = MaHD,
                    MAMON = mon.MAMON,
                    SOLUONGMON = 1,
                    DONGIA = mon.DONGIA
                };

                db.CHITIETHOADONs.Add(ct);
            }
            else
            {
                ct.SOLUONGMON++;
            }

            db.SaveChanges();

            LoadGioHang();
        }

        private void GiamMon(object obj)
        {
            if (!(obj is GioHangItem item))
                return;

            CHITIETHOADON ct =
                db.CHITIETHOADONs.FirstOrDefault(
                    x => x.MAHD == MaHD &&
                         x.MAMON == item.MAMON);

            if (ct == null)
                return;

            ct.SOLUONGMON--;

            if (ct.SOLUONGMON <= 0)
            {
                db.CHITIETHOADONs.Remove(ct);
            }

            db.SaveChanges();

            LoadGioHang();
        }

        private void XoaMon(object obj)
        {
            if (!(obj is GioHangItem item))
                return;

            CHITIETHOADON ct =
                db.CHITIETHOADONs.FirstOrDefault(
                    x => x.MAHD == MaHD &&
                         x.MAMON == item.MAMON);

            if (ct != null)
            {
                db.CHITIETHOADONs.Remove(ct);

                db.SaveChanges();
            }

            LoadGioHang();
        }

        private void TinhTongTien()
        {
            TongTien = GioHang.Sum(x => x.THANHTIEN);
            ThucThu = TongTien - GiamGia;
        }

        private void ThanhToan()
        {
            HOADON hd = db.HOADONs
                .FirstOrDefault(x => x.MAHD == MaHD);

            if (hd == null)
                return;

            hd.TRANGTHAI = "Đã thanh toán";

            BAN ban = db.BANs
                .FirstOrDefault(x => x.MABAN == hd.MABAN);

            if (ban != null)
            {
                ban.TRANGTHAI = "Trống";
            }

            db.SaveChanges();

            MessageBox.Show("Thanh toán thành công!");

            QuayLai();
        }

        private void TimKhach()
        {
            if (string.IsNullOrWhiteSpace(SdtTimKiem)) return;
            try
            {
                db = new QuanLyCafeEntities();
                var khach = db.Database.SqlQuery<KHACHHANG>("EXEC sp_TimKhachHangTheoSDT @p0", SdtTimKiem).FirstOrDefault();

                if (khach == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin khách hàng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MaKhachHang = khach.MAKH;
                ThongTinKhach = $"{khach.TENKH} | ĐT: {khach.SDT} | Hạng: {khach.LOAIKH} | Điểm: {khach.DIEMTICHLUY}";

                db.Database.ExecuteSqlCommand("EXEC sp_CapNhatKhachHangHoaDon @p0, @p1", MaHD, khach.MAKH);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void XoaKhach()
        {
            try
            {
                db = new QuanLyCafeEntities();
                db.Database.ExecuteSqlCommand("EXEC sp_CapNhatKhachHangHoaDon @p0, NULL", MaHD);

                MaKhachHang = null;
                ThongTinKhach = null;
                SdtTimKiem = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gỡ thông tin: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void QuayLai()
        {
            _banVM.LoadDanhSachBan(); // Làm mới lại trạng thái lưới bàn (Trống / Có người)
            _banVM.OrderMonVM = null;  // Gán bằng null để giao diện ẩn màn hình Order đi
        }

        //Nút lọc order món
        public RelayCommand LocMonCommand
        {
            get; set;
        }

        private void LocTheoLoai(object obj)
        {
            if (obj is LOAIMON loai)
                SelectedLoai = loai;
            else
                SelectedLoai = null; // Nút "Tất cả"
        }

    }
}