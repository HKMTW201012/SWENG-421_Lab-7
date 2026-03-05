using System;

public interface INovelEntity
{
    void Save();
    void Retrieve();
    string View();
    void Edit();
    void Delete();
}