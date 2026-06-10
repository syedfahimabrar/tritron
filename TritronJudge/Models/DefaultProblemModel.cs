using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model;

namespace TritronJudge.Models
{
    public class DefaultProblemModel
    {
        public DefaultProblemModel()
        {
            this.Problem = new Problem()
            {
                ProblemDescription =
                    "<h2 style=\"text-align: center;\"><span style=\"font-size: xx-large;\">Problem Name</span></h2>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: x-large;\"></span><span style=\"font-size: medium;\">Your Problem Description Here: This is a dummy Problem Description.</span></span></p>\r\n<p><strong><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\">Input Description:</span></span></strong></p>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\">Here is your dummy input description</span></span></p>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\"><strong>Output Description:</strong></span></span></p>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\"><strong></strong>Here is your dummy input description</span></span></p>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\"><br /></span></span></p>\r\n<h3>Sample 1:</h3>\r\n<table class=\"table table-sample\" style=\"width: 666px; height: 91px;\">\r\n<thead>\r\n<tr><th>Input</th><th>Output</th></tr>\r\n</thead>\r\n<tbody>\r\n<tr>\r\n<td class=\"sample-input\">100 100 50 20 10 3</td>\r\n<td class=\"sample-output\">\r\n<p>150 27</p>\r\n</td>\r\n</tr>\r\n</tbody>\r\n</table>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\"></span></span></p>\r\n<h3>Sample 2:</h3>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\"></span></span></p>\r\n<table class=\"table table-sample\" style=\"width: 666px; height: 51px;\">\r\n<thead>\r\n<tr><th>Input</th><th>Output</th></tr>\r\n</thead>\r\n<tbody>\r\n<tr>\r\n<td class=\"sample-input\">100 100 50 20 10 3</td>\r\n<td class=\"sample-output\">150 27</td>\r\n</tr>\r\n</tbody>\r\n</table>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: medium;\"><br /></span></span></p>\r\n<p><span style=\"font-size: xx-large;\"><span style=\"font-size: large;\"><br /></span></span></p>"
            };
        }
        public Problem Problem { get; set; }
    }
}