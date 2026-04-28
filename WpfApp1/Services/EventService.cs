using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    /// <summary>
    /// 事件服务 - 管理事件信息（使用SQLite数据库）
    /// </summary>
    public class EventService
    {
        private static EventService _instance;
        public static EventService Instance => _instance ??= new EventService();

        // 事件列表（从数据库加载）
        public ObservableCollection<EventInfo> Events { get; private set; }

        // 事件发生事件
        public event EventHandler<EventInfo> EventOccurred;

        private int _eventCounter = 1;

        private EventService()
        {
            // 初始化数据库
            EventDatabase.InitializeDatabase();
            
            // 从数据库加载事件
            Events = new ObservableCollection<EventInfo>(EventDatabase.GetAllEvents());
            
            // 更新计数器
            UpdateEventCounter();
        }

        /// <summary>
        /// 更新事件编号计数器
        /// </summary>
        private void UpdateEventCounter()
        {
            int maxNumber = 0;
            foreach (var ev in Events)
            {
                if (ev.EventNumber.Length >= 12)
                {
                    string numberPart = ev.EventNumber.Substring(ev.EventNumber.Length - 4);
                    if (int.TryParse(numberPart, out int num) && num > maxNumber)
                    {
                        maxNumber = num;
                    }
                }
            }
            _eventCounter = maxNumber + 1;
        }

        /// <summary>
        /// 添加事件
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="userName">用户名</param>
        /// <returns>添加的事件信息</returns>
        public EventInfo AddEvent(string eventName, string userName)
        {
            var eventInfo = new EventInfo
            {
                EventNumber = GenerateEventNumber(),
                EventName = eventName,
                UserName = userName,
                OccurTime = DateTime.Now
            };

            // 保存到数据库
            EventDatabase.AddEvent(eventInfo);
            
            // 添加到内存集合
            Events.Add(eventInfo);
            
            // 触发事件
            EventOccurred?.Invoke(this, eventInfo);

            return eventInfo;
        }

        /// <summary>
        /// 生成事件编号
        /// </summary>
        private string GenerateEventNumber()
        {
            string prefix = "EVT" + DateTime.Now.ToString("yyyyMMdd");
            string number = _eventCounter.ToString("D4");
            _eventCounter++;
            return prefix + number;
        }

        /// <summary>
        /// 批量添加事件
        /// </summary>
        public void AddEvents(IEnumerable<EventInfo> events)
        {
            foreach (var ev in events)
            {
                // 保存到数据库
                EventDatabase.AddEvent(ev);
                
                // 添加到内存集合
                Events.Add(ev);
                
                // 触发事件
                EventOccurred?.Invoke(this, ev);
            }
        }

        /// <summary>
        /// 清除所有事件
        /// </summary>
        public void ClearEvents()
        {
            // 清除数据库
            EventDatabase.ClearAllEvents();
            
            // 清除内存集合
            Events.Clear();
            
            // 重置计数器
            _eventCounter = 1;
        }

        /// <summary>
        /// 刷新事件列表（从数据库重新加载）
        /// </summary>
        public void RefreshEvents()
        {
            Events.Clear();
            var eventsFromDb = EventDatabase.GetAllEvents();
            foreach (var ev in eventsFromDb)
            {
                Events.Add(ev);
            }
            UpdateEventCounter();
        }

        /// <summary>
        /// 按时间范围获取事件
        /// </summary>
        public List<EventInfo> GetEventsByTimeRange(DateTime startTime, DateTime endTime)
        {
            return EventDatabase.GetEventsByTimeRange(startTime, endTime);
        }

        /// <summary>
        /// 按用户获取事件
        /// </summary>
        public List<EventInfo> GetEventsByUser(string userName)
        {
            return EventDatabase.GetEventsByUser(userName);
        }

        /// <summary>
        /// 删除单个事件
        /// </summary>
        /// <param name="eventId">事件ID</param>
        /// <returns>是否删除成功</returns>
        public bool DeleteEvent(Guid eventId)
        {
            // 从数据库删除
            bool result = EventDatabase.DeleteEvent(eventId);
            
            if (result)
            {
                // 从内存集合删除
                var eventToRemove = Events.FirstOrDefault(e => e.Id == eventId);
                if (eventToRemove != null)
                {
                    Events.Remove(eventToRemove);
                }
            }
            
            return result;
        }

        /// <summary>
        /// 获取事件数量
        /// </summary>
        public int EventCount => Events.Count;
    }
}
