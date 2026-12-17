using System.Collections.Generic;

// 미전송 요청을 보관하고 불러오는 방법을 정의한다.
public interface IPendingRequestRepository
{
    List<SyncRequest> Load();
    void Save(List<SyncRequest> requests);
    void Clear();
}
