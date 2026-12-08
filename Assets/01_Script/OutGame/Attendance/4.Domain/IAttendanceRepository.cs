// 출석 기록을 저장하고 불러오는 계약이다.
public interface IAttendanceRepository
{
    Attendance Load();
    void Save(Attendance attendance);
}
