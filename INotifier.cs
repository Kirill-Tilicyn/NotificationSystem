using System;

namespace NotificationSystem
{
    public interface INotifier
    {
        void Send(string message);

        void SendUrgent(string message);
    }
}