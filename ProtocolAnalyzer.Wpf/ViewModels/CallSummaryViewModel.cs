using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using ProtocolAnalyzer.Wpf.Models;

namespace ProtocolAnalyzer.Wpf.ViewModels
{
    public class CallSummaryViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<CallRecord> AllCallRecords { get; }
        public ICollectionView CallRecordsView { get; }

        public ObservableCollection<CounterItem> Counters { get; }

        private string _selectedProtocol;
        public string SelectedProtocol
        {
            get { return _selectedProtocol; }
            set
            {
                _selectedProtocol = value;
                OnPropertyChanged("SelectedProtocol");
                ReloadCounters();
            }
        }

        public CallSummaryViewModel()
        {
            AllCallRecords = new ObservableCollection<CallRecord>();
            Counters = new ObservableCollection<CounterItem>();

            CallRecordsView = CollectionViewSource.GetDefaultView(AllCallRecords);

            SelectedProtocol = "INAP";

            LoadDemoData();
            ReloadCounters();
        }

        private void LoadDemoData()
        {
            AllCallRecords.Clear();

            for (int i = 204; i <= 215; i++)
            {
                AllCallRecords.Add(new CallRecord
                {
                    CallId = i,
                    StartTime = DateTime.Now.AddSeconds(-i),
                    Caller = "38406787",
                    Callee = "73500126",
                    OPC = "1.1.1",
                    DPC = "2.2.2",
                    CIC = i % 32,
                    LinkSelection = 1,
                    TimeSlot = 23,
                    SourcePort = 1,
                    DestinationPort = 2,
                    BillingTime = 8000 + (i * 10),
                    Result = (i % 4 == 0) ? "Failed" : "Successful",
                    ReleaseCause = "Normal"
                });
            }
        }

        public void ApplyFilter(string filter)
        {
            CallRecordsView.Filter = record =>
            {
                var call = record as CallRecord;
                if (filter == "Successful Calls")
                    return call.Result == "Successful";
                if (filter == "Failed Calls")
                    return call.Result == "Failed";
                return true;
            };
        }

        private void ReloadCounters()
        {
            Counters.Clear();

            if (SelectedProtocol == "INAP")
            {
                Counters.Add(new CounterItem("INAP Messages", 1210));
                Counters.Add(new CounterItem("INAP Active Sessions", 18));
                Counters.Add(new CounterItem("INAP Completed Sessions", 512));
            }
            else if (SelectedProtocol == "ISUP")
            {
                Counters.Add(new CounterItem("ISUP Messages", 3562));
                Counters.Add(new CounterItem("ISUP Calls", 741));
                Counters.Add(new CounterItem("ISUP Active Calls", 22));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}
