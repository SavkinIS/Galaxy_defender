using Galaxy.Infrastructure.Parallax;
using VContainer.Unity;

namespace Galaxy.Game
{
    public sealed class GameParallaxAttachment : IStartable
    {
        private readonly ParallaxViewHolder _viewHolder;

        public GameParallaxAttachment(ParallaxViewHolder viewHolder)
        {
            _viewHolder = viewHolder;
        }

        public void Start()
        {
            if (_viewHolder == null)
                return;

            _viewHolder.HideAll();
            _viewHolder.SetVisible(false);
        }
    }
}
