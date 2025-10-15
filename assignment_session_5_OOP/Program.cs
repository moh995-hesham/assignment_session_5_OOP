namespace assignment_session_5_OOP
{
    using assignment_session_5_OOP.Interface_Q_2_;
    using Interface_Q_1_;
    using Interface_Q_3_;
    internal class Program
    {
        public static void sharp()
        {
            for (int i = 0; i < 50; i++)
            {
                Console.Write("=");

            }
            Console.WriteLine("");
        }
        static void Main(string[] args)
        {

            #region Q-1
            //IShape rectangle = new Rectangle();
            //rectangle.Area = 80;
            //rectangle.DisplayShapeInfo();
            //sharp();
            //IShape cir = new Circle();
            //cir.Area = 29.7;
            //cir.DisplayShapeInfo();
            //sharp();
            //IShape rectangle02 =new Rectangle(5,6);
            //rectangle02.DisplayShapeInfo();
            //sharp();
            //IShape cir02 = new Circle(5.6);

            //cir02.DisplayShapeInfo();








            #endregion

            #region Q-2
            //// بافتراض انه في شخصين (محمد و احمد  
            //IAuthenticationService mohamed = new BasicAuthenticationService();
            //bool isauth = mohamed.AuthenticateUser("mohamed123", "0128047Moh");
            //bool isuser = mohamed.AuthorizeUser("mohamed123", "manager");
            //Console.WriteLine($"Authentication= {isauth} ");
            //Console.WriteLine($"AuthorizeUser = {isuser}");



            #endregion

            #region Q-3
            //INotificationService email = new EmailNotificationService();
            //email.SendNotification("ALI", "This is to inform you that a new notification has been sent to your account.\nPlease check your dashboard for more details.\nBest regards");
            //sharp();
            //INotificationService Sms = new SmsNotificationService();
            //Sms.SendNotification("Alaa", "You have a new notification. Please check your account for details");
            //sharp();
            //INotificationService push = new PushNotificationService();
            //push.SendNotification("Saad", "New notification! Check your account for the latest update");


            #endregion

        }
    }
}
