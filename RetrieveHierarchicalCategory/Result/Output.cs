/*
 # Category Tree Performance Comparison (Short Version)

This project compares two ways to build and display a **multi-level (4+ levels) category tree** in a C# console application.

---

## 1. Solution A – Entity Framework + LINQ

### How it works
- Loads all categories into memory using EF.
- Builds the tree in C# using LINQ.

### Pros
- Simple and clean C# code  
- Easy to maintain  
- No SQL required  

### Cons
- Slower due to EF overhead  
- Loads more data into memory  
- Not ideal for large/deep trees  

---

## 2. Solution B – Stored Procedure (T-SQL)

### How it works
- A SQL Stored Procedure uses a recursive CTE to build the category hierarchy.
- The console app reads the ordered results and prints the tree.

### Pros
- Much faster  
- Very efficient memory usage  
- SQL Server handles recursion natively  
- Ideal for large/deep trees  

### Cons
- Logic is in the database, not in C#  
- Requires SQL knowledge  

---

## Which Approach Is Better?

### ✅ Preferred: **Stored Procedure**

**Reason:**  
Stored procedures are faster, use less memory, and scale better for large category tables. SQL Server executes recursive queries more efficiently than Entity Framework.

### When EF may be preferred:
- When tree size is small  
- When simplicity and C# maintainability are more important than raw performance  


*/