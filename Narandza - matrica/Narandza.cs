using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Narandza___matrica
{
    public class Narandza : INotifyPropertyChanged
    {
        private bool _healthy;
        private string _badge;
        private static int brojac;

        public event PropertyChangedEventHandler PropertyChanged;

        public int Id { get; } = ++brojac;

        public bool Healthy
        {
            get => _healthy;
            set
            {
                if (_healthy == value) return; 
                _healthy = value;
                OnPropertyChanged();         
            }
        }

        public string Badge
        {
            get => _badge;
            set
            {
                if (_badge == value) return;
                _badge = value;
                OnPropertyChanged();          
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
