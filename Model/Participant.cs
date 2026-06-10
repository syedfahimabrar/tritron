using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Participant
    {
        public Participant()
        {
            this.Contests = new HashSet<Contest>();
            this.Submissions = new HashSet<Submission>();
        }
        public virtual ICollection<Contest> Contests { get; set; }

        [Required]
        [Key]
        public string Id { get; set; }
        public virtual ICollection<Submission> Submissions { get; set; }
        public int? Score { get; set; }
    }
}
