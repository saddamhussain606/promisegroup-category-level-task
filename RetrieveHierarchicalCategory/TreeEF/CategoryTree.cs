using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RetrieveHierarchicalCategory.Data;
using RetrieveHierarchicalCategory.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetrieveHierarchicalCategory.TreeEF
{
    public static class CategoryTree
    {
        public static List<Category> BuildTree(List<Category> flat)
        {
            var lookup = flat.ToDictionary(x => x.Id);
            List<Category> roots = new();

            foreach (var category in flat)
            {
                if (category.ParentId == null)
                {
                    roots.Add(category);
                    continue;
                }

                lookup[(int)category.ParentId].Children.Add(category);
            }

            return roots;
        }

        public static void PrintTree(Category cat, int level = 0)
        {
            Console.WriteLine(new string(' ', level * 3) + "- " + cat.Name);
            foreach (var child in cat.Children)
                PrintTree(child, level + 1);
        }

        public static void TestEF()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            using var db = new AppDbContext();

            var categories = db.Categories.AsNoTracking().ToList();

            var tree = BuildTree(categories);

            sw.Stop();
            Console.WriteLine($"EF Load + Build Tree: {sw.ElapsedMilliseconds} ms");

            foreach (var root in tree)
                PrintTree(root);
        }


        static void TestSP()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            using var conn = new SqlConnection("your connection string");
            conn.Open();

            var cmd = new SqlCommand("GetCategoryTree", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            var reader = cmd.ExecuteReader();

            sw.Stop();
            Console.WriteLine($"Stored Procedure + SQL Execution: {sw.ElapsedMilliseconds} ms");

            while (reader.Read())
            {
                string name = reader["Name"].ToString();
                int level = (int)reader["Level"];
                Console.WriteLine(new string(' ', level * 3) + "- " + name);
            }
        }


    }
}
