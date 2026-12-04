using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Validators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.KhachHang
{
    public class DanhSachKhachHangViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // ─── Danh sách gốc (không bao giờ thay đổi khi filter) ───────────────
        private List<KHACHHANG> _danhSachGoc = new List<KHACHHANG>();

        // ─── Danh sách hiển thị (sau khi filter + search) ────────────────────
        private ObservableCollection<KHACHHANG> _danhSachKhachHang;
        public ObservableCollection<KHACHHANG> DanhSachKhachHang
        {
            get => _danhSachKhachHang;
            set
            {
                _danhSachKhachHang = value; OnPropertyChanged("DanhSachKhachHang");
            }
        }

        private KHACHHANG _selectedKhachHang;
        public KHACHHANG SelectedKhachHang
        {
            get => _selectedKhachHang;
            set
            {
                _selectedKhachHang = value; OnPropertyChanged("SelectedKhachHang");
            }
        }

        // ─── Tìm kiếm ────────────────────────────────────────────────────────
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged("SearchText");
                    ApplyFilter(); // ✅ dùng filter local thay vì gọi SP
                }
            }
        }

        // ─── Filter loại KH ──────────────────────────────────────────────────
        private string _filterLoaiKH = "Tất cả";
        public string FilterLoaiKH
        {
            get => _filterLoaiKH;
            set
            {
                if (_filterLoaiKH != value)
                {
                    _filterLoaiKH = value;
                    OnPropertyChanged("FilterLoaiKH");
                    ApplyFilter(); // ✅ chạy lại filter khi đổi loại
                }
            }
        }

        // ─── Form ─────────────────────────────────────────────────────────────
        private KhachHangInput _newKhachHang;
        public KhachHangInput NewKhachHang
        {
            get => _newKhachHang;
            set
            {
                _newKhachHang = value; OnPropertyChanged("NewKhachHang");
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

        public DanhSachKhachHangViewModel()
        {
            NewKhachHang = new KhachHangInput();
            LoadData();
            SelectedKhachHang = null;

            AddCommand = new RelayCommand(obj => AddButton());
            UpdateCommand = new RelayCommand(obj => UpdateButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
        }

        // ─── Load toàn bộ dữ liệu từ SP vào danh sách gốc ───────────────────
        private void LoadData()
        {
            _danhSachGoc = db.KHACHHANGs.ToList();
            ApplyFilter();
        }

        // ─── Áp dụng filter Search + LoaiKH trên danh sách gốc ──────────────
        private void ApplyFilter()
        {
            var result = _danhSachGoc.AsEnumerable();

            // Filter theo loại KH
            if (!string.IsNullOrEmpty(FilterLoaiKH) && FilterLoaiKH != "Tất cả")
            {
                result = result.Where(kh => kh.LOAIKH == FilterLoaiKH);
            }

            // Filter theo từ khóa tìm kiếm
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string kw = SearchText.ToLower();
                result = result.Where(kh =>
                    (kh.MAKH != null && kh.MAKH.ToLower().Contains(kw)) ||
                    (kh.TENKH != null && kh.TENKH.ToLower().Contains(kw)) ||
                    (kh.SDT != null && kh.SDT.ToLower().Contains(kw))
                );
            }

            DanhSachKhachHang = new ObservableCollection<KHACHHANG>(result.ToList());
        }

        private void AddButton()
        {
            NewKhachHang = new KhachHangInput { IsEdit = false };
            FormTitle = "Thêm khách hàng";
            IsFormVisible = Visibility.Visible;
            db.SaveChanges();
        }

        private void UpdateButton()
        {
            if (SelectedKhachHang == null)
            {
                MessageBox.Show("Chọn khách hàng cần sửa!");
                return;
            }

            NewKhachHang = new KhachHangInput
            {
                IsEdit = true,
                MaKH = SelectedKhachHang.MAKH,
                TenKH = SelectedKhachHang.TENKH,
                LoaiKH = SelectedKhachHang.LOAIKH,
                SDT = SelectedKhachHang.SDT,
                DiaChi = SelectedKhachHang.DIACHI,
                DiemTichLuy = SelectedKhachHang.DIEMTICHLUY ?? 0
            };

            FormTitle = "Sửa khách hàng";
            IsFormVisible = Visibility.Visible;
        }


        private void DeleteButton()
        {
            if (SelectedKhachHang == null)
            {
                MessageBox.Show("Chọn khách hàng cần xóa!");
                return;
            }

            if (MessageBox.Show(
                "Xóa khách hàng này?",
                "Xác nhận",
                MessageBoxButton.YesNo)
                != MessageBoxResult.Yes)
                return;

            try
            {
                KHACHHANG kh = db.KHACHHANGs
                    .FirstOrDefault(x =>
                        x.MAKH == SelectedKhachHang.MAKH);

                if (kh == null)
                {
                    MessageBox.Show("Không tìm thấy khách hàng!");
                    return;
                }

                // XÓA LIÊN KẾT HÓA ĐƠN
                var dsHoaDon = db.HOADONs
                    .Where(x => x.MAKH == kh.MAKH)
                    .ToList();

                foreach (var hd in dsHoaDon)
                {
                    hd.MAKH = null;
                }

                db.SaveChanges();

                // XÓA KHÁCH HÀNG
                db.KHACHHANGs.Remove(kh);

                db.SaveChanges();

                LoadData();

                MessageBox.Show("Xóa thành công!");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa: " + ex.Message,
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        private void SaveButton()
        {
            if (!NewKhachHang.IsValid())
            {
                MessageBox.Show("Dữ liệu không hợp lệ!");
                return;
            }

            try
            {
                // THÊM
                if (!NewKhachHang.IsEdit)
                {
                    KHACHHANG khTonTai =
                        db.KHACHHANGs.FirstOrDefault(
                            x => x.MAKH == NewKhachHang.MaKH);

                    if (khTonTai != null)
                    {
                        MessageBox.Show("Mã khách hàng đã tồn tại!");
                        return;
                    }

                    KHACHHANG kh = new KHACHHANG
                    {
                        MAKH = NewKhachHang.MaKH,
                        TENKH = NewKhachHang.TenKH,
                        LOAIKH = NewKhachHang.LoaiKH,
                        SDT = NewKhachHang.SDT,
                        DIACHI = NewKhachHang.DiaChi,
                        DIEMTICHLUY = NewKhachHang.DiemTichLuy
                    };

                    db.KHACHHANGs.Add(kh);
                }

                // SỬA
                else
                {
                    KHACHHANG kh =
                        db.KHACHHANGs.FirstOrDefault(
                            x => x.MAKH == NewKhachHang.MaKH);

                    if (kh == null)
                    {
                        MessageBox.Show("Không tìm thấy khách hàng!");
                        return;
                    }

                    kh.TENKH = NewKhachHang.TenKH;
                    kh.LOAIKH = NewKhachHang.LoaiKH;
                    kh.SDT = NewKhachHang.SDT;
                    kh.DIACHI = NewKhachHang.DiaChi;
                    kh.DIEMTICHLUY = NewKhachHang.DiemTichLuy;
                }

                db.SaveChanges();

                LoadData();

                IsFormVisible = Visibility.Collapsed;

                MessageBox.Show("Lưu thành công!");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    "Lỗi lưu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewKhachHang = new KhachHangInput();
        }
    }
}