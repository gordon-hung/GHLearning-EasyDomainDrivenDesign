using GHLearning.DomainDrivenDesignSample.Domain.SeedWork;

namespace GHLearning.DomainDrivenDesignSample.ApplicationTests.SeedWork;

public class ValueObjectTests
{
	private sealed class Money(int amount, string currency) : ValueObject
	{
		protected override IEnumerable<object> GetEqualityComponents() => [amount, currency];
	}

	private sealed class Price(int amount, string currency) : ValueObject
	{
		protected override IEnumerable<object> GetEqualityComponents() => [amount, currency];
	}

	[Fact]
	public void ValueObjects_AreEqual_WhenTypeAndComponentsMatch()
	{
		var money = new Money(1, "TWD");

		Assert.True(money.Equals(new Money(1, "TWD")));
		Assert.Equal(money.GetHashCode(), new Money(1, "TWD").GetHashCode());
		Assert.False(money.Equals(new Money(2, "TWD")));
		Assert.False(money.Equals(new Price(1, "TWD")));
		Assert.False(money.Equals(null));
	}
}
