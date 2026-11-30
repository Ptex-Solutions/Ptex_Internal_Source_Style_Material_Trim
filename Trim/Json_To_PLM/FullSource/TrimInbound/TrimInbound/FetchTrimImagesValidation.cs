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
    public class FetchTrimImagesValidation
    {
        TrimOverViewMapper trimOverviewInfo = new TrimOverViewMapper(); 
        TrimImageMapper trimImageMapper = new TrimImageMapper();
        public string fetchTrimImagesValidation()
        {
            List<string> imageExtension = System.Configuration.ConfigurationManager.AppSettings["ImagesExtension"].Split(',').ToList();
            string imageFolderpath = System.Configuration.ConfigurationManager.AppSettings["ImageUploadFilePath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string ImageSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageSuccessfulFileath"];
            string ImageUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageUnsuccessfulFileath"];
            string successWarningMsgImages = " Warning: Trim Image cannot be imported. ";
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;

            try
            {
                List<string> imgFileName = new List<string>();
                List<string> imgFileNameSpecialChar = new List<string>();
                List<string> imgFileNameFilter = new List<string>();
                List<string> imgFileExtension = new List<string>();
                List<string> trimCodeList = new List<string>();
                Dictionary<string, string> colorCodeList = new Dictionary<string, string>();
                List<KeyValuePair<string, string>> myduplicateDictionary = new List<KeyValuePair<string, string>>();
                List<string> typeList = new List<string>() { "OVIM" };
                var lstExtension = imageExtension.Distinct().ToList();

                string[] imageList = Directory.GetFiles(imageFolderpath); 
                if (imageList.Length != 0)
                {
                    string[] imageListCheck = Directory.GetFiles(imageFolderpath);
                    string specialChar = "!,@,#,%,^,&";
                    string[] charList = specialChar.Split(',');
                    if (imageListCheck.Length != 0)
                    {
                        foreach (string imgSpecialChar in imageListCheck) 
                        {
                            string filename = Path.GetFileName(imgSpecialChar);
                            imgFileNameSpecialChar.Add(filename); 
                        }

                        foreach (var item in imgFileNameSpecialChar)
                        {
                            for (int j = 0; j < charList.Length; j++)
                            {
                                if (item.Contains(charList[j]))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + item + successWarningMsgImages+" (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, item);
                                        sourceFile = System.IO.Path.Combine(imageFolderpath, item);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                        goto end;
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, item);
                                        sourceFile = System.IO.Path.Combine(imageFolderpath, item);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                        goto end;
                                    }
                                }
                            }
                            end:;
                        }
                    }
                    string[] imageListFilter = Directory.GetFiles(imageFolderpath); 
                    foreach (string imgFilter in imageListFilter) 
                    {
                        string filename = Path.GetFileName(imgFilter);
                        imgFileNameFilter.Add(filename);
                    }

                    foreach (string imageName in imgFileNameFilter)
                    {
                        try
                        {
                            if (imageName.Contains("OVIM"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_OVIM"));
                                int startIndex = imageName.LastIndexOf("OVIM_");
                                if (startIndex == -1)                               
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + successWarningMsgImages+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                        sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                        sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);
                                    }
                                }
                                else
                                {
                                    int endIndex = imageName.Length - startIndex;
                                    string title = imageName.Substring(startIndex, endIndex);
                                    string endFileName = title.Substring(title.IndexOf("OVIM") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + successWarningMsgImages+"(File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                            sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                            sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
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
                                                trimCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + successWarningMsgImages+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                            sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                            sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            if (e.Message.StartsWith("Length cannot be less than zero"))
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + successWarningMsgImages+"(Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                {
                                    System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                    destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                    sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);
                                }
                                else
                                {
                                    destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                    sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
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
                //else
                //{
                //    System.IO.File.AppendAllText(LogFile, "\n" + "Warning : Image can not be imported because no image file is present in folder." + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //}
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + ex.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
            }
            return "";
        }
    }
}