using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Model
{
    public class User:IdentityUser
    {
        public User()
            : this(string.Empty, string.Empty)
        {
        }

        public User(string userName, string email)
            : base(userName)
        {
            this.Email = email;
            this.UserSettings = new UserSettings();
            //this.CreatedOn = DateTime.Now;
        }


        public override string Email { get; set; }
        public virtual UserSettings UserSettings { get; set; }
        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        //public DateTime CreatedOn { get; set; }
    }
}
