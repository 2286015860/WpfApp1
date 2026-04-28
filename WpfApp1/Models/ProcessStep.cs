using System;
using System.ComponentModel;

namespace WpfApp1.Models
{
    /// <summary>
    /// 线性流程中的步骤。
    /// </summary>
    public class ProcessStep : INotifyPropertyChanged
    {
        private int _stepNo;
        private Guid _configuredEventId;
        private string _configuredEventCode;
        private string _configuredEventName;

        public event PropertyChangedEventHandler PropertyChanged;

        public Guid Id { get; set; } = Guid.NewGuid();

        public int StepNo
        {
            get => _stepNo;
            set
            {
                _stepNo = value;
                OnPropertyChanged(nameof(StepNo));
            }
        }

        public Guid ConfiguredEventId
        {
            get => _configuredEventId;
            set
            {
                _configuredEventId = value;
                OnPropertyChanged(nameof(ConfiguredEventId));
            }
        }

        public string ConfiguredEventCode
        {
            get => _configuredEventCode;
            set
            {
                _configuredEventCode = value;
                OnPropertyChanged(nameof(ConfiguredEventCode));
            }
        }

        public string ConfiguredEventName
        {
            get => _configuredEventName;
            set
            {
                _configuredEventName = value;
                OnPropertyChanged(nameof(ConfiguredEventName));
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
