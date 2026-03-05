using System;

public class Column : CompositeBase<IColumnChild>, IPageChild, IFrameChild
{
    public override void Save() => Console.WriteLine("A column has been saved.");
    public override void Retrieve() => Console.WriteLine("A column has been retrieved.");
    public override void Edit() => Console.WriteLine("One column is updated.");
    public override void Delete() => Console.WriteLine("A column has been deleted.");

    public override string View()
    {
        return base.View();
    }
}