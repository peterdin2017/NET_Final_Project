using NET_Final_Project.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_Final_Project.Validators
{
    public class NguyenLieuInput : BaseViewModel
    {
        private bool _isEdit;
        public bool IsEdit
        {
            get
            {
                return _isEdit;
            }
            set
            {
                if (_isEdit != value)
                {
                    _isEdit = value;
                    OnPropertyChanged("IsEdit");
                }
            }
        }

        private string _maNL;
        public string MaNL
        {
            get
            {
                return _maNL;
            }
            set
            {
                if (value != null)
                {
                    _maNL = value;
                    OnPropertyChanged("MaNL");
                }
            }
        }

        private string _tenNL;
        public string TenNL
        {
            get
            {
                return _tenNL;
            }
            set
            {
                if (value != null)
                {
                    _tenNL = value;
                    OnPropertyChanged("TenNL");
                }
            }
        }

        private string _dvt;
        public string DVT
        {
            get
            {
                return _dvt;
            }
            set
            {
                if (value != null)
                {
                    _dvt = value;
                    OnPropertyChanged("DVT");
                }
            }
        }

        private double _soLuongTon;
        public double SoLuongTon
        {
            get
            {
                return _soLuongTon;
            }
            set
            {
                if (_soLuongTon != value)
                {
                    _soLuongTon = value;
                    OnPropertyChanged("SoLuongTon");
                }
            }
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(MaNL) && !string.IsNullOrWhiteSpace(TenNL);
        }
    }
}