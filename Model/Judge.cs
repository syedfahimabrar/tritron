using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Judge
    {
        public Judge()
        {
            this.Contests = new HashSet<Contest>();
        }
        public virtual ICollection<Contest> Contests { get; set; }

        [Required]
        [Key]
        public string Id{ get; set; }
       
    }
}
