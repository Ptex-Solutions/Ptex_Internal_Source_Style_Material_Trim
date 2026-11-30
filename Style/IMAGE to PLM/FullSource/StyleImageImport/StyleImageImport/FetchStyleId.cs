using LibraryMapperCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewCL.OData.FetchReportData.StyleData;

namespace StyleImageImport
{
    public class FetchStyleId
    {

        StyleInfo styleOverviewInfo = new StyleInfo();
        StyleImageMapper styleimageMapper = new StyleImageMapper();
        GenericLookupMapper glmapper = new GenericLookupMapper();
        public string fetchStyleID()
        {
            List<string> imageExtension = System.Configuration.ConfigurationManager.AppSettings["ImagesExtension"].Split(',').ToList();
            // List<string> CareImagesExtension = System.Configuration.ConfigurationManager.AppSettings["CareImagesExtension"].Split(',').ToList();
            //List<string> styleImageExtension = System.Configuration.ConfigurationManager.AppSettings["StyleImagesExtension"].Split(',').ToList();
            string imageFolderpath = System.Configuration.ConfigurationManager.AppSettings["ImageUploadFilePath"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleImage_Log_" + LMonth, ".txt");

            string ImageSuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageSuccessfulFileath"];
            string ImageUnsuccessfulFileath = System.Configuration.ConfigurationManager.AppSettings["ImageUnsuccessfulFileath"];
            string Code = System.Configuration.ConfigurationManager.AppSettings["Code"];

            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string sourceFile = string.Empty;

            try
            {
                List<string> imgFileName = new List<string>();
                List<string> imgFileNameSpecialChar = new List<string>();
                List<string> imgFileNameFilter = new List<string>();

                List<string> imgFileExtension = new List<string>();
                List<string> styeCodeList = new List<string>();
                Dictionary<string, string> colorCodeList = new Dictionary<string, string>();
                List<KeyValuePair<string, string>> myduplicateDictionary = new List<KeyValuePair<string, string>>();

                // List<string> typeList = new List<string>() { "StyleOverview", "StyleColorways", "StyleImages", "Sketches", "Construction", "TechnicalDrawing", "Colorways", "Artwork", "Pattern", "Others","Care","2DTurnTable" };

                List<string> typeList = new List<string>() { "OVIM", "IGSK", "IGCN", "IGTD", "IGAW", "IGPT", "IGOT", "IGCO", "CAIM", "IG2D", "COIM" };

                var lstExtension = imageExtension.Distinct().ToList();

                string[] imageList = Directory.GetFiles(imageFolderpath); ////get all image with image file path
                if (imageList.Length != 0)
                {
                    #region Commented code for extension filter
                    ////foreach (string img in imageList) //// get all images file name
                    ////{
                    ////    string filename = Path.GetFileName(img);
                    ////    imgFileName.Add(filename);
                    ////}

                    ////foreach (string extname in imgFileName)
                    ////{
                    ////    string[] imageSplit3 = extname.Split('_');
                    ////    int length3 = imageSplit3.Length;
                    ////    string endWith3 = imageSplit3[length3 - 1];
                    ////    var str = endWith3.Split('.');
                    ////    string endName = str[0];
                    ////    string extName = "*." + str[1];
                    ////    if (lstExtension.Contains(extName))
                    ////    {
                    ////        imgFileExtension.Add(extName);
                    ////    }
                    ////    else
                    ////    {
                    ////        System.IO.File.AppendAllText(LogFile, "\n" +"File name :"+ extname + " Error : Image can not be imported because file extension " + extName + " does not supported/allowed in PLM." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    ////        if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                    ////        {
                    ////            System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                    ////            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, extname);
                    ////            sourceFile = System.IO.Path.Combine(imageFolderpath, extname);
                    ////            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                    ////            File.Delete(sourceFile);

                    ////        }
                    ////        else
                    ////        {
                    ////            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, extname);
                    ////            sourceFile = System.IO.Path.Combine(imageFolderpath, extname);
                    ////            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                    ////            File.Delete(sourceFile);
                    ////        }                          
                    ////    }

                    ////}
                    #endregion Commented code for extension filter

                    string[] imageListCheck = Directory.GetFiles(imageFolderpath);
                    string specialChar = "!,@,#,%,^,&";
                    string[] charList = specialChar.Split(',');
                    if (imageListCheck.Length != 0)
                    {
                        foreach (string imgSpecialChar in imageListCheck) //// get all images file name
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
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + item + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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

                    string[] imageListFilter = Directory.GetFiles(imageFolderpath); ////get all image with image file path
                    foreach (string imgFilter in imageListFilter) //// get all images file name
                    {
                        string filename = Path.GetFileName(imgFilter);
                        imgFileNameFilter.Add(filename);
                    }

                    #region Commented Code
                    //List<string> imgList = new List<string>();
                    //foreach (string imgName in imgFileNameFilter) //// get all images file name
                    //{
                    //    string filename = Path.GetFileName(imgName);
                    //    foreach (string type in typeList)
                    //    {
                    //        if(filename.Contains(type))
                    //        {
                    //            imgList.Add(filename);
                    //        }
                    //    }

                    //    imgFileNameFilter.Add(filename);
                    //}

                    //foreach (string image in imgFileName) ////get all images extension
                    //{
                    //    string extension = "*" + Path.GetExtension(image);
                    //    imgFileExtension.Add(extension);
                    //}
                    #endregion Commented Code

                    foreach (string imageName in imgFileNameFilter)
                    {
                        try
                        {
                            #region commented code
                            /*
                            //[Change by Rakshanda  Date:28/04/2020 As per Rocky Brand requirement image import from style colorways tab for colorway is not required//                                                 
                            if (imageName.Contains("StyleColorways"))
                            {
                                #region Commented Code
                                //string stylecodeStylecolorways = imageName.Substring(0, imageName.LastIndexOf("_StyleColorways"));
                                //int startIndex = imageName.LastIndexOf("StyleColorways");
                                //int endIndex = imageName.Length - startIndex;
                                //string title = imageName.Substring(startIndex, endIndex);
                                //string endFileName = title.Substring(title.IndexOf('_') + 1);
                                //var colorcodeStyleColorways = endFileName.Split('.');
                                //KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorcodeStyleColorways[0], imageName);
                                //myduplicateDictionary.Add(myItem);
                                //styeCodeList.Add(stylecodeStylecolorways);
                                #endregion Commented Code
                                string stylecodeStylecolorways = imageName.Substring(0, imageName.LastIndexOf("_StyleColorways"));
                                int startIndex = imageName.LastIndexOf("StyleColorways_");
                                if (startIndex == -1)                               //// This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg 
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported (Incorrect File nomenclature). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf('_') + 1);
                                    var colorcodeStyleColorways = endFileName.Split('.');
                                    KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorcodeStyleColorways[0], imageName);
                                    var key = myItem.Key;
                                    if (key == "")                                        //// This validation id for if color code not present in image file name eg: stylecode_StyleColorways_.jpeg 
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported (Incorrect File nomenclature). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        myduplicateDictionary.Add(myItem);
                                        styeCodeList.Add(stylecodeStylecolorways);
                                    }
                                }

                            }
                            // else if (imageName.Contains("Colorways"))
                            //[Change by Rakshanda  Date:28/04/2020 As per Rocky Brand requirement image import from style colorways tab for colorway is not required//                                                 
                            */
                            #endregion commented code

                            if (imageName.Contains("COIM"))
                            {
                                string stylecodeStylecolorways = imageName.Substring(0, imageName.LastIndexOf("_COIM"));
                                int startIndex = imageName.LastIndexOf("COIM_");
                                if (startIndex == -1)                               //// This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg 
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("COIM") + 5);
                                    var colorcodeStyleColorways = endFileName.Split('.');
                                    KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorcodeStyleColorways[0], imageName);
                                    var key = myItem.Key;
                                    if (key == "")                                        //// This validation id for if color code not present in image file name eg: stylecode_StyleColorways_.jpeg 
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        myduplicateDictionary.Add(myItem);
                                        styeCodeList.Add(stylecodeStylecolorways);
                                    }
                                }
                            }
                            else if (imageName.Contains("IGCO"))
                            {
                                #region Commented Code
                                //string stylecodeColorways = imageName.Substring(0, imageName.LastIndexOf("_Colorways"));
                                //int startIndex = imageName.LastIndexOf("Colorways");
                                //int endIndex = imageName.Length - startIndex;
                                //string title = imageName.Substring(startIndex, endIndex);
                                //string endFileName = title.Substring(title.IndexOf('_') + 1);
                                //var colorcodeColorways = endFileName.Split('.');
                                //KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorcodeColorways[0], imageName);
                                //myduplicateDictionary.Add(myItem);
                                //styeCodeList.Add(stylecodeColorways);
                                #endregion Commented Code
                                string stylecodeColorways = imageName.Substring(0, imageName.LastIndexOf("_IGCO"));
                                int startIndex = imageName.LastIndexOf("IGCO_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGCO") + 5);
                                    var colorcodeColorways = endFileName.Split('.');
                                    KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorcodeColorways[0], imageName);

                                    //int endIndex = imageName.Length - startIndex;
                                    //string title = imageName.Substring(startIndex, endIndex);
                                    //string endFileName = title.Substring(title.IndexOf("IG_CO") + 6);
                                    //int index = endFileName.LastIndexOf("_");
                                    //String colorCode = endFileName.Substring(0, index);
                                    //KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorCode, imageName);
                                    var key = myItem.Key;
                                    if (key == "")                                        /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways_.jpeg */
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        myduplicateDictionary.Add(myItem);
                                        styeCodeList.Add(stylecodeColorways);
                                    }
                                }
                            }
                            // else if (imageName.Contains("OV_IM") || imageName.Contains("StyleImages") || imageName.Contains("Sketches") || imageName.Contains("Construction") || imageName.Contains("TechnicalDrawing") || imageName.Contains("Artwork") || imageName.Contains("Pattern") || imageName.Contains("Others") || imageName.Contains("Care") || imageName.Contains("2DTurnTable"))
                            else if (imageName.Contains("OVIM"))
                            {
                                #region Commented Code
                                //string[] imageSplit1 = imageName.Split('_');
                                //int length2 = imageSplit1.Length;
                                //string endWith1 = imageSplit1[length2 - 1];
                                //var str = endWith1.Split('.');
                                //string endName = str[0];
                                //string extName = "*" + str[1];

                                //foreach (string end in typeList)
                                //{
                                //    //if (imageName.Contains(end))
                                //    if (endName.StartsWith(end))
                                //    {
                                //        string[] imageSplit = imageName.Split('_');
                                //        int length = imageSplit.Length;
                                //        string strSource = imageName;
                                //        string strStart = imageName.Substring(0, 1);
                                //        string endWith = imageSplit[length - 1];
                                //        string strEnd = "_" + endWith;
                                //        int Start, End;

                                //        #region Commented Code
                                //        //int colorStart, colorEnd;
                                //        //if (strEnd.StartsWith("_Colorways") || strEnd.StartsWith("_StyleColorways"))
                                //        //{
                                //        //    colorStart = strSource.IndexOf(strStart, 0) + strStart.Length - 1;
                                //        //    colorEnd = strSource.IndexOf(strEnd, colorStart);
                                //        //    string code = strSource.Substring(colorStart, colorEnd - colorStart);

                                //        //    string[] colorSplit = code.Split('_');
                                //        //    int length1 = colorSplit.Length;
                                //        //    string strSourceColor = code;
                                //        //    string strStartColor = code.Substring(0, 1);
                                //        //    string colorEndWuth = colorSplit[length1 - 1];
                                //        //    //colorCodeList.Add(colorEndWuth, imageName);
                                //        //    KeyValuePair<string, string> myItem = new KeyValuePair<string, string>(colorEndWuth, imageName);
                                //        //    myduplicateDictionary.Add(myItem);
                                //        //    string strEndColor = "_" + colorEndWuth;
                                //        //    int colorStart1, colorEnd1;
                                //        //    if (strSourceColor.Contains(strStartColor) && strSourceColor.Contains(strEndColor))
                                //        //    {
                                //        //        colorStart1 = strSourceColor.IndexOf(strStartColor, 0) + strStartColor.Length - 1;
                                //        //        colorEnd1 = strSourceColor.IndexOf(strEndColor, colorStart1);
                                //        //        string stylecode = strSourceColor.Substring(colorStart1, colorEnd1 - colorStart1);
                                //        //        styeCodeList.Add(stylecode);
                                //        //    }
                                //        //}
                                //        //else
                                //        //{
                                //        #endregion  Commented Code

                                //        if (strSource.Contains(strStart) && strSource.Contains(strEnd))
                                //        {
                                //            Start = strSource.IndexOf(strStart, 0) + strStart.Length - 1;
                                //            End = strSource.IndexOf(strEnd, Start);
                                //            string code = strSource.Substring(Start, End - Start);
                                //            styeCodeList.Add(code);
                                //        }
                                //        else
                                //        {
                                //            System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported (Incorrect File nomenclature). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //            if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                //            {
                                //                System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                //                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                //                sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                //                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                //                File.Delete(sourceFile);
                                //                goto exit;

                                //            }
                                //            else
                                //            {
                                //                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                                //                sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                                //                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                //                File.Delete(sourceFile);
                                //                goto exit;
                                //            }
                                //        }
                                //        //}
                                //    }
                                //    exit:;
                                //}
                                #endregion Commented Code
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_OVIM"));
                                int startIndex = imageName.LastIndexOf("OVIM_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("IGSK"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGSK"));
                                int startIndex = imageName.LastIndexOf("IGSK_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGSK") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("IGCN"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGCN"));
                                int startIndex = imageName.LastIndexOf("IGCN_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGCN") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("IGTD"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGTD"));
                                int startIndex = imageName.LastIndexOf("IGTD_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGTD") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            #region commented code
                            ////else if (imageName.Contains("IGCO"))
                            ////{
                            ////    string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGCO"));
                            ////    int startIndex = imageName.LastIndexOf("IGCO_");
                            ////    if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                            ////    {
                            ////        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported (Incorrect File nomenclature). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            ////        if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                            ////        {
                            ////            System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                            ////            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                            ////            sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                            ////            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                            ////            File.Delete(sourceFile);
                            ////        }
                            ////        else
                            ////        {
                            ////            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                            ////            sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                            ////            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                            ////            File.Delete(sourceFile);
                            ////        }
                            ////    }
                            ////    else
                            ////    {
                            ////        int endIndex = imageName.Length - startIndex;
                            ////        string title = imageName.Substring(startIndex, endIndex);
                            ////        string endFileName = title.Substring(title.IndexOf("IGCO") + 5);
                            ////        var seqNumber = endFileName.Split('.');
                            ////        var regx = new Regex("[^a-zA-Z0-9_.]");
                            ////        if (regx.IsMatch(seqNumber[0]))
                            ////        {
                            ////            System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image can not be imported because file contain unsupported special characters in its name. " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            ////            if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                            ////            {
                            ////                System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                            ////                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                            ////                sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                            ////                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                            ////                File.Delete(sourceFile);
                            ////            }
                            ////            else
                            ////            {
                            ////                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                            ////                sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                            ////                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                            ////                File.Delete(sourceFile);
                            ////            }
                            ////        }
                            ////        else if (seqNumber[0].All(char.IsDigit) && seqNumber[0].Length == 3)
                            ////        {
                            ////            foreach (string end in typeList)
                            ////            {
                            ////                if (title.StartsWith(end))
                            ////                {
                            ////                    styeCodeList.Add(stylecode);
                            ////                }
                            ////            }
                            ////        }
                            ////        else
                            ////        {
                            ////            System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported (Incorrect File nomenclature). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            ////            if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                            ////            {
                            ////                System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                            ////                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                            ////                sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                            ////                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                            ////                File.Delete(sourceFile);
                            ////            }
                            ////            else
                            ////            {
                            ////                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, imageName);
                            ////                sourceFile = System.IO.Path.Combine(imageFolderpath, imageName);
                            ////                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                            ////                File.Delete(sourceFile);
                            ////            }
                            ////        }
                            ////    }
                            ////}
                            #endregion commented code
                            else if (imageName.Contains("IGAW"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGAW"));
                                int startIndex = imageName.LastIndexOf("IGAW_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGAW") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("IGPT"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGPT"));
                                int startIndex = imageName.LastIndexOf("IGPT_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGPT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("IGOT"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IGOT"));
                                int startIndex = imageName.LastIndexOf("IGOT_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IGOT") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("CAIM"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_CAIM"));
                                int startIndex = imageName.LastIndexOf("CAIM_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("CAIM") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else if (imageName.Contains("IG2D"))
                            {
                                string stylecode = imageName.Substring(0, imageName.LastIndexOf("_IG2D"));
                                int startIndex = imageName.LastIndexOf("IG2D_");
                                if (startIndex == -1)                               /* This validation id for if color code not present in image file name eg: stylecode_StyleColorways.jpeg */
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                    string endFileName = title.Substring(title.IndexOf("IG2D") + 5);
                                    var seqNumber = endFileName.Split('.');
                                    var regx = new Regex("[^a-zA-Z0-9_.]");
                                    if (regx.IsMatch(seqNumber[0]))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (File name contains unsupported special characters) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                styeCodeList.Add(stylecode);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                            else
                            {
                                ////var imageextension = imageName.Split('.');
                                ////string extName = "*." + imageextension[1];
                                //if (imageExtension.Contains(extName))
                                //{
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                //}
                            }

                        }
                        catch (Exception e)
                        {
                            if (e.Message.StartsWith("Length cannot be less than zero"))
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + imageName + " Error : Image cannot be imported. (Incorrect file nomenclature) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                    List<string> styeCodeListDistinct = styeCodeList.Distinct().ToList();

                   
                    List<ValueItem> allPresentStyles = null;
                    var odataStyleInfo = styleOverviewInfo.ODATAGetAllStyleInfo();
                    if (odataStyleInfo != null)
                    {
                        if (odataStyleInfo.value != null)
                        {
                            allPresentStyles = odataStyleInfo.value.Where(x=>x.IsDeleted==0).ToList();
                        }
                    }

                    foreach (string styleCode in styeCodeListDistinct)
                    {
                        ////int? styleId = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                        if (allPresentStyles != null)
                        {
                            /* Start here :- Standrad development Change done by Roshan Base on style number n season name  date :-08/08/2022*/
                            var styleIdData = (dynamic)null;

                            if (Code.ToUpper() == "CODE")
                            {
                                var stylecode = styleCode.Split('_').First();
                                var seasoncode = styleCode.Split('_').Last();
                                if (seasoncode !=null)
                                {
                                    var seasonid = glmapper.GetByCode(seasoncode, 58).ID;
                                    if (seasonid != -99999999)
                                    {
                                        styleIdData = allPresentStyles.Find(i => i.IsDeleted == 0 && i.StyleCode.ToUpper().Trim() == stylecode.ToUpper().Trim() && i.SeasonId !=null && i.SeasonId == seasonid);
                                    }
                                }
                            }
                            else if (Code.ToUpper() == "NAME")
                            {
                                var stylename = styleCode.Split('_').First();
                                var seasonname = styleCode.Split('_').Last();
                                if (seasonname != null)
                                {
                                    var seasonid = glmapper.GetByName(seasonname, 58).ID;
                                    if (seasonid != -99999999)
                                    {
                                        styleIdData = allPresentStyles.Find(i => i.IsDeleted == 0 && i.Name!=null && i.Name.ToUpper().Trim() == stylename.ToUpper().Trim() && i.SeasonId != null && i.SeasonId == seasonid);
                                    }
                                }
                                //styleIdData = allPresentStyles.Find(i => i.IsDeleted == 0 && i.StyleCode.ToUpper().Trim() == styleCode.ToUpper().Trim());
                            }
                            /* End here :- Standrad development Change done by Roshan Base on style number n season name  date :-08/08/2022*/

                            if (styleIdData != null)
                            {
                                int? styleId = styleIdData.StyleId;
                                var imageData = styleimageMapper.GetStyleImageInfo(styleId);
                                var styleImageObject = imageData.entities.Where(p => p.name == "Style").FirstOrDefault();
                                if (styleImageObject.column.StyleColorways != null)
                                {
                                    List<string> stylecolorwaysCode = styleImageObject.column.StyleColorways.Select(s => s.Code.Trim()).ToList();
                                    var styleStartWith = myduplicateDictionary.FindAll(i => i.Value.StartsWith(styleCode)).ToList();
                                    foreach (var stylecode in styleStartWith)
                                    {
                                        if (stylecolorwaysCode.Contains(stylecode.Key))
                                        {
                                            //string ss = "asd";
                                        }
                                        else
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + stylecode.Value + " Error : Image cannot be imported. (Color code " + stylecode.Key + " does not exist in stylecode " + styleCode + ") " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                            {
                                                System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, stylecode.Value);
                                                sourceFile = System.IO.Path.Combine(imageFolderpath, stylecode.Value);
                                                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                                File.Delete(sourceFile);

                                            }
                                            else
                                            {
                                                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, stylecode.Value);
                                                sourceFile = System.IO.Path.Combine(imageFolderpath, stylecode.Value);
                                                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                                File.Delete(sourceFile);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var styleStartWith = myduplicateDictionary.FindAll(i => i.Value.StartsWith(styleCode)).ToList();
                                    foreach (var stylecode in styleStartWith)
                                    {
                                        var imageextension = stylecode.Value.Split('.');
                                        string extName = "*." + imageextension[1];
                                        if (imageExtension.Contains(extName))
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + stylecode.Value + " Error : Image cannot be imported. (Color code " + stylecode.Key + " does not exist in stylecode " + styleCode + ") " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                            {
                                                System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, stylecode.Value);
                                                sourceFile = System.IO.Path.Combine(imageFolderpath, stylecode.Value);
                                                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                                File.Delete(sourceFile);

                                            }
                                            else
                                            {
                                                destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, stylecode.Value);
                                                sourceFile = System.IO.Path.Combine(imageFolderpath, stylecode.Value);
                                                System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                                File.Delete(sourceFile);
                                            }
                                        }
                                    }
                                }

                                string[] imgList = Directory.GetFiles(imageFolderpath);
                                if (imgList.Length != 0)
                                {
                                    ImageImport import = new ImageImport();
                                    import.importImageFromFolder(styleId, styleCode);
                                }
                            }
                            else
                            {
                                //var styleDictionary = myduplicateDictionary.FindAll(i => i.Value.StartsWith(styleCode)).ToList();
                                List<string> imgFileNameList = new List<string>();
                                string[] imgListFolder = Directory.GetFiles(imageFolderpath);
                                foreach (string imgFilter in imgListFolder) //// get all images file name
                                {
                                    string filename = Path.GetFileName(imgFilter);
                                    imgFileNameList.Add(filename);
                                }

                                foreach (var style in imgFileNameList)
                                {
                                    if (style.StartsWith(styleCode))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + style + " Error : Image cannot be imported. (Style code " + styleCode + " does not exist in PLM)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                        {
                                            System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, style);
                                            sourceFile = System.IO.Path.Combine(imageFolderpath, style);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);

                                        }
                                        else
                                        {
                                            destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, style);
                                            sourceFile = System.IO.Path.Combine(imageFolderpath, style);
                                            System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                            File.Delete(sourceFile);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            List<string> imgFileNameList = new List<string>();
                            string[] imgListFolder = Directory.GetFiles(imageFolderpath);
                            foreach (string imgFilter in imgListFolder) //// get all images file name
                            {
                                string filename = Path.GetFileName(imgFilter);
                                imgFileNameList.Add(filename);
                            }

                            foreach (var style in imgFileNameList)
                            {
                                if (style.StartsWith(styleCode))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name :" + style + " Error : Image cannot be imported. (Style code " + styleCode + " does not exist in PLM)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                    if (!System.IO.Directory.Exists(ImageUnsuccessfulFileath))
                                    {
                                        System.IO.Directory.CreateDirectory(ImageUnsuccessfulFileath);
                                        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, style);
                                        sourceFile = System.IO.Path.Combine(imageFolderpath, style);
                                        System.IO.File.Copy(sourceFile, destUnsuccessfulFile, true);
                                        File.Delete(sourceFile);

                                    }
                                    else
                                    {
                                        destUnsuccessfulFile = System.IO.Path.Combine(ImageUnsuccessfulFileath, style);
                                        sourceFile = System.IO.Path.Combine(imageFolderpath, style);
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
                    System.IO.File.AppendAllText(LogFile, "\n" + "Error : Image can not be imported because no image file is present in folder." + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + ex.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
            }
            return "";
        }
    }
}
