using System.Globalization;
using System.Text.RegularExpressions;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class TensExerciseTests
{
    /// <summary>
    /// Checks that round number exercise answers match their questions.
    /// </summary>
    [TestMethod]
    public void RoundNumberExercisesMatchTheirPrompts()
    {
        var random = new Random(671);
        ExerciseKind[] kinds = [ExerciseKind.AddTens, ExerciseKind.SubtractFromTens, ExerciseKind.MultiplyTens];
        foreach (var exercise in Exercises.ForGroup(5).Where(e => kinds.Contains(e.Kind)))
        {
            for (var level = 1; level <= 3; level++)
            for (var i = 0; i < 100; i++)
            {
                var question = Exercises.Create(5, level, exercise, random);
                var match = Regex.Match(question.Prompt, @"^(\d+) ([+−×]) (\d+) = \?$");
                Assert.IsTrue(match.Success);
                var left = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                var right = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                var expected = exercise.Kind switch
                {
                    ExerciseKind.AddTens => left + right,
                    ExerciseKind.SubtractFromTens => left - right,
                    ExerciseKind.MultiplyTens => left * right,
                    _ => throw new InvalidOperationException()
                };
                Assert.AreEqual(AnswerResult.Correct,
                    question.Answer.Check(expected.ToString(CultureInfo.InvariantCulture)));
                if (exercise.Kind is ExerciseKind.AddTens or ExerciseKind.SubtractFromTens)
                {
                    Assert.AreEqual(0, left % 10);
                }

                if (exercise.Kind is ExerciseKind.AddTens or ExerciseKind.MultiplyTens)
                {
                    Assert.AreEqual(0, right % 10);
                }
            }
        }
    }

    /// <summary>
    /// Checks that higher level clock exercises include individual minutes.
    /// </summary>
    [TestMethod]
    public void HigherLevelClocksIncludeIndividualMinutes()
    {
        var random = new Random(184);
        foreach (var exercise in Exercises.ForGroup(5).Where(e =>
                     e.Kind is ExerciseKind.Clock or ExerciseKind.DigitalClock))
        {
            var foundIndividualMinute = false;
            for (var i = 0; i < 100; i++)
            {
                var question = Exercises.Create(5, 3, exercise, random);
                var answer = (TimeAnswer)question.Answer;
                foundIndividualMinute |= answer.Minute % 5 != 0;
            }

            Assert.IsTrue(foundIndividualMinute, exercise.Name);
        }
    }
}
