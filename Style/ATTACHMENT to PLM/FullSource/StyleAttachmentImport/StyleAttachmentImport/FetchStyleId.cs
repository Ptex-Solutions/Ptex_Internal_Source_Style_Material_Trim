using LibraryMapperCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewCL.OData.FetchReportData.StyleData;

namespace StyleAttachmentImport
{
    public class FetchStyleId
    {
        StyleInfo styleOverviewInfo = new StyleInfo();
        GenericLookupMapper glmapper = new GenericLookupMapper();
        public string fetchStyleID()
        {
            string attachmetFolderpath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUploadFilePath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleAttachmentLog_" + LMonth, ".txt");
            string attachmetSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentSuccessfulFileath"];
            string attachmetUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUnsuccessfulFileath"];
            string Code = System.Configuration.ConfigurationManager.AppSettings["Code"];
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;
            int logflag = 0;

            try
            {
                List<string> attaFileNameSpecialChar = new List<string>();
                List<string> attaFileNameFilter = new List<string>();
                List<string> styeCodeList = new List<string>();

                List<string> typeList = new List<string>() { "OVAT", "BMAT", "COAT", "CMAT", "PAAT" };

                string[] attaList = Directory.GetFiles(attachmetFolderpath); ////get all image with image file path

                if (attaList.Length != 0)
                {
                    string[] attaListCheck = Directory.GetFiles(attachmetFolderpath);
                    string specialChar = "!,@,#,%,^,&";
                    string[] charList = specialChar.Split(',');
                    if (attaListCheck.Length != 0)
                    {
                        foreach (string attaSpecialChar in attaListCheck) //// get all images file name
                        {
                            string filename = Path.GetFileName(attaSpecialChar);
                            attaFileNameSpecialChar.Add(filename);
                        }

                        foreach (var item in attaFileNameSpecialChar)
                        {
                            for (int j = 0; j < charList.Length; j++)
                            {
                                if (item.Contains(charList[j]))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + item + " Error : Attachment cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, item);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, item);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                        goto end;

                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, item);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, item);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                        goto end;
                                    }
                                }
                            }
                            end:;
                        }
                    }


                    string[] attachmentListFilter = Directory.GetFiles(attachmetFolderpath); ////get all image with image file path
                    foreach (string attaFilter in attachmentListFilter) //// get all images file name
                    {
                        string filename = Path.GetFileName(attaFilter);
                        attaFileNameFilter.Add(filename);
                    }

