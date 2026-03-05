using System;

public class Novel : CompositeBase<Page>
{
    public override void Save() => Console.WriteLine("A novel has been saved.");
    public override void Retrieve() => Console.WriteLine("A novel has been retrieved.");
    public override void Edit() => Console.WriteLine("A novel has been edited.");
    public override void Delete() => Console.WriteLine("A novel has been deleted.");

    public override string View()
    {
        return base.View();
    }
}