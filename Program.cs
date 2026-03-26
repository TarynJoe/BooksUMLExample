public class Book
{
    public string Title;
    private string _ISBN;
    public bool isAvailable;

    public bool CheckOut()
    {
        if (isAvailable)
            isAvailable = false;
        else
            isAvailable = true;
        return isAvailable;
    }
    public void ReturnBook()
    {
        isAvailable = true;
    }
}

public class Member
{
    public string Name;
    protected int MemberID;
    public List<Book> BorrowedBooks = new List<Book>();
    private static int _totalMemberCount;

    public Member(string name)
    {
        Name = name;
        _totalMemberCount++;
    }

    public void BorrowBook(Book ToBorrow)
    {
        if (ToBorrow.isAvailable)
        {
        ToBorrow.CheckOut();
        BorrowedBooks.Add(ToBorrow);
    }
 }
    public int TotalMemberCount()
    {
        return _totalMemberCount;
    }

}

public class GoldenMember : Member
{
    public int BorrowLimit;
    public GoldenMember(string name, int limit) : base(name) { } //base name indicates that there is a parent class and we want to use the constructor of the parent class
}