                    foreach (string attaName in attaFileNameFilter)
                    {
                        try
                        {
                            if (attaName.Contains("OVAT"))
                            {
                                //string stylecode = attaName.Substring(0, attaName.LastIndexOf("_OVAT"));
                                var t = attaName.Substring(0, attaName.LastIndexOf("_OVAT"));
                                string stylecode = t.Split('_')[0] + "_" + t.Split('_')[1];
                                int startIndex = attaName.LastIndexOf("OVAT_");
                                if (startIndex == -1)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                                else
                                {
                                    int endIndex = attaName.Length - startIndex;
                                    string title = attaName.Substring(startIndex, endIndex);
                                    string endFileName = title.Substring(title.IndexOf("OVAT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                    else if (seqNumber[0].All(char.IsDigit) && seqNumber[0].Length == 3)
                                    {
                                        foreach (string end in typeList)
                                        {
                                            if (title.StartsWith(end))
                                            {
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                            else if (attaName.Contains("BMAT"))
                            {
                                //string stylecode = attaName.Substring(0, attaName.LastIndexOf("_BMAT"));
                                var t = attaName.Substring(0, attaName.LastIndexOf("_BMAT"));
                                string stylecode = t.Split('_')[0] + "_" + t.Split('_')[1];
                                int startIndex = attaName.LastIndexOf("BMAT_");
                                if (startIndex == -1)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                                else
                                {
                                    int endIndex = attaName.Length - startIndex;
                                    string title = attaName.Substring(startIndex, endIndex);
                                    string endFileName = title.Substring(title.IndexOf("BMAT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                    else if (seqNumber[0].All(char.IsDigit) && seqNumber[0].Length == 3)
                                    {
                                        foreach (string end in typeList)
                                        {
                                            if (title.StartsWith(end))
                                            {
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                            else if (attaName.Contains("COAT"))
                            {
                                //string stylecode = attaName.Substring(0, attaName.LastIndexOf("_COAT"));
                                var t = attaName.Substring(0, attaName.LastIndexOf("_COAT"));
                                string stylecode = t.Split('_')[0] + "_" + t.Split('_')[1];
                                int startIndex = attaName.LastIndexOf("COAT_");
                                if (startIndex == -1)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                                else
                                {
                                    int endIndex = attaName.Length - startIndex;
                                    string title = attaName.Substring(startIndex, endIndex);
                                    string endFileName = title.Substring(title.IndexOf("COAT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                    else if (seqNumber[0].All(char.IsDigit) && seqNumber[0].Length == 3)
                                    {
                                        foreach (string end in typeList)
                                        {
                                            if (title.StartsWith(end))
                                            {
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                            else if (attaName.Contains("CMAT"))
                            {
                                //string stylecode = attaName.Substring(0, attaName.LastIndexOf("_CMAT"));
                                var t = attaName.Substring(0, attaName.LastIndexOf("_CMAT"));
                                string stylecode = t.Split('_')[0] + "_" + t.Split('_')[1];
                                int startIndex = attaName.LastIndexOf("CMAT_");
                                if (startIndex == -1)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                                else
                                {
                                    int endIndex = attaName.Length - startIndex;
                                    string title = attaName.Substring(startIndex, endIndex);
                                    string endFileName = title.Substring(title.IndexOf("CMAT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                    else if (seqNumber[0].All(char.IsDigit) && seqNumber[0].Length == 3)
                                    {
                                        foreach (string end in typeList)
                                        {
                                            if (title.StartsWith(end))
                                            {
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                            else if (attaName.Contains("PAAT"))
                            {
                                var t = attaName.Substring(0, attaName.LastIndexOf("_PAAT"));
                                string stylecode = t.Split('_')[0] + "_" + t.Split('_')[1];
                                int startIndex = attaName.LastIndexOf("PAAT_");
                                if (startIndex == -1)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                                else
                                {
                                    int endIndex = attaName.Length - startIndex;
                                    string title = attaName.Substring(startIndex, endIndex);
                                    string endFileName = title.Substring(title.IndexOf("PAAT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                    else if (seqNumber[0].All(char.IsDigit) && seqNumber[0].Length == 3)
                                    {
                                        foreach (string end in typeList)
                                        {
                                            if (title.StartsWith(end))
                                            {
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                {
                                    System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                    destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                    sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);

                                }
                                else
                                {
                                    destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                    sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            if (e.Message.StartsWith("Length cannot be less than zero"))
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + " Error : Attachment cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                {
                                    System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                    destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                    sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);

                                }
                                else
                                {
                                    destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, attaName);
                                    sourceFile = System.IO.Path.Combine(attachmetFolderpath, attaName);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);
                                }
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + e.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }

                        }
                    }

                    List<string> styeCodeListDistinct = styeCodeList.Distinct().ToList();

                    //var allPresentStyles = (dynamic)null;
                    List<ValueItem> allPresentStyles = null;
                    var odataStyleInfo = styleOverviewInfo.ODATAGetAllStyleInfo();
                    if (odataStyleInfo != null)
                    {
                        if (odataStyleInfo.value != null)
                        {
                            allPresentStyles = odataStyleInfo.value;
                            ////var tst= allPresentStyles.FindAll(i => i.IsDeleted == 0 ).ToList();
                        }
                    }


                    foreach (string styleCode in styeCodeListDistinct)
                    {
                        ////int? styleId = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                        if (allPresentStyles != null)
                        {
                            //var styleIdData = allPresentStyles.Find(i => i.IsDeleted == 0 && i.StyleCode.ToUpper().Trim() == styleCode.ToUpper().Trim());
                            var styleIdData = (dynamic)null;

                            if (Code.ToUpper() == "CODE")
                            {
                                var stylecode = styleCode.Split('_').First();
                                var seasoncode = styleCode.Split('_').Last();
                                if (seasoncode != null)
                                {
                                    var seasonid = glmapper.GetByCode(seasoncode, 58).ID;
                                    if (seasonid != -99999999)
                                    {
                                        styleIdData = allPresentStyles.Find(i => i.IsDeleted == 0 && i.StyleCode.ToUpper().Trim() == stylecode.ToUpper().Trim() && i.SeasonId == seasonid);
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + styleCode + " " + "Error: Style Attachment cannot be imported.Error in (Season value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                            }
                            else if (Code.ToUpper() == "NAME")
                            {
                                var stylecode = styleCode.Split('_').First();
                                var seasonname = styleCode.Split('_').Last();
                                if (seasonname != null)
                                {
                                    var seasonid = glmapper.GetByName(seasonname, 58).ID;
                                    if (seasonid != -99999999)
                                    {
                                        styleIdData = allPresentStyles.Find(i => i.IsDeleted == 0 && i.Name.ToUpper().Trim() == stylecode.ToUpper().Trim() && i.SeasonId == seasonid);
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + styleCode + " " + "Error: Style Attachment cannot be imported.Error in (Season value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                            }

                            if (styleIdData != null)
                            {
                                int? styleId = styleIdData.StyleId;
                                string[] imgList = Directory.GetFiles(attachmetFolderpath);
                                if (imgList.Length != 0)
                                {
                                    AttachmentImport import = new AttachmentImport();
                                    import.importAttachmentFromFolder(styleId, styleCode);
                                }
                            }
                            else
                            {
                                List<string> attaFileNameList = new List<string>();
                                string[] attaListFolder = Directory.GetFiles(attachmetFolderpath);
                                foreach (string imgFilter in attaListFolder) //// get all images file name
                                {
                                    string filename = Path.GetFileName(imgFilter);
                                    attaFileNameList.Add(filename);
                                }

                                foreach (var style in attaFileNameList)
                                {
                                    if (style.Contains(styleCode))
                                    {
                                        if (Code.ToUpper() == "NAME")
                                        {
                                            if (logflag==0)
                                            {
                                                var styleCodes = style.Split('_')[0];
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + style + " Error : Attachment cannot be imported. (Style name " + styleCodes + " does not exist in PLM)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }
                                        else
                                        {
                                            if (logflag == 0)
                                            {
                                                var styleCodes = style.Split('_')[1];
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + style + " Error : Attachment cannot be imported. (Style code " + styleCodes + " does not exist in PLM)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }
                                           
                                        if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, style);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, style);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, style);
                                            sourceFile = System.IO.Path.Combine(attachmetFolderpath, style);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            List<string> attaFileNameList = new List<string>();
                            string[] attaListFolder = Directory.GetFiles(attachmetFolderpath);
                            foreach (string imgFilter in attaListFolder) //// get all images file name
                            {
                                string filename = Path.GetFileName(imgFilter);
                                attaFileNameList.Add(filename);
                            }

                            foreach (var style in attaFileNameList)
                            {
                                if (style.Contains(styleCode))
                                {
                                    if (Code.ToUpper() == "NAME")
                                    {
                                        var styleCodes = style.Split('_')[0];
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + style + " Error : Attachment cannot be imported. (Style code " + styleCodes + " does not exist in PLM)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        var styleCodes = style.Split('_')[1];
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + style + " Error : Attachment cannot be imported. (Style code " + styleCodes + " does not exist in PLM)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }

                                    if (!System.IO.Directory.Exists(attachmetUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(attachmetUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, style);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, style);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(attachmetUnsuccessfulFileath, style);
                                        sourceFile = System.IO.Path.Combine(attachmetFolderpath, style);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                            }
                        }
                    }

                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "Error : Attachment cannot be imported because no image file is present in folder." + "Time:-" + System.DateTime.Now + Environment.NewLine);

                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + "Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
            }

            return "";
        }
    }
}
