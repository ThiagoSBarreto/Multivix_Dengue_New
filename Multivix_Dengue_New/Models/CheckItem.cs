using Multivix_Dengue_New.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multivix_Dengue_New.Models
{
    public class CheckItem : BaseViewModel
    {
        public string Titulo { get; set; }

        private bool _isChecked;
        public bool isChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }
    }
}
