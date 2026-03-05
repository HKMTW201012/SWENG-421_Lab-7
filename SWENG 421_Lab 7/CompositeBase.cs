using System;
using System.Collections.Generic;
using System.Linq;

public abstract class CompositeBase<T> : INovelEntity where T : INovelEntity
{
    protected List<T> children = new List<T>();

    public void Add(T child)
    {
        children.Add(child);
    }

    public virtual string View()
    {
        string result = "";

        foreach (var child in children)
        {
            result += child.View();
        }

        return result;
    }

    public abstract void Save();
    public abstract void Retrieve();
    public abstract void Edit();
    public abstract void Delete();
}