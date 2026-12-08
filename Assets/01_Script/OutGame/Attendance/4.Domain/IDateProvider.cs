using System;

// 출석 판정에 쓸 오늘 날짜를 알려 주는 계약이다.
public interface IDateProvider
{
    DateTime Today { get; }
}
