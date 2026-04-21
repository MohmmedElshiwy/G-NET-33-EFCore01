using GNET33EFCore01;
using Microsoft.EntityFrameworkCore;

using var dbContext = new ApplicationDbContext();

dbContext.Database.EnsureCreated();
await dbContext.Database.MigrateAsync();
Console.WriteLine("Database created successfully.");