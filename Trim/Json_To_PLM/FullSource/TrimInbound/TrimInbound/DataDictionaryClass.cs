using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimInbound
{
    public class DataDictionaryClass
    {
        public Dictionary<string, string> DicAttachmentCode { get; }
        public DataDictionaryClass()
        {
            this.DicAttachmentCode = new Dictionary<string, string>()
        {
            {"TrimOverviewAttachmentCode","E0021"},
            {"TrimAttachmentCode","E0022"},
            {"TrimCareSymbols","E0038"},
            
        };
        }
    }
}
