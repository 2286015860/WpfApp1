using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Event.xaml 的交互逻辑
    /// </summary>
    public partial class Event : UserControl
    {
        private readonly EventService _eventService;

        public Event()
        {
            InitializeComponent();
            _eventService = EventService.Instance;

            // 绑定数据源（从数据库加载）
            EventDataGrid.ItemsSource = _eventService.Events;
        }

        #region 公共方法 - 供后端调用

        /// <summary>
        /// 添加事件（供后端调用）
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="userName">用户名</param>
        /// <returns>添加的事件信息</returns>
        public EventInfo AddEvent(string eventName, string userName)
        {
            return _eventService.AddEvent(eventName, userName);
        }

        /// <summary>
        /// 批量添加事件（供后端调用）
        /// </summary>
        public void AddEvents(IEnumerable<EventInfo> events)
        {
            _eventService.AddEvents(events);
        }

        /// <summary>
        /// 清除所有事件（供后端调用）
        /// </summary>
        public void ClearEvents()
        {
            _eventService.ClearEvents();
        }

        /// <summary>
        /// 获取事件数量（供后端调用）
        /// </summary>
        public int GetEventCount()
        {
            return _eventService.EventCount;
        }

        /// <summary>
        /// 刷新事件列表（从数据库重新加载）
        /// </summary>
        public void RefreshEvents()
        {
            _eventService.RefreshEvents();
        }

        /// <summary>
        /// 删除选中的事件（供右键菜单调用）
        /// </summary>
        /// <returns>是否删除成功</returns>
        public bool DeleteSelectedEvent()
        {
            // 获取选中的事件
            if (EventDataGrid.SelectedItem is EventInfo selectedEvent)
            {
                // 确认删除
                var result = MessageBox.Show(
                    $"确定要删除事件 {selectedEvent.EventNumber} - {selectedEvent.EventName} 吗？",
                    "确认删除",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // 调用服务删除事件
                    bool deleteResult = _eventService.DeleteEvent(selectedEvent.Id);
                    
                    if (deleteResult)
                    {
                        MessageBox.Show("事件已删除！", "删除成功", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("删除失败！", "错误", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    
                    return deleteResult;
                }
            }
            else
            {
                MessageBox.Show("请先选中要删除的事件！", "提示", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            
            return false;
        }

        /// <summary>
        /// 根据ID删除事件（供后端调用）
        /// </summary>
        /// <param name="eventId">事件ID</param>
        /// <returns>是否删除成功</returns>
        public bool DeleteEventById(Guid eventId)
        {
            return _eventService.DeleteEvent(eventId);
        }

        #endregion
    }
}
