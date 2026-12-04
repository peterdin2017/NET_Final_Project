namespace NET_Final_Project.Helpers
{
    public static class CurrentUser
    {
        // Thông tin người dùng đang đăng nhập
        public static string Username
        {
            get; set;
        }

        public static string HoTen
        {
            get; set;
        }

        public static string Quyen
        {
            get; set;
        }

        public static string MaNV
        {
            get; set;
        }

        // Kiểm tra quyền
        public static bool IsAdmin
        {
            get
            {
                if (Quyen == "Admin")
                    return true;

                return false;
            }
        }

        public static bool IsQuanLy
        {
            get
            {
                if (Quyen == "Quản lý")
                    return true;

                return false;
            }
        }

        public static bool IsNhanVien
        {
            get
            {
                if (Quyen == "Nhân viên")
                    return true;

                return false;
            }
        }

        // Phân quyền chức năng
        public static bool CoQuyenBan
        {
            get
            {
                if (IsAdmin || IsQuanLy || IsNhanVien)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenNhanVien
        {
            get
            {
                if (IsAdmin || IsQuanLy)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenCaLam
        {
            get
            {
                if (IsAdmin || IsQuanLy)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenHoaDon
        {
            get
            {
                if (IsAdmin || IsQuanLy || IsNhanVien)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenMenu
        {
            get
            {
                if (IsAdmin || IsQuanLy)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenNhapHang
        {
            get
            {
                if (IsAdmin || IsQuanLy)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenKhachHang
        {
            get
            {
                if (IsAdmin || IsQuanLy)
                    return true;

                return false;
            }
        }

        public static bool CoQuyenThongKe
        {
            get
            {
                if (IsAdmin || IsQuanLy)
                    return true;

                return false;
            }
        }
    }
}