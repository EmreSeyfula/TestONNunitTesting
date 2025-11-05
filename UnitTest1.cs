using Moq;

namespace BankingSim.Lib.Test
{
    public class Tests
    {
        private CheckingAccount account;

        [SetUp]
        public void SetUp()
        {

            account = new CheckingAccount("Ivan", 100m, 200m);
        }

        [TearDown]
        public void TearDown()
        {
            account = null;
        }

        [Test]
        public void Constructor_ShouldInitializeProperties()
        {
            Assert.That(account.Owner, Is.EqualTo("Ivan"));
            Assert.That(account.Balance, Is.EqualTo(100m));
            Assert.That(account.OverdraftLimit, Is.EqualTo(200m));
        }

        [Test]
        public void WithdrawDecreasesBalanceProperly()
        {
            account.Withdraw(50m);
            Assert.That(account.Balance, Is.EqualTo(50m));
        }

        [Test]
        public void Withdraw_ShouldThrow_WhenAmountIsZeroOrNegative(
            [Values(0, -10)] decimal invalidAmount)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(invalidAmount));
        }



    }

}