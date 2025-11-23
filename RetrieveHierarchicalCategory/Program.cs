using Microsoft.EntityFrameworkCore;
using RetrieveHierarchicalCategory.Data;
using RetrieveHierarchicalCategory.TreeEF;
using RetrieveHierarchicalCategory.Utils;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        /*
         To run the application, first execute the SQL file (CreateDBScript.sql) to create the database and tables, 
        then run the console application.
         */

        /*
         Task 1
            Having tree based, at least 4 level category table, using a console application, write
            code that compare performance of two solutions:

            1. Using Entity Framework (EF) and LINQ build a category tree and display it in the
            console.

            2. Using a T-SQL stored procedure build the category tree and also display it in the
            console.

            Which approach would you prefer and why.
         */

        Console.WriteLine("=== EF / LINQ TREE ===");
        CategoryTree.TestEF();

        Console.WriteLine("=== Stored Procedure TREE ===");
        CategoryTree.TestEF();



        /*
         Task 2
            Write memory allocation free base64 url string to guid converter.
         */
        string base64Url = "yV+Nj/9MTHy1gt8OmweWwQ";

        Console.WriteLine("Input Base64-URL string:");
        Console.WriteLine(base64Url);
        Console.WriteLine();

        if (Guidconvertor.TryParseBase64UrlGuid(base64Url.AsSpan(), out Guid result))
        {
            Console.WriteLine("Parsed GUID:");
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Invalid Base64-URL GUID.");
        }


        Console.ReadKey();
    }


}
