using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Infrastructure.Controls
{
    /// <summary>Listens to several controllers at once. The first one that starts an action wins the tick.</summary>
    public sealed class CombinedActionSource : IActionSource
    {
        private readonly IActionSource[] _sources;

        public CombinedActionSource(params IActionSource[] sources)
        {
            _sources = sources;
        }

        public ActionReading Read()
        {
            var started = PlayerAction.Idle;
            bool isBlocking = false;
            foreach (IActionSource source in _sources)
            {
                ActionReading reading = source.Read();
                started = started == PlayerAction.Idle ? reading.Started : started;
                isBlocking |= reading.IsBlocking;
            }

            return new ActionReading(started, isBlocking);
        }
    }
}
