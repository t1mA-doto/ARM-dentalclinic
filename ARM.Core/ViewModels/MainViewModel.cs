using System;
using System.Collections.Generic;
using System.Text;

namespace ARM.Core.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string _title = "ARM DentalClinic";

        public string Title 
        { 
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }
    }
}
