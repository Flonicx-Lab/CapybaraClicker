// 계정별 출석 수령 기록의 저장과 복원을 정의한다.
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
