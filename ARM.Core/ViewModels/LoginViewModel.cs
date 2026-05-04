using ARM.Core.Services;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ARM.Core.ViewModels
{
    internal class LoginViewModel : ViewModelBase
    {
        private readonly UserServices _userServices;
        private string _login = string.Empty;

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }
    }
}
