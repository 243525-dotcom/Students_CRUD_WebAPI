using Microsoft.EntityFrameworkCore;

namespace Students_CRUD_WebAPI.Models.Data
{
    public class ApiDbContext: DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options)
            : base(options)
        {
        }

        public DbSet<StudentModel> StudentModel { get; set; }
    }
}
