using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using GlobalAssets.extensions;
using Model;

namespace TritronJudge.DTOS
{
    public class SubmissionDto
    {
        public virtual Problem Problem { get; set; }
        public virtual Participant Participant { get; set; }
        public virtual Contest Contest { get; set; }
        public string Language { get; set; }
        public bool IsContestTime { get; set; }
        public byte[] Content { get; set; }
        [NotMapped]
        public string code
        {
            get
            {
                return this.Content.Decompress();
            }

            set
            {

                this.Content = value.Compress();
            }
        }
        public bool IsCompiledSuccessfully { get; set; }
        public string CompilerComment { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsProcessing { get; set; }
        public string ProcessingComment { get; set; }
        public DateTime SubmissionTime { get; set; }
    }
}