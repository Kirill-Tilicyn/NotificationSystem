using System;

namespace NotificationSystem
{
    public interface INotifier
    {
        void Send(string message);
    }
}