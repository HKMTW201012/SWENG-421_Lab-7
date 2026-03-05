using System;

public class WriterProxy : IWriterOps
{
    private readonly INovelEntity _target;

    public WriterProxy(INovelEntity target)
    {
        _target = target ?? throw new ArgumentNullException(nameof(target));
    }

    public string View() => _target.View();
    public void Edit() => _target.Edit();
}