using System;

namespace NotificationSystem
{
    public abstract class Notifier
    {
        private string _name;

        public Notifier(string name) 
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Default";
            }
            else
            {
                _name = name;
            }
        }
    }
}
