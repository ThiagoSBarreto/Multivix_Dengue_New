using System;
using Multivix_Dengue_New.ViewModels;

namespace Multivix_Dengue_New.Models
{
    public class ImageModel : BaseViewModel
    {
        private string _path;
        public string Path { get => _path; set => SetProperty(ref _path, value); }

        private string _comment;
        public string Comment { get => _comment; set => SetProperty(ref _comment, value); }

        private bool _isResolved;
        public bool IsResolved { get => _isResolved; set => SetProperty(ref _isResolved, value); }
    }
}