using NET_Final_Project.Models;
using NET_Final_Project.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.NhanVien
{
    public class ChamCongViewModel : BaseViewModel
    {
        //Database
        private QuanLyCafeEntities db = new QuanLyCafeEntities();
        
        //Ngày chọn để xem và chấm công
        private DateTime _ngayChon = DateTime.Today;
        public DateTime NgayChon
        {
            get 
            {
                return _ngayChon; 
            }
            set
            {
                if (_ngayChon != value)
                {
                    _ngayChon = value;
                    OnPropertyChanged("NgayChon");
                    LoadDanhSachCa();
                    SelectedCa = null;
                    MaNVNhap = string.Empty;
                    ThongTinCC = null;
                }
            }
        }

        //Danh sách ca làm
        private ObservableCollection<CALAM> _danhSachCa;
        public ObservableCollection<CALAM> DanhSachCa
        {
            get
            {
                return _danhSachCa;
            }
            set
            {
                if (_danhSachCa != value)
                {
                    _danhSachCa = value;
                    OnPropertyChanged("DanhSachCa");
                }
            }
        }

        //Ca được chọn
        private CALAM _selectedCa;
        public CALAM SelectedCa
        {
            get
            {
                return _selectedCa;
            }
            set
            {
                if (_selectedCa != value)
                {
                    _selectedCa = value;
                    OnPropertyChanged("SelectedCa");
                    // Tự động tải thông tin chấm công khi đổi ca làm việc
                    LoadThongTinCC();
                }
            }
        }

        // Mã nhân viên được nhập để chấm công
        private string _maNVNhap;
        public string MaNVNhap
        {
            get
            {
                return _maNVNhap;
            }
            set
            {
                if (_maNVNhap != value)
                {
                    _maNVNhap = value;
                    OnPropertyChanged("MaNVNhap");
                    // Tự động tải thông tin chấm công khi nhân viên gõ xong mã của mình
                    LoadThongTinCC();
                }
            }
        }

        // Thông tin chấm công của nhân viên cho ca và ngày đã chọn
        private CHAMCONG _thongTinCC;
        public CHAMCONG ThongTinCC
        {
            get
            {
                return _thongTinCC;
            }
            set
            {
                if (_thongTinCC != value)
                {
                    _thongTinCC = value;
                    OnPropertyChanged("ThongTinCC");
                    OnPropertyChanged("CoThongTin");
                }
            }
        }
        
        public bool CoThongTin
        {
            get
            {
                if (ThongTinCC != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        //Constructor
        public ChamCongViewModel()
        {
            LoadDanhSachCa();
            CheckInCommand = new RelayCommand(obj => CheckInButton());
            CheckOutCommand = new RelayCommand(obj => CheckOutButton());
        }

        private void LoadDanhSachCa()
        {
            var data = db.CALAMs.Where(ca => ca.TRANGTHAI == "Hoạt động").OrderBy(ca => ca.MACA).ToList();

            DanhSachCa = new ObservableCollection<CALAM>(data);
        }

        //Load dữ liệu lên khi chấm công thành công
        private void LoadThongTinCC()
        {
            
            if (SelectedCa == null || string.IsNullOrWhiteSpace(MaNVNhap))
            {
                ThongTinCC = null;
                return;
            }

            try
            {
                string maNV = MaNVNhap.Trim().ToUpper();
                DateTime ngay = NgayChon.Date;

                CHAMCONG cc = db.CHAMCONGs
                    .Include("NHANVIEN")
                    .Include("CALAM")
                    .FirstOrDefault(x =>
                x.MANV == maNV &&
                x.MACA == SelectedCa.MACA &&
                x.NGAYLAM == ngay);

                ThongTinCC = cc;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thông tin: {ex.Message}");
            }
        }

        private bool KiemTraTruocKhiCham()
        {

            //Kiểm tra chấm công trong hôm nay
            DateTime ngaykt = NgayChon.Date;
            if (ngaykt != DateTime.Today)
            {
                MessageBox.Show("Chỉ được phép chấm công cho ngày hôm nay!","Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);

                return false;
            }
            if (SelectedCa == null)
            {
                MessageBox.Show("Vui lòng chọn ca làm việc!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(MaNVNhap))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string maNV = MaNVNhap.Trim().ToUpper();
            DateTime ngay = NgayChon.Date;

            using (var db = new QuanLyCafeEntities())
            {
                bool coPhancong = db.PHANCONGCAs.Any(pc =>
                    pc.MANV == maNV &&
                    pc.MACA == SelectedCa.MACA &&
                    pc.NGAYLAM == ngay
                );

                if (!coPhancong)
                {
                    MessageBox.Show("Nhân viên này không có trong lịch phân công ca đã chọn!", "Thông báo",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            return true;
        }
  
        //Nút
        //Nút check in
        public RelayCommand CheckInCommand
        {
            get; set;
        }

        private void CheckInButton()
        {
            //Kiểm tra trước khi chấm công
            if (!KiemTraTruocKhiCham()) 
            { 
                return; 
            }
                     
            string maNV = MaNVNhap.Trim().ToUpper();
            DateTime ngay = NgayChon.Date;

            try
            {
                CHAMCONG newcc = db.CHAMCONGs.FirstOrDefault(
                    cc => cc.MANV == maNV &&
                    cc.MACA == SelectedCa.MACA &&
                    cc.NGAYLAM == ngay
                );

                //Kiểm tra xem đã check in chưa
                if (newcc != null && newcc.CHECKIN != null)
                {
                    MessageBox.Show("Nhân viên này đã check-in ca này rồi!", "Thông báo",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadThongTinCC();
                    return;
                }

                //Nếu chưa chấm công thì taọ mới
                if (newcc == null)
                {
                    newcc = new CHAMCONG
                    {
                        MANV = maNV,
                        MACA = SelectedCa.MACA,
                        NGAYLAM = ngay,
                        CHECKIN = DateTime.Now
                    };
                    db.CHAMCONGs.Add(newcc);
                }
                else
                {
                    newcc.CHECKIN = DateTime.Now;
                }

                //Lưu lại database
                db.SaveChanges();
                db = new QuanLyCafeEntities();
                MessageBox.Show("Check-in thành công!", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
                LoadThongTinCC();
            }
            catch (Exception ex)
            {
                Exception innerEx = ex;
                while (innerEx.InnerException != null)
                    innerEx = innerEx.InnerException;

                MessageBox.Show(
                    $"Lỗi thực thi Check-in:\n\n" +
                    $"Outer: {ex.Message}\n\n" +
                    $"Inner: {innerEx.Message}",
                    "Lỗi hệ thống",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Nút check out
        public RelayCommand CheckOutCommand
        {
            get; set;
        }
        private void CheckOutButton()
        {
            if (!KiemTraTruocKhiCham()) return;

            string maNV = MaNVNhap.Trim().ToUpper();
            DateTime ngay = NgayChon.Date;

            if (ngay != DateTime.Today)
            {
                MessageBox.Show("Chỉ được phép chấm công cho ngày hôm nay!",
                    "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                CHAMCONG cc = db.CHAMCONGs.FirstOrDefault(c =>
                    c.MANV == maNV &&
                    c.MACA == SelectedCa.MACA &&
                    c.NGAYLAM == ngay
                );

                // Chưa check-in thì không thể check-out
                if (cc == null || cc.CHECKIN == null)
                {
                    MessageBox.Show("Nhân viên này chưa check-in ca này, không thể check-out!",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Đã check-out rồi
                if (cc.CHECKOUT != null)
                {
                    MessageBox.Show("Nhân viên này đã hoàn thành check-out ca này trước đó!",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadThongTinCC();
                    return;
                }

                // Thực hiện check-out
                cc.CHECKOUT = DateTime.Now;
                db.SaveChanges();
                db = new QuanLyCafeEntities();
                MessageBox.Show("Check-out thành công!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadThongTinCC();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thực thi Check-out: {ex.Message}", "Lỗi hệ thống",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}