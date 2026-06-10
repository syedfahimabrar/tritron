using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class News :Entity
    {
        public string Header { get; set; }
        public string Description { get; set; }
        public byte[] Image { get; set; }
    }
}
