
using MyMathNamespace;

namespace TestProject1
{
    public class Tests
    {
        MyMath math;

        [SetUp]
        public void Setup()
        {
            math = new MyMath();
        }

        [Test]
        public void Addiction()
        {
            Assert.That(4 == math.Add(2, 2), Is.True, "2 + 2 should be 4");
        }

        [Test]
        public void Substraction()
        {
            Assert.That(-1 == math.Sub(2, 3), Is.True, "2 - 3 should be -1");
        }
    }
}
