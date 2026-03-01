using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GroupProject.Models;

public class Identity2DbContext : IdentityDbContext<IdentityUser>
{
    public Identity2DbContext(DbContextOptions<Identity2DbContext> options) : base(options)
    {
        
    }
}