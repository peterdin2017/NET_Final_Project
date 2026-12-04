using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using NET_Final_Project.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

// TODO: Cần thêm chức năng quên mật khẩu
namespace NET_Final_Project.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        private string _username;
        public string Username
        {
            get
            {
                return _username;
            }
            set
            {
                _username = value;
                OnPropertyChanged("Username");
            }
        }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(LoginButton);
        }
        //Nút đăng nhập
        public RelayCommand LoginCommand
        {
            get;
            set;
        }
        private void LoginButton(object obj)
        {
            PasswordBox pwdBox = obj as PasswordBox;
            string password = pwdBox.Password;

            TAIKHOAN tk = db.TAIKHOANs.FirstOrDefault(x => x.TENTK == Username && x.MATKHAU == password);

            // Kiểm tra tài khoản tồn tại trước
            if (tk == null)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Sau đó mới kiểm tra trạng thái nhân viên
            NHANVIEN nv = db.NHANVIENs.FirstOrDefault(x => x.MANV == tk.MANV);
            if (nv != null && (nv.TRANGTHAI == "Nghỉ" || nv.TRANGTHAI == "Tạm nghỉ"))
            {
                MessageBox.Show("Tài khoản này đã bị vô hiệu hóa!\nVui lòng liên hệ quản lí", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Lưu thông tin vào CurrentUser
            CurrentUser.Username = tk.TENTK;
            CurrentUser.Quyen = tk.QUYEN;
            CurrentUser.HoTen = tk.NHANVIEN.HOTEN;
            CurrentUser.MaNV = tk.MANV;
            MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);

            MainView main = new MainView();
            main.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window is LoginView)
                {
                    window.Close();
                    break;
                }
            }
        }

    }
}
