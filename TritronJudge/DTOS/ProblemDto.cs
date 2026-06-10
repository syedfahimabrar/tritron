using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GlobalAssets;
using GlobalAssets.extensions;
using Model;

namespace TritronJudge.DTOS
{
    public class ProblemDto
    {
        public Guid Id { get; set; }
        public string ProblemName { get; set; }
    }
}
