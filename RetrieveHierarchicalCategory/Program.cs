using Microsoft.EntityFrameworkCore;
using RetrieveHierarchicalCategory.Data;
using RetrieveHierarchicalCategory.TreeEF;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("=== EF / LINQ TREE ===");
        CategoryTree.TestEF();

        Console.WriteLine("=== Stored Procedure TREE ===");
        CategoryTree.TestEF();

    }


}
