using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleImageImport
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

            /*start-27032020 rakshu*/
            {"StyleCareSymbol","E0034"},
            /*end-27032020 rakshu*/

             /*start-31032020 rakshu*/
            {"StyleCareImage","E0035"},
            /*end-31032020 rakshu*/

            /*start-01042020 rakshu*/
            {"StyleImagesAttachmentCode","E0012"},
            /*start-01042020 rakshu*/

            /*start-24042020 rakshu*/
            {"StyleImages2DTurnTable","E0012"},
            /*start-24042020 rakshu*/
        };

        }
    }
}
