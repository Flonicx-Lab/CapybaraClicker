using NUnit.Framework;

// 큰 숫자 표기가 정해 둔 형식을 지키는지 확인하는 테스트.
public class NumberExtensionTests
{
    [Test]
    public void 값이_1000이면_1점00K를_돌려준다()
    {
        // 준비: 값 1000.
        double amount = 1000d;

        // 실행: 문자열로 바꾼다.
        string text = amount.ToFormattedString();

        // 확인: 1.00K여야 한다.
        Assert.That(text, Is.EqualTo("1.00K"));
    }

    [Test]
    public void 값이_1000000이면_1점00M을_돌려준다()
    {
        // 준비: 값 1000000.
        double amount = 1000000d;

        // 실행: 문자열로 바꾼다.
        string text = amount.ToFormattedString();

        // 확인: 1.00M이어야 한다.
        Assert.That(text, Is.EqualTo("1.00M"));
    }

    [Test]
    public void 값이_999면_999를_돌려준다()
    {
        // 준비: 값 999.
        double amount = 999d;

        // 실행: 문자열로 바꾼다.
        string text = amount.ToFormattedString();

        // 확인: 접미사 없이 999여야 한다.
        Assert.That(text, Is.EqualTo("999"));
    }

    [Test]
    public void 값이_999999면_1점00M을_돌려준다()
    {
        // 준비: 값 999999.
        double amount = 999999d;

        // 실행: 문자열로 바꾼다.
        string text = amount.ToFormattedString();

        // 확인: 반올림되어 다음 단위인 1.00M이어야 한다.
        Assert.That(text, Is.EqualTo("1.00M"));
    }

    [Test]
    public void 값이_NaN이면_0을_돌려준다()
    {
        // 준비: 값 NaN.
        double amount = double.NaN;

        // 실행: 문자열로 바꾼다.
        string text = amount.ToFormattedString();

        // 확인: 0이어야 한다.
        Assert.That(text, Is.EqualTo("0"));
    }
}
