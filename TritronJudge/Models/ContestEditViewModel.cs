using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class ContestEditViewModel
    {
        public Contest Contest { get; set; }
        public Problem Problem { get; set; }
        public IEnumerable<Problem> Problems { get; set; }
    }
}