using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration.Install;
using System.ServiceProcess;

namespace LocalWorker
{
    [RunInstaller(true)]
    public class InstallerService:Installer
    {
        public InstallerService()
        {
            var serviceProcessInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem,
                Password = null,
                Username = null
            };

            var serviceInstaller = new ServiceInstaller
            {
                StartType = ServiceStartMode.Automatic,
                DisplayName = "Judge Submission",
                ServiceName = "Judge Submission",
                Description =
                    "Tritron Judge is processing the submission files. Processes are executed on the current machine.",
            };

            this.Installers.AddRange(new Installer[] { serviceProcessInstaller, serviceInstaller });
        }
    }
}
