using System;

public class EditorProxy : IEditorOps
{
    private readonly INovelEntity _target;

    public EditorProxy(INovelEntity target)
    {
        _target = target ?? throw new ArgumentNullException(nameof(target));
    }

    public void Save() => _target.Save();
    public void Retrieve() => _target.Retrieve();
    public void Delete() => _target.Delete();
}