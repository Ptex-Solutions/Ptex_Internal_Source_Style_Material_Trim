using ImageUpload;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TrimInbound
{
    public class AttachmentImport
    {
        DataDictionaryClass dictionary = new DataDictionaryClass();
        TrimUploadAttachmentFromFolder uploadatta = new TrimUploadAttachmentFromFolder();
        public string importAttachmentFromFolder(int? trimId, string trimCode)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string attachmetFolderpath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUploadFilePath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string attachmetSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentSuccessfulFileath"];
            string attachmetUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUnsuccessfulFileath"];
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;
            List<object> lst_uploadatta_AttachmentUpload_sp = new List<object>();
            for (int i = 0; i <= 1; i++)
            {
                trimCode = SpecialCharTrimcode(trimCode);
                List<string> attaNameTypeList = new List<string>() { trimCode + "_" + "OVAT", trimCode + "_" + "OVIM" };
                List<string> typeList = new List<string>() { "OVAT", "OVIM" };
                string attacodeList = dictionary.DicAttachmentCode["TrimAttachmentCode"];
                string[] attapath = Directory.GetFiles(attachmetFolderpath);

                if (typeList[i] == "OVAT")
                {
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    Parallel.ForEach(attapath, (path) =>
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(attaNameTypeList[i]))
                        {
                            if (filenames.StartsWith(trimCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    });
                    
                    foreach (string lstStr in imageList)
                    {
                        uploadatta.AttachmentUpload(trimId, lstStr, attacodeList, typeList[i]);
                    }
                }
                //else if (typeList[i] == "OVIM")
                //{
                //    List<string> imageList = new List<string>();
                //    List<string> extensionList = new List<string>();

                //    Parallel.ForEach(attapath, (path) =>
                //    {
                //        string filenames = Path.GetFileName(path);
                //        if (filenames.Contains(attaNameTypeList[i]))
                //        {
                //            if (filenames.StartsWith(trimCode))
                //            {
                //                imageList.Add(filenames);
                //            }
                //        }
                //    });
                    
                //    foreach (string lstStr in imageList)
                //    {
                //        uploadatta.AttachmentUpload(trimId, lstStr, attacodeList, typeList[i]);
                //    }
                //}
            }
            return "";
        }
       
        /*To match the special char of Image file that are allowed in PLM but not allowed in image file Naming */
        public string SpecialCharTrimcode(string trimcode)
        {
            var regx = new Regex("[^0-9A-Za-z-(){};+=$' ]");
            string replaceBy = "_";
            string specialChartrimcode;
            if (regx.IsMatch(trimcode))
            {
                specialChartrimcode = Regex.Replace(trimcode, @"[^0-9A-Za-z-(){}\[\];+=$' ]", replaceBy);
            }
            else
            {
                specialChartrimcode = trimcode;
            }
            return specialChartrimcode;
        }
        /*To match the special char of Image file that are allowed in PLM but not allowed in image file Naming */
    }
}
