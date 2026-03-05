using System;

public class Image : IColumnChild, IFrameChild, ITextChild
{
    private readonly string _name;

    public Image(string name = "Image")
    {
        _name = name;
    }

    public void Save() => Console.WriteLine("An image has been saved.");
    public void Retrieve() => Console.WriteLine("An image has been retrieved.");
    public void Edit() => Console.WriteLine("An image has been edited.");
    public void Delete() => Console.WriteLine("An image has been deleted.");

    public string View()
    {
        return "";
    }

    public override string ToString() => "Image (class name hidden)";
}