using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalAssets;

namespace Model
{
    public class Contest:Entity
    {
        public Contest()
        {
            this.Judges = new HashSet<Judge>();
            this.Participants = new HashSet<Participant>();
        }
        [MaxLength(GlobalConstants.ContestNameMaxLength)]
        [MinLength(GlobalConstants.ContestNameMinLength)]
        public string Name { get; set; }
        public bool Visible { get; set; }

        public virtual ICollection<Judge> Judges { get; set; }
        public virtual ICollection<Participant> Participants { get; set; }
        public virtual List<Problem> Problems { get; set; }
        public virtual ICollection<Standing> Standings { get; set; }
        [Column(TypeName = "datetime2")]
        public DateTime StarTime { get; set; }
        [Column(TypeName = "datetime2")]
        public DateTime EndTime { get; set; }
        public virtual List<Submission> Submissions { get; set; }
    }
}
