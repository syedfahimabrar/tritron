using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace LocalWorker
{
    public class Program
    {
        private static void Main()
        {

            try
            {
                var servicesToRun = new ServiceBase[] {new SubmissionProcessingService()};
                ServiceBase.Run(servicesToRun);
            }
            catch (Exception e)
            {
                
                    EventLog.WriteEntry("Application", e.ToString(), EventLogEntryType.Error);
            }
        }

        public void Start()
        {
#if DEBUG
            SubmissionProcessingService service = new SubmissionProcessingService();
            service.OnDebug();
            System.Threading.Thread.Sleep(System.Threading.Timeout.Infinite);
#else
            var servicesToRun = new ServiceBase[] { new SubmissionProcessingService() };
            //var serv = new SubmissionProcessingService();
            SubmissionProcessingService.Run(servicesToRun);
            ServiceBase.Run(servicesToRun);
#endif
        }

    }
}
