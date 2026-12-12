using System.Transactions;

public class Video
{
    private List<Comment> _comments = new List<Comment>();
    private string _author;
    private string _title;
    private int _length;
    public Video(string author, string title, int length)
    {
        _author = author;
        _title = title;
        _length = length;
    }
    public void AddComment(string name, string text)
    {
        Comment newComment = new Comment(name, text);
        _comments.Add(newComment); 
    }
    public int GetCommentCount()
    {
        return _comments.Count;
    }
    public List<Comment> GetComments()
    {
        return _comments;
    }
    public string GetAuthor()
    {
        return _author;
    }
    public string GetTitle()
    {
        return _title;
    }
    public int GetLength()
    {
        return _length;
    }
}