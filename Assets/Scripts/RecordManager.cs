using System;
using System.Collections;
using System.IO;

public class RecordManager
{
    public class Event
    {
        public string Name;
        public string Description;
        public DateTime BeginDate;
        public DateTime EndDate;
        public TimeSpan Span;
    }

    [Flags]
    public enum SearchType
    {
        ByName = 0x01,
        ByBeginDate = 0x02,
        ByTerm = 0x04
    }

    protected ArrayList eventData;

    public RecordManager()
    {
        eventData = new ArrayList();
    }

    public void ClearEvents()
    {
        eventData.Clear();
        eventData = new ArrayList();
    }

    public void AddEvent(Event newEvent)
    {
        int index = GetInsertIndex(newEvent.BeginDate);

        newEvent.Span = TimeSpan.Zero;
        eventData.Insert(index, newEvent);

        if (GetNumberOfEvents() == 1)
        {
            return;
        }

        if (index > 0)
        {
            Event previousEvent = (Event)eventData[index - 1];

            if (string.Equals(previousEvent.Name, newEvent.Name))
            {
                eventData.RemoveAt(index);
                return;
            }

            previousEvent.EndDate = newEvent.BeginDate;
            previousEvent.Span =
                previousEvent.EndDate.Subtract(previousEvent.BeginDate);
        }

        if (index < GetNumberOfEvents() - 1)
        {
            Event nextEvent = (Event)eventData[index + 1];

            if (string.Equals(nextEvent.Name, newEvent.Name))
            {
                eventData.RemoveAt(index + 1);
            }

            if (index + 1 >= GetNumberOfEvents())
            {
                return;
            }

            newEvent.EndDate = nextEvent.BeginDate;
            newEvent.Span =
                newEvent.EndDate.Subtract(newEvent.BeginDate);
        }
    }

    public void AddEvent(string newEventName, DateTime beginDate)
    {
        Event newEvent = new Event
        {
            Name = newEventName,
            BeginDate = beginDate
        };

        AddEvent(newEvent);
    }

    public void AddEvent(string newEventName)
    {
        AddEvent(newEventName, DateTime.Now);
    }

    public int GetInsertIndex(DateTime beginDate)
    {
        int numberOfEvents = GetNumberOfEvents();

        if (numberOfEvents == 0)
        {
            return 0;
        }

        Event firstEvent = (Event)eventData[0];

        if (firstEvent.BeginDate.CompareTo(beginDate) > 0)
        {
            return 0;
        }

        Event lastEvent = (Event)eventData[numberOfEvents - 1];

        if (lastEvent.BeginDate.CompareTo(beginDate) < 0)
        {
            return numberOfEvents;
        }

        for (int index = eventData.Count - 1; index >= 0; index--)
        {
            Event existingEvent = (Event)eventData[index];

            if (existingEvent.BeginDate.CompareTo(beginDate) >= 0)
            {
                return index;
            }
        }

        return numberOfEvents;
    }

    public int GetNumberOfEvents()
    {
        return eventData.Count;
    }

    public Event GetEvent(int index)
    {
        if (index < 0 || index >= eventData.Count)
        {
            return null;
        }

        return (Event)eventData[index];
    }

    protected bool NameMatch(Event examinedEvent, string name)
    {
        return string.Equals(name, examinedEvent.Name);
    }

    protected bool DateMatch(Event examinedEvent, DateTime date)
    {
        string keyString = date.ToString("yyyy/MM/dd");
        string examinedString =
            examinedEvent.BeginDate.ToString("yyyy/MM/dd");

        return string.Equals(keyString, examinedString);
    }

    protected bool TermMatch(
        Event examinedEvent,
        DateTime beginDate,
        DateTime endDate)
    {
        return examinedEvent.BeginDate >= beginDate &&
               examinedEvent.BeginDate <= endDate;
    }

