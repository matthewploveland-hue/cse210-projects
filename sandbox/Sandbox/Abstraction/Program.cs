using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection.PortableExecutable;
class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        Video video1 = new Video("John Smith", "History of the World", 360);
        videos.Add(video1);
        video1.AddComment("getrekd", "lol");
        video1.AddComment("Ritzeeeee", "Wow this is very interesting");
        video1.AddComment("goreadl", "the renesance era was my favorite");
        Video video2 = new Video("Rayban", "All About Economics", 451);
        videos.Add(video2); 
        video2.AddComment("Reacher56", "If you really think about it, economics is just nonsense.");
        video2.AddComment("plushie<3", "What's the best way to make money??????");
        video2.AddComment("qualmzh8er", "I love the thumbnail lol");
        video2.AddComment("qualmzh8er", "pin me!!!");
        Video video3 = new Video("Funny Memez", "Funny memes #453", 603);
        videos.Add(video3); 
        video3.AddComment("donaldduck890", "please pin me");
        video3.AddComment("EricWright", "the video with the dog was hilarious");
        video3.AddComment("yoruisbest", "I'm glad she's okay haha");
        foreach (Video video in videos)
        {
            Console.WriteLine($"{video.GetTitle()} by {video.GetAuthor()} that is {video.GetLength()} seconds long. It has {video.GetCommentCount()} comments:");
            Console.WriteLine("~~~~~");
            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.GetName()} said: '{comment.GetText()}'");
            }
            Console.WriteLine();
        }
    }

}