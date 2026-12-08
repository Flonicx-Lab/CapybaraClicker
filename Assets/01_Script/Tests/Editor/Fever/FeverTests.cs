using System;
using NUnit.Framework;

// 피버 게이지를 채우는 규칙을 검증한다.
public class FeverTests
{
    [Test]
    public void 필요_횟수_100으로_만들면_클릭_0이고_게이지가_가득_차지_않는다()
    {
        // 준비:
        int requiredClickCount = 100;

        // 실행:
        var fever = new Fever(requiredClickCount);

        // 확인:
        Assert.AreEqual(0, fever.ClickCount);
        Assert.AreEqual(100, fever.RequiredClickCount);
        Assert.IsFalse(fever.IsGaugeFull);
    }

    [Test]
    public void 처음_상태에서_한_번_클릭하면_클릭_횟수는_1이다()
    {
        // 준비:
        var fever = new Fever(100);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(1, fever.ClickCount);
    }

    [Test]
    public void 클릭을_99번_하면_게이지가_가득_차지_않는다()
    {
        // 준비:
        var fever = new Fever(100);

        // 실행:
        RecordClicks(fever, 99);

        // 확인:
        Assert.AreEqual(99, fever.ClickCount);
        Assert.IsFalse(fever.IsGaugeFull);
    }

    [Test]
    public void 백_번째_클릭을_하면_게이지가_가득_찬다()
    {
        // 준비:
        var fever = new Fever(100);
        RecordClicks(fever, 99);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(100, fever.ClickCount);
        Assert.IsTrue(fever.IsGaugeFull);
    }

    [Test]
    public void 가득_찬_뒤_더_클릭해도_클릭_횟수는_100에_머문다()
    {
        // 준비:
        var fever = new Fever(100);
        RecordClicks(fever, 100);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(100, fever.ClickCount);
        Assert.IsTrue(fever.IsGaugeFull);
    }

    [Test]
    public void 필요_횟수가_1이면_한_번_클릭으로_가득_찬다()
    {
        // 준비:
        var fever = new Fever(1);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.IsTrue(fever.IsGaugeFull);
    }

    [Test]
    public void 필요_횟수가_0이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비:
        int requiredClickCount = 0;

        // 실행:
        TestDelegate create = () => new Fever(requiredClickCount);

        // 확인:
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 필요_횟수가_음수면_ArgumentOutOfRangeException이_난다()
    {
        // 준비:
        int requiredClickCount = -1;

        // 실행:
        TestDelegate create = () => new Fever(requiredClickCount);

        // 확인:
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    private static void RecordClicks(Fever fever, int count)
    {
        for (int i = 0; i < count; i++)
        {
            fever.RecordManualClick();
        }
    }
}
