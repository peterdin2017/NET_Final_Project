using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System.Collections.ObjectModel;
using NET_Final_Project.Validators;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace NET_Final_Project.ViewModels.KhoVaNhapHang
{
    public class DanhSachNhaCungCapViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // Danh sách nhà cung cấp
        private ObservableCollection<NHACUNGCAP> _danhSachNCC;
        public ObservableCollection<NHACUNGCAP> DanhSachNCC
        {
            get => _danhSachNCC;
            set
            {
                _danhSachNCC = value; OnPropertyChanged("DanhSachNCC");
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

        private NHACUNGCAP _selectedNCC;
        public NHACUNGCAP SelectedNCC
        {
            get => _selectedNCC;
            set
            {
                _selectedNCC = value; OnPropertyChanged("SelectedNCC");
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged("SearchText");
                DanhSachView?.Refresh();
            }
        }

        private NhaCungCapInput _newNCC;
        public NhaCungCapInput NewNCC
        {
            get => _newNCC;
            set
            {
                _newNCC = value; OnPropertyChanged("NewNCC");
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

        // Commands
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

        public DanhSachNhaCungCapViewModel()
        {
            NewNCC = new NhaCungCapInput();
            LoadData();

            AddCommand = new RelayCommand(obj => AddButton());
            UpdateCommand = new RelayCommand(obj => UpdateButton());
            DeleteCommand = new RelayCommand(obj => DeleteButton());
            SaveCommand = new RelayCommand(obj => SaveButton());
            CancelCommand = new RelayCommand(obj => CancelButton());
        }

        private void LoadData()
        {
            db = new QuanLyCafeEntities();
            var ds = db.NHACUNGCAPs.OrderBy(n => n.MANCC).ToList();
            DanhSachNCC = new ObservableCollection<NHACUNGCAP>(ds);
            DanhSachView = CollectionViewSource.GetDefaultView(DanhSachNCC);
            DanhSachView.Filter = FilterNCC;
        }

        private bool FilterNCC(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            NHACUNGCAP ncc = obj as NHACUNGCAP;
            if (ncc == null) return false;

            string kw = SearchText.ToLower();
            bool matchMa = ncc.MANCC?.ToLower().Contains(kw) == true;
            bool matchTen = ncc.TENNCC?.ToLower().Contains(kw) == true;
            bool matchSDT = ncc.SDT?.ToLower().Contains(kw) == true;

            return matchMa || matchTen || matchSDT;
        }

        private void AddButton()
        {
            NewNCC = new NhaCungCapInput { IsEdit = false };
            FormTitle = "Thêm nhà cung cấp";
            IsFormVisible = Visibility.Visible;
        }

        private void UpdateButton()
        {
            if (SelectedNCC == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewNCC = new NhaCungCapInput
            {
                IsEdit = true,
                MaNCC = SelectedNCC.MANCC,
                TenNCC = SelectedNCC.TENNCC,
                SDT = SelectedNCC.SDT,
                DiaChi = SelectedNCC.DIACHI
            };
            FormTitle = "Sửa nhà cung cấp";
            IsFormVisible = Visibility.Visible;
        }

        // Thay thế hoàn toàn db.sp_XoaNhaCungCap bằng xử lý ORM
        private void DeleteButton()
        {
            if (SelectedNCC == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhà cung cấp \"{SelectedNCC.TENNCC}\"?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                db = new QuanLyCafeEntities();
                var nccOriginal = db.NHACUNGCAPs.Find(SelectedNCC.MANCC);
                if (nccOriginal != null)
                {
                    db.NHACUNGCAPs.Remove(nccOriginal);
                    db.SaveChanges(); // Thực hiện xoá dòng dữ liệu trong DB
                    LoadData();
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Nhà cung cấp không tồn tại hoặc đã bị xóa từ trước.");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi xóa nhà cung cấp (Có thể dữ liệu đang được sử dụng ở phiếu nhập): " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Thay thế hoàn toàn db.sp_ThemNhaCungCap và db.sp_SuaNhaCungCap
        private void SaveButton()
        {
            if (NewNCC == null || string.IsNullOrWhiteSpace(NewNCC.MaNCC) || string.IsNullOrWhiteSpace(NewNCC.TenNCC))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã và Tên nhà cung cấp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                db = new QuanLyCafeEntities();

                if (NewNCC.IsEdit == false)
                {
                    // Check trùng mã
                    if (db.NHACUNGCAPs.Any(n => n.MANCC == NewNCC.MaNCC))
                    {
                        MessageBox.Show("Mã nhà cung cấp đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var ncc = new NHACUNGCAP
                    {
                        MANCC = NewNCC.MaNCC,   // Sửa thành MaNCC
                        TENNCC = NewNCC.TenNCC, // Sửa thành TenNCC
                        SDT = string.IsNullOrWhiteSpace(NewNCC.SDT) ? null : NewNCC.SDT,
                        DIACHI = string.IsNullOrWhiteSpace(NewNCC.DiaChi) ? null : NewNCC.DiaChi
                    };
                    db.NHACUNGCAPs.Add(ncc);
                }
                else
                {
                    var nccOriginal = db.NHACUNGCAPs.Find(NewNCC.MaNCC);
                    if (nccOriginal != null)
                    {
                        nccOriginal.TENNCC = NewNCC.TenNCC;
                        nccOriginal.SDT = string.IsNullOrWhiteSpace(NewNCC.SDT) ? null : NewNCC.SDT;
                        nccOriginal.DIACHI = string.IsNullOrWhiteSpace(NewNCC.DiaChi) ? null : NewNCC.DiaChi;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy đối tượng gốc!");
                        return;
                    }
                }

                db.SaveChanges(); // Đồng bộ thực tế vào CSDL SQL Server
                LoadData();
                IsFormVisible = Visibility.Collapsed;
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton()
        {
            IsFormVisible = Visibility.Collapsed;
            NewNCC = new NhaCungCapInput();
        }
    }
}