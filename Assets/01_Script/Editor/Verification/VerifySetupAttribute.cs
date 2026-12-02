using System;

// 검증 항목의 사전 준비 함수에 붙인다. 인자 없는 static 함수여야 하고, Play 시작 뒤 장면이 안정되면 불린다.
// 반환값이 string이면 결과 안내로 콘솔에 남기고, IEnumerator면 단계별로 진행한다(VerificationRunner 참고).
// 플레이어 배치처럼 프로젝트마다 다른 준비는 프로젝트의 Editor 코드에 이 속성을 붙인 함수로 만든다.
[AttributeUsage(AttributeTargets.Method)]
public sealed class VerifySetupAttribute : Attribute
{
    public VerifySetupAttribute(string name)
    {
        Name = name;
    }

    public string Name { get; }
}
