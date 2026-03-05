using System;

public class Character : IColumnChild, ITextChild
{
    private readonly char _ch;

    public Character(char ch)
    {
        _ch = ch;
    }

    public void Save() => Console.WriteLine("A character has been saved.");
    public void Retrieve() => Console.WriteLine("A character has been retrieved.");
    public void Edit() => Console.WriteLine("A character has been edited.");
    public void Delete() => Console.WriteLine("A character has been deleted.");

    public string View()
    {
        return _ch.ToString();
    }

    public override string ToString() => "Character (class name hidden)";
}