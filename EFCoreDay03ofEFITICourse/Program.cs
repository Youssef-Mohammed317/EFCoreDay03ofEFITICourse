using Microsoft.EntityFrameworkCore;

namespace EFCoreDay03ofEFITICourse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Context context = new Context();
            #region Eager/Explict Loading

            #region Eager Loading

            //var query = context.Departments.AsNoTracking()
            //    .Include(d => d.Employees)
            //    .ThenInclude(e => e.Attendances)
            //    .Include(d => d.Branch).ToList(); // this use join (more less performance)

            #endregion

            //var query = context.Departments.ToList();
            //foreach (var item in query)
            //{
            //    #region Explcit Loading
            //    //context.Entry(item).Collection(d => d.Employees).Load();
            //    //context.Entry(item).Reference(d => d.Branch).Load(); // .Query().Where(e => e.ID == 10);
            //    #endregion

            //    Console.WriteLine(item.Name);
            //    foreach (var item2 in item.Employees)
            //    {
            //        Console.WriteLine(item2.Name);
            //    }
            //}
            #endregion

            #region Client vs Server Evaluation and EF Functions
            //var query =
            //    from d in context.Departments
            //    where EF.Functions.Like(d.Name, "%d%") //d.Name.Contains("d")
            //    select d.Name;
            //select string.Join(':',"Dept", d.Name); // Client evaluation

            #endregion
            #region Tracking

            //var query = context.Departments.AsNoTrackingWithIdentityResolution().Include(d => d.Employees);
            #endregion

            #region Global Query Filter
            //var query = context.Departments.First();

            //context.Entry(query).Property("IsDeleted").CurrentValue = true; // set and get

            //bool x = EF.Property<bool>(query, "IsDeleted"); // only get
            #endregion

        }
    }
}
