using MyMathNamespace;

namespace TestProjectXUnit
{
    public class UnitTest1
    {
        MyMath math;

        public UnitTest1()
        {
            math = new MyMath();
        }

        [Fact]
        public void Test1()
        {
            Assert.Equal(4, math.Add(2, 2));
        }
    }
}
