using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.TrangChu
{
    // Class chứa dữ liệu doanh thu từng ngày
    public class DoanhThuNgayItem
    {
        public string Ngay
        {
            get; set;
        }
        public decimal DoanhThu
        {
            get; set;
        }
    }

    public class TrangChuViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db;

        // Lời chào
        private string _tenChao;
        public string TenChao
        {
            get => _tenChao;
            set
            {
                if (_tenChao != value) { _tenChao = value; OnPropertyChanged("TenChao"); }
            }
        }

        // Doanh thu hôm nay
        private decimal _doanhThuHomNay;
        public decimal DoanhThuHomNay
        {
            get => _doanhThuHomNay;
            set
            {
                if (_doanhThuHomNay != value) { _doanhThuHomNay = value; OnPropertyChanged("DoanhThuHomNay"); }
            }
        }

        // Tổng hóa đơn hôm nay
        private int _tongHoaDonHomNay;
        public int TongHoaDonHomNay
        {
            get => _tongHoaDonHomNay;
            set
            {
                if (_tongHoaDonHomNay != value) { _tongHoaDonHomNay = value; OnPropertyChanged("TongHoaDonHomNay"); }
            }
        }

        // Tổng nhân viên đang làm
        private int _tongNhanVien;
        public int TongNhanVien
        {
            get => _tongNhanVien;
            set
            {
                if (_tongNhanVien != value) { _tongNhanVien = value; OnPropertyChanged("TongNhanVien"); }
            }
        }

        // Tổng món đang bán
        private int _tongMon;
        public int TongMon
        {
            get => _tongMon;
            set
            {
                if (_tongMon != value) { _tongMon = value; OnPropertyChanged("TongMon"); }
            }
        }

        // Danh sách doanh thu 7 ngày gần nhất
        private ObservableCollection<DoanhThuNgayItem> _danhSachDoanhThu;
        public ObservableCollection<DoanhThuNgayItem> DanhSachDoanhThu
        {
            get => _danhSachDoanhThu;
            set
            {
                if (_danhSachDoanhThu != value) { _danhSachDoanhThu = value; OnPropertyChanged("DanhSachDoanhThu"); }
            }
        }

        // Constructor
        public TrangChuViewModel()
        {
            DanhSachDoanhThu = new ObservableCollection<DoanhThuNgayItem>();
            TenChao = "Xin chào, " + CurrentUser.Username + "!";
            LoadThongKe();
        }

        // Load thống kê
        private void LoadThongKe()
        {
            try
            {
                // Chỉ khởi tạo db 1 lần duy nhất để tránh xung đột kết nối
                db = new QuanLyCafeEntities();
                DateTime homNay = DateTime.Today;

                // 1. Tính doanh thu hôm nay (Kiểm tra HasValue an toàn)
                decimal doanhThuHomNay = 0;
                var danhSachHoaDonHomNay = db.HOADONs.ToList();

                foreach (HOADON hd in danhSachHoaDonHomNay)
                {
                    if (hd.TRANGTHAI == "Đã thanh toán" && hd.NGAYLAP.HasValue)
                    {
                        DateTime ngayLap = hd.NGAYLAP.Value;

                        if (ngayLap.Date == homNay.Date)
                        {
                            // Nếu TONGTIEN bị null thì cộng thêm 0 để chống lỗi Nullable
                            doanhThuHomNay += hd.TONGTIEN ?? 0;
                        }
                    }
                }
                DoanhThuHomNay = doanhThuHomNay;

                // 2. Tổng hóa đơn hôm nay (Dùng HasValue để lọc an toàn trước khi so sánh)
                TongHoaDonHomNay = db.HOADONs.Count(hd =>
                    hd.NGAYLAP.HasValue &&
                    hd.NGAYLAP.Value.Day == homNay.Day &&
                    hd.NGAYLAP.Value.Month == homNay.Month &&
                    hd.NGAYLAP.Value.Year == homNay.Year
                );

                // 3. Tổng nhân viên đang làm
                TongNhanVien = db.NHANVIENs.Count(nv => nv.TRANGTHAI == "Đang làm");

                // 4. Tổng món đang bán
                TongMon = db.MONs.Count(mon => mon.TRANGTHAI == "Đang bán");

                // 5. Doanh thu 7 ngày gần nhất
                DanhSachDoanhThu.Clear();

                var danhSachHoaDon7Ngay = db.HOADONs
                        .Where(hd => hd.TRANGTHAI == "Đã thanh toán" && hd.NGAYLAP.HasValue)
                        .ToList();

                for (int i = 6; i >= 0; i--)
                {
                    DateTime ngay = DateTime.Today.AddDays(-i);
                    decimal doanhThu7Ngay = 0;

                    foreach (HOADON hd in danhSachHoaDon7Ngay)
                    {
                        if (hd.NGAYLAP.Value.Date == ngay.Date)
                        {
                            doanhThu7Ngay += hd.TONGTIEN ?? 0;
                        }
                    }

                    DanhSachDoanhThu.Add(new DoanhThuNgayItem
                    {
                        Ngay = ngay.ToString("dd/MM"),
                        DoanhThu = doanhThu7Ngay
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải thống kê trang chủ: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}