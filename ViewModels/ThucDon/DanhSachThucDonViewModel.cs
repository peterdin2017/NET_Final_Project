using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Validators;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace NET_Final_Project.ViewModels.ThucDon
{
    public class DanhSachThucDonViewModel : BaseViewModel
    {
        // ─── Database ────────────────────────────────────────────────────────
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // ─── Danh sách món (dùng ICollectionView để hỗ trợ filter) ──────────
        private ObservableCollection<MON> _danhSachMonGoc; // Lưu toàn bộ để filter

        private ICollectionView _danhSachMon;
        public ICollectionView DanhSachMon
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

        // ─── Danh sách loại món (dùng cho ComboBox trên form) ───────────────
        private ObservableCollection<LOAIMON> _danhSachLoaiMon;
        public ObservableCollection<LOAIMON> DanhSachLoaiMon
        {
            get
            {
                return _danhSachLoaiMon;
            }
            set
            {
                _danhSachLoaiMon = value; OnPropertyChanged("DanhSachLoaiMon");
            }
        }

        // ─── Món được chọn trong DataGrid ───────────────────────────────────
        private MON _selectedMon;
        public MON SelectedMon
        {
            get
            {
                return _selectedMon;
            }
            set
            {
                _selectedMon = value;
                OnPropertyChanged("SelectedMon");
            }
        }

        // ─── Ô tìm kiếm — tự động refresh filter khi thay đổi ──────────────
        private string _searchText;
        public string SearchText
        {
            get
            {
                return _searchText;
            }
            set
            {
                _searchText = value;
                OnPropertyChanged("SearchText");
                DanhSachMon?.Refresh(); // Kích hoạt lại bộ lọc
            }
        }

        // ─── Form thêm/sửa món ──────────────────────────────────────────────
        private MonInput _newMon;
        public MonInput NewMon
        {
            get
            {
                return _newMon;
            }
            set
            {
                _newMon = value; OnPropertyChanged("NewMon");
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

        // ─── Loại món được chọn trên ComboBox form ──────────────────────────
        private LOAIMON _selectedLoaiMon;
        public LOAIMON SelectedLoaiMon
        {
            get
            {
                return _selectedLoaiMon;
            }
            set
            {
                _selectedLoaiMon = value;
                OnPropertyChanged("SelectedLoaiMon");
                if (NewMon != null)
                    NewMon.MaLoai = value?.MALOAI;
            }
        }

        // ─── Trạng thái CheckBox "Đang bán" trên form ───────────────────────
        private bool _trangThaiHienThi = true;
        public bool TrangThaiHienThi
        {
            get
            {
                return _trangThaiHienThi;
            }
            set
            {
                _trangThaiHienThi = value;
                OnPropertyChanged("TrangThaiHienThi");
                if (NewMon != null)
                    NewMon.TrangThai = value ? "Đang bán" : "Ngưng bán";
            }
        }

        // ─── Lệnh ────────────────────────────────────────────────────────────
        public RelayCommand ThemCommand
        {
            get; set;
        }
        public RelayCommand SuaCommand
        {
            get; set;
        }
        public RelayCommand AnCommand
        {
            get; set;
        } // Ngưng bán
        public RelayCommand LuuCommand
        {
            get; set;
        }
        public RelayCommand HuyCommand
        {
            get; set;
        }

        // ─── Constructor ─────────────────────────────────────────────────────
        public DanhSachThucDonViewModel()
        {
            NewMon = new MonInput();

            LoadData();

            ThemCommand = new RelayCommand(obj => ThemButton());
            SuaCommand = new RelayCommand(obj => SuaButton());
            AnCommand = new RelayCommand(obj => AnButton());
            LuuCommand = new RelayCommand(obj => LuuButton());
            HuyCommand = new RelayCommand(obj => HuyButton());
        }

        // ─── Load món từ database ─────────────────────────────────────────────
        private void LoadData()
        {
            db = new QuanLyCafeEntities();

            // Include LOAIMON để hiển thị tên loại trên DataGrid
            _danhSachMonGoc = new ObservableCollection<MON>(
                db.MONs.Include("LOAIMON").ToList()
            );

            // Load danh sách loại mon cho ComboBox
            DanhSachLoaiMon = new ObservableCollection<LOAIMON>(
                db.LOAIMONs.ToList()
            );

            // Gán filter vào CollectionView để hỗ trợ tìm kiếm
            var view = CollectionViewSource.GetDefaultView(_danhSachMonGoc);
            view.Filter = FilterMon;
            DanhSachMon = view;
        }

        // ─── Hàm filter — lọc theo tên món hoặc tên loại ─────────────────────
        private bool FilterMon(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;

            var mon = obj as MON;
            if (mon == null) return false;

            string kw = SearchText.ToLower();
            bool matchTen = mon.TENMON?.ToLower().Contains(kw) == true;
            bool matchLoai = mon.LOAIMON?.TENLOAI?.ToLower().Contains(kw) == true;

            return matchTen || matchLoai;
        }

        // ─── Nút thêm — hiện form trống ──────────────────────────────────────
        private void ThemButton()
        {
            NewMon = new MonInput();
            NewMon.IsEdit = false;

            SelectedLoaiMon = null;
            TrangThaiHienThi = true; // Mặc định "Đang bán"

            FormTitle = "Thêm món mới";
            IsFormVisible = Visibility.Visible;
        }

        // ─── Nút sửa — điền sẵn dữ liệu vào form ────────────────────────────
        private void SuaButton()
        {
            if (SelectedMon == null)
            {
                MessageBox.Show("Vui lòng chọn món cần sửa!");
                return;
            }

            NewMon = new MonInput
            {
                IsEdit = true,
                MaMon = SelectedMon.MAMON,
                TenMon = SelectedMon.TENMON,
                DonGia = SelectedMon.DONGIA,
                MaLoai = SelectedMon.MALOAI,
                TrangThai = SelectedMon.TRANGTHAI
            };

            // Gán đúng item trên ComboBox
            SelectedLoaiMon = DanhSachLoaiMon?.FirstOrDefault(l => l.MALOAI == SelectedMon.MALOAI);

            // Gán đúng trạng thái CheckBox
            TrangThaiHienThi = SelectedMon.TRANGTHAI == "Đang bán";

            FormTitle = "Sửa món";
            IsFormVisible = Visibility.Visible;
        }

        // ─── Nút ngưng bán — chuyển trạng thái món thành "Ngưng bán" ────────
        private void AnButton()
        {
            if (SelectedMon == null)
            {
                MessageBox.Show("Vui lòng chọn món cần ngưng bán!");
                return;
            }

            if (SelectedMon.TRANGTHAI == "Ngưng bán")
            {
                MessageBox.Show("Món này đã ngưng bán rồi!");
                return;
            }

            if (MessageBox.Show(
                    $"Bạn có chắc muốn ngưng bán món \"{SelectedMon.TENMON}\" không?",
                    "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes)
                return;

            try
            {
                // Tìm món trong database và cập nhật trạng thái
                MON mon = db.MONs.FirstOrDefault(x => x.MAMON == SelectedMon.MAMON);
                if (mon != null)
                {
                    mon.TRANGTHAI = "Ngưng bán";
                    db.SaveChanges();
                }

                LoadData();
                MessageBox.Show("Đã ngưng bán món!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Nút lưu — xử lý cả Thêm lẫn Sửa ───────────────────────────────
        private void LuuButton()
        {
            // Gán MaLoai từ ComboBox trước khi validate
            if (NewMon != null)
                NewMon.MaLoai = SelectedLoaiMon?.MALOAI;

            if (!NewMon.IsValid())
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin hợp lệ!\n(Mã món, tên món, loại món và đơn giá không được để trống)",
                    "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedLoaiMon == null)
            {
                MessageBox.Show("Vui lòng chọn loại món!", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (NewMon.IsEdit == false)
                {
                    // Kiểm tra mã món đã tồn tại chưa
                    if (db.MONs.Any(x => x.MAMON == NewMon.MaMon))
                    {
                        MessageBox.Show($"Mã món \"{NewMon.MaMon}\" đã tồn tại, vui lòng dùng mã khác!",
                            "Trùng mã", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MON monMoi = new MON
                    {
                        MAMON = NewMon.MaMon.Trim(),
                        TENMON = NewMon.TenMon.Trim(),
                        DONGIA = NewMon.DonGia ?? 0,
                        MALOAI = SelectedLoaiMon.MALOAI,
                        TRANGTHAI = TrangThaiHienThi ? "Đang bán" : "Ngưng bán"
                    };

                    db.MONs.Add(monMoi);
                }
                else
                {
                    MON monCanSua = db.MONs.FirstOrDefault(x => x.MAMON == NewMon.MaMon);

                    if (monCanSua == null)
                    {
                        MessageBox.Show("Không tìm thấy món trong cơ sở dữ liệu!", "Lỗi",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    monCanSua.TENMON = NewMon.TenMon.Trim();
                    monCanSua.DONGIA = NewMon.DonGia ?? 0;
                    monCanSua.MALOAI = SelectedLoaiMon.MALOAI;
                    monCanSua.TRANGTHAI = TrangThaiHienThi ? "Đang bán" : "Ngưng bán";
                }

                db.SaveChanges();
                LoadData();
                SelectedMon = null;

                IsFormVisible = Visibility.Collapsed;
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Nút hủy — đóng form, không lưu ─────────────────────────────────
        private void HuyButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewMon = new MonInput();
            SelectedLoaiMon = null;
            TrangThaiHienThi = true;
        }
    }
}
