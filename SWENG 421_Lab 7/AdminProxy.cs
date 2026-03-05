using System;

public class AdminProxy : IAdminOps
{
    private readonly INovelEntity _target;

    public AdminProxy(INovelEntity target)
    {
        _target = target ?? throw new ArgumentNullException(nameof(target));
    }

    public void Save() => _target.Save();
    public void Retrieve() => _target.Retrieve();
    public string View() => _target.View();
    public void Edit() => _target.Edit();
    public void Delete() => _target.Delete();
}