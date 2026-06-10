using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class JudgeContestModel
    {
        public Contest Contest { get; set; }
        public Judge Judge { get; set; }
    }
}