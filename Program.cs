using System;
using System.Collections.Generic;

namespace NotificationSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<INotifier> notifiers = new List<INotifier>()
            {
                new EmailNotifier("kirill@mail.ru"),
                new PushNotifier("fwejRDFFFFFF1111")
            };

            foreach (INotifier notifier in notifiers)
            {
                notifier.Send("Привет!");
            }
        }
    }
}