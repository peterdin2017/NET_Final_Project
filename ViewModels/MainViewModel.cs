using NET_Final_Project.ViewModels.NhanVien;
using NET_Final_Project.Helpers;
using NET_Final_Project.ViewModels.TrangChu;
using NET_Final_Project.Models;
using NET_Final_Project.ViewModels;
using NET_Final_Project.ViewModels.Ban;
using NET_Final_Project.ViewModels.ThucDon;
using NET_Final_Project.ViewModels.ThongKe;
using NET_Final_Project.ViewModels.HoaDon;
using NET_Final_Project.ViewModels.KhachHang;
using NET_Final_Project.ViewModels.KhoVaNhapHang;
using NET_Final_Project.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

//ToDo: Chưa làm xong phần ThucDon
namespace NET_Final_Project.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        //Thông tin tài khoản hiện tại
        private string _currentUsername;
        public string CurrentUsername
        {
            get
            {
                return _currentUsername;
            }
            set
            {
                if (_currentUsername != value)
                {
                    _currentUsername = value;
                    OnPropertyChanged("CurrentUsername");
                }
            }
        }

        //Role hiện tại
        private string _currentRole;
        public string CurrentRole
        {
            get
            {
                return _currentRole;
            }
            set
            {
                if (_currentRole != value)
                {
                    _currentRole = value;
                    OnPropertyChanged("CurrentRole");
                }
            }
        }

        
        //View hiện tại
        private object _currentView;
        public object CurrentView
        {
            get
            {
                return _currentView;
            }
            set
            {
                if (_currentView != value)
                {
                    _currentView = value;
                    OnPropertyChanged("CurrentView");
                }
            }
        }

        #region AnHienChucNang
        public Visibility BanVisible
        {
            get
            {
                return CurrentUser.CoQuyenBan
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }
        public Visibility NhanVienVisible
        {
            get
            {
                if (CurrentUser.CoQuyenNhanVien)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public Visibility CaLamVisible
        {
            get
            {
                if (CurrentUser.CoQuyenCaLam)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public Visibility HoaDonVisible
        {
            get
            {
                if (CurrentUser.CoQuyenHoaDon)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public Visibility MenuVisible
        {
            get
            {
                if (CurrentUser.CoQuyenMenu)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public Visibility NhapHangVisible
        {
            get
            {
                if (CurrentUser.CoQuyenNhapHang)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public Visibility KhachHangVisible
        {
            get
            {
                if (CurrentUser.CoQuyenKhachHang)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public Visibility ThongKeVisible
        {
            get
            {
                if (CurrentUser.CoQuyenThongKe)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        #endregion
        //Constructor
        public MainViewModel()
        {
            //Cho mặc định là trang chủ khi đăng nhập thành công
            CurrentView = new TrangChuViewModel();

            //Thông tin tài khoản hiện tại
            CurrentUsername = CurrentUser.Username;
            CurrentRole = CurrentUser.Quyen;

            //Thông tin tải khoản
            ThongTinTaiKhoanCommand = new RelayCommand(obj => ThongTinTaiKhoanButton());

            //Trang chủ
            //Nút trang chủ
            TrangChuCommand = new RelayCommand(obj => TrangChuButton());

            //Bàn
            //Nút bàn
            BanCommand = new RelayCommand(obj => BanButton());

            //Nhân viên
            //Nút danh sách nhân viên
            DanhSachNhanVienCommand = new RelayCommand(obj => DanhSachNhanVienButton());

            //Nút chấm công
            ChamCongCommand = new RelayCommand(obj => ChamCongButton());

            //Nút phân công
            PhanCongCommand = new RelayCommand(obj => PhanCongButton());

            //Nút bảng công
            BangCongCommand = new RelayCommand(obj => BangCongButton());

            //Nút bảng lương
            BangLuongCommand = new RelayCommand(obj => BangLuongButton());

            //Nút danh sách tài khoản
            DanhSachTaiKhoanCommand = new RelayCommand(obj => DanhSachTaiKhoanButton());

            //Thực đơn
            //Nút thực đơn
            DanhSachThucDonCommand = new RelayCommand(obj => DanhSachThucDonButton());

            //Nút hóa đơn
            DanhSachHoaDonCommand = new RelayCommand(obj => DanhSachHoaDonButton());

            //Nút kho và nhập hàng
            //Danh sách nhà cung cấp        
            DanhSachNhaCungCapCommand = new RelayCommand(obj => DanhSachNhaCungCapButton());
            DanhSachPhieuNhapCommand = new RelayCommand(obj => DanhSachPhieuNhapButton());
            DanhSachNguyenLieuCommand = new RelayCommand(obj => DanhSachNguyenLieuButton());

            //Nút khách hàng
            DanhSachKhachHangCommand = new RelayCommand(obj => DanhSachKhachHangButton());

            //Nút thống kê
            ThongKeCommand = new RelayCommand(obj => ThongKeButton());


            //Nút đăng xuất
            LogoutCommand = new RelayCommand(obj => LogoutButton());
        }
        //Nút thông tin tài khoản
        public RelayCommand ThongTinTaiKhoanCommand
        {
            get; set;
        }

        private void ThongTinTaiKhoanButton()
        {
            CurrentView = new ThongTinTaiKhoanViewModel();
        }
        //Nút đăng xuất
        public RelayCommand LogoutCommand
        {
            get; set;
        }

        private void LogoutButton()
        {
            //Mở lại LoginView
            LoginView login = new LoginView();
            login.Show();

            //Đóng MainView
            foreach (Window window in Application.Current.Windows)
            {
                //Nếu cửa sổ là MainView thì đóng nó
                if (window is MainView)
                {
                    window.Close();
                    break; // Thoát vòng lặp sau khi đóng cửa sổ
                }
            }
        }

        //Trang chủ
        //Nút trang chủ
        public RelayCommand TrangChuCommand
        {
            get; set;
        }

        private void TrangChuButton()
        {
            CurrentView = new TrangChuViewModel();
        }
        
        //Bàn
        //Nút bàn
        public RelayCommand BanCommand
        {
            get; set;
        }

        private void BanButton()
        {
            CurrentView = new QuanLyBanViewModel();
        }
        
        //Nhân viên
        //Nút danh sách nhân viên
        public RelayCommand DanhSachNhanVienCommand
        {
            get; set;
        }
       
        private void DanhSachNhanVienButton()
        {
            CurrentView = new DanhSachNhanVienViewModel();
        }
        
        //Nút chấm công trong Nhân viên
        public RelayCommand ChamCongCommand
        {
            get;
            set;
        }
        
        private void ChamCongButton()
        {
            CurrentView = new ChamCongViewModel();
        }

        //Nút phân công trong Nhân viên
        public RelayCommand PhanCongCommand
        {
            get;
            set;
        }
        
        private void PhanCongButton()
        {
            CurrentView = new PhanCongViewModel();
        }

        //Nút bảng công
        public RelayCommand BangCongCommand
        {
            get;
            set;
        }
        
        private void BangCongButton()
        {
            CurrentView = new BangCongViewModel();
        }
        
        //Nút bảng lương
        public RelayCommand BangLuongCommand
        {
            get;
            set;
        }

        private void BangLuongButton()
        {
            CurrentView = new BangLuongViewModel();
        }
        
        //Nút danh sách tải khoản
        public RelayCommand DanhSachTaiKhoanCommand
        {
            get;
            set;
        }

        private void DanhSachTaiKhoanButton()
        {
            CurrentView = new DanhSachTaiKhoanViewModel();
        }
        //Thực đơn
        public RelayCommand DanhSachThucDonCommand
        {
            get; set;
        }
        private void DanhSachThucDonButton()
        {
            CurrentView = new DanhSachThucDonViewModel();
        }
        

        //Hóa đơn
        public RelayCommand DanhSachHoaDonCommand
        {
            get;
            set;
        }

        private void DanhSachHoaDonButton()
        {
            CurrentView = new DanhSachHoaDonViewModel();
        }

        //Kho và nhập hàng
        //Danh sách nhà cung cấp
        public RelayCommand DanhSachNhaCungCapCommand
        {
            get;
            set;
        }

        private void DanhSachNhaCungCapButton()
        {
            CurrentView = new DanhSachNhaCungCapViewModel();
        }
        //Danh sách phiếu nhập
        public RelayCommand DanhSachPhieuNhapCommand
        {
            get;
            set;
        }

        private void DanhSachPhieuNhapButton()
        {
            CurrentView = new DanhSachPhieuNhapViewModel();
        }

        //Danh sách nguyên liệu
        public RelayCommand DanhSachNguyenLieuCommand
        {
            get;
            set;
        }
        
        private void DanhSachNguyenLieuButton()
        {
            CurrentView = new DanhSachNguyenLieuViewModel();
        }
        
        //Khách hàng
        public RelayCommand DanhSachKhachHangCommand
        {
            get;
            set;
        }

        public void DanhSachKhachHangButton()
        {
            CurrentView = new DanhSachKhachHangViewModel();
        }


        //Thống kê
       
        public RelayCommand ThongKeCommand
        {
            get;
            set;
        }

        private void ThongKeButton()
        {
            CurrentView = new ThongKeViewModel();
        }
        
    }
}
