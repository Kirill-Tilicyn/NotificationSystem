using System;

namespace NotificationSystem
{
    public class EmailNotifier : INotifier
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

        public void Send(string message)
        {
            Console.WriteLine($"Пользователь: {_email}\nСообщение: {message}");
        }
    }
}