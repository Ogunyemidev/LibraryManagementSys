using System.Collections.Generic;

namespace LibraryManager;

public class Book
{
    public string Isbn { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Category { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string isbn, string title, string author, string category, bool isAvailable)
    {
        Isbn = isbn;
        Title = title;
        Author = author;
        Category = category;
        IsAvailable = isAvailable;
    }

    public override string ToString()
    {
        return $"ISBN: {Isbn}, Title: {Title}, Author: {Author}, Category: {Category}, Available: {IsAvailable}";
    }
}

public class Member
{
    public int MemberId { get; set; }
    public string Name { get; set; }

    public Member(int memberId, string name)
    {
        MemberId = memberId;
        Name = name;
    }
}