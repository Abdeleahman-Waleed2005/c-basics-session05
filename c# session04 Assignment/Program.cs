using System;

// Q04 - Declare Genre enum
enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    // Q01 - Private password field
    private string password = "secret";

    // Q02 - Internal copiesInStock field
    internal int copiesInStock = 5;

    // Q03 - Public Title field
    public string Title;

    // Q04 - Add Genre property
    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        // Q01 - Try to access private password from Main
        // Console.WriteLine(book.password);

        // This causes a compile-time error because password is private.


        // Q02 - Access internal copiesInStock
        Console.WriteLine(book.copiesInStock);


        // Q03 - Set and print public Title
        book.Title = "Clean Code";

        Console.WriteLine(book.Title);


        // Q04 - Assign Genre.Science and print it
        book.Genre = Genre.Science;

        Console.WriteLine(book.Genre);


        // Q05 - Print underlying int values of enum members
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);


        // Q06 - Convert int into Genre value
        int genreNumber = 1;

        Genre selectedGenre = (Genre)genreNumber;

        Console.WriteLine(selectedGenre);


        // Q07 - Convert Genre into string using ToString()
        Genre genre = Genre.Fiction;

        string genreString = genre.ToString();

        Console.WriteLine(genreString);


        // Q08 - Convert string into Genre using Enum.Parse()
        string genreText = "Science";

        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);

        Console.WriteLine(parsedGenre);


        // Q09 - Use Enum.TryParse() for invalid genre
        string badGenreText = "Mystery";

        if (Enum.TryParse(badGenreText, out Genre result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}