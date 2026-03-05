using System;

public class Frame : CompositeBase<IFrameChild>, IPageChild, IColumnChild
{
    public override void Save() => Console.WriteLine("A frame has been saved.");
    public override void Retrieve() => Console.WriteLine("A frame has been retrieved.");
    public override void Edit() => Console.WriteLine("A frame has been updated.");
    public override void Delete() => Console.WriteLine("A frame has been deleted.");

    public override string View()
    {
        return base.View();
    }
}