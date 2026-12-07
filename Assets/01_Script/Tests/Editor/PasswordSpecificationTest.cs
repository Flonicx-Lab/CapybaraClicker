using NUnit.Framework;

// 비밀번호 명세가 규칙대로 답하는지 확인하는 테스트.
public class PasswordSpecificationTests
{
    [Test]
    public void 영문과_숫자가_있는_8자는_통과한다()
    {
        // 준비: 명세를 만든다.
        var spec = new PasswordSpecification();

        // 실행: 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy1234");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영문과_숫자가_있는_7자는_거부된다()
    {
        // 준비: 명세를 만든다.
        var spec = new PasswordSpecification();

        // 실행: 7자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy123");

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문과_숫자가_있는_20자는_통과한다()
    {
        // 준비: 명세를 만들고 20자 비밀번호를 만든다.
        var spec = new PasswordSpecification();
        string password = new string('a', 19) + "1";

        // 실행: 20자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy(password);

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영문과_숫자가_있는_21자는_거부된다()
    {
        // 준비: 명세를 만들고 21자 비밀번호를 만든다.
        var spec = new PasswordSpecification();
        string password = new string('a', 20) + "1";

        // 실행: 21자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy(password);

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문만_있으면_거부된다()
    {
        // 준비: 명세를 만든다.
        var spec = new PasswordSpecification();

        // 실행: 숫자가 없는 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capybara");

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 숫자만_있으면_거부된다()
    {
        // 준비: 명세를 만든다.
        var spec = new PasswordSpecification();

        // 실행: 영문이 없는 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("12345678");

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 널이면_거부된다()
    {
        // 준비: 명세를 만든다.
        var spec = new PasswordSpecification();

        // 실행: 널을 묻는다.
        bool result = spec.IsSatisfiedBy(null);

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 빈_글자이면_거부된다()
    {
        // 준비: 명세를 만든다.
        var spec = new PasswordSpecification();

        // 실행: 빈 글자를 묻는다.
        bool result = spec.IsSatisfiedBy(string.Empty);

        // 확인: 거부해야 한다.
        Assert.That(result, Is.False);
    }
}