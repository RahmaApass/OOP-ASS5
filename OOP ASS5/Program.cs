using OOP_ASS5.Q1;
using OOP_ASS5.Q2;
using OOP_ASS5.Q3;
namespace OOP_ASS5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //IShape shape1 = new Circle();
            //shape1.Area = 100;
            ////shape1.Radius=10//Invalid
            //shape1.DisplayShapeInfo();
            //IShape shape2 = new Rectangle();
            //shape2.Area = 200;
            ////shape2.Height=20;//Invalid
            //shape2.DisplayShapeInfo();
            ////////////////////////////////
            //ICircle circle = new Circle();
            //circle.Radius = 10;//valid
            //IRectangle rectangle = new Rectangle();
            //rectangle.Height = 20;//valid
            //rectangle.Width = 20;
            //rectangle.DisplayShapeInfo();

            #endregion
            #region Q2
            //UsersStorage usersStorage = new UsersStorage();
            //usersStorage[0] = new User("rahma", 1234, Role.Admin);
            //usersStorage[1] = new User("sara", 5678, Role.User);
            //usersStorage[2] = new User("Ali", 9101, Role.Guest);
            //BasicAuthenticationService authService = new BasicAuthenticationService(usersStorage);
            //Console.WriteLine(authService.AuthenticateUser("rahma", 50));
            //Console.WriteLine(authService.AuthorizeUser("sara", Role.User));
            #endregion
            #region Q3
            INotificationService notificationService ;
            Console.WriteLine("Enter message type (SMS, Email, Push):");
            Enum.TryParse(Console.ReadLine(), out MassageType messageType);
            switch (messageType)
            {
                case MassageType.SMS:
                    notificationService = new SmsNotificationService();
                    break;
                case MassageType.Email:
                    notificationService = new EmailNotificationService();
                    break;
                case MassageType.Push:
                    notificationService = new PushNotificationService();
                    break;
                default:
                    Console.WriteLine("Invalid message type.");
                    return;
            }
            notificationService.SendNotification("sami","hi \n how you doin!");
            #endregion
        }
    }
}
