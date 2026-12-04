using Microsoft.Win32;
using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Validators;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.NhanVien
{
    public class DanhSachNhanVienViewModel : BaseViewModel
    {
        // Database
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        //Danh sách nhân viên
        private ObservableCollection<NHANVIEN> _danhSachNhanVien;
        public ObservableCollection<NHANVIEN> DanhSachNhanVien
        {
            get
            {
                return _danhSachNhanVien;
            }
            set
            {
                _danhSachNhanVien = value;
                OnPropertyChanged("DanhSachNhanVien");
            }
        }

        //Nhân viên được chọn trong DataGrid
        private NHANVIEN _selectedNhanVien;
        public NHANVIEN SelectedNhanVien
        {
            get
            {
                return _selectedNhanVien;
            }
            set
            {
                _selectedNhanVien = value;
                OnPropertyChanged("SelectedNhanVien");
            }
        }

        //Ô tìm kiếm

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

                TimKiemNhanVien();
            }
        }

        //Form thêm/sửa nhân viên
        private NhanVienInput _newNhanVien;
        public NhanVienInput NewNhanVien
        {
            get
            {
                return _newNhanVien;
            }
            set
            {
                _newNhanVien = value;
                OnPropertyChanged("NewNhanVien");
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
                _isFormVisible = value;
                OnPropertyChanged("IsFormVisible");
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
                _formTitle = value;
                OnPropertyChanged("FormTitle");
            }
        }

        //Lệnh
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
        public RelayCommand ChonAnhCommand
        {
            get; set;
        }

        //constructor

        public DanhSachNhanVienViewModel()
        {
            NewNhanVien = new NhanVienInput();

            LoadData();

            AddCommand = new RelayCommand(obj => AddButton());
            UpdateCommand = new RelayCommand(obj => UpdateButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
            ChonAnhCommand = new RelayCommand(ChonAnh);
        }

        //Load nhân viên từ database
        private void LoadData()
        {
            var data = db.NHANVIENs.OrderBy(nv => nv.MANV).ToList();
            DanhSachNhanVien =new ObservableCollection<NHANVIEN>(data);
        }

        // Tìm kiếm nhân viên
        private void TimKiemNhanVien()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadData();
                return;
            }

            //Cho từ khóa tìm kiếm về chữ thường để so sánh không phân biệt hoa thường
            string keyword = SearchText.ToLower();

            //So sánh tên nhân viên hoặc mã nhân viên với từ khóa tìm kiếm
            var data =db.NHANVIENs.Where(nv=>nv.HOTEN.ToLower().Contains(keyword)||
                                        nv.MANV.ToLower().Contains(keyword)||
                                        nv.SDT.ToLower().Contains(keyword)).OrderBy(nv => nv.MANV).ToList();

            DanhSachNhanVien =new ObservableCollection<NHANVIEN>(data);
        }

        //Nút thêm, hiện form trống
        private void AddButton()
        {
            NewNhanVien = new NhanVienInput();

            NewNhanVien.IsEdit = false;
            NewNhanVien.TrangThai = "Đang làm";

            FormTitle = "Thêm nhân viên";

            IsFormVisible = Visibility.Visible;
        }

        //Nút sửa
        private void UpdateButton()
        {
            if (SelectedNhanVien == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                return;
            }

            NewNhanVien = new NhanVienInput
            {
                IsEdit = true,

                MaNV = SelectedNhanVien.MANV,
                HoTen = SelectedNhanVien.HOTEN,
                SDT = SelectedNhanVien.SDT,

                NgaySinh = SelectedNhanVien.NGAYSINH,
                NgayVaoLam = SelectedNhanVien.NGAYVAOLAM,

                ChucVu = SelectedNhanVien.CHUCVU,
                TrangThai = SelectedNhanVien.TRANGTHAI,

                AnhThe = SelectedNhanVien.ANHTHE
            };

            FormTitle = "Sửa nhân viên";

            IsFormVisible = Visibility.Visible;
        }

        // Chọn ảnh
        private void ChonAnh(object obj)
        {
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            dialog.Title = "Chọn ảnh thẻ nhân viên";

            if (dialog.ShowDialog() == true)
            {
                string duongDanGoc = dialog.FileName;
                string tenFile = System.IO.Path.GetFileName(duongDanGoc);

                string thuMucImages = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Images"
                );

                if (!System.IO.Directory.Exists(thuMucImages))
                {
                    System.IO.Directory.CreateDirectory(thuMucImages);
                }

                string duongDanDich = System.IO.Path.Combine(thuMucImages, tenFile);

                System.IO.File.Copy(duongDanGoc, duongDanDich, overwrite: true);

                // Lưu đường dẫn tương đối vào property
                NewNhanVien.AnhThe = "Images\\" + tenFile;
            }
        }

        //Nút nghỉ việc
        private void DeleteButton()
        {
            if (SelectedNhanVien == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                return;
            }

            if (MessageBox.Show(
                "Cho nhân viên nghỉ việc?",
                "Xác nhận",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question)
                != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                //Tìm nhân viên trong database và cập nhật trạng thái thành "Nghỉ"
                NHANVIEN nv =db.NHANVIENs.FirstOrDefault(x=>x.MANV == SelectedNhanVien.MANV);
                if (nv!=null)
                {
                    nv.TRANGTHAI = "Nghỉ";
                    db.SaveChanges();
                    db = new QuanLyCafeEntities();
                }
                LoadData();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        //Nút lưu
        private void SaveButton()
        {
            if (!NewNhanVien.IsValid())
            {
                MessageBox.Show("Dữ liệu không hợp lệ!");
                return;
            }

            try
            {   
                if (NewNhanVien.IsEdit == false)
                {
                    //Thêm mới nhân viên
                    NHANVIEN newNV = new NHANVIEN();                      

                    newNV.MANV = NewNhanVien.MaNV;
                    newNV.HOTEN = NewNhanVien.HoTen;
                    newNV.NGAYSINH = NewNhanVien.NgaySinh;
                    newNV.SDT = NewNhanVien.SDT;
                    newNV.NGAYVAOLAM = NewNhanVien.NgayVaoLam;
                    newNV.CHUCVU = NewNhanVien.ChucVu;
                    newNV.TRANGTHAI = NewNhanVien.TrangThai;
                    newNV.ANHTHE = NewNhanVien.AnhThe;  
                    
                    //Thêm mới một nhân viên vào database
                    db.NHANVIENs.Add(newNV);
                }
                else
                {
                    //Sửa thông tin nhân viên
                    //Tìm nhân viên đang có trong database theo mã nhân viên
                    NHANVIEN nvCanSua=db.NHANVIENs.FirstOrDefault(x => x.MANV == NewNhanVien.MaNV);

                    if(nvCanSua!= null)
                    {
                        nvCanSua.HOTEN = NewNhanVien.HoTen;
                        nvCanSua.NGAYSINH = NewNhanVien.NgaySinh;
                        nvCanSua.SDT = NewNhanVien.SDT;
                        nvCanSua.NGAYVAOLAM = NewNhanVien.NgayVaoLam;
                        nvCanSua.CHUCVU = NewNhanVien.ChucVu;
                        nvCanSua.TRANGTHAI = NewNhanVien.TrangThai;
                        nvCanSua.ANHTHE = NewNhanVien.AnhThe;
                    }

                }

                //Lưu thay đổi vào database
                db.SaveChanges();
                db=new QuanLyCafeEntities();
                LoadData();

                //Ẩn form sau khi lưu
                IsFormVisible = Visibility.Collapsed;

                //Thông báo lưu thành công
                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        //Nút hủy
        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewNhanVien = new NhanVienInput();
        }
    }
}