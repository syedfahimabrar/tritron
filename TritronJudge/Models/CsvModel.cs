using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TritronJudge.Models
{
    public class CsvModel
    {
        public HttpPostedFileBase file { get; set; }
        public Guid ContestId { get; set; }
    }
}