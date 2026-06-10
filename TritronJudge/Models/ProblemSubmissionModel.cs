using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class ProblemSubmissionModel
    {
        public Problem Problem { get; set; }
        public ICollection<Submission> Submissions { get; set; }
        public HttpPostedFileBase File { get; set; }
        public string Language { get; set; }
    }
}