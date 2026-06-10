using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Worker
{
    public class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            try
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                    new SubmissionProcessingService()
                };
                ServiceBase.Run(ServicesToRun);
            }
            catch (Exception e)
            {
                EventLog.WriteEntry("Application", e.ToString(), EventLogEntryType.Error);
            }
        }
        public void Start()
        {
//#if DEBUG
//            SubmissionProcessingService service = new SubmissionProcessingService();
//            service.OnDebug();
//            System.Threading.Thread.Sleep(System.Threading.Timeout.Infinite);
//#else
//            var servicesToRun = new ServiceBase[] { new SubmissionProcessingService() };
//            //var serv = new SubmissionProcessingService();
//            SubmissionProcessingService.Run(servicesToRun);
//            ServiceBase.Run(servicesToRun);
//#endif
        }
    }
}
