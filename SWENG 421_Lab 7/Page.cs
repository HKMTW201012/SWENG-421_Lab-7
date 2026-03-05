using System;

public class Page : CompositeBase<IPageChild>
{
    public override void Save() => Console.WriteLine("A page has been saved.");
    public override void Retrieve() => Console.WriteLine("A page has been retrieved.");
    public override void Edit() => Console.WriteLine("A page has been updated.");
    public override void Delete() => Console.WriteLine("A page has been deleted.");

    public override string View()
    {
        return base.View();
    }
}