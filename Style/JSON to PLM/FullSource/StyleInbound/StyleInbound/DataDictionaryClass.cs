using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class DataDictionaryClass
    {
        public Dictionary<string, string> DicAttachmentCode { get; }
        public Dictionary<List<string>, List<int>> BomColorway = new Dictionary<List<string>, List<int>>();

        public DataDictionaryClass()
        {
            this.DicAttachmentCode = new Dictionary<string, string>()
        {

            {"StyleOverviewAttachmentCode","E0012"},
            {"StyleColorwaysAttachmentCode","E0049"},
            {"ImageTabStyleColorwaysAttachmentCode","E0036"},
            {"StyleImagesSketches","E0036"},
            {"StyleImagesConstruction","E0043"},
            {"StyleImagesTechnicalDrawings","E0036"},
            {"StyleImagesArtwork","E0036"},
            {"StyleImagesPattern","E0036"},
            {"StyleImagesOther","E0036"},

            {"StyleCareSymbol","E0034"},

            {"StyleCareImage","E0035"},

            {"StyleImagesAttachmentCode","E0012"},

            {"StyleImages2DTurnTable","E0012"},

            {"StyleSample","E0046"},
            {"StyleBOMLine","E0030"},
            {"StyleSampleCommentImageAI","E0048"},
            {"StyleSampleCommentImageJPG","E0047"}



        };
        }
    }
}
