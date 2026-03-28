using System;

namespace VesuviusApp.Shared.HelperModels
{
    public class Watch
    {
        public string TimeElapsedString
        {
            get { return TimeElapsed.ToString(); }
            set { TimeElapsedString = value; }
        }
        public TimeSpan TimeElapsed { get; set; }
        public TimeSpan CumulateTimeElapsed { get; set; } = new TimeSpan();
        public DateTime DateBegin { get; set; } = DateTime.Now;
        public bool IsRunning { get; set; } = false;
    }
}
