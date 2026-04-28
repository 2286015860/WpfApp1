using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    /// <summary>
    /// 流程配置服务：管理步骤增删改及保存/重载。
    /// </summary>
    public class ProcessConfigService
    {
        public ObservableCollection<ConfiguredEvent> ConfiguredEvents { get; } = new ObservableCollection<ConfiguredEvent>();
        public ObservableCollection<ProcessStep> ProcessSteps { get; } = new ObservableCollection<ProcessStep>();

        public ProcessConfigService()
        {
            ProcessConfigDatabase.InitializeDatabase();
            Reload();
        }

        public void Reload()
        {
            ConfiguredEvents.Clear();
            foreach (var item in ConfiguredEventCatalog.GetAll().Where(e => e.IsEnabled))
            {
                ConfiguredEvents.Add(item);
            }

            ProcessSteps.Clear();
            foreach (var step in ProcessConfigDatabase.GetProcessSteps().OrderBy(s => s.StepNo))
            {
                ProcessSteps.Add(step);
            }
        }

        public ProcessStep AddStep(Guid configuredEventId)
        {
            var configuredEvent = ConfiguredEvents.FirstOrDefault(x => x.Id == configuredEventId);
            if (configuredEvent == null)
            {
                throw new InvalidOperationException("未找到可用事件。");
            }

            var nextNo = ProcessSteps.Count == 0 ? 1 : ProcessSteps.Max(s => s.StepNo) + 1;
            var step = new ProcessStep
            {
                StepNo = nextNo,
                ConfiguredEventId = configuredEvent.Id,
                ConfiguredEventCode = configuredEvent.Code,
                ConfiguredEventName = configuredEvent.Name
            };

            ProcessSteps.Add(step);
            return step;
        }

        public bool RemoveStep(Guid stepId)
        {
            var step = ProcessSteps.FirstOrDefault(s => s.Id == stepId);
            if (step == null)
            {
                return false;
            }

            ProcessSteps.Remove(step);
            ResequenceSteps();
            return true;
        }

        public bool UpdateStepEvent(Guid stepId, Guid configuredEventId)
        {
            var step = ProcessSteps.FirstOrDefault(s => s.Id == stepId);
            var configuredEvent = ConfiguredEvents.FirstOrDefault(e => e.Id == configuredEventId);
            if (step == null || configuredEvent == null)
            {
                return false;
            }

            step.ConfiguredEventId = configuredEvent.Id;
            step.ConfiguredEventCode = configuredEvent.Code;
            step.ConfiguredEventName = configuredEvent.Name;
            return true;
        }

        public void Save()
        {
            var normalized = ProcessSteps
                .OrderBy(s => s.StepNo)
                .Select((step, index) =>
                {
                    step.StepNo = index + 1;
                    return step;
                })
                .ToList();

            ProcessConfigDatabase.SaveProcessSteps(normalized);
        }

        private void ResequenceSteps()
        {
            var ordered = ProcessSteps.OrderBy(s => s.StepNo).ToList();
            ProcessSteps.Clear();
            for (var i = 0; i < ordered.Count; i++)
            {
                ordered[i].StepNo = i + 1;
                ProcessSteps.Add(ordered[i]);
            }
        }
    }
}
