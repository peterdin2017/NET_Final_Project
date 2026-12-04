using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Validators;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.KhoVaNhapHang
{
    public class DanhSachNguyenLieuViewModel : BaseViewModel
    {
        // Database Context
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // Danh sách nguyên liệu hiển thị lên DataGrid
        private ObservableCollection<NGUYENLIEU> _danhSachNguyenLieu;
        public ObservableCollection<NGUYENLIEU> DanhSachNguyenLieu
        {
            get => _danhSachNguyenLieu;
            set
            {
                _danhSachNguyenLieu = value; OnPropertyChanged("DanhSachNguyenLieu");
            }
        }

        // Nguyên liệu được chọn trong DataGrid
        private NGUYENLIEU _selectedNguyenLieu;
        public NGUYENLIEU SelectedNguyenLieu
        {
            get => _selectedNguyenLieu;
            set
            {
                _selectedNguyenLieu = value; OnPropertyChanged("SelectedNguyenLieu");
            }
        }

        // Ô tìm kiếm dữ liệu
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged("SearchText");
                TimKiemNguyenLieu(); // Tự động tìm kiếm khi gõ dữ liệu
            }
        }

        // Đối tượng chứa dữ liệu Form nhập (Thêm/Sửa)
        private NguyenLieuInput _newNguyenLieu;
        public NguyenLieuInput NewNguyenLieu
        {
            get => _newNguyenLieu;
            set
            {
                _newNguyenLieu = value; OnPropertyChanged("NewNguyenLieu");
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

        // Khai báo các Lệnh (Commands)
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

        // Constructor công khai
        public DanhSachNguyenLieuViewModel()
        {
            NewNguyenLieu = new NguyenLieuInput();

            LoadData();

            AddCommand = new RelayCommand(obj => AddButton());
            UpdateCommand = new RelayCommand(obj => UpdateButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
        }

        // Thay thế sp_DanhSachNguyenLieu bằng LINQ OrderBy
        private void LoadData()
        {
            try
            {
                db = new QuanLyCafeEntities();
                var data = db.NGUYENLIEUx.OrderBy(nl => nl.MANL).ToList();
                DanhSachNguyenLieu = new ObservableCollection<NGUYENLIEU>(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nguyên liệu: " + ex.Message);
            }
        }

        // Thay thế sp_TimKiemNguyenLieu bằng LINQ C#
        private void TimKiemNguyenLieu()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadData();
                return;
            }

            string kw = SearchText.ToLower();
            var data = db.NGUYENLIEUx
                         .Where(nl => nl.MANL.ToLower().Contains(kw) || nl.TENNL.ToLower().Contains(kw))
                         .OrderBy(nl => nl.MANL)
                         .ToList();

            DanhSachNguyenLieu = new ObservableCollection<NGUYENLIEU>(data);
        }

        private void AddButton()
        {
            NewNguyenLieu = new NguyenLieuInput
            {
                IsEdit = false,
                SoLuongTon = 0
            };
            FormTitle = "Thêm nguyên liệu";
            IsFormVisible = Visibility.Visible;
        }

        private void UpdateButton()
        {
            if (SelectedNguyenLieu == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu!");
                return;
            }

            NewNguyenLieu = new NguyenLieuInput
            {
                IsEdit = true,
                MaNL = SelectedNguyenLieu.MANL,
                TenNL = SelectedNguyenLieu.TENNL,
                DVT = SelectedNguyenLieu.DVT,
                SoLuongTon = SelectedNguyenLieu.SOLUONGTON ?? 0
            };
            FormTitle = "Sửa nguyên liệu";
            IsFormVisible = Visibility.Visible;
        }

        // Thay thế hành động xóa trực tiếp bằng EF
        private void DeleteButton()
        {
            if (SelectedNguyenLieu == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu!");
                return;
            }

            if (MessageBox.Show("Xóa nguyên liệu này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var original = db.NGUYENLIEUx.Find(SelectedNguyenLieu.MANL);
                if (original != null)
                {
                    db.NGUYENLIEUx.Remove(original);
                    db.SaveChanges(); // Lưu thay đổi xuống SQL Server
                    LoadData();
                    MessageBox.Show("Xóa thành công!");
                }
                else
                {
                    MessageBox.Show("Dữ liệu không tồn tại hoặc đã bị xóa trước đó.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa nguyên liệu do vướng ràng buộc dữ liệu: " + ex.Message);
            }
        }

        private void SaveButton()
        {
            if (NewNguyenLieu == null || string.IsNullOrWhiteSpace(NewNguyenLieu.MaNL) || string.IsNullOrWhiteSpace(NewNguyenLieu.TenNL))
            {
                MessageBox.Show("Dữ liệu không hợp lệ!");
                return;
            }

            try
            {
                if (NewNguyenLieu.IsEdit == false)
                {
                    // Kiểm tra xem mã đã tồn tại hay chưa
                    if (db.NGUYENLIEUx.Any(nl => nl.MANL == NewNguyenLieu.MaNL))
                    {
                        MessageBox.Show("Mã nguyên liệu đã tồn tại trong hệ thống!");
                        return;
                    }

                    // Thực hiện thêm đối tượng mới
                    var item = new NGUYENLIEU
                    {
                        MANL = NewNguyenLieu.MaNL,
                        TENNL = NewNguyenLieu.TenNL,
                        DVT = NewNguyenLieu.DVT,
                        SOLUONGTON = NewNguyenLieu.SoLuongTon
                    };
                    db.NGUYENLIEUx.Add(item);
                }
                else
                {
                    // Thực hiện tìm kiếm và cập nhật thuộc tính đối tượng có sẵn
                    var original = db.NGUYENLIEUx.Find(NewNguyenLieu.MaNL);
                    if (original != null)
                    {
                        original.TENNL = NewNguyenLieu.TenNL;
                        original.DVT = NewNguyenLieu.DVT;
                        original.SOLUONGTON = NewNguyenLieu.SoLuongTon;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu gốc để cập nhật.");
                        return;
                    }
                }

                db.SaveChanges(); // Submit các câu lệnh Insert/Update một cách tự động
                LoadData();

                IsFormVisible = Visibility.Collapsed;
                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewNguyenLieu = new NguyenLieuInput();
        }
    }
}