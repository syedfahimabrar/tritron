using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace LocalWorker
{
    public class Compiler
    {
        public string Language, SourceCode;
        public Guid SubmissionID;
        private Submission submission;
        public Compiler(string Language, Guid SubmissionId,Submission submission)
        {
            this.Language = Language;
            this.SubmissionID = SubmissionId;
            this.submission = submission;
        }

        public CompilerResult Compile()
        {
            if (Language == "CPP")
            {
                byte[] content = this.submission.Content;
                cppCompiler compiler = new cppCompiler(content,SubmissionID);
                string result = compiler.ExecuteCommand();
                CompilerResult compilerResult;
                if (result == "Success!")
                {
                    compilerResult = new CompilerResult(true,result,SubmissionID.ToString()+"exe");
                    return compilerResult;
                }
                compilerResult = new CompilerResult(false,result,null);
                return compilerResult;
            }
            return null;
        }
    }
}