    protected TimeSpan GetSpan(
        string eventName,
        DateTime beginDate,
        DateTime endDate,
        int searchType)
    {
        TimeSpan span = TimeSpan.Zero;

        for (int i = 0; i < eventData.Count; i++)
        {
            Event examinedEvent = (Event)eventData[i];

            if ((searchType & (int)SearchType.ByName) != 0 &&
                !NameMatch(examinedEvent, eventName))
            {
                continue;
            }

            if ((searchType & (int)SearchType.ByBeginDate) != 0 &&
                !DateMatch(examinedEvent, beginDate))
            {
                continue;
            }

            if ((searchType & (int)SearchType.ByTerm) != 0 &&
                !TermMatch(examinedEvent, beginDate, endDate))
            {
                continue;
            }

            span = span.Add(examinedEvent.Span);
        }

        return span;
    }

    protected string[] GetEventName(
        DateTime beginDate,
        DateTime endDate,
        int searchType)
    {
        if (eventData.Count == 0)
        {
            return new string[0];
        }

        ArrayList nameList = new ArrayList();

        for (int i = 0; i < eventData.Count; i++)
        {
            Event examinedEvent = (Event)eventData[i];

            if ((searchType & (int)SearchType.ByTerm) != 0 &&
                !TermMatch(examinedEvent, beginDate, endDate))
            {
                continue;
            }

            if ((searchType & (int)SearchType.ByBeginDate) != 0 &&
                !DateMatch(examinedEvent, beginDate))
            {
                continue;
            }

            bool alreadyRecorded = false;

            for (int j = 0; j < nameList.Count; j++)
            {
                string recordedName = (string)nameList[j];

                if (NameMatch(examinedEvent, recordedName))
                {
                    alreadyRecorded = true;
                    break;
                }
            }

            if (!alreadyRecorded)
            {
                nameList.Add(examinedEvent.Name);
            }
        }

        return (string[])nameList.ToArray(typeof(string));
    }

    public string[] GetEventName()
    {
        return GetEventName(DateTime.MinValue, DateTime.MinValue, 0);
    }

    public string[] GetEventName(DateTime beginDate)
    {
        return GetEventName(
            beginDate,
            DateTime.MinValue,
            (int)SearchType.ByBeginDate);
    }

    public string[] GetEventName(
        DateTime beginDate,
        DateTime endDate)
    {
        return GetEventName(
            beginDate,
            endDate.AddDays(1),
            (int)SearchType.ByTerm);
    }

    public TimeSpan GetSpan(string eventName)
    {
        return GetSpan(
            eventName,
            DateTime.MinValue,
            DateTime.MinValue,
            (int)SearchType.ByName);
    }

    public TimeSpan GetSpan(
        string eventName,
        DateTime beginDate)
    {
        return GetSpan(
            eventName,
            beginDate,
            DateTime.MinValue,
            (int)(SearchType.ByName | SearchType.ByBeginDate));
    }

    public TimeSpan GetSpan(
        string eventName,
        DateTime beginDate,
        DateTime endDate)
    {
        return GetSpan(
            eventName,
            beginDate,
            endDate.AddDays(1),
            (int)(SearchType.ByName | SearchType.ByTerm));
    }

    public void SaveEventFile(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            foreach (Event eventDataItem in eventData)
            {
                writer.WriteLine(eventDataItem.BeginDate);
                writer.WriteLine(eventDataItem.Name);
                writer.WriteLine(eventDataItem.Description);
            }
        }
    }

    public void LoadEventFile(string filename)
    {
        eventData.Clear();
        eventData = new ArrayList();

        if (!System.IO.File.Exists(filename))
        {
            return;
        }

        using (StreamReader reader = new StreamReader(filename))
        {
            while (!reader.EndOfStream)
            {
                Event newEvent = new Event
                {
                    BeginDate = DateTime.Parse(reader.ReadLine()),
                    Name = reader.ReadLine(),
                    Description = reader.ReadLine()
                };

                AddEvent(newEvent);
            }
        }
    }

    protected Event ParseLine(string line)
    {
        Event newEvent = new Event();

        int dateLength =
            line.IndexOf(" ", line.IndexOf(" ", 0) + 1) + 1;

        newEvent.BeginDate =
            DateTime.Parse(line.Substring(0, dateLength));

        newEvent.Name = line.Substring(dateLength);

        return newEvent;
    }

    public static bool IsNull(RecordManager recordManager)
    {
        return recordManager == null;
    }
}