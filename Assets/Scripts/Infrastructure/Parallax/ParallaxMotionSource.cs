namespace Galaxy.Infrastructure.Parallax
{
    /// <summary>
    /// What moves the parallax planes. Camera keeps the original behaviour, the other two let a
    /// scene drive the background without any camera movement.
    /// </summary>
    public enum ParallaxMotionSource
    {
        /// <summary>The main camera: the planes react to camera movement (lobby).</summary>
        Camera = 0,

        /// <summary>A scene transform: the planes follow that object.</summary>
        Transform = 1,

        /// <summary>A constant world scroll: the planes move on their own, no camera involved.</summary>
        AutoScroll = 2
    }
}
