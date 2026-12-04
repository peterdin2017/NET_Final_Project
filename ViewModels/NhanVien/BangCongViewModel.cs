using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace NET_Final_Project.ViewModels.NhanVien
{
    public class BangCongViewModel : BaseViewModel
    {
        private ObservableCollection<CHAMCONG> _danhSachChamCong;
        public ObservableCollection<CHAMCONG> DanhSachChamCong
        {
            get => _danhSachChamCong;
            set
            {
                if (_danhSachChamCong != value) { _danhSachChamCong = value; OnPropertyChanged(nameof(DanhSachChamCong)); }
            }
        }


        private ObservableCollection<KeyValuePair<string, string>> _danhSachNhanVien;
        public ObservableCollection<KeyValuePair<string, string>> DanhSachNhanVien
        {
            get => _danhSachNhanVien;
            set
            {
                if (_danhSachNhanVien != value) { _danhSachNhanVien = value; OnPropertyChanged(nameof(DanhSachNhanVien)); }
            }
        }

        private int _thangChon;
        public int ThangChon
        {
            get => _thangChon;
            set
            {
                if (_thangChon != value) { _thangChon = value; OnPropertyChanged(nameof(ThangChon)); }
            }
        }

        private int _namChon;
        public int NamChon
        {
            get => _namChon;
            set
            {
                if (_namChon != value) { _namChon = value; OnPropertyChanged(nameof(NamChon)); }
            }
        }

        private string _maNVChon;
        public string MaNVChon
        {
            get => _maNVChon;
            set
            {
                if (_maNVChon != value) { _maNVChon = value; OnPropertyChanged(nameof(MaNVChon)); }
            }
        }

        private CHAMCONG _dongDangChon;
        public CHAMCONG DongDangChon
        {
            get => _dongDangChon;
            set
            {
                if (_dongDangChon != value) { _dongDangChon = value; OnPropertyChanged(nameof(DongDangChon)); }
            }
        }

        private string _tongKet;
        public string TongKet
        {
            get => _tongKet;
            set
            {
                if (_tongKet != value) { _tongKet = value; OnPropertyChanged(nameof(TongKet)); }
            }
        }

        public List<int> DanhSachThang
        {
            get; set;
        }
        public List<int> DanhSachNam
        {
            get; set;
        }

        // COMMANDS
        public ICommand XemCommand
        {
            get; set;
        }
        public ICommand LuuCommand
        {
            get; set;
        }

        // CONSTRUCTOR
        public BangCongViewModel()
        {
            ThangChon = DateTime.Now.Month;
            NamChon = DateTime.Now.Year;
            MaNVChon = null;

            DanhSachThang = new List<int>();
            for (int i = 1; i <= 12; i++)
            {
                DanhSachThang.Add(i);
            }

            DanhSachNam = new List<int>();
            for (int i = DateTime.Now.Year; i >= DateTime.Now.Year - 4; i--)
            {
                DanhSachNam.Add(i);
            }

            DanhSachChamCong = new ObservableCollection<CHAMCONG>();

            XemCommand = new RelayCommand(ExecXem);
            LuuCommand = new RelayCommand(ExecLuu, CanLuu);

            LoadDanhSachNhanVien();
            ExecXem(null);
        }


        private void LoadDanhSachNhanVien()
        {
            DanhSachNhanVien = new ObservableCollection<KeyValuePair<string, string>>();

   
            DanhSachNhanVien.Add(new KeyValuePair<string, string>(null, "-- Tất cả --"));

            try
            {
                using (var db = new QuanLyCafeEntities())
                {
                    var danhSach = db.NHANVIENs
                        .Where(nv => nv.TRANGTHAI == "Đang làm")
                        .OrderBy(nv => nv.HOTEN)
                        .Select(nv => new { nv.MANV, nv.HOTEN })
                        .ToList();

                    foreach (var nv in danhSach)
                    {
                        DanhSachNhanVien.Add(new KeyValuePair<string, string>(nv.MANV, nv.HOTEN));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load nhân viên: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecXem(object param)
        {
            DanhSachChamCong.Clear();
            DongDangChon = null;

            try
            {
                using (var db = new QuanLyCafeEntities())
                {
            
                    var query = db.CHAMCONGs
                        .Include(cc => cc.NHANVIEN)
                        .Include(cc => cc.CALAM)
                        .Where(cc => cc.NGAYLAM != null &&
                                     cc.NGAYLAM.Month == ThangChon &&
                                     cc.NGAYLAM.Year == NamChon)
                        .AsQueryable();

                    // Lọc nhân viên nếu có chọn
                    if (!string.IsNullOrEmpty(MaNVChon))
                    {
                        query = query.Where(cc => cc.MANV == MaNVChon);
                    }

                    var ketQua = query
                        .OrderBy(cc => cc.MANV)
                        .ThenBy(cc => cc.NGAYLAM)
                        .ToList();

                    foreach (var cc in ketQua)
                    {
                        DanhSachChamCong.Add(cc);
                    }
                }

                TinhTongKet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng công: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanLuu(object param)
        {
            return DongDangChon != null;
        }

        private void ExecLuu(object param)
        {
            if (DongDangChon == null) return;


            if (DongDangChon.CHECKIN != null && DongDangChon.CHECKOUT != null)
            {
                if (DongDangChon.CHECKOUT <= DongDangChon.CHECKIN)
                {
                    MessageBox.Show("Giờ check-out phải sau giờ check-in.", "Lỗi dữ liệu",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                using (var db = new QuanLyCafeEntities())
                {
                  
                    var target = db.CHAMCONGs.FirstOrDefault(cc =>
                        cc.MANV == DongDangChon.MANV &&
                        cc.MACA == DongDangChon.MACA &&
                        cc.NGAYLAM == DongDangChon.NGAYLAM
                    );

                    if (target != null)
                    {
                  
                        target.CHECKIN = DongDangChon.CHECKIN;
                        target.CHECKOUT = DongDangChon.CHECKOUT;
                        db.SaveChanges();

                        MessageBox.Show("Lưu thành công!", "Thông báo",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        TinhTongKet();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu chấm công tương ứng để cập nhật!", "Lỗi",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TinhTongKet()
        {
            int tongNgayCong = DanhSachChamCong.Count(cc => cc.CHECKIN != null);
            TongKet = $"Tổng: {tongNgayCong} ngày công trong tháng {ThangChon}/{NamChon}";
        }
    }
}