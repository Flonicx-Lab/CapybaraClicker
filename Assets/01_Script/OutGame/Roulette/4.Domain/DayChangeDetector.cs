using System;

// 직전에 본 날짜와 비교해 날짜가 바뀌었는지 알려 준다.
public class DayChangeDetector
{
    private DateTime _lastSeenDate;

    public DayChangeDetector(DateTime today)
    {
        _lastSeenDate = today.Date;
    }

    public bool TryDetectChange(DateTime today)
    {
        if (today.Date == _lastSeenDate)
        {
            return false;
        }

        _lastSeenDate = today.Date;
        return true;
    }
}
