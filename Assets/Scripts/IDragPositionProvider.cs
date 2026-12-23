using System;

public interface IDragPositionProvider
{
    public float XSize { get; }
    public float XPosition { get; }
    public float YPosition { get; }

    public float LeftBound { get; }
    public float RightBound { get; }
}
