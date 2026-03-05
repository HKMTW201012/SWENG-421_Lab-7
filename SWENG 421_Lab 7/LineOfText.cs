using System;

public class LineOfText : CompositeBase<ITextChild>, IColumnChild
{
    public override void Save() => Console.WriteLine("A line of text has been saved.");
    public override void Retrieve() => Console.WriteLine("A line of text has been retrieved.");
    public override void Edit() => Console.WriteLine("A line of text has been edited.");
    public override void Delete() => Console.WriteLine("A line of text has been deleted.");

    public override string View()
    {
        return base.View();
    }
}