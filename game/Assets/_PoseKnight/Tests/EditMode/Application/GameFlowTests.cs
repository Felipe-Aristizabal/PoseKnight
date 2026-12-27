using System.Collections.Generic;
using NUnit.Framework;
using PoseKnight.Application.Navigation;

namespace PoseKnight.Tests.EditMode.Application
{
    /// <summary>Keeps impossible screen changes impossible.</summary>
    public sealed class GameFlowTests
    {
        [Test]
        public void AllowedMovesAreAnnounced()
        {
            var flow = new GameFlow();
            var moves = new List<string>();
            flow.Changed += (from, to) => moves.Add(from + ">" + to);

            foreach (GameState state in new[]
                     {
                         GameState.Tutorial, GameState.Running, GameState.Paused, GameState.Running,
                         GameState.Results, GameState.Running, GameState.Paused, GameState.Menu
                     })
            {
                Assert.That(flow.TryGoTo(state), Is.True, state.ToString());
            }

            Assert.That(moves, Has.Count.EqualTo(8));
            Assert.That(moves[0], Is.EqualTo("Menu>Tutorial"));
        }

        [TestCase(GameState.Menu)]
        [TestCase(GameState.Paused)]
        [TestCase(GameState.Results)]
        public void ForbiddenMovesFromTheMenuChangeNothing(GameState target)
        {
            var flow = new GameFlow();
            int changes = 0;
            flow.Changed += (from, to) => changes++;

            Assert.That(flow.TryGoTo(target), Is.False);
            Assert.That(flow.State, Is.EqualTo(GameState.Menu));
            Assert.That(changes, Is.Zero);
        }

        [Test]
        public void ARunCannotBeLeftWithoutPausing()
        {
            var flow = new GameFlow();
            flow.TryGoTo(GameState.Running);

            Assert.That(flow.TryGoTo(GameState.Menu), Is.False);
            Assert.That(flow.TryGoTo(GameState.Tutorial), Is.False);
        }
    }
}
