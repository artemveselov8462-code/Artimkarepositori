using Xunit;
using CSharpProject1;

namespace TestProject1
{
    public class UnitTest1
    {
        private readonly Class1 _calc = new Class1();
        [Fact]
        public void Test1() => Assert.Equal(80m, _calc.CalculatePrice(100m, 20m));

        [Fact]
        public void Test2() => Assert.Equal(50m, _calc.CalculatePrice(50m, 0m));

        [Fact]
        public void Test3() => Assert.Equal(0m, _calc.CalculatePrice(200m,100m));

        [Fact]
        public void Test4() => Assert.Equal(50m, _calc.CalculatePrice(50m, 0m));

        [Fact]
        public void Test5() => Assert.Throws<ArgumentException>(() => _calc.CalculatePrice(-10m,20m));

        [Fact]
        public void Test6() => Assert.Throws<ArgumentException>(() => _calc.CalculatePrice(100m, -5m));


        [Fact]
        public void Test7() => Assert.Throws<ArgumentException>(() => _calc.CalculatePrice(100m, 101m));

        [Fact]
        public void Test8() => Assert.Equal (85+(47/100), _calc.CalculatePrice(100.55m, 15m));
    }
}