
namespace Specify.Tests
{
    public abstract class TestsFor<TSut> : Specify.TestsFor<TSut> where TSut : class
    {
        [Before(Test)]
        public virtual void SetUp()
        {
            BaseSetup();
        }

        [After(Test)]
        public virtual void TearDown()
        {
            BaseTearDown();
        }
    }
}