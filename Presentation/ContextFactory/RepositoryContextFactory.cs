using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Repository;

namespace Presentation;

public class RepositoryContextFactory : IDesignTimeDbContextFactory<RepositoryContext>
{
	public RepositoryContext CreateDbContext(string[] args)
	{
		var configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json")
			.Build();

		var builder = new DbContextOptionsBuilder<RepositoryContext>()
			.UseSqlServer(configuration.GetConnectionString("sqlConnection"),
			b => b.MigrationsAssembly("Presentation"));

		return new RepositoryContext(builder.Options);
	}
}
/*
SELECT TABLE_NAME, COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE COLUMN_NAME LIKE '%pic%' AND DATA_TYPE = 'bigint'
*/
/*
CREATE UNIQUE NONCLUSTERED INDEX idx_CategoryId_notnull
ON Bi.CourseCategory(CategoryId,CourseId)
WHERE CategoryId IS NOT NULL;


CREATE UNIQUE NONCLUSTERED INDEX idx_CategoryCategoryId_notnull
ON Bi.CourseCategory(CategoryCategoryId,CourseId)
WHERE CategoryCategoryId IS NOT NULL;
*/
/*
drop index idx_CategoryCategoryId_notnull on Bi.CourseCategory
drop index idx_CategoryId_notnull on Bi.CourseCategory

create unique index CourseCategory_CategoryId_CourseId_unique on Bi.CourseCategory(CategoryId, CourseId) 
where CategoryId is not null and CourseId is not null

create unique index CourseCategory_CategoryCategoryId_CourseId_unique on Bi.CourseCategory(CategoryCategoryId, CourseId) 
where CategoryCategoryId is not null and CourseId is not null

 CREATE UNIQUE NONCLUSTERED INDEX [IX_Permission] ON [Common].[Permission]
 (
    Action ASC,
	Controller ASC
  )
 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE =
 OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF,
 ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] 

with toupdate as (
      select c.*, row_number() over (order by customerid) as seqnum
      from customer c
     )
update toupdate
    set customername = 'Customer' + convert(varchar(10), seqnum);
//https://stackoverflow.com/questions/41921504/windowed-functions-can-only-appear-in-the-select-or-order-by-clauses-update-in-c
*/