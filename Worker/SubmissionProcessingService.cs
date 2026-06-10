using System.Collections.Generic;
using System.ServiceProcess;
using System.Threading;

namespace Worker
{
    public partial class SubmissionProcessingService : ServiceBase
    {
        private readonly IList<Thread> threads;
        private readonly IList<IJob> jobs;
        public SubmissionProcessingService()
        {
            threads = new List<Thread>();
            jobs = new List<IJob>();
            SynchronizedHashtable processingSubmissionIds = new SynchronizedHashtable();

            for (int i = 1; i <= 2; i++)
            {
                SubmissionJob job = new SubmissionJob("Tritron", processingSubmissionIds);
                Thread thread = new Thread(job.Start) { Name = string.Format("Thread №{0}", i) };
                jobs.Add(job);
                threads.Add(thread);
            }
        }

        protected override void OnStart(string[] args)
        {
            foreach (Thread thread in threads)
            {

                thread.Start();

                Thread.Sleep(234);
            }
        }
        public void OnDebug()
        {
            OnStart(null);
        }

        protected override void OnStop()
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
