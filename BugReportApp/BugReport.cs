using System;

namespace BugReportApp
{
    public class BugReport
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string StepsToReproduce { get; set; }
        public string ExpectedResult { get; set; }
        public string ActualResult { get; set; }
        public string Priority { get; set; }
        public string BugType { get; set; }
        public DateTime DateFound { get; set; }
        public string Reporter { get; set; }
        public string ScreenshotPath { get; set; }
        public string FilePath { get; set; }
        public string UserId { get; set; }

        public BugReport()
        {
            DateFound = DateTime.Now;
        }
    }
}