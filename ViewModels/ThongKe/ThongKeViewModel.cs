using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.ThongKe
{
    // ─── Model kết quả SP ─────────────────────────────────────────────────────

    public class DoanhThuRow
    {
        public DateTime? Ngay
        {
            get; set;
        }
        public int SoHoaDon
        {
            get; set;
        }
        public decimal DoanhThu
        {
            get; set;
        }

        // Dùng cho thống kê theo tháng
        public int Thang
        {
            get; set;
        }
    }

    public class TopMonRow
    {
        public string MaMon
        {
            get; set;
        }
        public string TenMon
        {
            get; set;
        }
        public string TenLoai
        {
            get; set;
        }
        public int TongSoLuong
        {
            get; set;
        }
        public decimal DoanhThu
        {
            get; set;
        }
    }

    public class TonKhoRow
    {
        public string MANL
        {
            get; set;
        }
        public string TENNL
        {
            get; set;
        }
        public string DVT
        {
            get; set;
        }
        public double SOLUONGTON
        {
            get; set;
        }
        public string TrangThai
        {
            get; set;
        }
    }

    public class KhachHangThongKeRow
    {
        public string LoaiKH
        {
            get; set;
        }
        public int SoLuong
        {
            get; set;
        }
        public double DiemTBinh
        {
            get; set;
        }
        public int DiemCaoNhat
        {
            get; set;
        }
        public int TongDiem
        {
            get; set;
        }
    }

    public class NhapKhoRow
    {
        public int Thang
        {
            get; set;
        }
        public int SoPhieuNhap
        {
            get; set;
        }
        public decimal TongChiPhi
        {
            get; set;
        }
    }


    // ─── ViewModel ────────────────────────────────────────────────────────────

    public class ThongKeViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // ── Tab đang chọn ──────────────────────────────────────────────────────
        private int _selectedTab = 0;
        public int SelectedTab
        {
            get => _selectedTab;
            set
            {
                _selectedTab = value; OnPropertyChanged("SelectedTab");
            }
        }

        public bool IsTheoThang
        {
            get => !XemTheoNgay;
            set
            {
                XemTheoNgay = !value;
                OnPropertyChanged("IsTheoThang");
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // 1. DOANH THU
        // ══════════════════════════════════════════════════════════════════════

        private int _thangDT = DateTime.Now.Month;
        public int ThangDT
        {
            get => _thangDT;
            set
            {
                _thangDT = value; OnPropertyChanged("ThangDT");
            }
        }

        private int _namDT = DateTime.Now.Year;
        public int NamDT
        {
            get => _namDT;
            set
            {
                _namDT = value; OnPropertyChanged("NamDT");
            }
        }

        private bool _xemTheoNgay = true;
        public bool XemTheoNgay
        {
            get => _xemTheoNgay;
            set
            {
                _xemTheoNgay = value; OnPropertyChanged("XemTheoNgay");
            }
        }

        private ObservableCollection<DoanhThuRow> _doanhThuList;
        public ObservableCollection<DoanhThuRow> DoanhThuList
        {
            get => _doanhThuList;
            set
            {
                _doanhThuList = value; OnPropertyChanged("DoanhThuList"); OnPropertyChanged("TongDoanhThu");
            }
        }

        public decimal TongDoanhThu =>
            DoanhThuList?.Sum(d => d.DoanhThu) ?? 0;

        public int TongHoaDon =>
            DoanhThuList?.Sum(d => d.SoHoaDon) ?? 0;

        // 2. TOP MÓN BÁN CHẠY

        private DateTime _tuNgayMon = DateTime.Now.AddMonths(-1);
        public DateTime TuNgayMon
        {
            get => _tuNgayMon;
            set
            {
                _tuNgayMon = value; OnPropertyChanged("TuNgayMon");
            }
        }

        private DateTime _denNgayMon = DateTime.Now;
        public DateTime DenNgayMon
        {
            get => _denNgayMon;
            set
            {
                _denNgayMon = value; OnPropertyChanged("DenNgayMon");
            }
        }

        private int _topN = 10;
        public int TopN
        {
            get => _topN;
            set
            {
                _topN = value; OnPropertyChanged("TopN");
            }
        }

        private ObservableCollection<TopMonRow> _topMonList;
        public ObservableCollection<TopMonRow> TopMonList
        {
            get => _topMonList;
            set
            {
                _topMonList = value; OnPropertyChanged("TopMonList");
            }
        }

        // 3. TỒN KHO
        private ObservableCollection<TonKhoRow> _tonKhoList;
        public ObservableCollection<TonKhoRow> TonKhoList
        {
            get => _tonKhoList;
            set
            {
                _tonKhoList = value;
                OnPropertyChanged("TonKhoList");
                OnPropertyChanged("SoMatHangHetHang");
                OnPropertyChanged("SoMatHangSapHet");
            }
        }

        public int SoMatHangHetHang => TonKhoList?.Count(t => t.TrangThai == "Hết hàng") ?? 0;
        public int SoMatHangSapHet => TonKhoList?.Count(t => t.TrangThai == "Sắp hết") ?? 0;

        // 4. KHÁCH HÀNG
        private ObservableCollection<KhachHangThongKeRow> _khachHangTKList;
        public ObservableCollection<KhachHangThongKeRow> KhachHangTKList
        {
            get => _khachHangTKList;
            set
            {
                _khachHangTKList = value; OnPropertyChanged("KhachHangTKList");
            }
        }

        // 5. NHẬP KHO

        private int _namNhapKho = DateTime.Now.Year;
        public int NamNhapKho
        {
            get => _namNhapKho;
            set
            {
                _namNhapKho = value; OnPropertyChanged("NamNhapKho");
            }
        }

        private ObservableCollection<NhapKhoRow> _nhapKhoList;
        public ObservableCollection<NhapKhoRow> NhapKhoList
        {
            get => _nhapKhoList;
            set
            {
                _nhapKhoList = value; OnPropertyChanged("NhapKhoList"); OnPropertyChanged("TongChiPhiNhapKho");
            }
        }

        public decimal TongChiPhiNhapKho =>
            NhapKhoList?.Sum(n => n.TongChiPhi) ?? 0;

        // ─── Commands ─────────────────────────────────────────────────────────
        public RelayCommand XemDoanhThuCommand
        {
            get; set;
        }
        public RelayCommand XemTopMonCommand
        {
            get; set;
        }
        public RelayCommand XemTonKhoCommand
        {
            get; set;
        }
        public RelayCommand XemKhachHangCommand
        {
            get; set;
        }
        public RelayCommand XemNhapKhoCommand
        {
            get; set;
        }

        public ThongKeViewModel()
        {
            DoanhThuList = new ObservableCollection<DoanhThuRow>();
            TopMonList = new ObservableCollection<TopMonRow>();
            TonKhoList = new ObservableCollection<TonKhoRow>();
            KhachHangTKList = new ObservableCollection<KhachHangThongKeRow>();
            NhapKhoList = new ObservableCollection<NhapKhoRow>();

            XemDoanhThuCommand = new RelayCommand(obj => LoadDoanhThu());
            XemTopMonCommand = new RelayCommand(obj => LoadTopMon());
            XemTonKhoCommand = new RelayCommand(obj => LoadTonKho());
            XemKhachHangCommand = new RelayCommand(obj => LoadKhachHang());
            XemNhapKhoCommand = new RelayCommand(obj => LoadNhapKho());

            // Load mặc định
            LoadDoanhThu();
            LoadTopMon();
            LoadTonKho();
            LoadKhachHang();
            LoadNhapKho();
        }

        // ─── Load doanh thu ───────────────────────────────────────────────────
        private void LoadDoanhThu()
        {
            try
            {

                db = new QuanLyCafeEntities();

                if (XemTheoNgay)
                {
                    var data = db.HOADONs
                        .Where(h =>
                            h.TRANGTHAI == "Đã thanh toán" &&
                            h.NGAYLAP.HasValue &&
                            h.NGAYLAP.Value.Month == ThangDT &&
                            h.NGAYLAP.Value.Year == NamDT)

                        .GroupBy(h => new
                        {
                            Year = h.NGAYLAP.Value.Year,
                            Month = h.NGAYLAP.Value.Month,
                            Day = h.NGAYLAP.Value.Day
                        })

                        .Select(g => new
                        {
                            g.Key.Year,
                            g.Key.Month,
                            g.Key.Day,

                            SoHoaDon = g.Count(),

                            DoanhThu = g.Sum(x =>
                                (x.TONGTIEN ?? 0)
                              - (x.GIAMGIA ?? 0))
                        })
                        .ToList();

                    DoanhThuList =
                        new ObservableCollection<DoanhThuRow>(
                            data.Select(x => new DoanhThuRow
                            {
                                Ngay = new DateTime(
                                    x.Year,
                                    x.Month,
                                    x.Day),

                                SoHoaDon = x.SoHoaDon,
                                DoanhThu = x.DoanhThu
                            })
                        );
                }
                else
                {
                    var data = db.HOADONs
                        .Where(h =>
                            h.TRANGTHAI == "Đã thanh toán" &&
                            h.NGAYLAP.HasValue &&
                            h.NGAYLAP.Value.Year == NamDT)

                        .GroupBy(h => h.NGAYLAP.Value.Month)

                        .Select(g => new DoanhThuRow
                        {
                            Thang = g.Key,
                            SoHoaDon = g.Count(),
                            DoanhThu = g.Sum(x =>
                                (x.TONGTIEN ?? 0)
                              - (x.GIAMGIA ?? 0))
                        })
                        .ToList();

                    DoanhThuList =
                        new ObservableCollection<DoanhThuRow>(data);
                }

                OnPropertyChanged("TongDoanhThu");
                OnPropertyChanged("TongHoaDon");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải doanh thu: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load top món bán chạy ────────────────────────────────────────────
        private void LoadTopMon()
        {
            try
            {
                db = new QuanLyCafeEntities();
                var data = db.CHITIETHOADONs
                    .Where(ct =>
                        ct.HOADON.NGAYLAP >= TuNgayMon &&
                        ct.HOADON.NGAYLAP <= DenNgayMon)
                    .GroupBy(ct => new
                    {
                        ct.MAMON,
                        ct.MON.TENMON,
                        ct.MON.LOAIMON.TENLOAI
                    })
                    .Select(g => new TopMonRow
                    {
                        MaMon = g.Key.MAMON,
                        TenMon = g.Key.TENMON,
                        TenLoai = g.Key.TENLOAI,
                        TongSoLuong = g.Sum(x => x.SOLUONGMON),
                        DoanhThu = g.Sum(x =>
                            x.SOLUONGMON * x.DONGIA)
                    })
                    .OrderByDescending(x => x.TongSoLuong)
                    .Take(TopN)
                    .ToList();
                TopMonList = new ObservableCollection<TopMonRow>(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải top món: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load tồn kho ─────────────────────────────────────────────────────
        private void LoadTonKho()
        {
            try
            {
                db = new QuanLyCafeEntities();

                var data = db.NGUYENLIEUx
                    .ToList()
                    .Select(nl => new TonKhoRow
                    {
                        MANL = nl.MANL,
                        TENNL = nl.TENNL,
                        DVT = nl.DVT,

                        SOLUONGTON = (nl.SOLUONGTON ?? 0),

                        TrangThai =
                            (nl.SOLUONGTON ?? 0) <= 0
                            ? "Hết hàng"
                            : (nl.SOLUONGTON ?? 0) <= 10
                                ? "Sắp hết"
                                : "Còn hàng"
                    })
                    .ToList();

                TonKhoList = new ObservableCollection<TonKhoRow>(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải tồn kho: " + ex.Message);
            }
        }

        // ─── Load thống kê khách hàng ─────────────────────────────────────────
        private void LoadKhachHang()
        {
            try
            {
                db = new QuanLyCafeEntities();
                var data = db.KHACHHANGs
                    .GroupBy(k => k.LOAIKH)
                    .Select(g => new KhachHangThongKeRow
                    {
                        LoaiKH = g.Key,
                        SoLuong = g.Count(),
                        DiemTBinh = g.Average(x => x.DIEMTICHLUY ?? 0),

                        DiemCaoNhat = g.Max(x => x.DIEMTICHLUY ?? 0),

                        TongDiem = g.Sum(x => x.DIEMTICHLUY ?? 0)
                    })
                    .ToList();
                KhachHangTKList = new ObservableCollection<KhachHangThongKeRow>(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê KH: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load nhập kho ────────────────────────────────────────────────────
        private void LoadNhapKho()
        {
            try
            {
                db = new QuanLyCafeEntities();
                var data = db.PHIEUNHAPs
                    .Where(p =>
                        p.NGAYNHAP.HasValue &&
                        p.NGAYNHAP.Value.Year == NamNhapKho)

                    .GroupBy(p => p.NGAYNHAP.Value.Month)
                    .Select(g => new NhapKhoRow
                    {
                        Thang = g.Key,
                        SoPhieuNhap = g.Count(),
                        TongChiPhi =
                            g.Sum(x => x.TONGTIEN ?? 0)
                    })
                    .OrderBy(x => x.Thang)
                    .ToList();
                NhapKhoList = new ObservableCollection<NhapKhoRow>(data);
                OnPropertyChanged("TongChiPhiNhapKho");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhập kho: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
