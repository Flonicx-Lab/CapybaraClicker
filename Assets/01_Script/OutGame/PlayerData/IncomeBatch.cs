// 아직 요청으로 만들지 않은 수입과 수동 클릭 수를 모은다.
public class IncomeBatch
{
    public double Gold { get; private set; }
    public int Clicks { get; private set; }

    public void Record(double gold, bool isManualClick)
    {
        Gold += gold;
        if (isManualClick)
        {
            Clicks++;
        }
    }

    public bool TrySeal(out SyncRequest request)
    {
        request = null;
        if (Gold <= 0d)
        {
            return false;
        }

        request = SyncRequest.CreateIncome(Gold, Clicks);
        Gold = 0d;
        Clicks = 0;
        return true;
    }
}
