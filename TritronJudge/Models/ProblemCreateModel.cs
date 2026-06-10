using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class ProblemCreateModel
    {
        public Problem Problem { get; set; }
        public HttpPostedFileBase Input { get; set; }
        public HttpPostedFileBase Output { get; set; }
    }
}