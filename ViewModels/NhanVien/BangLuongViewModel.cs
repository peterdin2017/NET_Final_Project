using NET_Final_Project.Helpers;
using NET_Final_Project.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace NET_Final_Project.ViewModels.NhanVien
{
    public class BangLuongViewModel : BaseViewModel
    {
        private QuanLyCafeEntities db = new QuanLyCafeEntities();

        private ObservableCollection<BANGLUONG> _danhSachBangLuong;
        public ObservableCollection<BANGLUONG> DanhSachBangLuong
        {
            get
            {
                return _danhSachBangLuong;
            }
            set
            {
                _danhSachBangLuong = value; OnPropertyChanged("DanhSachBangLuong");
            }
        }

        private ObservableCollection<NHANVIEN> _danhSachNhanVien;
        public ObservableCollection<NHANVIEN> DanhSachNhanVien
        {
            get
            {
                return _danhSachNhanVien;
            }
            set
            {
                _danhSachNhanVien = value; OnPropertyChanged("DanhSachNhanVien");
            }
        }

        private NHANVIEN _nhanVienChon;
        public NHANVIEN NhanVienChon
        {
            get
            {
                return _nhanVienChon;
            }
            set
            {
                _nhanVienChon = value; OnPropertyChanged("NhanVienChon");
            }
        }

        private int _thangChon;
        public int ThangChon
        {
            get
            {
                return _thangChon;
            }
            set
            {
                _thangChon = value; OnPropertyChanged("ThangChon");
            }
        }

        private int _namChon;
        public int NamChon
        {
            get
            {
                return _namChon;
            }
            set
            {
                _namChon = value; OnPropertyChanged("NamChon");
            }
        }

        private string _tongKet;
        public string TongKet
        {
            get
            {
                return _tongKet;
            }
            set
            {
                _tongKet = value; OnPropertyChanged("TongKet");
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

        public RelayCommand XemCommand
        {
            get; set;
        }

        public BangLuongViewModel()
        {
            ThangChon = DateTime.Now.Month;
            NamChon = DateTime.Now.Year;

            DanhSachThang = new List<int>();
            for (int i = 1; i <= 12; i++) DanhSachThang.Add(i);

            DanhSachNam = new List<int>();
            for (int i = DateTime.Now.Year; i >= DateTime.Now.Year - 4; i--) DanhSachNam.Add(i);

            var list = db.NHANVIENs.Where(nv => nv.TRANGTHAI == "Đang làm").OrderBy(nv => nv.HOTEN).ToList();
            list.Insert(0, new NHANVIEN { MANV = null, HOTEN = "-- Tất cả --" });
            DanhSachNhanVien = new ObservableCollection<NHANVIEN>(list);
            NhanVienChon = DanhSachNhanVien[0];

            XemCommand = new RelayCommand(obj => LoadData());
            CapNhatLuongCommand = new RelayCommand(obj => CapNhatBangLuong());
            LoadData();
        }

        private void LoadData()
        {
            var list = db.BANGLUONGs
                .Include("NHANVIEN")
                .ToList();

            if (NhanVienChon != null &&
                NhanVienChon.MANV != null)
            {
                list = list.Where(x =>
                    x.MANV == NhanVienChon.MANV)
                    .ToList();
            }

            list = list.Where(x =>
                x.THANG == ThangChon &&
                x.NAM == NamChon)
                .ToList();

            DanhSachBangLuong = new ObservableCollection<BANGLUONG>(list);

            decimal tongChiLuong = 0;


            foreach (var item in DanhSachBangLuong)
            {
                tongChiLuong += item.TONGLUONG;
            }

            TongKet =
                $"Tổng: {DanhSachBangLuong.Count} nhân viên | Tổng chi lương: {tongChiLuong:N0} đ";
        }

        //Nút cập nhật lương
        public RelayCommand CapNhatLuongCommand
        {
            get; set;
        }

        private void CapNhatBangLuong()
        {
            try
            {
                // Xóa bảng lương cũ của tháng đang chọn
                var dsCu = db.BANGLUONGs.Where(x =>
                    x.THANG == ThangChon &&
                    x.NAM == NamChon);

                db.BANGLUONGs.RemoveRange(dsCu);

                db.SaveChanges();

                // Danh sách nhân viên
                var dsNhanVien = db.NHANVIENs
                    .Where(x => x.TRANGTHAI == "Đang làm")
                    .ToList();

                int stt = 1;

                foreach (var nv in dsNhanVien)
                {
                    decimal soNgayCong =
                        db.CHAMCONGs.Count(cc =>
                            cc.MANV == nv.MANV &&
                            cc.NGAYLAM.Month == ThangChon &&
                            cc.NGAYLAM.Year == NamChon &&
                            cc.CHECKIN != null &&
                            cc.CHECKOUT != null);

                    decimal luongCoBan = 200000;

                    decimal tongLuong =
                        soNgayCong * luongCoBan;

                    BANGLUONG bl = new BANGLUONG();

                    bl.MABANGLUONG = "BL" + stt.ToString("000");

                    bl.MANV = nv.MANV;
                    bl.THANG = ThangChon;
                    bl.NAM = NamChon;

                    bl.LUONGCOBAN = luongCoBan;
                    bl.PHUCAP = 0;
                    bl.THUONG = 0;
                    bl.KHAUTRU = 0;

                    bl.SONGAYCONG = soNgayCong;

                    bl.TONGLUONG = tongLuong;

                    bl.TRANGTHAI = "Chưa trả";

                    db.BANGLUONGs.Add(bl);

                    stt++;
                }

                db.SaveChanges();

                MessageBox.Show("Cập nhật bảng lương thành công!");

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}