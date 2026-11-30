using System;
using System.Collections.Generic;
using System.Linq;
using ImageUpload;
using LibraryMapperCL;
using System.IO;
using System.Text.RegularExpressions;

namespace TrimInbound
{
    public class ImageImportTrim
    {
        DataDictionaryClass datadictionary = new DataDictionaryClass();
        TrimUploadImageFromFolder uploadimage = new TrimUploadImageFromFolder();
        TrimImageMapper trimImageMapper = new TrimImageMapper();
        public string importImageFromFolder(int? trimId, string trimCode)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string imageExtension = System.Configuration.ConfigurationManager.AppSettings["ImagesExtension"];
            string imageFolderpath = System.Configuration.ConfigurationManager.AppSettings["ImageUploadFilePath"];
            string ImageSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageSuccessfulFileath"];
            string ImageUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageUnsuccessfulFileath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;
            string successWarningMsgImages = " Warning: Trim Image cannot be imported. ";
            var imageData = trimImageMapper.GetTrimImageInfo(trimId);
            //int outerloopCount = 0;
            
            for (int i = 0; i < 1; i++)
            {
                trimCode=SpecialCharTrimcode(trimCode);
                List<string> imageNameTypeList = new List<string>() { trimCode + "_" + "OVIM"};
                List<string> typeList = new List<string>() { "OVIM"};
                List<string> attacodeList = new List<string>() { datadictionary.DicAttachmentCode["TrimOverviewAttachmentCode"] };
                string[] imagepath = Directory.GetFiles(imageFolderpath);
                
                if (typeList[i] == "OVIM")
                {
                    string[] patterns = imageExtension.Split(',');
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    foreach (string path in imagepath)
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(imageNameTypeList[i]))
                        {
                            if (filenames.StartsWith(trimCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    }

                    foreach (string img in imageList)
                    {
                        string fileExtension = Path.GetExtension(img.ToLower());
                        if (patterns.Contains("*" + fileExtension))
                        {
                            extensionList.Add("*" + fileExtension);
                        }
                    }
                    string[] extensions = extensionList.ToArray();

                    if (extensions.Length != 0)
                    {
                        foreach (string lstStr in imageList)
                        {
                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName != "*.zip")
                            {
                                List<string> lstimages = new List<string>();
                                lstimages.Add(Convert.ToString(lstStr));
                                uploadimage.ImageUpload(trimId, lstimages, attacodeList[i], extensions, typeList[i]);
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + successWarningMsgImages+"(File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                {
                                    System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                    destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, lstStr);
                                    sourceFile = System.IO.Path.Combine(imageFolderpath, lstStr);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);
                                }
                                else
                                {
                                    destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, lstStr);
                                    sourceFile = System.IO.Path.Combine(imageFolderpath, lstStr);
                                    System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                    File.Delete(sourceFile);
                                }
                            }
                        }
                    }
                }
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
