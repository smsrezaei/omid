// See https://aka.ms/new-console-template for more information
//using ConsoleApp1.Model;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, World!");

//dotnet tool install --global dotnet-ef --version 8.*

// cd consoleapp1
//dotnet ef dbcontext scaffold "Server=.;Database=elearning;User=sa;Password=123mnbZAQ!;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Model -d
//dotnet ef dbcontext scaffold "Server=.;Database=ECommerce;User=sa;Password=123;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Model

//var cx = new Elearning2Context();

//var data = cx.Factors.Where(c => c.EntityId == 43 && c.DocumentId != null)
//                                                                .Include(c => c.FactorDetails)
//                                                                .ThenInclude(c => c.Course)
//                                                                .ThenInclude(x => x.StudentCourseStatistics)
//                                                                .ToQueryString();
//Console.WriteLine(data);