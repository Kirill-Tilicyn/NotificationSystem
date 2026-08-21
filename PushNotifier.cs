using System;

namespace NotificationSystem
{
    public class PushNotifier
    {
        private string _deviceToken;

        public PushNotifier(string deviceToken)
        {
            if (string.IsNullOrEmpty(deviceToken))
            {
                _deviceToken = "frj39jHFj4";
            }
            else
            {
                _deviceToken = deviceToken;
            }
        }
    }
}