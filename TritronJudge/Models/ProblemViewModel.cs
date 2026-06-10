using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class ProblemViewModel
    {
        public IEnumerable<Contest> Contests { get; set; }
        public Problem Problem { get; set; }
    }
}