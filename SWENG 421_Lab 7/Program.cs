using System;

public class Program
{
    public static void Main(string[] args)
    {
        Novel novel = new Novel();

        Page page = new Page();
        novel.Add(page);

        Column column1 = new Column();
        Frame frame1 = new Frame();

        page.Add(column1);
        page.Add(frame1);

        LineOfText line1 = new LineOfText();

        line1.Add(new Character('S'));
        line1.Add(new Character('W'));
        line1.Add(new Character('E'));
        line1.Add(new Character('N'));
        line1.Add(new Character('G'));

        column1.Add(line1);

        Column column2 = new Column();
        frame1.Add(column2);

        LineOfText line2 = new LineOfText();

        line2.Add(new Character('4'));
        line2.Add(new Character('2'));
        line2.Add(new Character('1'));

        column2.Add(line2);

        IWriterOps writer = new WriterProxy(novel);

        string result = writer.View();

        Console.WriteLine(result);

        Console.ReadKey();
    }
}