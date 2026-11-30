
using ImageUpload;
using LibraryMapperCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleImageImport
{
    public class ImageImport
    {
        DataDictionaryClass datadictionary = new DataDictionaryClass();
        UploadImageFromFolder uploadimage = new UploadImageFromFolder();
        StyleImageMapper styleimageMapper = new StyleImageMapper();
        public string importImageFromFolder(int? styleId,string styleCode)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string imageExtension = System.Configuration.ConfigurationManager.AppSettings["ImagesExtension"];
            string imageFolderpath = System.Configuration.ConfigurationManager.AppSettings["ImageUploadFilePath"];
            string ImageSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageSuccessfulFileath"];
            string ImageUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageUnsuccessfulFileath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleImageLog_" + LMonth, ".txt");
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;
            var imageData = styleimageMapper.GetStyleImageInfo(styleId);
            int outerloopCount = 0;
            // for (int i = 0; i <= 11; i++)
            for (int i = 0; i <= 10; i++)
            {
                #region commented code
                /*
                //[Change by Rakshanda  Date:28/04/2020 commented due to changes in naming convention// 
               //List<string> imageNameTypeList = new List<string>() { styleCode + "_" + "StyleOverview",styleCode + "_" + "StyleImages", styleCode + "_" + "Sketches", styleCode + "_" + "Construction", styleCode + "_" + "TechnicalDrawing",styleCode + "_" + "Artwork", styleCode + "_" + "Pattern", styleCode + "_" + "Others", styleCode + "_" + "StyleColorways", styleCode + "_" + "Colorways", styleCode+"_"+"Care", styleCode + "_" + "2DTurnTable" };
               // List<string> typeList = new List<string>() { "StyleOverview", "StyleImages", "Sketches", "Construction", "TechnicalDrawing","Artwork", "Pattern", "Others", "StyleColorways", "Colorways","Care", "2DTurnTable" };
               //List<string> attacodeList = new List<string>() { datadictionary.DicAttachmentCode["StyleOverviewAttachmentCode"], datadictionary.DicAttachmentCode["StyleImagesAttachmentCode"], datadictionary.DicAttachmentCode["StyleImagesSketches"], datadictionary.DicAttachmentCode["StyleImagesConstruction"], datadictionary.DicAttachmentCode["StyleImagesTechnicalDrawings"], datadictionary.DicAttachmentCode["StyleImagesArtwork"], datadictionary.DicAttachmentCode["StyleImagesPattern"], datadictionary.DicAttachmentCode["StyleImagesOther"], datadictionary.DicAttachmentCode["StyleColorwaysAttachmentCode"], datadictionary.DicAttachmentCode["ImageTabStyleColorwaysAttachmentCode"],datadictionary.DicAttachmentCode["StyleCareImage"], datadictionary.DicAttachmentCode["StyleImages2DTurnTable"] };
               //[Change by Rakshanda  Date:28/04/2020 commented due to changes in naming convention// 
                */
                #endregion commented code


                List<string> imageNameTypeList = new List<string>() { styleCode + "_" + "OVIM", styleCode + "_" + "IGSK", styleCode + "_" + "IGCN", styleCode + "_" + "IGTD", styleCode + "_" + "IGAW", styleCode + "_" + "IGPT", styleCode + "_" + "IGOT", styleCode + "_" + "IGCO", styleCode + "_" + "CAIM", styleCode + "_" + "IG2D", styleCode + "_" + "COIM" };
                List<string> typeList = new List<string>() { "OVIM", "IGSK", "IGCN", "IGTD", "IGAW", "IGPT", "IGOT", "IGCO", "CAIM", "IG2D","COIM" };
                List<string> attacodeList = new List<string>() { datadictionary.DicAttachmentCode["StyleOverviewAttachmentCode"],datadictionary.DicAttachmentCode["StyleImagesSketches"], datadictionary.DicAttachmentCode["StyleImagesConstruction"], datadictionary.DicAttachmentCode["StyleImagesTechnicalDrawings"], datadictionary.DicAttachmentCode["StyleImagesArtwork"], datadictionary.DicAttachmentCode["StyleImagesPattern"], datadictionary.DicAttachmentCode["StyleImagesOther"], datadictionary.DicAttachmentCode["ImageTabStyleColorwaysAttachmentCode"], datadictionary.DicAttachmentCode["StyleCareImage"], datadictionary.DicAttachmentCode["StyleImages2DTurnTable"], datadictionary.DicAttachmentCode["StyleColorwaysAttachmentCode"] };
                string[] imagepath = Directory.GetFiles(imageFolderpath);

                #region Commented Code

                /*
                //[Change by Rakshanda  Date:28/04/2020 As per Rocky Brand requirement image import from style colorways tab for colorway & Style Image from image tab is not required// 
                ////if (typeList[i] == "StyleImages")
                ////{
                ////    string[] patterns = imageExtension.Split(',');
                ////    List<string> imageList = new List<string>();
                ////    List<string> extensionList = new List<string>();
                ////    foreach (string path in imagepath)
                ////    {
                ////        string filenames = Path.GetFileName(path);
                ////        if (filenames.Contains(imageNameTypeList[i]))
                ////        {
                ////            // imageList.Add(filenames);
                ////            if (filenames.StartsWith(styleCode))
                ////            {
                ////                imageList.Add(filenames);
                ////            }
                ////        }
                ////    }

                ////    foreach (string img in imageList)
                ////    {
                ////        string fileExtension = Path.GetExtension(img);
                ////        if (patterns.Contains("*" + fileExtension))
                ////        {
                ////            extensionList.Add("*" + fileExtension);
                ////        }
                ////    }
                ////    string[] extensions = extensionList.ToArray();

                ////    if (extensions.Length != 0)
                ////    {
                ////        foreach (string lstStr in imageList)
                ////        {
                ////            List<string> lstimages = new List<string>();
                ////            lstimages.Add(Convert.ToString(lstStr));
                ////            uploadimage.ImageUpload(styleId, lstimages, attacodeList[i], extensions, typeList[i]);
                ////        }
                ////    }

                ////}
                */
                //[Change by Rakshanda  Date:28/04/2020 As per Rocky Brand requirement image import from style colorways tab for colorway & Style Image from image tab is not required// 
                #endregion Commented Code

                if (typeList[i] == "COIM")
                {
                    #region Commented Code
                    // var imageData = styleimageMapper.GetStyleImageInfo(styleId);
                    //var styleImageObject = imageData.entities.Where(p => p.name == "Style").FirstOrDefault();
                    //List<string> stylecolorwaysCode = styleImageObject.column.StyleColorways.Select(s => s.Code).ToList();

                    //string[] imagepathStyleColorway = Directory.GetFiles(imageFolderpath);
                    // string[] patterns = styleImageExtension.Split(',');

                    //List<string> extensionList = new List<string>();
                    //List<string> colorwayimageList = new List<string>();
                    //List<string> imageListColorways = new List<string>();

                    //foreach (string path1 in imagepath)
                    //{
                    //    string filenames1 = Path.GetFileName(path1);
                    //    string[] colorcode = filenames1.Split('_');
                    //    int length = colorcode.Length;
                    //    string colorCode = colorcode[length - 2];

                    //    if (stylecolorwaysCode.Contains(colorCode))
                    //    {
                    //        string colorwayImage = styleCode + "_" + colorCode + "_" + "Colorways";
                    //        colorwayimageList.Add(colorwayImage);
                    //        imageListColorways.Add(filenames1);
                    //    }
                    //    else
                    //    {
                    //        System.IO.File.AppendAllText(LogFile, "\n" + "Image file name : " + filenames1 + " Error : Color code does not exist in style or invalid color code. " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //        if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                    //        {
                    //            System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                    //            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, filenames1);
                    //            sourceFile = System.IO.Path.Combine(imageFolderpath, filenames1);
                    //            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                    //            File.Delete(sourceFile);

                    //        }
                    //        else
                    //        {
                    //            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, filenames1);
                    //            sourceFile = System.IO.Path.Combine(imageFolderpath, filenames1);
                    //            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                    //            File.Delete(sourceFile);
                    //        }
                    //    }
                    //}
                    #endregion Commented Code

                    List<string> imageListColorways = new List<string>();
                    List<string> colorwayimageList = new List<string>();
                    List<string> extensionListColorways = new List<string>();
                    string[] patterns = imageExtension.Split(',');
                    var styleImageObject = imageData.entities.Where(p => p.name == "Style").FirstOrDefault();
                    if (styleImageObject.column.StyleColorways != null)
                    {
                        List<string> stylecolorwaysCode = styleImageObject.column.StyleColorways.Select(s => s.Code.Trim()).ToList();
                        foreach (string code in stylecolorwaysCode)
                        {
                            string colorwayImage = styleCode + "_" + "COIM" + "_" + code;
                            colorwayimageList.Add(colorwayImage);
                        }
                    }


                    foreach (string path in imagepath)
                    {
                        string filenames = Path.GetFileName(path);
                        for (int j = 0; j < colorwayimageList.Count; j++)
                        {
                            if (filenames.Contains(colorwayimageList[j]))
                            {
                                //imageListColorways.Add(filenames);
                                if (filenames.StartsWith(styleCode))
                                {
                                    imageListColorways.Add(filenames);
                                }
                            }
                        }
                    }

                    foreach (string img in imageListColorways)
                    {
                        string fileExtension = Path.GetExtension(img.ToLower());
                        if (patterns.Contains("*" + fileExtension))
                        {
                            extensionListColorways.Add("*" + fileExtension);
                        }
                    }

                    string[] extensions = extensionListColorways.ToArray();

                    if (extensions.Length != 0)
                    {
                        foreach (var lstStr in imageListColorways)
                        {
                            List<string> lstimages = new List<string>();
                            List<string> colorCodeList = new List<string>();
                            string[] colorcode = lstStr.Split('_');
                            int length = colorcode.Length;
                            string colorCode = colorcode[length - 2];
                            string stylecodeStylecolorways = lstStr.Substring(0, lstStr.LastIndexOf("_COIM"));
                            int startIndex = lstStr.LastIndexOf("COIM");
                            int endIndex = lstStr.Length - startIndex;
                            string title = lstStr.Substring(startIndex, endIndex);
                            string endFileName = title.Substring(title.IndexOf("COIM") + 5);
                            var colorcodeStyleColorways = endFileName.Split('.');

                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName != "*.zip")
                            {
                                if (imageListColorways.Count != 0)
                                {
                                    List<int> stylecolorwaysId = styleImageObject.column.StyleColorways.Where(l => l.Code.Trim() == colorcodeStyleColorways[0]).Select(s => s.StyleColorwayId).ToList();
                                    for (int j = outerloopCount; j < stylecolorwaysId.Count(); j++)
                                    {
                                        lstimages.Add(lstStr);
                                        lstimages.Remove("");
                                        uploadimage.styleColorwayImageUpload(stylecolorwaysId[j], lstimages, attacodeList[i], patterns, typeList[i]);
                                        break;

                                    }
                                }
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + " Error : Image cannot be imported. (File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                else if (typeList[i] == "OVIM")
                {
                    string[] patterns = imageExtension.Split(',');
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    foreach (string path in imagepath)
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(imageNameTypeList[i]))
                        {
                            //imageList.Add(filenames);
                            if (filenames.StartsWith(styleCode))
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

                        #region Commented Code
                        //else
                        //{
                        //    System.IO.File.AppendAllText(LogFile, "\n" + " " + "Error : Invalid image file with extension " + fileExtension + " Time:-" + System.DateTime.Now + Environment.NewLine);
                        //    if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                        //    {
                        //        System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                        //        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, img);
                        //        sourceFile = System.IO.Path.Combine(imageFolderpath, img);
                        //        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                        //        File.Delete(sourceFile);
                        //       // goto exit;
                        //    }
                        //    else
                        //    {
                        //        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, img);
                        //        sourceFile = System.IO.Path.Combine(imageFolderpath, img);
                        //        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                        //        File.Delete(sourceFile);
                        //       // goto exit;
                        //    }
                        //}
                        #endregion Commented Code
                    }
                    string[] extensions = extensionList.ToArray();

                    if(extensions.Length != 0)
                    {
                        foreach (string lstStr in imageList)
                        {
                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName != "*.zip")
                            {
                                List<string> lstimages = new List<string>();
                                lstimages.Add(Convert.ToString(lstStr));
                                uploadimage.ImageUpload(styleId, lstimages, attacodeList[i], extensions, typeList[i]);
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + " Error : Image cannot be imported. (File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                //else  if (typeList[i] == "Colorways")
                else if (typeList[i] == "IGCO")
                {
                        string[] patterns = imageExtension.Split(',');
                        string[] patternsColorways = imageExtension.Split(',');
                        List<string> imageListColorways = new List<string>();
                        List<string> colorwayimageList = new List<string>();
                        List<string> extensionListColorways = new List<string>();
                        List<string> colorCodeList = new List<string>();
                        var styleImageObject = imageData.entities.Where(p => p.name == "Style").FirstOrDefault();
                    if(styleImageObject.column.StyleColorways != null)
                    {
                        List<string> stylecolorwaysCode = styleImageObject.column.StyleColorways.Select(s => s.Code.Trim()).ToList();
                        foreach (string code in stylecolorwaysCode)
                        {
                            //string colorwayImage = styleCode + "_" + "Colorways" + "_" + code;
                            string colorwayImage = styleCode + "_" + "IGCO" + "_" + code;
                            colorwayimageList.Add(colorwayImage);
                        }
                    }
                       
                   foreach (string path in imagepath)
                    {
                        ////string name = Path.GetFileName(path);
                        ////for (int j = 0; j < colorwayimageList.Count; j++)
                        ////{
                        ////    var filename = name.Split('.');
                        ////    string fName = filename[0];
                        ////    if (fName.Equals(colorwayimageList[j]))
                        ////    {
                        ////        // imageListColorways.Add(filenames);
                        ////        if (name.StartsWith(styleCode))
                        ////        {
                        ////            imageListColorways.Add(name);
                        ////        }
                        ////    }
                        ////}

                        string name = Path.GetFileName(path);
                        for (int j = 0; j < colorwayimageList.Count; j++)
                        {
                            if (name.Contains(colorwayimageList[j]))
                            {
                                // imageListColorways.Add(filenames);
                                if (name.StartsWith(styleCode))
                                {
                                    imageListColorways.Add(name);
                                }
                            }
                        }
                    }

                    foreach (string img in imageListColorways)
                    {
                        string fileExtension = Path.GetExtension(img.ToLower());
                        if (patterns.Contains("*" + fileExtension))
                        {
                            extensionListColorways.Add("*" + fileExtension);
                        }
                    }

                   string[] extensionsColorways = extensionListColorways.ToArray();
                    if(extensionsColorways.Length != 0)
                    {
                        foreach (string lstStr in imageListColorways)
                        {
                            List<string> lstimages = new List<string>();
                            string[] colorcode = lstStr.Split('_');
                            int length = colorcode.Length;
                            string colorCode = colorcode[length - 2];
                            string stylecodeColorways = lstStr.Substring(0, lstStr.LastIndexOf("_IGCO"));
                            int startIndex = lstStr.LastIndexOf("IGCO");
                            int endIndex = lstStr.Length - startIndex;
                            string title = lstStr.Substring(startIndex, endIndex);
                            string endFileName = title.Substring(title.IndexOf("IGCO") + 5);
                            var colorcodeColorways = endFileName.Split('.');

                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName != "*.zip")
                            {

                                if (imageListColorways.Count != 0)
                                {

                                    List<int> stylecolorwaysId = styleImageObject.column.StyleColorways.Where(l => l.Code.Trim() == colorcodeColorways[0]).Select(s => s.StyleColorwayId).ToList();
                                    if (stylecolorwaysId.Count() != 0)
                                    {
                                        for (int j = outerloopCount; j <= stylecolorwaysId.Count(); j++)
                                        {
                                                lstimages.Add(lstStr);
                                                lstimages.Remove("");
                                                uploadimage.ColorwayImageUpload(styleId, lstimages, attacodeList[i], extensionsColorways, stylecolorwaysId[j], typeList[i]);
                                                break;                                           
                                        }
                                    }
                                }
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + " Error : Image cannot be imported. (File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                    else if(typeList[i] == "CAIM")
                    {
                    string[] patterns = imageExtension.Split(',');
                    List<string> imageList = new List<string>();
                    List<string> careExtensionList = new List<string>();

                    foreach (string path in imagepath)
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(imageNameTypeList[i]))
                        {
                            if (filenames.StartsWith(styleCode))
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
                            careExtensionList.Add("*" + fileExtension);
                        }                       
                    }
                    string[] extensions = careExtensionList.ToArray();

                    if(extensions.Length != 0)
                    {
                        foreach (string lstStr in imageList)
                        {
                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName != "*.zip")
                            {
                                List<string> lstimages = new List<string>();
                                lstimages.Add(Convert.ToString(lstStr));
                                uploadimage.careImageUpload(styleId, styleCode, lstimages, attacodeList[i], extensions, typeList[i]);
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + " Error : Image cannot be imported. (File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                else if (typeList[i] == "IG2D")
                {
                    string[] patterns = imageExtension.Split(',');
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    foreach (string path in imagepath)
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(imageNameTypeList[i]))
                        {
                            //imageList.Add(filenames);
                            if (filenames.StartsWith(styleCode))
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

                        #region Commented Code
                        //else
                        //{
                        //    System.IO.File.AppendAllText(LogFile, "\n" + " " + "Error : Invalid image file with extension " + fileExtension + " Time:-" + System.DateTime.Now + Environment.NewLine);
                        //    if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                        //    {
                        //        System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                        //        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, img);
                        //        sourceFile = System.IO.Path.Combine(imageFolderpath, img);
                        //        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                        //        File.Delete(sourceFile);
                        //       // goto exit;
                        //    }
                        //    else
                        //    {
                        //        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, img);
                        //        sourceFile = System.IO.Path.Combine(imageFolderpath, img);
                        //        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                        //        File.Delete(sourceFile);
                        //       // goto exit;
                        //    }
                        //}
                        #endregion Commented Code
                    }
                    string[] extensions = extensionList.ToArray();

                    if (extensions.Length != 0)
                    {
                        foreach (string lstStr in imageList)
                        {
                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName == "*.zip")
                            {
                                List<string> lstimages = new List<string>();
                                lstimages.Add(Convert.ToString(lstStr));
                                uploadimage.ImageUpload(styleId, lstimages, attacodeList[i], extensions, typeList[i]);
                            }
                            else
                            {
                                if (imageExtension.Contains(extName))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + " Error : Image cannot be imported. (File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                else //if(typeList[i] == "Sketches"|| typeList[i] == "Construction"|| typeList[i] == "TechnicalDrawing"|| typeList[i] == "Artwork" || typeList[i] == "Pattern"|| typeList[i] == "Others")
                    {
                    string[] patterns = imageExtension.Split(',');
                    List<string> imageList = new List<string>();
                    List<string> extensionList = new List<string>();

                    foreach (string path in imagepath)
                    {
                        string filenames = Path.GetFileName(path);
                        if (filenames.Contains(imageNameTypeList[i]))
                        {
                            if(filenames.StartsWith(styleCode))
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

                    if(extensions.Length != 0)
                    {
                        foreach (string lstStr in imageList)
                        {
                            var imageextension = lstStr.Split('.');
                            string extName = "*." + imageextension[1];
                            if (extName != "*.zip")
                            {
                                List<string> lstimages = new List<string>();
                                lstimages.Add(Convert.ToString(lstStr));
                                uploadimage.ImageUpload(styleId, lstimages, attacodeList[i], extensions, typeList[i]);
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + lstStr + " Error : Image cannot be imported. (File type is not supported) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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

    }
   
  }

