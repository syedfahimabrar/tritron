using System;

namespace AzureCompiler
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory());//Assuming Test is your Folder
            //FileInfo[] Files = d.GetFiles(); //Getting Text files
            //string str = "";
            //foreach (FileInfo file in Files)
            //{
            //    str = str + ", " + file.Name;
            //}
            Console.WriteLine("Hello");
            //Environment.SetEnvironmentVariable("Path", ConfigurationManager.AppSettings["Path"],
            //    EnvironmentVariableTarget.Machine);
            //Console.WriteLine(str);
            //Console.ReadKey();

            run();


        }

        public static void run()
        {
            SubmissionProcessingService service = new SubmissionProcessingService();
            service.OnStart();
        }
    }
}
