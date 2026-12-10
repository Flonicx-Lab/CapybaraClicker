using System;
using System.Collections.Generic;
using NUnit.Framework;

// 퀘스트 한 줄의 누적 진행도와 단계 수령 규칙을 확인하는 테스트.
public class QuestTests
{
    [Test]
    public void 진행도_49이면_받을_수_없고_1을_더해_50이면_받을_수_있다()
    {
        // 준비: 1단계 목표 50인 줄에 진행도 49를 둔다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 49d);
        bool canClaimBefore = quest.CanClaim;

        // 실행: 진행도 1을 더한다.
        quest.AddProgress(1d);

        // 확인: 49에서는 받을 수 없고 50에서는 받을 수 있어야 한다.
        Assert.That(canClaimBefore, Is.False);
        Assert.That(quest.CanClaim, Is.True);
    }

    [Test]
    public void 진행도_67에서_1단계를_받으면_수령_단계_1_진행도_67_현재_목표_150이다()
    {
        // 준비: 진행도 67인 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 67d);

        // 실행: 1단계를 받는다.
        bool isClaimed = quest.TryClaim(out _);

        // 확인: 진행도는 그대로이고 다음 목표로 바뀌어야 한다.
        Assert.That(isClaimed, Is.True);
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(1));
        Assert.That(quest.Progress, Is.EqualTo(67d));
        Assert.That(quest.CurrentStep.Target, Is.EqualTo(150d));
    }

    [Test]
    public void 첫_단계를_받으면_골드_200을_돌려준다()
    {
        // 준비: 1단계를 달성한 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 50d);

        // 실행: 받는다.
        quest.TryClaim(out Currency reward);

        // 확인: 골드 200이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 200d)));
    }

    [Test]
    public void 셋째_단계를_받으면_젬_3을_돌려준다()
    {
        // 준비: 2단계까지 받고 3단계 목표 400을 달성한 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 400d, 2);

        // 실행: 받는다.
        quest.TryClaim(out Currency reward);

        // 확인: 젬 3이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 3d)));
    }

    [Test]
    public void 같은_단계를_두_번_받으려_하면_두_번째는_false이고_수령_단계는_1이다()
    {
        // 준비: 진행도 67로 1단계를 한 번 받는다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 67d);
        quest.TryClaim(out _);

        // 실행: 한 번 더 받는다.
        bool isClaimed = quest.TryClaim(out _);

        // 확인: 두 번째는 실패하고 수령 단계는 1이어야 한다.
        Assert.That(isClaimed, Is.False);
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(1));
    }

    [Test]
    public void 둘째_단계에서_진행도_67이면_표시_진행도는_67이고_받을_수_없다()
    {
        // 준비: 1단계를 받은 진행도 67인 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 67d, 1);

        // 실행: 표시 진행도를 읽는다.
        double displayProgress = quest.DisplayProgress;

        // 확인: 67이고 받을 수 없어야 한다.
        Assert.That(displayProgress, Is.EqualTo(67d));
        Assert.That(quest.CanClaim, Is.False);
    }

    [Test]
    public void 첫_단계에서_진행도_200이면_표시_진행도는_50이다()
    {
        // 준비: 1단계 목표 50을 넘은 진행도 200인 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 200d);

        // 실행: 표시 진행도를 읽는다.
        double displayProgress = quest.DisplayProgress;

        // 확인: 현재 목표 50이어야 한다.
        Assert.That(displayProgress, Is.EqualTo(50d));
    }

    [Test]
    public void 진행도에_음수를_더하면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click));

        // 실행: 음수를 더한다.
        TestDelegate addProgress = () => quest.AddProgress(-1d);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(addProgress);
    }

    [Test]
    public void 수령_단계가_6이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 단계 5개인 줄 스펙을 만든다.
        QuestSpec spec = QuestTestData.CreateSpec(QuestType.Click);

        // 실행: 수령 단계 6으로 만든다.
        TestDelegate create = () => new Quest(spec, 0d, 6);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 진행도_150에서_첫째와_둘째_단계를_모두_받으면_골드_200과_500이고_현재_목표_400이다()
    {
        // 준비: 1, 2단계 목표(50, 150)를 달성한 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 150d);

        // 실행: 모두 받는다.
        List<Currency> rewards = quest.ClaimAll();

        // 확인: 두 단계의 보상을 순서대로 받고 3단계로 넘어가야 한다.
        Assert.That(rewards, Is.EqualTo(new[] { new Currency(CurrencyType.Gold, 200d), new Currency(CurrencyType.Gold, 500d) }));
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(2));
        Assert.That(quest.CurrentStep.Target, Is.EqualTo(400d));
    }

    [Test]
    public void 받을_단계가_없으면_모두_받기는_빈_목록이고_수령_단계는_그대로다()
    {
        // 준비: 1단계를 받고 2단계 목표에 못 미친 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 67d, 1);

        // 실행: 모두 받는다.
        List<Currency> rewards = quest.ClaimAll();

        // 확인: 받은 것이 없고 수령 단계는 1이어야 한다.
        Assert.That(rewards, Is.Empty);
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(1));
    }

    [Test]
    public void 진행도_150에서_개별_수령은_첫_단계만_받는다()
    {
        // 준비: 1, 2단계를 달성한 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 150d);

        // 실행: 개별 수령한다.
        quest.TryClaim(out Currency reward);

        // 확인: 1단계 보상만 받고 2단계는 아직 받을 수 있어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 200d)));
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(1));
        Assert.That(quest.CanClaim, Is.True);
    }

    [Test]
    public void 진행도_1500에서_다섯_단계를_모두_받으면_완료이고_더_받을_수_없다()
    {
        // 준비: 5단계 목표 1500을 달성한 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 1500d);

        // 실행: 모두 받는다.
        quest.ClaimAll();

        // 확인: 완료이고 더 받을 수 없으며 마지막 단계를 보여야 한다.
        Assert.That(quest.IsCompleted, Is.True);
        Assert.That(quest.TryClaim(out _), Is.False);
        Assert.That(quest.CurrentStep.Target, Is.EqualTo(1500d));
    }

    [Test]
    public void 네_단계까지_받았으면_완료가_아니다()
    {
        // 준비: 네 단계를 받은 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 800d, 4);

        // 실행: 완료 여부를 읽는다.
        bool isCompleted = quest.IsCompleted;

        // 확인: 완료가 아니어야 한다.
        Assert.That(isCompleted, Is.False);
    }

    [Test]
    public void 진행도_67_수령_단계_1에서_하루를_닫으면_지급_없이_진행도_0_수령_단계_0이다()
    {
        // 준비: 1단계를 받고 2단계 목표에 못 미친 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 67d, 1);

        // 실행: 하루를 닫는다.
        List<Currency> rewards = quest.CloseDay();

        // 확인: 지급이 없고 처음 상태로 돌아가야 한다.
        Assert.That(rewards, Is.Empty);
        Assert.That(quest.Progress, Is.EqualTo(0d));
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(0));
    }

    [Test]
    public void 진행도_150에서_받지_않고_하루를_닫으면_골드_200과_500을_받고_처음으로_돌아간다()
    {
        // 준비: 1, 2단계를 달성하고 받지 않은 줄을 만든다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 150d);

        // 실행: 하루를 닫는다.
        List<Currency> rewards = quest.CloseDay();

        // 확인: 두 단계 보상을 받고 처음 상태로 돌아가야 한다.
        Assert.That(rewards, Is.EqualTo(new[] { new Currency(CurrencyType.Gold, 200d), new Currency(CurrencyType.Gold, 500d) }));
        Assert.That(quest.Progress, Is.EqualTo(0d));
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(0));
    }

    [Test]
    public void 하루를_두_번_닫으면_두_번째는_빈_목록이다()
    {
        // 준비: 진행도 150인 줄의 하루를 한 번 닫는다.
        var quest = new Quest(QuestTestData.CreateSpec(QuestType.Click), 150d);
        quest.CloseDay();

        // 실행: 한 번 더 닫는다.
        List<Currency> rewards = quest.CloseDay();

        // 확인: 두 번 지급하지 않아야 한다.
        Assert.That(rewards, Is.Empty);
    }

    [Test]
    public void 진행도가_음수면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 줄 스펙을 만든다.
        QuestSpec spec = QuestTestData.CreateSpec(QuestType.Click);

        // 실행: 진행도 -1로 만든다.
        TestDelegate create = () => new Quest(spec, -1d);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }
}
