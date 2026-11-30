using LibraryMapperCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;    

namespace TrimInbound
{
    public class FetchTrimAttachmentValidation
    {
        TrimOverViewMapper trimOverviewInfo = new TrimOverViewMapper();
        public string fetchTrimAttachmentValidation()
        {
            string attachmetFolderpath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUploadFilePath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string attachmetSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentSuccessfulFileath"];
            string attachmetUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUnsuccessfulFileath"];
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;
            string successWarningMsgAttach = " Warning: Trim Attachement cannot be imported. ";

            try
            {
                List<string> attaFileNameSpecialChar = new List<string>();
                List<string> attaFileNameFilter = new List<string>();
                List<string> trimCodeList = new List<string>();
                List<string> typeList = new List<string>() { "OVAT"};
                string[] attaList = Directory.GetFiles(attachmetFolderpath); 

                #region To Check specialChar
                if (attaList.Length != 0)
                {
                    string[] attaListCheck = Directory.GetFiles(attachmetFolderpath);
                    string specialChar = "!,@,#,%,^,&";
                    string[] charList = specialChar.Split(',');
                    if (attaListCheck.Length != 0)
                    {
                        foreach (string attaSpecialChar in attaListCheck) 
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
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + item + successWarningMsgAttach+"(File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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

                    #endregion To Check specialChar


                #region Attachment
                    string[] attachmentListFilter = Directory.GetFiles(attachmetFolderpath); 
                    foreach (string attaFilter in attachmentListFilter) 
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
                                string trimcode = attaName.Substring(0, attaName.LastIndexOf("_OVAT"));
                                int startIndex = attaName.LastIndexOf("OVAT_");
                                if (startIndex == -1)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + successWarningMsgAttach+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + successWarningMsgAttach+"(File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                trimCodeList.Add(trimcode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + successWarningMsgAttach+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if(attaName.Contains("OVIM"))
                            {

                            }
                            else
                            {
                                var filenamecheck = attaName.Split('.');
                                if (filenamecheck[1] == "ai")
                                {
                                }
                                else
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + successWarningMsgAttach+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                        catch (Exception e)
                        {
                            if (e.Message.StartsWith("Length cannot be less than zero"))
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + attaName + successWarningMsgAttach+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                }
               
                #endregion Attachment
            }
            catch (Exception ex)
            {
                File.AppendAllText(LogFile, "\n" + "Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
            }
            return "";
        }
    }
}
