using System;
using System.Collections.Generic;
using System.Threading;

namespace AzureCompiler
{
    public class SubmissionProcessingService
    {
        private readonly IList<Thread> threads;
        private readonly IList<IJob> jobs;
        public SubmissionProcessingService()
        {
            threads = new List<Thread>();
            jobs = new List<IJob>();
            SynchronizedHashtable processingSubmissionIds = new SynchronizedHashtable();

            for (int i = 1; i <= 1; i++)
            {
                SubmissionJob job = new SubmissionJob("Tritron", processingSubmissionIds);
                Thread thread = new Thread(job.Start) { Name = string.Format("Thread №{0}", i) };
                Console.WriteLine(thread.Name);
                jobs.Add(job);
                threads.Add(thread);
            }
        }

        public void OnStart()
        {
            foreach (Thread thread in threads)
            {

                thread.Start();
                Console.WriteLine("thread started");
                Thread.Sleep(234);
                Console.WriteLine("Thread sleeped");
            }
        }
        public void OnDebug()
        {
            OnStart();
        }

        public void OnStop()
        {
            foreach (IJob job in jobs)
            {
                job.Stop();

            }

            Thread.Sleep(10000);

            foreach (Thread thread in threads)
            {
                thread.Abort();

            }
        }
    }
}
