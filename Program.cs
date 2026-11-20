using System;
using System.Collections.Generic;

class Song
{
    private string name;     
    private string author;   
    private Song prev;       


    public Song()
    {
    }

    // 1) название и автор, предыдущая песня = null
    public Song(string name, string author)
    {
        this.name = name;
        this.author = author;
        this.prev = null;
    }

    // 2) название, автор и предыдущая песня
    public Song(string name, string author, Song prev)
    {
        this.name = name;
        this.author = author;
        this.prev = prev;
    }

    public void SetName(string newName) { name = newName; }
    public void SetAuthor(string newAuthor) { author = newAuthor; }
    public void SetPrev(Song newPrev) { prev = newPrev; }
    public Song GetPrev() { return prev; }

    public string Title()
    {
        return name + " - " + author;
    }

    public override bool Equals(object d)
    {
        Song other = d as Song;
        if (other == null)
            return false;

        return name == other.name && author == other.author;
    }

    public override int GetHashCode()
    {
        return Title().GetHashCode();
    }
}

class Program
{
    static void Main()
    {
 
        Song mySong = new Song();
        mySong.SetName("Bohemian Rhapsody");
        mySong.SetAuthor("Queen");

        // Конструктор 1: название и автор, prev = null
        Song s2 = new Song("Yesterday", "The Beatles");

        // Конструктор 2: название, автор и предыдущая песня
        Song s3 = new Song("Smoke on the Water", "Deep Purple", s2);
        Song s4 = new Song("Numb", "Linkin Park", s3);

        List<Song> songs = new List<Song> { mySong, s2, s3, s4 };

        foreach (Song song in songs)
        {
            Song p = song.GetPrev();
            string prevText = (p == null) ? "нет" : p.Title();
            Console.WriteLine($"{song.Title()} (предыдущая: {prevText})");
        }
    }
}