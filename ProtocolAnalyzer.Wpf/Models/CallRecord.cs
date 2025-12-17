using System;

namespace ProtocolAnalyzer.Wpf.Models
{
    public class CallRecord
    {
        public int CallId { get; set; }
        public DateTime StartTime { get; set; }
        public string Caller { get; set; }
        public string Callee { get; set; }
        public string OPC { get; set; }
        public string DPC { get; set; }
        public int CIC { get; set; }
        public int LinkSelection { get; set; }
        public int TimeSlot { get; set; }
        public int SourcePort { get; set; }
        public int DestinationPort { get; set; }
        public int BillingTime { get; set; }
        public string Result { get; set; }
        public string ReleaseCause { get; set; }
    }
}
