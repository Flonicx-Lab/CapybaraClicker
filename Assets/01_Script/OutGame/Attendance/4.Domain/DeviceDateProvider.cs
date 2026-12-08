using System;

// 기기 현지 시간의 오늘 날짜를 알려 준다.
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Today;
}
