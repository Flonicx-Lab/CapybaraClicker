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
        var fever = new Fever(requiredClickCount, 10f, 2d);

        // 확인:
        Assert.AreEqual(0, fever.ClickCount);
        Assert.AreEqual(100, fever.RequiredClickCount);
        Assert.IsFalse(fever.IsActive);
    }

    [Test]
    public void 처음_상태에서_한_번_클릭하면_클릭_횟수는_1이다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(1, fever.ClickCount);
    }

    [Test]
    public void 클릭을_99번_하면_게이지가_가득_차지_않는다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);

        // 실행:
        RecordClicks(fever, 99);

        // 확인:
        Assert.AreEqual(99, fever.ClickCount);
        Assert.IsFalse(fever.IsActive);
    }

    [Test]
    public void 백_번째_클릭을_하면_게이지가_가득_찬다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);
        RecordClicks(fever, 99);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(100, fever.ClickCount);
        Assert.IsTrue(fever.IsActive);
    }

    [Test]
    public void 가득_찬_뒤_더_클릭해도_클릭_횟수는_100에_머문다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);
        RecordClicks(fever, 100);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(100, fever.ClickCount);
        Assert.IsTrue(fever.IsActive);
    }

    [Test]
    public void 필요_횟수가_1이면_한_번_클릭으로_가득_찬다()
    {
        // 준비:
        var fever = new Fever(1, 10f, 2d);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.IsTrue(fever.IsActive);
    }

    [Test]
    public void 필요_횟수가_0이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비:
        int requiredClickCount = 0;

        // 실행:
        TestDelegate create = () => new Fever(requiredClickCount, 10f, 2d);

        // 확인:
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 필요_횟수가_음수면_ArgumentOutOfRangeException이_난다()
    {
        // 준비:
        int requiredClickCount = -1;

        // 실행:
        TestDelegate create = () => new Fever(requiredClickCount, 10f, 2d);

        // 확인:
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 처음에는_피버가_아니고_배율은_1이다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);

        // 실행:
        double multiplier = fever.DamageMultiplier;

        // 확인:
        Assert.IsFalse(fever.IsActive);
        Assert.AreEqual(1d, multiplier);
    }

    [Test]
    public void 백_번째_클릭에_피버가_발동하고_배율은_2_남은_시간은_10초다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);
        RecordClicks(fever, 99);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.IsTrue(fever.IsActive);
        Assert.AreEqual(2d, fever.DamageMultiplier);
        Assert.AreEqual(10f, fever.RemainingTime);
    }

    [Test]
    public void 피버_중_9초가_흐르면_남은_시간은_1초이고_유지된다()
    {
        // 준비:
        Fever fever = CreateActiveFever();

        // 실행:
        fever.Tick(9f);

        // 확인:
        Assert.AreEqual(1f, fever.RemainingTime);
        Assert.IsTrue(fever.IsActive);
    }

    [Test]
    public void 피버_중_10초가_흐르면_끝나고_게이지가_0이_된다()
    {
        // 준비:
        Fever fever = CreateActiveFever();

        // 실행:
        fever.Tick(10f);

        // 확인:
        Assert.IsFalse(fever.IsActive);
        Assert.AreEqual(1d, fever.DamageMultiplier);
        Assert.AreEqual(0, fever.ClickCount);
        Assert.AreEqual(0f, fever.RemainingTime);
    }

    [Test]
    public void 피버가_아닐_때_시간이_흘러도_바뀌지_않는다()
    {
        // 준비:
        var fever = new Fever(100, 10f, 2d);
        RecordClicks(fever, 50);

        // 실행:
        fever.Tick(10f);

        // 확인:
        Assert.AreEqual(50, fever.ClickCount);
        Assert.AreEqual(0f, fever.RemainingTime);
        Assert.IsFalse(fever.IsActive);
    }

    [Test]
    public void 피버_중에_클릭해도_횟수와_남은_시간이_바뀌지_않는다()
    {
        // 준비:
        Fever fever = CreateActiveFever();
        fever.Tick(4f);

        // 실행:
        fever.RecordManualClick();

        // 확인:
        Assert.AreEqual(100, fever.ClickCount);
        Assert.AreEqual(6f, fever.RemainingTime);
    }

    [Test]
    public void 피버가_끝난_뒤_100번_클릭하면_다시_발동한다()
    {
        // 준비:
        Fever fever = CreateActiveFever();
        fever.Tick(10f);

        // 실행:
        RecordClicks(fever, 100);

        // 확인:
        Assert.IsTrue(fever.IsActive);
        Assert.AreEqual(10f, fever.RemainingTime);
    }

    [Test]
    public void 지속_시간이_0이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비:
        float duration = 0f;

        // 실행:
        TestDelegate create = () => new Fever(100, duration, 2d);

        // 확인:
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 배율이_1보다_작으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비:
        double activeMultiplier = 0.5d;

        // 실행:
        TestDelegate create = () => new Fever(100, 10f, activeMultiplier);

        // 확인:
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    private static Fever CreateActiveFever()
    {
        var fever = new Fever(100, 10f, 2d);
        RecordClicks(fever, 100);
        return fever;
    }

    private static void RecordClicks(Fever fever, int count)
    {
        for (int i = 0; i < count; i++)
        {
            fever.RecordManualClick();
        }
    }
}
