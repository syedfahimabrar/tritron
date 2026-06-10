using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DAL;


namespace LocalWorker
{
    public class SubmissionProcessingService :ServiceBase
    {
        private readonly IList<Thread> threads;
        private readonly IList<IJob> jobs;
        

        public SubmissionProcessingService()
        {

            this.threads = new List<Thread>();
            this.jobs = new List<IJob>();
            var processingSubmissionIds = new SynchronizedHashtable();

            for (int i = 1; i <= 2; i++)
            {
                var job = new SubmissionJob("Tritron");
                var thread = new Thread(job.Start) { Name = string.Format("Thread №{0}", i) };
                this.jobs.Add(job);
                this.threads.Add(thread);
            }

            
        }

        protected override void OnStart(string[] args)
        {
            

            foreach (var thread in this.threads)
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
            

            foreach (var job in this.jobs)
            {
                job.Stop();
                
            }

            Thread.Sleep(10000);

            foreach (var thread in this.threads)
            {
                thread.Abort();
                
            }

            
        }
    }
}
