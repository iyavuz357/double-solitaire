using DoubleSolitaire.Core.Randomness;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class SeededRandomTests
    {
        [Test]
        public void SameSeed_ProducesSameSequence()
        {
            var a = new SeededRandom(42);
            var b = new SeededRandom(42);

            for (int i = 0; i < 20; i++)
                Assert.AreEqual(a.Next(1000), b.Next(1000));
        }

        [Test]
        public void ParameterlessConstructor_TwoInstancesBackToBack_ProduceDifferentSequences()
        {
            var a = new SeededRandom();
            var b = new SeededRandom();

            bool anyDifferent = false;
            for (int i = 0; i < 20; i++)
            {
                if (a.Next(int.MaxValue) != b.Next(int.MaxValue))
                {
                    anyDifferent = true;
                    break;
                }
            }

            Assert.IsTrue(anyDifferent, "Art arda oluşturulan iki parametresiz SeededRandom aynı diziyi üretmemeli.");
        }
    }
}
