using Microsoft.VisualStudio.TestTools.UnitTesting;
using LetterWork;

namespace LetterWorkTests
{
    [TestClass]
    public class LetterIntegrationTests
    {
        [TestMethod]
        public void Letter_ToUpper_ThenCheckVowel()
        {
            Letter letter = new Letter('a');

            char upper = letter.ToUpper();
            bool isVowel = letter.IsVowel();

            Assert.AreEqual('A', upper);
            Assert.IsTrue(isVowel);
        }

        [TestMethod]
        public void Letter_ToLower_ThenCheckVowel()
        {
            Letter letter = new Letter('B');

            char lower = letter.ToLower();
            bool isVowel = letter.IsVowel();

            Assert.AreEqual('b', lower);
            Assert.IsFalse(isVowel);
        }

        [TestMethod]
        public void Letter_RussianVowel_Check()
        {
            Letter letter = new Letter('Я');

            letter.ToLower();
            bool result = letter.IsVowel();

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Letter_Consonant_Check()
        {
            Letter letter = new Letter('z');

            bool result = letter.IsVowel();

            Assert.IsFalse(result);
        }
    }
}