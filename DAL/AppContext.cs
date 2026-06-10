using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.EntityFramework;
using Model;

namespace DAL
{
    public class AppContext:IdentityDbContext<User>
    {
        public AppContext()
            : base("name=DefaultConnection")
        {
            //Database.SetInitializer<AppContext>(null);
        }
        public DbSet<Contest> Contests { get; set; }
        //public DbSet<User> Users { get; set; }
        //Identity and Authorization
        //public DbSet<UserLogin> UserLogins { get; set; }
        //public DbSet<UserClaim> UserClaims { get; set; }
        //public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Participant>Participants {get;set;}
        public DbSet<Judge> Judges { get; set; }
        public DbSet<Problem>Problems {get;set;}
        public DbSet<Resources>Resourceses {get;set;}
        public DbSet<Submission>Submissions {get;set;}
        public DbSet<Tag>Tags {get;set;}
        public DbSet<UserSettings>UserSettingses {get;set;}
        public DbSet<Standing> Standings { get; set; }
        public DbSet<News> Newses { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
