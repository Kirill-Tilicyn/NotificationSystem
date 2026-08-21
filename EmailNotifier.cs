using System;

namespace NotificationSystem
{
    public class EmailNotifier
    {
        private string _email;

        public EmailNotifier(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                _email = "default@mail.ru";
            }
            else
            {
                _email = email;
            }
        }
    }
}