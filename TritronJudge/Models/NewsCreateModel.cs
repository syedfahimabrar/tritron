using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class NewsCreateModel
    {
        public News News { get; set; }
        public HttpPostedFileBase Image { get; set; }
    }
}