using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class ClockWordsTests
{
    /// <summary>
    /// Checks Dutch and English spoken times around the half hour and twelve o'clock.
    /// </summary>
    [TestMethod]
    public void DutchAndEnglishSpokenTimesHandleHalfHoursAndTwelve()
    {
        Assert.AreEqual("half 4", ClockWords.Describe(3, 30, false));
        Assert.AreEqual("half past 3", ClockWords.Describe(3, 30, true));
        Assert.AreEqual("kwart voor 1", ClockWords.Describe(12, 45, false));
        Assert.AreEqual("quarter to 1", ClockWords.Describe(12, 45, true));
        Assert.AreEqual("5 voor half 1", ClockWords.Describe(12, 25, false));
        Assert.AreEqual("5 over half 1", ClockWords.Describe(12, 35, false));
        Assert.AreEqual("12 uur", ClockWords.Describe(12, 0, false));
        Assert.IsTrue(ClockWords.Matches("  HALF   4 ", 3, 30));
        Assert.IsTrue(ClockWords.Matches("half past 3", 3, 30));
        Assert.IsFalse(ClockWords.Matches("half 3", 3, 30));
        var answer = new TimeAnswer(3, 30);
        Assert.AreEqual(AnswerResult.Correct, answer.Check("half 4"));
        Assert.AreEqual(AnswerResult.Correct, answer.Check("half past 3"));
        Assert.AreEqual(AnswerResult.Incorrect, answer.Check("half 3"));
        Assert.AreEqual(AnswerResult.Invalid, answer.Check("half"));
    }

    /// <summary>
    /// Checks that spoken forms distinguish every time on a twelve hour clock.
    /// </summary>
    [TestMethod]
    public void SpokenFormsDistinguishAllTimesOnTheTwelveHourClock()
    {
        var dutch = new HashSet<string>();
        var english = new HashSet<string>();
        for (var hour = 1; hour <= 12; hour++)
        for (var minute = 0; minute < 60; minute++)
        {
            var nl = ClockWords.Describe(hour, minute, false);
            var en = ClockWords.Describe(hour, minute, true);
            Assert.IsTrue(dutch.Add(nl), nl);
            Assert.IsTrue(english.Add(en), en);
            Assert.IsTrue(ClockWords.Matches(nl, hour, minute));
            Assert.IsTrue(ClockWords.Matches(en, hour, minute));
        }
    }
}
