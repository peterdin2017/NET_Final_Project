using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.NhanVien
{
    public class NhanVienSimple
    {
        public string MANV
        {
            get; set;
        }
        public string HOTEN
        {
            get; set;
        }
    }

    public class CaLamSimple
    {
        public string MACA
        {
            get; set;
        }
        public string TENCA
        {
            get; set;
        }
        public TimeSpan? GIODB
        {
            get; set;
        }
        public TimeSpan? GIOKT
        {
            get; set;
        }
    }

    public class NhanVienLichItem
    {
        public string MANV
        {
            get; set;
        }
        public string HOTEN
        {
            get; set;
        }
        public string Thu2
        {
            get; set;
        }
        public string Thu3
        {
            get; set;
        }
        public string Thu4
        {
            get; set;
        }
        public string Thu5
        {
            get; set;
        }
        public string Thu6
        {
            get; set;
        }
        public string Thu7
        {
            get; set;
        }
        public string ChuNhat
        {
            get; set;
        }
    }

    public class PhanCongViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();
        
        //Property
        private DateTime _ngayBatDauTuan;
        public DateTime NgayBatDauTuan
        {
            get
            {
                return _ngayBatDauTuan;
            }
            set
            {
                if (_ngayBatDauTuan != value)
                {
                    _ngayBatDauTuan = value;
                    OnPropertyChanged("NgayBatDauTuan");
                    OnPropertyChanged("TieuDeTuan");
                }
            }
        }

        public string TieuDeTuan
        {
            get
            {
                //Tính toán ngày kết thúc tuần (cộng thêm 6 ngày)
                DateTime ngayKetThucTuan = NgayBatDauTuan.AddDays(6);

                //Định dạng chuỗi rõ ràng, tường minh
                return $"Tuần: {NgayBatDauTuan:dd/MM/yyyy} - {ngayKetThucTuan:dd/MM/yyyy}";
            }
        }

        private ObservableCollection<NhanVienSimple> _danhSachNV;
        public ObservableCollection<NhanVienSimple> DanhSachNV
        {
            get
            {
                return _danhSachNV;
            }
            set
            {
                _danhSachNV = value; OnPropertyChanged("DanhSachNV");
            }
        }

        private NhanVienSimple _selectedNV;
        public NhanVienSimple SelectedNV
        {
            get
            {
                return _selectedNV;
            }
            set
            {
                _selectedNV = value; OnPropertyChanged("SelectedNV");
            }
        }

        private ObservableCollection<CaLamSimple> _danhSachCa;
        public ObservableCollection<CaLamSimple> DanhSachCa
        {
            get
            {
                return _danhSachCa;
            }
            set
            {
                _danhSachCa = value; OnPropertyChanged("DanhSachCa");
            }
        }

        private CaLamSimple _selectedCa;
        public CaLamSimple SelectedCa
        {
            get
            {
                return _selectedCa;
            }
            set
            {
                _selectedCa = value; OnPropertyChanged("SelectedCa");
            }
        }

        private DateTime _ngayDuocChon = DateTime.Today;
        public DateTime NgayDuocChon
        {
            get
            {
                return _ngayDuocChon;
            }
            set
            {
                _ngayDuocChon = value; OnPropertyChanged("NgayDuocChon");
            }
        }

        private ObservableCollection<NhanVienLichItem> _lichTuan;
        public ObservableCollection<NhanVienLichItem> LichTuan
        {
            get
            {
                return _lichTuan;
            }
            set
            {
                _lichTuan = value; OnPropertyChanged("LichTuan");
            }
        }


        public string NgayThu2
        {
            get
            {
                return "Thứ 2\n" + NgayBatDauTuan.ToString("dd/MM");
            }
        }

        public string NgayThu3
        {
            get
            {
                return "Thứ 3\n" + NgayBatDauTuan.AddDays(1).ToString("dd/MM");
            }
        }

        public string NgayThu4
        {
            get
            {
                return "Thứ 4\n" + NgayBatDauTuan.AddDays(2).ToString("dd/MM");
            }
        }

        public string NgayThu5
        {
            get
            {
                return "Thứ 5\n" + NgayBatDauTuan.AddDays(3).ToString("dd/MM");
            }
        }

        public string NgayThu6
        {
            get
            {
                return "Thứ 6\n" + NgayBatDauTuan.AddDays(4).ToString("dd/MM");
            }
        }

        public string NgayThu7
        {
            get
            {
                return "Thứ 7\n" + NgayBatDauTuan.AddDays(5).ToString("dd/MM");
            }
        }

        public string NgayChuNhat
        {
            get
            {
                return "CN\n" + NgayBatDauTuan.AddDays(6).ToString("dd/MM");
            }
        }

        public RelayCommand TuanTruocCommand
        {
            get; set;
        }
        public RelayCommand TuanSauCommand
        {
            get; set;
        }
        public RelayCommand ThemPhanCongCommand
        {
            get; set;
        }
        public RelayCommand XoaPhanCongCommand
        {
            get; set;
        }

        //Constructor
        public PhanCongViewModel()
        {
            // Tính thứ 2 đầu tuần hiện tại
            var today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            NgayBatDauTuan = today.AddDays(-diff);

            DanhSachNV = new ObservableCollection<NhanVienSimple>();
            DanhSachCa = new ObservableCollection<CaLamSimple>();
            LichTuan = new ObservableCollection<NhanVienLichItem>();

            TuanTruocCommand = new RelayCommand(obj => ChuyenTuan(-7));
            TuanSauCommand = new RelayCommand(obj => ChuyenTuan(7));
            ThemPhanCongCommand = new RelayCommand(obj => ThemPhanCong());
            XoaPhanCongCommand = new RelayCommand(obj => XoaPhanCong(obj));

            LoadDuLieu();
        }

        //Load dữ liệu
        private void LoadDuLieu()
        {
            try
            {
                db = new QuanLyCafeEntities();

                // Lấy danh sách nhân viên đang làm việc
                DanhSachNV.Clear();
                var dsNV = db.NHANVIENs
                    .Where(nv => nv.TRANGTHAI == "Đang làm")
                    .ToList();
                foreach (var nv in dsNV)
                {
                    DanhSachNV.Add(new NhanVienSimple
                    {
                        MANV = nv.MANV,
                        HOTEN = nv.HOTEN
                    });
                }

                // Lấy danh sách ca làm việc
                DanhSachCa.Clear();
                var dsCa = db.CALAMs.ToList();
                foreach (var ca in dsCa)
                {
                    DanhSachCa.Add(new CaLamSimple
                    {
                        MACA = ca.MACA,
                        TENCA = ca.TENCA,
                        GIODB = ca.GIODB,
                        GIOKT = ca.GIOKT
                    });
                }

                LoadLichTuan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadLichTuan()
        {
            try
            {
                db = new QuanLyCafeEntities();
                DateTime ngayKetThuc = NgayBatDauTuan.AddDays(6);

                // Lấy tất cả phân công trong tuần
                var dsPhanCong = db.PHANCONGCAs
                    .Where(pc => pc.NGAYLAM >= NgayBatDauTuan && pc.NGAYLAM <= ngayKetThuc)
                    .ToList();

                LichTuan.Clear();

                // Nhóm theo mã nhân viên (lấy danh sách mã NV duy nhất trong tuần này)
                var dsMaNV = dsPhanCong.Select(pc => pc.MANV).Distinct().ToList();

                foreach (var maNV in dsMaNV)
                {
                    // Lấy tên nhân viên
                    var nv = db.NHANVIENs.FirstOrDefault(n => n.MANV == maNV);
                    var hoTen = (nv != null) ? nv.HOTEN : maNV;

                    // Lọc các phân công của nhân viên này trong tuần
                    var caOfNV = dsPhanCong.Where(pc => pc.MANV == maNV).ToList();

                    var row = new NhanVienLichItem { MANV = maNV, HOTEN = hoTen };

                    // Điền tên ca vào từng ngày trong tuần (0 = Thứ 2, ..., 6 = Chủ Nhật)
                    for (int i = 0; i < 7; i++)
                    {
                        DateTime ngay = NgayBatDauTuan.AddDays(i);

                        
                        var pc = caOfNV.FirstOrDefault(x => x.NGAYLAM == ngay);

                        // Lấy tên ca, nếu không có phân công thì hiện "-"
                        string tenCa = "-";
                        if (pc != null)
                        {
                            var ca = db.CALAMs.FirstOrDefault(c => c.MACA == pc.MACA);
                            tenCa = (ca != null) ? ca.TENCA : pc.MACA;
                        }

                        switch (i)
                        {
                            case 0: row.Thu2 = tenCa; break;
                            case 1: row.Thu3 = tenCa; break;
                            case 2: row.Thu4 = tenCa; break;
                            case 3: row.Thu5 = tenCa; break;
                            case 4: row.Thu6 = tenCa; break;
                            case 5: row.Thu7 = tenCa; break;
                            case 6: row.ChuNhat = tenCa; break;
                        }
                    }

                    LichTuan.Add(row);
                }

                // Cập nhật lại header cột ngày
                OnPropertyChanged("NgayThu2");
                OnPropertyChanged("NgayThu3");
                OnPropertyChanged("NgayThu4");
                OnPropertyChanged("NgayThu5");
                OnPropertyChanged("NgayThu6");
                OnPropertyChanged("NgayThu7");
                OnPropertyChanged("NgayChuNhat");
                OnPropertyChanged("TieuDeTuan");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ===== CHUYỂN TUẦN =====

        private void ChuyenTuan(int soNgay)
        {
            NgayBatDauTuan = NgayBatDauTuan.AddDays(soNgay);
            LoadLichTuan();
        }

        // ===== THÊM PHÂN CÔNG =====

        private void ThemPhanCong()
        {
            if (SelectedNV == null || SelectedCa == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên và ca làm!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                db = new QuanLyCafeEntities();

                // Kiểm tra đã phân công chưa (cùng nhân viên, cùng ngày)
                bool daPC = db.PHANCONGCAs.Any(pc =>
                    pc.MANV == SelectedNV.MANV &&
                    pc.NGAYLAM == NgayDuocChon
                );

                if (daPC)
                {
                    MessageBox.Show("Nhân viên này đã được phân công ngày này rồi!", "Thông báo",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Thêm bản ghi phân công mới
                var newPC = new PHANCONGCA
                {
                    MANV = SelectedNV.MANV,
                    MACA = SelectedCa.MACA,
                    NGAYLAM = NgayDuocChon
                };
                db.PHANCONGCAs.Add(newPC);
                db.SaveChanges();

                db = new QuanLyCafeEntities();

                MessageBox.Show("Phân công thành công!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadLichTuan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phân công: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Xóa phân công

        private void XoaPhanCong(object obj)
        {
            // Kiểm tra obj có phải NhanVienLichItem không
            if (!(obj is NhanVienLichItem item))
            {
                return;
            }

            var result = MessageBox.Show(
                $"Xác nhận xóa phân công của {item.HOTEN} ngày {NgayDuocChon:dd/MM/yyyy}?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                db = new QuanLyCafeEntities();

                // Tìm bản ghi phân công cần xóa
                PHANCONGCA pc = db.PHANCONGCAs.FirstOrDefault(p =>
                    p.MANV == item.MANV &&
                    p.NGAYLAM == NgayDuocChon
                );

                if (pc == null)
                {
                    MessageBox.Show("Không tìm thấy phân công cần xóa!", "Thông báo",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                db.PHANCONGCAs.Remove(pc);
                db.SaveChanges();

                // Reset context
                db = new QuanLyCafeEntities();

                LoadLichTuan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa phân công: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}