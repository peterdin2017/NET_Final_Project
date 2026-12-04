using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Validators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.NhanVien
{
    public class DanhSachTaiKhoanViewModel : BaseViewModel
    {
        // Database
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // Danh sách tài khoản
        private ObservableCollection<TAIKHOAN> _danhSachTaiKhoan;
        public ObservableCollection<TAIKHOAN> DanhSachTaiKhoan
        {
            get
            {
                return _danhSachTaiKhoan;
            }
            set
            {
                _danhSachTaiKhoan = value; OnPropertyChanged("DanhSachTaiKhoan");
            }
        }

        // Tài khoản được chọn trong DataGrid
        private TAIKHOAN _selectedTaiKhoan;
        public TAIKHOAN SelectedTaiKhoan
        {
            get
            {
                return _selectedTaiKhoan;
            }
            set
            {
                _selectedTaiKhoan = value; OnPropertyChanged("SelectedTaiKhoan");
            }
        }

        // Ô tìm kiếm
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
                TimKiemTaiKhoan();
            }
        }

        // Form thêm/sửa tài khoản
        private TaiKhoanInput _newTaiKhoan;
        public TaiKhoanInput NewTaiKhoan
        {
            get => _newTaiKhoan;
            set
            {
                _newTaiKhoan = value; OnPropertyChanged("NewTaiKhoan");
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

        // Danh sách nhân viên chưa có tài khoản (để chọn khi thêm mới)
        private ObservableCollection<NHANVIEN> _danhSachNhanVienChuaCoTK;
        public ObservableCollection<NHANVIEN> DanhSachNhanVienChuaCoTK
        {
            get
            {
                return _danhSachNhanVienChuaCoTK;
            }
            set
            {
                _danhSachNhanVienChuaCoTK = value; OnPropertyChanged("DanhSachNhanVienChuaCoTK");
            }
        }

        // Lệnh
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

        // Constructor
        public DanhSachTaiKhoanViewModel()
        {
            NewTaiKhoan = new TaiKhoanInput();

            LoadData();

            AddCommand = new RelayCommand(obj => AddButton());
            UpdateCommand = new RelayCommand(obj => UpdateButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
        }

        // Load tài khoản từ database
        private void LoadData()
        {
            var data = db.TAIKHOANs.OrderBy(tk => tk.TENTK).ToList();
            DanhSachTaiKhoan = new ObservableCollection<TAIKHOAN>(data);
        }

        // Tìm kiếm tài khoản
        private void TimKiemTaiKhoan()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadData();
                return;
            }

            string keyword = SearchText.ToLower();

            var data = db.TAIKHOANs
                .Where(tk => tk.TENTK.ToLower().Contains(keyword)
                          || (tk.MANV != null && tk.MANV.ToLower().Contains(keyword))
                          || (tk.QUYEN != null && tk.QUYEN.ToLower().Contains(keyword)))
                .OrderBy(tk => tk.TENTK)
                .ToList();

            DanhSachTaiKhoan = new ObservableCollection<TAIKHOAN>(data);
        }

        // Load danh sách nhân viên chưa có tài khoản (1 NV - 1 TK)
        private void LoadNhanVienChuaCoTK(string maNVDangSua = null)
        {
            var daCoTK = db.TAIKHOANs
                .Where(tk => tk.MANV != null && tk.MANV != maNVDangSua)
                .Select(tk => tk.MANV)
                .ToList();

            var data = db.NHANVIENs
                .Where(nv => !daCoTK.Contains(nv.MANV))
                .OrderBy(nv => nv.MANV)
                .ToList();

            DanhSachNhanVienChuaCoTK = new ObservableCollection<NHANVIEN>(data);
        }

        // Nút thêm, hiện form trống
        private void AddButton()
        {
            NewTaiKhoan = new TaiKhoanInput();
            NewTaiKhoan.IsEdit = false;
            NewTaiKhoan.Quyen = "Nhân viên";

            LoadNhanVienChuaCoTK();

            FormTitle = "Cấp tài khoản";
            IsFormVisible = Visibility.Visible;
        }

        // Nút sửa
        private void UpdateButton()
        {
            if (SelectedTaiKhoan == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!");
                return;
            }

            NewTaiKhoan = new TaiKhoanInput
            {
                IsEdit = true,
                TenTK = SelectedTaiKhoan.TENTK,
                MatKhau = "",
                XacNhanMatKhau = "",
                MaNV = SelectedTaiKhoan.MANV,
                Quyen = SelectedTaiKhoan.QUYEN
            };

            // Vẫn cho phép giữ nguyên NV hiện tại trong danh sách chọn
            LoadNhanVienChuaCoTK(SelectedTaiKhoan.MANV);

            FormTitle = "Sửa tài khoản";
            IsFormVisible = Visibility.Visible;
        }

        // Nút xóa tài khoản
        private void DeleteButton()
        {
            if (SelectedTaiKhoan == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!");
                return;
            }

            if (MessageBox.Show(
                "Xóa tài khoản này?",
                "Xác nhận",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question)
                != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                TAIKHOAN tk = db.TAIKHOANs.FirstOrDefault(x => x.TENTK == SelectedTaiKhoan.TENTK);
                if (tk != null)
                {
                    db.TAIKHOANs.Remove(tk);
                    db.SaveChanges();
                    db = new QuanLyCafeEntities();
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Nút lưu
        private void SaveButton()
        {
            if (!NewTaiKhoan.IsValid())
            {
                MessageBox.Show("Dữ liệu không hợp lệ! Kiểm tra tên đăng nhập, mật khẩu (khớp xác nhận) và quyền.");
                return;
            }

            try
            {
                if (NewTaiKhoan.IsEdit == false)
                {
                    // Kiểm tra trùng tên đăng nhập
                    bool trung = db.TAIKHOANs.Any(x => x.TENTK == NewTaiKhoan.TenTK);
                    if (trung)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!");
                        return;
                    }

                    TAIKHOAN newTK = new TAIKHOAN();
                    newTK.TENTK = NewTaiKhoan.TenTK;
                    newTK.MATKHAU = NewTaiKhoan.MatKhau;
                    newTK.MANV = string.IsNullOrWhiteSpace(NewTaiKhoan.MaNV) ? null : NewTaiKhoan.MaNV;
                    newTK.QUYEN = NewTaiKhoan.Quyen;

                    db.TAIKHOANs.Add(newTK);
                }
                else
                {
                    TAIKHOAN tkCanSua = db.TAIKHOANs.FirstOrDefault(x => x.TENTK == NewTaiKhoan.TenTK);
                    if (tkCanSua != null)
                    {
                        // Chỉ cập nhật mật khẩu nếu người dùng có nhập mật khẩu mới
                        if (!string.IsNullOrWhiteSpace(NewTaiKhoan.MatKhau))
                        {
                            tkCanSua.MATKHAU = NewTaiKhoan.MatKhau;
                        }

                        tkCanSua.MANV = string.IsNullOrWhiteSpace(NewTaiKhoan.MaNV) ? null : NewTaiKhoan.MaNV;
                        tkCanSua.QUYEN = NewTaiKhoan.Quyen;
                    }
                }

                db.SaveChanges();
                db = new QuanLyCafeEntities();
                LoadData();

                IsFormVisible = Visibility.Collapsed;

                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Nút hủy
        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewTaiKhoan = new TaiKhoanInput();
        }
    }
}
