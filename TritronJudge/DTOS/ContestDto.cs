using GlobalAssets;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TritronJudge.DTOS
{
    public class ContestDto
    {
        public ContestDto()
        {
            //this.Judges = new HashSet<Judge>();
        }
        [MaxLength(GlobalConstants.ContestNameMaxLength)]
        [MinLength(GlobalConstants.ContestNameMinLength)]
        public string Name { get; set; }
        public bool Visible { get; set; }

        //public virtual ICollection<Judge> Judges { get; set; }


        //public List<Guid> Participants_Id { get; set; }
        //public virtual List<User> Participants { get; set; }
        //public virtual List<Problem> Problems { get; set; }
        public virtual ICollection<Standing> Standings { get; set; }

        public DateTime StarTime { get; set; }

        public DateTime EndTime { get; set; }
        //public virtual List<Submission> Submissions { get; set; }
    }
}