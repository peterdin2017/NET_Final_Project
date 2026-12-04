using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Linq;
using System.Windows.Media.Imaging;
namespace NET_Final_Project.ViewModels
{
    //TODO: Cần thêm thư mục Images để thêm vào ảnh thẻ nhân viên
    public class ThongTinTaiKhoanViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        #region Properties

        private string _tenTK;
        public string TenTK
        {
            get => _tenTK;
            set
            {
                _tenTK = value;
                OnPropertyChanged("TenTK");
            }
        }

        private string _hoTen;
        public string HoTen
        {
            get => _hoTen;
            set
            {
                _hoTen = value;
                OnPropertyChanged("HoTen");
            }
        }

        private string _maNV;
        public string MaNV
        {
            get => _maNV;
            set
            {
                _maNV = value;
                OnPropertyChanged("MaNV");
            }
        }

        private string _sdt;
        public string SDT
        {
            get => _sdt;
            set
            {
                _sdt = value;
                OnPropertyChanged("SDT");
            }
        }

        private string _chucVu;
        public string ChucVu
        {
            get => _chucVu;
            set
            {
                _chucVu = value;
                OnPropertyChanged("ChucVu");
            }
        }

        private string _quyen;
        public string Quyen
        {
            get => _quyen;
            set
            {
                _quyen = value;
                OnPropertyChanged("Quyen");
            }
        }

        private DateTime? _ngaySinh;
        public DateTime? NgaySinh
        {
            get => _ngaySinh;
            set
            {
                _ngaySinh = value;
                OnPropertyChanged("NgaySinh");
            }
        }

        private DateTime _ngayVaoLam;
        public DateTime NgayVaoLam
        {
            get => _ngayVaoLam;
            set
            {
                _ngayVaoLam = value;
                OnPropertyChanged("NgayVaoLam");
            }
        }

        private BitmapImage _anhThe;
        public BitmapImage AnhThe
        {
            get => _anhThe;
            set
            {
                _anhThe = value;
                OnPropertyChanged("AnhThe");
            }
        }

        #endregion

        public ThongTinTaiKhoanViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            NHANVIEN nv = db.NHANVIENs.FirstOrDefault(x => x.MANV == CurrentUser.MaNV);

            if (nv == null)
                return;

            // Thông tin tài khoản
            TenTK = CurrentUser.Username;
            Quyen = CurrentUser.Quyen;

            // Thông tin nhân viên
            MaNV = nv.MANV;
            HoTen = nv.HOTEN;
            SDT = nv.SDT;
            ChucVu = nv.CHUCVU;

            NgaySinh = nv.NGAYSINH;
            NgayVaoLam = (DateTime)nv.NGAYVAOLAM;

            // Đường dẫn ảnh
            if (!string.IsNullOrEmpty(nv.ANHTHE))
            {
                try
                {
                    string debugPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        nv.ANHTHE);

                    var bitmap = new BitmapImage(new Uri(debugPath, UriKind.Absolute));
                    AnhThe = bitmap;
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Lỗi load ảnh: " + ex.Message);
                    AnhThe = null;
                }
            }

        }
    }
}