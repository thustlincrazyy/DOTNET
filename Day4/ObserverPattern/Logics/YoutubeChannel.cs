using System;
using System.Collections.Generic;
using System.Text;

namespace ObserverPattern.Logics
{
    internal class YoutubeChannel
    {
		private string channel_name;
        public delegate void MyYtHandler(string title);
        public event MyYtHandler newvideoupload;

        public YoutubeChannel(string Name)
        {
            channel_name = Name;
        }
        public string Name
		{
			get { return channel_name;}
			set { channel_name = value; }
		}

        public void uploadVideo(string title)
        {
            Console.WriteLine($"{channel_name} uploaded {title} video");
            //if not null then print 
            newvideoupload?.Invoke(title);

        }
	}
}
