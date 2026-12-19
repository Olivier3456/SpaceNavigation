using System;

public interface IDragEventSender
{
    public event EventHandler onPositionChanged;
}
