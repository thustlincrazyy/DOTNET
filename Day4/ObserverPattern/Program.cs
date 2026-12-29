using ObserverPattern.Logics;

namespace ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YoutubeChannel("Vlogs");
            var riya = new Subscriber("Riya");
            var adii = new Subscriber("Adii");
            var sneha = new Subscriber("Sneha");

            channel.newvideoupload -= riya.ReceiveNotification;
            channel.newvideoupload += adii.ReceiveNotification;
            channel.newvideoupload += sneha.ReceiveNotification;

            channel.uploadVideo("My first Vlog");

        }
    }
}
