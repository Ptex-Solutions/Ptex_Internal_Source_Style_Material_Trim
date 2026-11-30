using ImageUpload;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleAttachmentImport
{
    public class AttachmentImport
    {
        AttachmentDataDictionary dictionary = new AttachmentDataDictionary();
        UploadAttachmentFromFolder uploadatta = new UploadAttachmentFromFolder();
        public string importAttachmentFromFolder(int? styleId, string styleCode)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string attachmetFolderpath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUploadFilePath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleAttachmentLog_" + LMonth, ".txt");
            string attachmetSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentSuccessfulFileath"];
            string attachmetUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["AttachmentUnsuccessfulFileath"];
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;

            for (int i = 0; i <= 4; i++)
            {
                List<string> attaNameTypeList = new List<string>() { styleCode + "_" + "OVAT", styleCode + "_" + "BMAT", styleCode + "_" + "COAT", styleCode + "_" + "CMAT", styleCode + "_" + "PAAT" };
                List<string> typeList = new List<string>() { "OVAT", "BMAT", "COAT", "CMAT", "PAAT" };
                //List<string> attaNameTypeList = new List<string>() { styleCode + "_" + "OVAT", styleCode + "_" + "BMAT", styleCode + "_" + "COAT", styleCode + "_" + "CMAT" };
                //List<string> typeList = new List<string>() { "OVAT", "BMAT", "COAT", "CMAT" };
                string attacodeList =  dictionary.DicAttachmentCode["styleAttachmentCode"];
                string[] attapath = Directory.GetFiles(attachmetFolderpath);

                if (typeList[i] == "OVAT")
                {
                   // string[] patterns = imageExtension.Split(',');
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    Parallel.ForEach(attapath, (path) =>
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(attaNameTypeList[i]))
                        {

                            if (filenames.Contains(styleCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    });

                    ////foreach (string path in attapath)
                    ////{
                    ////    string filenames = Path.GetFileName(path);
                    ////    if (filenames.Contains(attaNameTypeList[i]))
                    ////    {

                    ////        if (filenames.StartsWith(styleCode))
                    ////        {
                    ////            imageList.Add(filenames);
                    ////        }
                    ////    }
                    ////}


                    foreach (string lstStr in imageList)
                        {
                        //List<string> lstimages = new List<string>();
                        //lstimages.Add(Convert.ToString(lstStr));
                         uploadatta.AttachmentUpload(styleId, lstStr, attacodeList, typeList[i]);
                        }
                   
                }
                else if(typeList[i] == "BMAT")
                {
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    Parallel.ForEach(attapath, (path) =>
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(attaNameTypeList[i]))
                        {

                            if (filenames.Contains(styleCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    });

                    foreach (string lstStr in imageList)
                    {
                        uploadatta.AttachmentUpload(styleId, lstStr, attacodeList, typeList[i]);
                    }                  
                }
                else if (typeList[i] == "COAT")
                {
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    Parallel.ForEach(attapath, (path) =>
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(attaNameTypeList[i]))
                        {

                            if (filenames.Contains(styleCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    });

                    foreach (string lstStr in imageList)
                    {
                        uploadatta.AttachmentUpload(styleId, lstStr, attacodeList, typeList[i]);
                    }
                }
                else if (typeList[i] == "CMAT")
                {
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    Parallel.ForEach(attapath, (path) =>
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(attaNameTypeList[i]))
                        {

                            if (filenames.Contains(styleCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    });

                    foreach (string lstStr in imageList)
                    {
                        uploadatta.AttachmentUpload(styleId, lstStr, attacodeList, typeList[i]);
                    }
                }
                else if (typeList[i] == "PAAT")
                {
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    Parallel.ForEach(attapath, (path) =>
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(attaNameTypeList[i]))
                        {

                            //if (filenames.StartsWith(styleCode))
                            //{
                            //    imageList.Add(filenames);
                            //}
                            if (filenames.Contains(styleCode))
                            {
                                imageList.Add(filenames);
                            }
                        }
                    });

                    foreach (string lstStr in imageList)
                    {
                        uploadatta.AttachmentUpload(styleId, lstStr, attacodeList, typeList[i]);
                    }
                }
            }
            return "";
        }
    }
}
