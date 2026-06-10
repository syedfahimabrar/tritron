using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalWorker
{
    public class CompilerResult
    {
        public CompilerResult(bool isCompiledSuccessfully, string compilerComment, string outputFile = null)
        {
            this.IsCompiledSuccessfully = isCompiledSuccessfully;
            this.CompilerComment = compilerComment;
            this.OutputFile = outputFile;
        }

        public CompilerResult()
        {
            //throw new NotImplementedException();
        }

        public bool IsCompiledSuccessfully { get; set; }

        public string CompilerComment { get; set; }

        public string OutputFile { get; set; }
    }
}
