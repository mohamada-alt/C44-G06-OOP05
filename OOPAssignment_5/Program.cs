using System;
using OOPAssignment_5;



namespace OOPAsignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            ICircle circle = new Circle(5);
            IRectangle rectangle = new Rectangle(4, 6);

            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();

            #endregion

            #region Q2

            IAuthenticationService authService = new BasicAuthenticationService();

            string user = "alice";
            string pass = "password123";

            bool isAuthenticated = authService.AuthenticateUser(user, pass);
            Console.WriteLine($"User '{user}' authenticated: {isAuthenticated}");

            string roleToCheck = "Admin";
            bool isAuthorized = authService.AuthorizeUser(user, roleToCheck);
            Console.WriteLine($"User '{user}' authorized for role '{roleToCheck}': {isAuthorized}");

            #endregion

            #region Q3

            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            string emailRecipient = "user@example.com";
            string smsRecipient = "+1234567890";
            string pushRecipient = "device_token_123";

            string message = "Hello! This is a test notification.";

            emailService.SendNotification(emailRecipient, message);
            smsService.SendNotification(smsRecipient, message);
            pushService.SendNotification(pushRecipient, message);

            #endregion




        }
    }
}