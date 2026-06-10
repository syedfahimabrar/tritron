using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalWorker
{
    public class cppCompiler
    {
        private string filePath;
        private string outFile;
        public cppCompiler(byte[] content, Guid Id)
        {
            string cppFilepath = Directory.GetParent(Directory.GetParent(Directory.GetCurrentDirectory().ToString()).ToString()).ToString();
            cppFilepath += @"\" + Id + ".cpp";
            string c = Directory.GetCurrentDirectory().ToString();
            this.outFile = Id + ".exe";
            this.filePath = cppFilepath;
            if (!File.Exists(cppFilepath))
            {
                FileStream fs = null;
                using (fs = File.Create(cppFilepath))
                {
                    // Add some information to the file.
                    fs.Write(content, 0, content.Length);
                }
            }
        }
        public string ExecuteCommand()
        {
            //Console.WriteLine(command);
            string strError = string.Empty;
            // create the ProcessStartInfo using "cmd" as the program to be run, and "/c " as the parameters.
            // Incidentally, /c tells cmd that we want it to execute the command that follows, and then exit.
            var arguments = new StringBuilder();
            //this.filePath = @"C:\Users\fahim\Documents\Visual Studio 2017\Projects\TritronJudge\hello.cpp";
            arguments.Append($"\"{this.filePath}\"");
            arguments.Append(' ');
            arguments.Append($"-o \"{outFile}\"");
            arguments.Append(' ');
            string arg = arguments.ToString().Trim();
            //arg = @"/C g++ -o C:\Users\fahim\Documents\Visual Studio 2017\Projects\Compiler\Compiler\hello  C:\Users\fahim\Documents\Visual Studio 2017\Projects\Compiler\Compiler\hello.cpp  ";

            System.Diagnostics.ProcessStartInfo procStartInfo = new
                System.Diagnostics.ProcessStartInfo();
            // The following commands are needed to redirect the standard output.
            //This means that it will be redirected to the Process.StandardOutput StreamReader.
            procStartInfo.Arguments = arg;
            procStartInfo.CreateNoWindow = false;
            procStartInfo.FileName = @"C:\MinGW\bin\g++.exe";
            //"cmd.exe";
            procStartInfo.RedirectStandardOutput = true;
            procStartInfo.RedirectStandardError = true;
            procStartInfo.UseShellExecute = false;
            // Do not create the black window.
            procStartInfo.CreateNoWindow = true;
            // Now we create a process, assign its ProcessStartInfo and start it
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.StartInfo = procStartInfo;
            proc.Start();

            // Get the output into a string

            string result = proc.StandardOutput.ReadToEnd();
            //MessageBox.Show("warning"+result);
            //if (result == "")
            //{
            //    result += command + "success";
            //    ce_obj.statusMsg(result);
            //}
            //strError += "standardoutput----->"+proc.StandardOutput.ReadToEnd()+"<\r\n";
            strError = proc.StandardError.ReadToEnd();
            if (strError != "")
                result = strError;
            else
                result = "Success!";
            //MessageBox.Show("error"+strError);
            return result;

        }
    }
}
