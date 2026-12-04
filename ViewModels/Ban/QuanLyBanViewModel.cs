using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.Ban
{

    public class BanItem
    {
        public string MABAN
        {
            get; set;
        }
        public string TENBAN
        {
            get; set;
        }
        public string TRANGTHAI
        {
            get; set;
        }
        public string MAHD_HIEN_TAI
        {
            get; set;
        }
        public string MauNen
        {
            get
            {
                switch (TRANGTHAI)
                {
                    case "Đang sử dụng": return "#E74C3C";
                    case "Đã đặt": return "#F39C12";
                    default: return "#27AE60"; // Trống
                }
            }
        }
    }


    public class QuanLyBanViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        // Danh sách bàn hiển thị lên giao diện GirdView/ListView
        private ObservableCollection<BanItem> _danhSachBan;
        public ObservableCollection<BanItem> DanhSachBan
        {
            get
            {
                return _danhSachBan;
            }
            set
            {
                _danhSachBan = value; OnPropertyChanged("DanhSachBan");
            }
        }

        // Đối tượng quản lý màn hình gọi món (Dùng để hiển thị View con đè lên lưới bàn)
        private OrderMonViewModel _orderMonVM;
        public OrderMonViewModel OrderMonVM
        {
            get
            {
                return _orderMonVM;
            }
            set
            {
                _orderMonVM = value;
                OnPropertyChanged("OrderMonVM");
                OnPropertyChanged("IsLuoiBanVisible");
                OnPropertyChanged("IsOrderVisible");
            }
        }

        // Bàn được chọn
        private BanItem _selectedBan;
        public BanItem SelectedBan
        {
            get
            {
                return _selectedBan;
            }

            set
            {
                _selectedBan = value;
                OnPropertyChanged("SelectedBan");

                if (_selectedBan != null)
                {
                    MaBan = _selectedBan.MABAN;
                    TenBan = _selectedBan.TENBAN;
                    TrangThai = _selectedBan.TRANGTHAI;
                }
            }


        }

        // Nhập dữ liệu
        private string _maBan;
        public string MaBan
        {
            get
            {
                return _maBan;
            }
            set
            {
                _maBan = value;
                OnPropertyChanged("MaBan");
            }
        }

        private string _tenBan;
        public string TenBan
        {
            get
            {
                return _tenBan;
            }
            set
            {
                _tenBan = value;
                OnPropertyChanged("TenBan");
            }
        }

        private string _trangThai;
        public string TrangThai
        {
            get
            {
                return _trangThai;
            }
            set
            {
                _trangThai = value;
                OnPropertyChanged("TrangThai");
            }
        }



        // Command khi người dùng nhấn chọn vào một bàn cụ thể
        public RelayCommand ChonBanCommand
        {
            get; set;
        }

        public RelayCommand ThemBanCommand
        {
            get; set;
        }

        public RelayCommand SuaBanCommand
        {
            get; set;
        }

        public RelayCommand XoaBanCommand
        {
            get; set;
        }



        public Visibility IsLuoiBanVisible
        {
            get
            {
                if (OrderMonVM == null)
                {
                    return Visibility.Visible;
                }
                else
                {
                    return Visibility.Collapsed;
                }
            }
        }

        public Visibility IsOrderVisible
        {
            get
            {
                if (OrderMonVM != null)
                {
                    return Visibility.Visible;
                }
                else
                {
                    return Visibility.Collapsed;
                }
            }
        }
        public QuanLyBanViewModel()
        {
            DanhSachBan = new ObservableCollection<BanItem>();
            ChonBanCommand = new RelayCommand(obj => ThucHienChonBan(obj));

            ThemBanCommand = new RelayCommand(obj => ThemBan());

            SuaBanCommand = new RelayCommand(obj => SuaBan());

            XoaBanCommand = new RelayCommand(obj => XoaBan());



            LoadDanhSachBan();
        }

        // Tải danh sách bàn bằng SQL thuần gọi Stored Procedure
        public void LoadDanhSachBan()
        {
            try
            {
                db = new QuanLyCafeEntities();

                var data = db.BANs
                    .Select(b => new BanItem
                    {
                        MABAN = b.MABAN,
                        TENBAN = b.TENBAN,
                        TRANGTHAI = b.TRANGTHAI,

                        MAHD_HIEN_TAI = db.HOADONs
                            .Where(h =>
                                h.MABAN == b.MABAN &&
                                h.TRANGTHAI == "Chưa thanh toán")
                            .Select(h => h.MAHD)
                            .FirstOrDefault()
                    })
                    .ToList();

                DanhSachBan.Clear();

                foreach (var item in data)
                {
                    DanhSachBan.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Logic xử lý điều hướng khi bấm vào bàn
        private void ThucHienChonBan(object obj)
        {
            BanItem banDuocChon = obj as BanItem;
            if (banDuocChon == null) return;

            try
            {
                db = new QuanLyCafeEntities();
                string maHD = banDuocChon.MAHD_HIEN_TAI;

                // Nếu bàn trống (chưa có hóa đơn), tiến hành tạo hóa đơn mới bằng SQL thuần trước
                if (string.IsNullOrEmpty(maHD))
                {
                    string maMoi = "HD" + DateTime.Now.Ticks.ToString().Substring(10);

                    HOADON hd = new HOADON
                    {
                        MAHD = maMoi,
                        MABAN = banDuocChon.MABAN,
                        NGAYLAP = DateTime.Now,
                        TRANGTHAI = "Chưa thanh toán"
                    };

                    db.HOADONs.Add(hd);

                    BAN banUpdate = db.BANs.FirstOrDefault(x => x.MABAN == banDuocChon.MABAN);

                    if (banUpdate != null)
                    {
                        banUpdate.TRANGTHAI = "Đang sử dụng";
                    }

                    db.SaveChanges();

                    maHD = maMoi;
                }

                // Khởi tạo file ViewModel thứ 2 và truyền dữ liệu sang
                OrderMonVM = new OrderMonViewModel(maHD, banDuocChon.TENBAN, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở bàn: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ThemBan()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(MaBan) ||
                    string.IsNullOrWhiteSpace(TenBan))
                {
                    MessageBox.Show("Nhập đầy đủ thông tin!");
                    return;
                }

                BAN banTonTai = db.BANs
                    .FirstOrDefault(x => x.MABAN == MaBan);

                if (banTonTai != null)
                {
                    MessageBox.Show("Mã bàn đã tồn tại!");
                    return;
                }

                BAN ban = new BAN
                {
                    MABAN = MaBan,
                    TENBAN = TenBan,
                    TRANGTHAI = "Trống"
                };

                db.BANs.Add(ban);

                db.SaveChanges();

                LoadDanhSachBan();

                MessageBox.Show("Thêm bàn thành công!");

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void SuaBan()
        {
            try
            {
                if (SelectedBan == null)
                {
                    MessageBox.Show("Chọn bàn cần sửa!");
                    return;
                }
                
                BAN ban = db.BANs
                    .FirstOrDefault(x => x.MABAN == SelectedBan.MABAN);

                if (ban == null)
                    return;

                ban.TENBAN = TenBan;
                ban.TRANGTHAI = TrangThai;

                db.SaveChanges();

                LoadDanhSachBan();

                MessageBox.Show("Sửa bàn thành công!");

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void XoaBan()
        {
            try
            {
                if (SelectedBan == null)
                {
                    MessageBox.Show("Chọn bàn cần xóa!");
                    return;
                }

                BAN ban = db.BANs
                    .FirstOrDefault(x => x.MABAN == SelectedBan.MABAN);

                if (ban == null)
                    return;

                db.BANs.Remove(ban);

                db.SaveChanges();

                LoadDanhSachBan();

                MessageBox.Show("Xóa bàn thành công!");

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void ClearForm()
        {
            MaBan = "";
            TenBan = "";
            TrangThai = "Trống";

            SelectedBan = null;
        }




    }
}