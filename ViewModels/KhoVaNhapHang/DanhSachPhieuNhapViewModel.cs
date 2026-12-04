using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Validators;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace NET_Final_Project.ViewModels.KhoVaNhapHang
{
    public class ChiTietPhieuNhapRow
    {
        public string TenNguyenLieu
        {
            get; set;
        }
        public string DVT
        {
            get; set;
        }
        public double SoLuong
        {
            get; set;
        }
        public decimal DonGia
        {
            get; set;
        }
        public decimal ThanhTien => (decimal)SoLuong * DonGia;
    }

    public class DanhSachPhieuNhapViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // Danh sách phiếu nhập hiển thị dữ liệu chính
        private ObservableCollection<PHIEUNHAP> _danhSach;
        public ObservableCollection<PHIEUNHAP> DanhSach
        {
            get => _danhSach;
            set
            {
                _danhSach = value; OnPropertyChanged("DanhSach");
            }
        }

        private PHIEUNHAP _selected;
        public PHIEUNHAP Selected
        {
            get => _selected;
            set
            {
                _selected = value;
                OnPropertyChanged("Selected");
                LoadChiTiet(); // Tải danh sách con tương ứng
            }
        }

        // Lọc ngày tháng
        private DateTime? _tuNgay;
        public DateTime? TuNgay
        {
            get => _tuNgay;
            set
            {
                _tuNgay = value; OnPropertyChanged("TuNgay"); DanhSachView?.Refresh();
            }
        }

        private DateTime? _denNgay;
        public DateTime? DenNgay
        {
            get => _denNgay;
            set
            {
                _denNgay = value; OnPropertyChanged("DenNgay"); DanhSachView?.Refresh();
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value; OnPropertyChanged("SearchText"); DanhSachView?.Refresh();
            }
        }

        private ICollectionView _danhSachView;
        public ICollectionView DanhSachView
        {
            get => _danhSachView;
            set
            {
                _danhSachView = value; OnPropertyChanged("DanhSachView");
            }
        }

        // Dữ liệu hiển thị chi tiết dưới lưới phụ
        private ObservableCollection<ChiTietPhieuNhapRow> _chiTietList;
        public ObservableCollection<ChiTietPhieuNhapRow> ChiTietList
        {
            get => _chiTietList;
            set
            {
                _chiTietList = value; OnPropertyChanged("ChiTietList");
            }
        }

        private string _tenNhaCungCap;
        public string TenNhaCungCap
        {
            get => _tenNhaCungCap;
            set
            {
                _tenNhaCungCap = value; OnPropertyChanged("TenNhaCungCap");
            }
        }

        private string _tenNhanVien;
        public string TenNhanVien
        {
            get => _tenNhanVien;
            set
            {
                _tenNhanVien = value; OnPropertyChanged("TenNhanVien");
            }
        }

        private decimal _tongTienThucTe;
        public decimal TongTienThucTe
        {
            get => _tongTienThucTe;
            set
            {
                _tongTienThucTe = value; OnPropertyChanged("TongTienThucTe");
            }
        }

        private Visibility _chiTietVisible = Visibility.Collapsed;
        public Visibility ChiTietVisible
        {
            get => _chiTietVisible;
            set
            {
                _chiTietVisible = value; OnPropertyChanged("ChiTietVisible");
            }
        }

        private ObservableCollection<NGUYENLIEU> _danhSachNguyenLieu;
        public ObservableCollection<NGUYENLIEU> DanhSachNguyenLieu
        {
            get => _danhSachNguyenLieu;
            set
            {
                _danhSachNguyenLieu = value; OnPropertyChanged("DanhSachNguyenLieu");
            }
        }

        // Form điền thông tin phiếu nhập mới
        private PhieuNhapInput _newPN;
        public PhieuNhapInput NewPN
        {
            get => _newPN;
            set
            {
                _newPN = value; OnPropertyChanged("NewPN");
            }
        }

        private Visibility _isFormVisible = Visibility.Collapsed;
        public Visibility IsFormVisible
        {
            get => _isFormVisible;
            set
            {
                _isFormVisible = value; OnPropertyChanged("IsFormVisible");
            }
        }

        private string _formTitle;
        public string FormTitle
        {
            get => _formTitle;
            set
            {
                _formTitle = value; OnPropertyChanged("FormTitle");
            }
        }

        // Khởi tạo các Lệnh điều khiển Button
        public RelayCommand AddCommand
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
        public RelayCommand ThemDongCommand
        {
            get; set;
        }
        public RelayCommand XoaDongCommand
        {
            get; set;
        }

        public DanhSachPhieuNhapViewModel()
        {
            NewPN = new PhieuNhapInput();
            ChiTietList = new ObservableCollection<ChiTietPhieuNhapRow>();
            LoadData();
            Selected = null;

            AddCommand = new RelayCommand(obj => AddButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
            ResetFilterCommand = new RelayCommand(obj => ResetFilter());
            ThemDongCommand = new RelayCommand(obj => ThemDong());
            XoaDongCommand = new RelayCommand(obj => XoaDong(obj));

            LoadDanhSachNguyenLieu();
        }

        private void LoadData()
        {
            db = new QuanLyCafeEntities();
            DanhSach = new ObservableCollection<PHIEUNHAP>(
                db.PHIEUNHAPs
                  .Include("NHACUNGCAP")
                  .Include("NHANVIEN")
                  .Include("CHITIETPHIEUNHAPs")
                  .OrderByDescending(p => p.NGAYNHAP)
                  .ToList()
            );
            DanhSachView = CollectionViewSource.GetDefaultView(DanhSach);
            DanhSachView.Filter = FilterPhieuNhap;
        }

        private void LoadDanhSachNguyenLieu()
        {
            db = new QuanLyCafeEntities();
            var ds = db.Set<NGUYENLIEU>().OrderBy(n => n.TENNL).ToList();
            DanhSachNguyenLieu = new ObservableCollection<NGUYENLIEU>(ds);
        }

        private void ThemDong()
        {
            if (NewPN.SelectedNguyenLieu == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (NewPN.SoLuongNhap <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (NewPN.DonGiaNhap <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool trung = NewPN.DanhSachChiTiet.Any(d => d.MaNL == NewPN.SelectedNguyenLieu.MANL);
            if (trung)
            {
                MessageBox.Show("Nguyên liệu này đã có trong danh sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewPN.DanhSachChiTiet.Add(new ChiTietNhapDong
            {
                MaNL = NewPN.SelectedNguyenLieu.MANL,
                TenNL = NewPN.SelectedNguyenLieu.TENNL,
                DVT = NewPN.SelectedNguyenLieu.DVT,
                SoLuong = NewPN.SoLuongNhap,
                DonGia = NewPN.DonGiaNhap
            });

            NewPN.NotifyTongTien();
            NewPN.SelectedNguyenLieu = null;
            NewPN.SoLuongNhap = 0;
            NewPN.DonGiaNhap = 0;
        }

        private void XoaDong(object obj)
        {
            ChiTietNhapDong dong = obj as ChiTietNhapDong;
            if (dong == null) return;
            NewPN.DanhSachChiTiet.Remove(dong);
            NewPN.NotifyTongTien();
        }

        private bool FilterPhieuNhap(object obj)
        {
            var pn = obj as PHIEUNHAP;
            if (pn == null) return false;

            if (TuNgay.HasValue && pn.NGAYNHAP.HasValue && pn.NGAYNHAP.Value.Date < TuNgay.Value.Date) return false;
            if (DenNgay.HasValue && pn.NGAYNHAP.HasValue && pn.NGAYNHAP.Value.Date > DenNgay.Value.Date) return false;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string kw = SearchText.ToLower();
                bool matchPN = pn.MAPN?.ToLower().Contains(kw) == true;
                bool matchNCC = pn.MANCC?.ToLower().Contains(kw) == true;
                bool matchNV = pn.MANV?.ToLower().Contains(kw) == true;
                if (!matchPN && !matchNCC && !matchNV) return false;
            }
            return true;
        }

        private void LoadChiTiet()
        {
            if (Selected == null || string.IsNullOrEmpty(Selected.MAPN))
            {
                ChiTietVisible = Visibility.Collapsed;
                ChiTietList.Clear();
                TenNhaCungCap = string.Empty;
                TenNhanVien = string.Empty;
                TongTienThucTe = 0;
                return;
            }

            ChiTietVisible = Visibility.Visible;
            TenNhaCungCap = Selected.NHACUNGCAP?.TENNCC ?? "Không có";
            TenNhanVien = Selected.NHANVIEN?.HOTEN ?? "Chưa rõ";
            TongTienThucTe = Selected.TONGTIEN ?? 0;

            var chiTiet = db.CHITIETPHIEUNHAPs
                            .Where(ct => ct.MAPN == Selected.MAPN)
                            .ToList();

            ChiTietList = new ObservableCollection<ChiTietPhieuNhapRow>(
                chiTiet.Select(ct => new ChiTietPhieuNhapRow
                {
                    TenNguyenLieu = db.NGUYENLIEUx.FirstOrDefault(n => n.MANL == ct.MANL)?.TENNL ?? ct.MANL,
                    DVT = db.NGUYENLIEUx.FirstOrDefault(n => n.MANL == ct.MANL)?.DVT ?? "",
                    SoLuong = ct.SOLUONG, // Bỏ hoàn toàn '?? 0'
                    DonGia = ct.DONGIA    // Bỏ hoàn toàn '?? 0'
                })
            );
        }

        private void AddButton()
        {
            NewPN = new PhieuNhapInput
            {
                MaPN = "PN" + DateTime.Now.ToString("ddMMHHmm"),
                NgayNhap = DateTime.Now,
                MaNV = "NV001" // Mã nhân viên mặc định test hệ thống
            };
            NewPN.DanhSachChiTiet.Clear();
            FormTitle = "Lập phiếu nhập kho mới";
            IsFormVisible = Visibility.Visible;
        }

       
        private void DeleteButton()
        {
            if (Selected == null || string.IsNullOrEmpty(Selected.MAPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Xóa phiếu {Selected.MAPN}? Thao tác này sẽ hoàn trả (trừ bớt) số lượng tồn kho tương ứng!", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    string targetMaPN = Selected.MAPN;
                    var details = db.CHITIETPHIEUNHAPs.Where(ct => ct.MAPN == targetMaPN).ToList();

                    // 1. Hoàn lại số lượng tồn kho của nguyên liệu
                    foreach (var ct in details)
                    {
                        var nl = db.NGUYENLIEUx.Find(ct.MANL);
                        if (nl != null)
                        {
                            nl.SOLUONGTON -= ct.SOLUONG; // Trừ lại lượng đã nhập
                        }
                    }

                    // 2. Xóa các chi tiết phiếu nhập trước
                    db.CHITIETPHIEUNHAPs.RemoveRange(details);

                    // 3. Xóa phiếu nhập cha chính thức
                    var parent = db.PHIEUNHAPs.Find(targetMaPN);
                    if (parent != null)
                    {
                        db.PHIEUNHAPs.Remove(parent);
                    }

                    db.SaveChanges();
                    transaction.Commit(); // Hoàn tất giao dịch an toàn dữ liệu

                    LoadData();
                    Selected = null;
                    MessageBox.Show("Xóa phiếu nhập và cập nhật tồn kho thành công!");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi hệ thống khi xóa phiếu nhập: " + ex.Message, "Thất bại");
                }
            }
        }

        // Thay thế sp_ThemPhieuNhap + thêm nhiều dòng sp_ThemChiTietPhieuNhap bằng mô hình Entity Đối tượng
        private void SaveButton()
        {
            if (string.IsNullOrWhiteSpace(NewPN.MaPN))
            {
                MessageBox.Show("Vui lòng điền mã phiếu nhập!");
                return;
            }
            if (NewPN.DanhSachChiTiet.Count == 0)
            {
                MessageBox.Show("Danh sách nguyên liệu nhập trống! Không thể lưu.");
                return;
            }

            if (db.PHIEUNHAPs.Any(p => p.MAPN == NewPN.MaPN))
            {
                MessageBox.Show("Mã phiếu nhập đã tồn tại trong hệ thống!", "Thông báo");
                return;
            }

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // 1. Khởi tạo đối tượng Phiếu Nhập Cha
                    var pn = new PHIEUNHAP
                    {
                        MAPN = NewPN.MaPN,
                        MANV = NewPN.MaNV,
                        MANCC = string.IsNullOrWhiteSpace(NewPN.MaNCC) ? null : NewPN.MaNCC,
                        NGAYNHAP = NewPN.NgayNhap ?? DateTime.Now,
                        TONGTIEN = NewPN.TongTien
                    };
                    db.PHIEUNHAPs.Add(pn);

                    // 2. Lặp qua danh sách UI để thêm Chi Tiết đồng thời tăng kho tự động
                    foreach (var row in NewPN.DanhSachChiTiet)
                    {
                        var ct = new CHITIETPHIEUNHAP
                        {
                            MAPN = NewPN.MaPN,
                            MANL = row.MaNL,
                            SOLUONG = row.SoLuong,
                            DONGIA = row.DonGia
                        };
                        db.CHITIETPHIEUNHAPs.Add(ct);

                        // Thực hiện Cộng dồn số lượng tồn kho nguyên liệu trực tiếp
                        var nl = db.NGUYENLIEUx.Find(row.MaNL);
                        if (nl != null)
                        {
                            nl.SOLUONGTON = (nl.SOLUONGTON ?? 0) + row.SoLuong;
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit(); // Commit lưu toàn bộ chuỗi thực thi một lượt duy nhất

                    LoadData();
                    IsFormVisible = Visibility.Collapsed;
                    MessageBox.Show("Lưu phiếu nhập kho hoàn chỉnh thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi lưu phiếu nhập kho: " + ex.Message, "Lỗi hệ thống");
                }
            }
        }

        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewPN = new PhieuNhapInput();
            FormTitle = string.Empty;
        }

        private void ResetFilter()
        {
            TuNgay = null;
            DenNgay = null;
            SearchText = string.Empty;
            LoadData();
        }
    }
}