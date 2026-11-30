using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleAttachmentImport
{
    public class AttachmentDataDictionary
    {
        public Dictionary<string, string> DicAttachmentCode { get; }
        public AttachmentDataDictionary()
        {
            this.DicAttachmentCode = new Dictionary<string, string>()
        {
            {"styleAttachmentCode","E0013"},
           
        };

        }
    }
}
