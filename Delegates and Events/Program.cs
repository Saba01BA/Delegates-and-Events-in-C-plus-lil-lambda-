namespace Delegates_and_Events
{
    internal class Program
    {
        /* static void EmailNotification(string videoTitle)
         {
             Console.WriteLine($"Email Notification sent: {videoTitle}");
         }
         static void PhoneNotification(string videoTitle)
         {
             Console.WriteLine($"Phone Notification sent: {videoTitle}");
         }
         */
        /*
         static void CallingPolice(string reason)
         {
             Console.WriteLine($"Police Called: {reason}");
         }


         static void SendSMS(string reason)
         {
             Console.WriteLine($"SMS Sent: {reason}");
         }
        */


         // There will be NO NEED FOR Extra onetime use Static Methods, we will use Lambda//
        static void Main(string[] args)
        {
            #region Task Description
            /*
  Write an Alarm class: Write an Alarm class:

Event called OnTriggered
Method Trigger() that fires it, prints "Alarm triggered!"
OnTriggered passes a string reason to subscribers
In Main, subscribe two methods — CallPolice(string reason)
and SendSMS(string reason) — then call Trigger("Motion detected")
*/
            #endregion

            #region Task1
            YouTubeChannel saba = new YouTubeChannel();

            // two people subscribe
            saba.OnVideoUploaded += videoTitle => Console.WriteLine($"Email Notification sent: {videoTitle}");
            saba.OnVideoUploaded += videoTitle => Console.WriteLine($"Phone Notification sent: {videoTitle}");

            // one upload — both get notified automatically
            saba.UploadVideo("SOLID Principles Explained");

            #endregion

            #region Task2

            Alarm alarm = new Alarm();

            alarm.OnTriggered += reason => Console.WriteLine($"Police Called: {reason}");
            alarm.OnTriggered += reason => Console.WriteLine($"SMS Sent: {reason}");

            alarm.Trigger("Motion Detected");

            #endregion
        }
    }



    class Alarm
    {
        public delegate void AlarmHandler(string reason);
        public event AlarmHandler OnTriggered;
        public void Trigger(string reason)
        {
            Console.WriteLine("Alarm Triggered");
            OnTriggered?.Invoke(reason);
        }
    }

    class YouTubeChannel
    {
        // delegate — defines what a "notification" looks like
        public delegate void NotifyHandler(string videoTitle);

        // event — the subscription list
        public event NotifyHandler OnVideoUploaded;

        // only the channel can upload (fire the event)
        public void UploadVideo(string title)
        {
            Console.WriteLine($"Video '{title}' uploaded!");
            OnVideoUploaded?.Invoke(title); // notify all subscribers
        }
    }
} 

