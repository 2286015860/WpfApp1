using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Pages
{
    /// <summary>
    /// FlowPage.xaml 的交互逻辑
    /// </summary>
    public partial class FlowPage : UserControl, INotifyPropertyChanged
    {
        private readonly ProcessConfigService _processConfigService;
        private ProcessStep _selectedStep;
        private ConfiguredEvent _selectedConfiguredEvent;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<ConfiguredEvent> ConfiguredEvents => _processConfigService.ConfiguredEvents;
        public ObservableCollection<ProcessStep> ProcessSteps => _processConfigService.ProcessSteps;

        public ProcessStep SelectedStep
        {
            get => _selectedStep;
            set
            {
                _selectedStep = value;
                OnPropertyChanged(nameof(SelectedStep));

                if (_selectedStep == null)
                {
                    return;
                }

                // 如果该步骤引用的事件已从代码清单中移除，则下拉框保持空（流程图仍显示存储的 Code/Name）
                SelectedConfiguredEvent = ConfiguredEvents.FirstOrDefault(e => e.Id == _selectedStep.ConfiguredEventId);
            }
        }

        public ConfiguredEvent SelectedConfiguredEvent
        {
            get => _selectedConfiguredEvent;
            set
            {
                _selectedConfiguredEvent = value;
                OnPropertyChanged(nameof(SelectedConfiguredEvent));
            }
        }

        public FlowPage()
        {
            InitializeComponent();
            _processConfigService = new ProcessConfigService();
            DataContext = this;
            LoadData();
        }

        private void LoadData()
        {
            _processConfigService.Reload();
            SelectedStep = ProcessSteps.FirstOrDefault();
            SelectedConfiguredEvent = ConfiguredEvents.FirstOrDefault();
            OnPropertyChanged(nameof(ProcessSteps));
            OnPropertyChanged(nameof(ConfiguredEvents));
        }

        private void AddStepButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedConfiguredEvent == null)
            {
                MessageBox.Show("请先选择一个可用事件。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var newStep = _processConfigService.AddStep(SelectedConfiguredEvent.Id);
            SelectedStep = newStep;
        }

        private void UpdateStepButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStep == null)
            {
                MessageBox.Show("请先选择要修改的步骤。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (SelectedConfiguredEvent == null)
            {
                MessageBox.Show("请先选择一个可用事件。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var updated = _processConfigService.UpdateStepEvent(SelectedStep.Id, SelectedConfiguredEvent.Id);
            if (!updated)
            {
                MessageBox.Show("步骤修改失败，请重试。", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteStepButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStep == null)
            {
                MessageBox.Show("请先选择要删除的步骤。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"确定删除 Step {SelectedStep.StepNo} - {SelectedStep.ConfiguredEventName} 吗？",
                "确认删除",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            var removed = _processConfigService.RemoveStep(SelectedStep.Id);
            if (!removed)
            {
                MessageBox.Show("删除失败，请重试。", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            SelectedStep = ProcessSteps.FirstOrDefault();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _processConfigService.Save();
            MessageBox.Show("流程配置已保存并生效。", "保存成功", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ReloadButton_Click(object sender, RoutedEventArgs e)
        {
            _processConfigService.Reload();
            SelectedStep = ProcessSteps.FirstOrDefault();
            SelectedConfiguredEvent = ConfiguredEvents.FirstOrDefault();
            MessageBox.Show("未保存修改已撤销。", "已撤销", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
