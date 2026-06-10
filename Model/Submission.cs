using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using GlobalAssets.extensions;

namespace Model
{
    public class Submission:Entity
    {
        public virtual Problem Problem { get; set; }
        [Index(IsUnique = false)]
        public virtual Participant Participant { get; set; }
        [Index(IsUnique = false)]
        public virtual Contest Contest { get; set; }
        public string Language { get; set; }
        public bool IsContestTime { get; set; }
        public byte[] Content { get; set; }
        [NotMapped]
        public string code
        {
            get
            {
                return System.Text.Encoding.UTF8.GetString(this.Content);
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
