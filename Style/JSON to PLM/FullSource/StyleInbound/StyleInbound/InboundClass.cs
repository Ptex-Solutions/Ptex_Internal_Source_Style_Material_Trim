using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleOverview.Delete.Request;
using ProductDevelopmentCL.StyleOverview.Delete.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ViewCL.OData.FetchReportData.StyleData;
using ViewCL.OData.Response;
using ViewCL.OData.Style;

namespace StyleInbound
{
    internal class InboundClass
    {
        public void StyleInboundClass()
        {
            string LocalSuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalSuccessfulFolder"].ToString();
            string LocalUnsuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnsuccessfulFolder"].ToString();
            string LocalSrcFolder = System.Configuration.ConfigurationManager.AppSettings["jsonContentFolder"].ToString();
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string fileName = string.Empty;
            string successfileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
            string destUnprocessedFolder = string.Empty;
            int StyId = 0;
            List<int> StyleIds = new List<int>();
            string filecheck = string.Empty;
            try
            {
                foreach (string file in Directory.EnumerateFiles(LocalSrcFolder, "*.json"))
                {
                    int overviewunsuccess = 0;
                    int msgcheck = 0;
                    int msgchecksize = 0;
                    List<string> lstStatus = new List<string>();
                    string contents = File.ReadAllText(file);
                    string fileNameCheck = System.IO.Path.GetFileName(file);
                    filecheck = fileNameCheck;
                    StyleInfo styleOverviewInfo = new StyleInfo();
                    StyleInboundClasses.StyleInboundRoot InboundData = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(contents);
                    //string stylenumber = Convert.ToString(InboundData.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                    var catchid = 0;
                    try
                    {
                        if (fileNameCheck.StartsWith("StyleImport"))
                        {
                            var c = "";
                            int styleid = 0;
                            string stylenumber = Convert.ToString(InboundData.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                            StyleInfoRequestPayload styleInfo = new StyleInfoRequestPayload();
                            OdataStyleResponseRoot CheckStyleResponseData;
                            ExecuteODataAPI checkapiCallerInsert = new ExecuteODataAPI(
                                            APIList.ODATA2_STYLE,
                                            AppConfigValues.headers,
                                            "?$filter=StyleCode eq '" + stylenumber + "' and IsDeleted eq 0"
                                        );
                            CheckStyleResponseData = checkapiCallerInsert.GetResponse<OdataStyleResponseRoot>();
                            if (CheckStyleResponseData != null && CheckStyleResponseData.value != null && CheckStyleResponseData.value.Count > 0)
                            {
                                c = CheckStyleResponseData.value.Select(x => x.StyleCode).FirstOrDefault();
                                styleid=CheckStyleResponseData.value.Select(x=>x.StyleId).FirstOrDefault();    
                            }
                            if (!string.IsNullOrEmpty(c))
                            {
                                
                                UpdateStyleInfoRequestPayload upstyleinfo = new UpdateStyleInfoRequestPayload();
                                string styleInformation = (upstyleinfo.StyleInfo(fileNameCheck, contents, styleid));
                                if (styleInformation == "success")
                                {
                                    UpdateStyleSupplierRequestPayload stylesup = new UpdateStyleSupplierRequestPayload();

                                    string StyleSupplier = (stylesup.StyleSupplier(fileNameCheck, contents, msgcheck));
                                    if (StyleSupplier == "overviewunsuccess")
                                    {
                                        overviewunsuccess = 1;
                                    }
                                    else if (StyleSupplier == "nosupplier")
                                    {
                                        
                                    }
                                    else if (StyleSupplier == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessSupplier");
                                    }
                                    else if (StyleSupplier == "success")
                                    {
                                        string styleInformation1 = (upstyleinfo.UpdateStyleInfo(fileNameCheck, contents, msgcheck, styleid));

                                        if (styleInformation1 == "unsuccess")
                                        {
                                            msgcheck = 1;
                                            lstStatus.Add("unsuccessstyleInformation1");
                                        }
                                        else if (styleInformation1 == "unprocess")
                                        {
                                            lstStatus.Add("unprocess_UpdateStyleInfo");
                                        }
                                    }
                                    else if (StyleSupplier == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_UpdateStyleInfo");
                                    }
                                    if (overviewunsuccess == 1)
                                    {
                                        fileName = System.IO.Path.GetFileName(file);
                                        destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                        System.IO.File.Copy(file, destUnprocessedFolder, true);
                                        File.Delete(file);
                                        goto error_handler;
                                    }

                                    UpdateStyleColorwaysRequestPayload styleColorIb = new UpdateStyleColorwaysRequestPayload();
                                    string styleColor = (styleColorIb.StyleColorways(fileNameCheck, contents, msgcheck, styleid));
                                    if (styleColor == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleColor");
                                    }
                                    else if (styleColor == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleColor");
                                    }
                                    UpdateStyleCareRequestPayload styleCareIb = new UpdateStyleCareRequestPayload();
                                    string styleCare = styleCareIb.StylecareAndContent(fileNameCheck, contents, msgcheck, styleid);
                                    if (styleCare == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleCare");
                                    }
                                    else if (styleCare == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleCare");
                                    }

                                    UpdateStyleOverview2RequestPayload StyleOverview2Inbound = new UpdateStyleOverview2RequestPayload();
                                    string StyleOverview2 = StyleOverview2Inbound.updatestyleOverview2Info(fileNameCheck, contents, msgcheck, styleid);
                                    if (StyleOverview2 == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleOverview2");
                                    }
                                    else if (StyleOverview2 == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleOverview2");
                                    }

                                    UpdateStyleCharacteristicsRequestPayload matCharacterstics = new UpdateStyleCharacteristicsRequestPayload();
                                    string styleCharacteristics = matCharacterstics.updateStyleCharacteristics(fileNameCheck, contents, msgcheck, styleid);
                                    if (styleCharacteristics == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleCharacteristics");
                                    }
                                    else if (styleCharacteristics == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleCharacteristics");
                                    }

                                    UpdateStyleSizeRangeRequestPayload stylesizes = new UpdateStyleSizeRangeRequestPayload();
                                    string StyleSizes = (stylesizes.UpdateStyleSizesRangeInfo(fileNameCheck, contents, msgcheck));
                                    if (StyleSizes == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleSizes");
                                    }
                                    else if (StyleSizes == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleSizes");
                                    }
                                    else if (StyleSizes == "no sizerange")
                                    {
                                    }

                                    UpdateStyleMeasurementRequestPayload styleMeasurementIb = new UpdateStyleMeasurementRequestPayload();
                                    string styleMeasuremen = styleMeasurementIb.styleMeasurement(fileNameCheck, contents, msgcheck, styleid);
                                    if (styleMeasuremen == "success")
                                    {
                                    }
                                    else if (styleMeasuremen == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleMeasurement");
                                    }
                                    else if (styleMeasuremen == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleMeasurement");
                                    }
                                    else if (styleMeasuremen == "Invalid_GradeRule-Data")
                                    {
                                        lstStatus.Add("unprocess_StyleMeasurement");
                                    }

                                    UpdateStyleBOORequestPayload styleBOO = new UpdateStyleBOORequestPayload();
                                    string styleBOOs = (styleBOO.StyleBOO(fileNameCheck, contents, msgcheck, styleid));
                                    if (styleBOOs == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleBOOs");
                                    }
                                    else if (styleBOOs == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleBOOs");
                                    }
                                    UpdateStyleBOMsRequestPayload styleBOMs = new UpdateStyleBOMsRequestPayload();
                                    string StyleBOMs = (styleBOMs.StyleBOMs(fileNameCheck, contents, msgcheck,styleid));
                                    if (StyleBOMs == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleBOMs");
                                    }
                                    else if (StyleBOMs == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleBOMs");
                                    }

                                    UpdateStyleCostingRequestPayload styleCost = new UpdateStyleCostingRequestPayload();
                                    string styleCostInformation = (styleCost.styleCosting(fileNameCheck, contents, msgcheck, styleid));
                                    if (styleCostInformation == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleCostInformation");
                                    }
                                    else if (styleCostInformation == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleCostInformation");
                                    }

                                    if (lstStatus.Count > 0)
                                    {
                                        try
                                        {
                                            if (lstStatus.Any(i => i.StartsWith("unsuccess")))
                                            {
                                                fileName = System.IO.Path.GetFileName(file);
                                                destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                                                System.IO.File.Copy(file, destUnsuccessfulFile, true);
                                                File.Delete(file);
                                                goto error_handler;
                                            }
                                            else if (lstStatus.Any(i => i.StartsWith("unprocess")))
                                            {
                                                fileName = System.IO.Path.GetFileName(file);
                                                destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                                System.IO.File.Copy(file, destUnprocessedFolder, true);
                                                File.Delete(file);
                                                goto error_handler;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + fileNameCheck + " " + " Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);

                                            fileName = System.IO.Path.GetFileName(file);
                                            destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                            System.IO.File.Copy(file, destUnprocessedFolder, true);
                                            File.Delete(file);

                                            goto error_handler;
                                        }
                                    }
                                }
                                else
                                {
                                    fileName = System.IO.Path.GetFileName(file);
                                    destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                    System.IO.File.Copy(file, destUnprocessedFolder, true);
                                    File.Delete(file);
                                    goto error_handler;
                                }
                            }
                            else
                            {
                                StyleInfoRequestPayload styleInfod = new StyleInfoRequestPayload();
                                string styleInformation = (styleInfod.StyleInfo(fileNameCheck, contents));
                                if (styleInformation.StartsWith("success"))
                                {
                                    StyleSupplierRequestPayload stylesup = new StyleSupplierRequestPayload();
                                    var ids = styleInformation.Split('-');
                                    var id = Convert.ToInt32(ids[1].ToString().Trim());
                                    string StyleSupplier = (stylesup.StyleSupplier(fileNameCheck, contents, msgcheck, id));
                                    if (StyleSupplier == "overviewunsuccess")
                                    {
                                        overviewunsuccess = 1;
                                    }
                                    else if (StyleSupplier == "nosupplier")
                                    {

                                    }
                                    else if (StyleSupplier == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessSupplier");

                                    }
                                    else if (StyleSupplier == "success")
                                    {

                                        string styleInformation1 = (styleInfod.UpdateStyleInfo(fileNameCheck, contents, msgcheck, id));
                                        if (styleInformation1 == "unsuccess")
                                        {
                                            msgcheck = 1;
                                            lstStatus.Add("unsuccessstyleInformation1");
                                        }
                                        else if (styleInformation1 == "unprocess")
                                        {
                                            lstStatus.Add("unprocess_UpdateStyleInfo");
                                        }
                                    }
                                    else if (StyleSupplier == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_UpdateStyleInfo");
                                    }

                                    if (overviewunsuccess == 1)
                                    {
                                        fileName = System.IO.Path.GetFileName(file);
                                        destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                        System.IO.File.Copy(file, destUnprocessedFolder, true);
                                        File.Delete(file);
                                        goto error_handler;
                                    }

                                    StyleColorwaysRequestPayload styleColorIb = new StyleColorwaysRequestPayload();
                                    string styleColor = (styleColorIb.StyleColorways(fileNameCheck, contents, msgcheck, id));
                                    if (styleColor == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleColor");
                                    }
                                    else if (styleColor == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleColor");
                                    }



                                    StyleOverview2RequestPayload StyleOverview2Inbound = new StyleOverview2RequestPayload();
                                    string StyleOverview2 = StyleOverview2Inbound.StyleOverview2(fileNameCheck, contents, msgcheck, id);
                                    if (StyleOverview2 == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleOverview2");
                                    }
                                    else if (StyleOverview2 == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleOverview2");
                                    }

                                    StyleCharacteristicsRequestPayload matCharacterstics = new StyleCharacteristicsRequestPayload();
                                    string styleCharacteristics = matCharacterstics.StyleCharacteristics(fileNameCheck, contents, msgcheck, id);
                                    if (styleCharacteristics == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleCharacteristics");
                                    }
                                    else if (styleCharacteristics == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleCharacteristics");
                                    }


                                    StyleSizeRangeRequestPayload stylesizes = new StyleSizeRangeRequestPayload();
                                    string StyleSizes = (stylesizes.StyleSizesRange(fileNameCheck, contents, msgcheck, id));
                                    if (StyleSizes == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleSizes");
                                    }
                                    else if (StyleSizes == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleSizes");
                                    }
                                    else if (StyleSizes == "no sizerange")
                                    {
                                    }


                                    StyleMeasurementRequestPayload styleMeasurementIb = new StyleMeasurementRequestPayload();
                                    string styleMeasuremen = styleMeasurementIb.styleMeasurement(fileNameCheck, contents, msgcheck, id);
                                    if (styleMeasuremen == "success")
                                    {
                                        //string measurementUpdate = styleMeasurementIb.updateStyleMeasurement(fileNameCheck, contents, msgcheck);
                                        //if (measurementUpdate == "unsuccess")
                                        //{
                                        //    lstStatus.Add("unsuccessStyleMeasurement");
                                        //}
                                        //else if (measurementUpdate == "unprocess")
                                        //{
                                        //    lstStatus.Add("unprocess");
                                        //}
                                    }
                                    else if (styleMeasuremen == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleMeasurement");
                                    }
                                    else if (styleMeasuremen == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleMeasurement");
                                    }
                                    else if (styleMeasuremen == "Invalid_GradeRule-Data")
                                    {
                                        lstStatus.Add("unprocess_StyleMeasurement");
                                    }

                                    StyleSampleMeasurementRequestPayload stylesampmeasIb = new StyleSampleMeasurementRequestPayload();
                                    string stylesamplemeas = stylesampmeasIb.stylesampleMeasurement(fileNameCheck, contents, msgcheck, id);
                                    if (stylesamplemeas == "success")
                                    {

                                    }
                                    else if (stylesamplemeas == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleSampleMeasurement");
                                    }
                                    else if (stylesamplemeas == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StylesampleMeasurement");
                                    }

                                    StyleBOORequestPayload styleBOO = new StyleBOORequestPayload();
                                    string styleBOOs = (styleBOO.StyleBOO(fileNameCheck, contents, msgcheck, id));
                                    if (styleBOOs == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleBOMs");
                                    }
                                    else if (styleBOOs == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleBOMs");
                                    }


                                    StyleBOMsRequestPayload styleBOMs = new StyleBOMsRequestPayload();
                                    string StyleBOMs = (styleBOMs.StyleBOMs(fileNameCheck, contents, msgcheck, id));
                                    if (StyleBOMs == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessStyleBOMs");
                                    }
                                    else if (StyleBOMs == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_StyleBOMs");
                                    }

                                    StyleCareRequestPayload styleCareIb = new StyleCareRequestPayload();
                                    string styleCare = styleCareIb.StylecareAndContent(fileNameCheck, contents, msgcheck, id);
                                    if (styleCare == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleCare");
                                    }
                                    else if (styleCare == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleCare");
                                    }

                                    StyleCostingRequestPayload styleCost = new StyleCostingRequestPayload();
                                    string styleCostInformation = (styleCost.styleCosting(fileNameCheck, contents, msgcheck, id));
                                    if (styleCostInformation == "unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleCostInformation");
                                    }
                                    else if (styleCostInformation == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleCostInformation");
                                    }
                                    StyleRequestPayload styleRequest = new StyleRequestPayload();
                                    string styleReq = styleRequest.styleRequest(fileNameCheck, contents, msgcheck, id);
                                    if(styleReq =="unsuccess")
                                    {
                                        msgcheck = 1;
                                        lstStatus.Add("unsuccessstyleRequest");
                                    }
                                    else if (styleReq == "unprocess")
                                    {
                                        lstStatus.Add("unprocess_styleRequest");
                                    }


                                    //ODataStyleGetResponseRoot ODataStyleGetResponseRoot;
                                    //ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                                    //           APIList.ODATA_STYLE_GET,
                                    //           null,
                                    //           AppConfigValues.headers,
                                    //           "?$filter= IsDeleted eq 0 and Stylecode eq '" + stylenumber + "'"
                                    //       );
                                    //ODataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();
                                    //StyId = ODataStyleGetResponseRoot.value.Select(x => Convert.ToInt32(x.StyleId)).FirstOrDefault();

                                    StyId = id;
                                    catchid = id;
                                    if (lstStatus.Count > 0)
                                    {
                                        StyleIds.Add(StyId);
                                        try
                                        {
                                            if (lstStatus.Any(i => i.StartsWith("unsuccess")))
                                            {
                                                fileName = System.IO.Path.GetFileName(file);
                                                destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                                                System.IO.File.Copy(file, destUnsuccessfulFile, true);
                                                File.Delete(file);
                                                goto error_handler;
                                            }
                                            else if (lstStatus.Any(i => i.StartsWith("unprocess")))
                                            {
                                                fileName = System.IO.Path.GetFileName(file);
                                                destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                                System.IO.File.Copy(file, destUnprocessedFolder, true);
                                                File.Delete(file);
                                                goto error_handler;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + fileNameCheck + " " + " Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);

                                            fileName = System.IO.Path.GetFileName(file);
                                            destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                            System.IO.File.Copy(file, destUnprocessedFolder, true);
                                            File.Delete(file);

                                            goto error_handler;
                                        }
                                    }
                                }
                                else
                                {
                                    fileName = System.IO.Path.GetFileName(file);
                                    destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                    System.IO.File.Copy(file, destUnprocessedFolder, true);
                                    File.Delete(file);
                                    goto error_handler;
                                }

                            }
                            ///
                            //string styleInformation = (styleInfo.StyleInfo(fileNameCheck, contents));
                            //if (styleInformation.StartsWith("success"))
                            //{
                            //    StyleSupplierRequestPayload stylesup = new StyleSupplierRequestPayload();
                            //    var ids = styleInformation.Split('-');
                            //    var id = Convert.ToInt32(ids[1].ToString().Trim());
                            //    string StyleSupplier = (stylesup.StyleSupplier(fileNameCheck, contents, msgcheck,id));
                            //    if (StyleSupplier == "overviewunsuccess")
                            //    {
                            //        overviewunsuccess = 1;
                            //    }
                            //    else if (StyleSupplier == "nosupplier")
                            //    {

                            //    }
                            //    else if (StyleSupplier == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessSupplier");

                            //    }
                            //    else if (StyleSupplier == "success")
                            //    {

                            //        string styleInformation1 = (styleInfo.UpdateStyleInfo(fileNameCheck, contents, msgcheck,id));
                            //        if (styleInformation1 == "unsuccess")
                            //        {
                            //            msgcheck = 1;
                            //            lstStatus.Add("unsuccessstyleInformation1");
                            //        }
                            //        else if (styleInformation1 == "unprocess")
                            //        {
                            //            lstStatus.Add("unprocess_UpdateStyleInfo");
                            //        }
                            //    }
                            //    else if (StyleSupplier == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_UpdateStyleInfo");
                            //    }

                            //    if (overviewunsuccess == 1)
                            //    {
                            //        fileName = System.IO.Path.GetFileName(file);
                            //        destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                            //        System.IO.File.Copy(file, destUnprocessedFolder, true);
                            //        File.Delete(file);
                            //        goto error_handler;
                            //    }

                            //    StyleColorwaysRequestPayload styleColorIb = new StyleColorwaysRequestPayload();
                            //    string styleColor = (styleColorIb.StyleColorways(fileNameCheck, contents, msgcheck,id));
                            //    if (styleColor == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessstyleColor");
                            //    }
                            //    else if (styleColor == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_styleColor");
                            //    }

                                

                            //    StyleOverview2RequestPayload StyleOverview2Inbound = new StyleOverview2RequestPayload();
                            //    string StyleOverview2 = StyleOverview2Inbound.StyleOverview2(fileNameCheck, contents, msgcheck,id);
                            //    if (StyleOverview2 == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessStyleOverview2");
                            //    }
                            //    else if (StyleOverview2 == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_StyleOverview2");
                            //    }

                            //    StyleCharacteristicsRequestPayload matCharacterstics = new StyleCharacteristicsRequestPayload();
                            //    string styleCharacteristics = matCharacterstics.StyleCharacteristics(fileNameCheck, contents, msgcheck,id);
                            //    if (styleCharacteristics == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessstyleCharacteristics");
                            //    }
                            //    else if (styleCharacteristics == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_styleCharacteristics");
                            //    }


                            //    StyleSizeRangeRequestPayload stylesizes = new StyleSizeRangeRequestPayload();
                            //    string StyleSizes = (stylesizes.StyleSizesRange(fileNameCheck, contents, msgcheck,id));
                            //    if (StyleSizes == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessStyleSizes");
                            //    }
                            //    else if (StyleSizes == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_StyleSizes");
                            //    }
                            //    else if (StyleSizes == "no sizerange")
                            //    {
                            //    }


                            //    StyleMeasurementRequestPayload styleMeasurementIb = new StyleMeasurementRequestPayload();
                            //    string styleMeasuremen = styleMeasurementIb.styleMeasurement(fileNameCheck, contents, msgcheck,id);
                            //    if (styleMeasuremen == "success")
                            //    {
                            //        //string measurementUpdate = styleMeasurementIb.updateStyleMeasurement(fileNameCheck, contents, msgcheck);
                            //        //if (measurementUpdate == "unsuccess")
                            //        //{
                            //        //    lstStatus.Add("unsuccessStyleMeasurement");
                            //        //}
                            //        //else if (measurementUpdate == "unprocess")
                            //        //{
                            //        //    lstStatus.Add("unprocess");
                            //        //}
                            //    }
                            //    else if (styleMeasuremen == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessStyleMeasurement");
                            //    }
                            //    else if (styleMeasuremen == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_StyleMeasurement");
                            //    }
                            //    else if (styleMeasuremen == "Invalid_GradeRule-Data")
                            //    {
                            //        lstStatus.Add("unprocess_StyleMeasurement");
                            //    }

                            //    StyleSampleMeasurementRequestPayload stylesampmeasIb = new StyleSampleMeasurementRequestPayload();
                            //    string stylesamplemeas = stylesampmeasIb.stylesampleMeasurement(fileNameCheck, contents, msgcheck, id);
                            //    if (stylesamplemeas == "success")
                            //    {

                            //    }
                            //    else if (stylesamplemeas == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessStyleSampleMeasurement");
                            //    }
                            //    else if (stylesamplemeas == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_StylesampleMeasurement");
                            //    }

                            //    StyleBOORequestPayload styleBOO = new StyleBOORequestPayload();
                            //    string styleBOOs = (styleBOO.StyleBOO(fileNameCheck, contents, msgcheck, id));
                            //    if (styleBOOs == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessStyleBOMs");
                            //    }
                            //    else if (styleBOOs == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_StyleBOMs");
                            //    }


                            //    StyleBOMsRequestPayload styleBOMs = new StyleBOMsRequestPayload();
                            //    string StyleBOMs = (styleBOMs.StyleBOMs(fileNameCheck, contents, msgcheck, id));
                            //    if (StyleBOMs == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessStyleBOMs");
                            //    }
                            //    else if (StyleBOMs == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_StyleBOMs");
                            //    }

                            //    StyleCareRequestPayload styleCareIb = new StyleCareRequestPayload();
                            //    string styleCare = styleCareIb.StylecareAndContent(fileNameCheck, contents, msgcheck, id);
                            //    if (styleCare == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessstyleCare");
                            //    }
                            //    else if (styleCare == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_styleCare");
                            //    }

                            //    StyleCostingRequestPayload styleCost = new StyleCostingRequestPayload();
                            //    string styleCostInformation = (styleCost.styleCosting(fileNameCheck, contents, msgcheck, id));
                            //    if (styleCostInformation == "unsuccess")
                            //    {
                            //        msgcheck = 1;
                            //        lstStatus.Add("unsuccessstyleCostInformation");
                            //    }
                            //    else if (styleCostInformation == "unprocess")
                            //    {
                            //        lstStatus.Add("unprocess_styleCostInformation");
                            //    }


                            //    //ODataStyleGetResponseRoot ODataStyleGetResponseRoot;
                            //    //ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                            //    //           APIList.ODATA_STYLE_GET,
                            //    //           null,
                            //    //           AppConfigValues.headers,
                            //    //           "?$filter= IsDeleted eq 0 and Stylecode eq '" + stylenumber + "'"
                            //    //       );
                            //    //ODataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();
                            //    //StyId = ODataStyleGetResponseRoot.value.Select(x => Convert.ToInt32(x.StyleId)).FirstOrDefault();
                                
                            //    StyId = id;
                            //    catchid = id;
                            //    if (lstStatus.Count > 0)
                            //    {
                            //        StyleIds.Add(StyId);
                            //        try
                            //        {
                            //            if (lstStatus.Any(i => i.StartsWith("unsuccess")))
                            //            {
                            //                fileName = System.IO.Path.GetFileName(file);
                            //                destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                            //                System.IO.File.Copy(file, destUnsuccessfulFile, true);
                            //                File.Delete(file);
                            //                goto error_handler;
                            //            }
                            //            else if (lstStatus.Any(i => i.StartsWith("unprocess")))
                            //            {
                            //                fileName = System.IO.Path.GetFileName(file);
                            //                destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                            //                System.IO.File.Copy(file, destUnprocessedFolder, true);
                            //                File.Delete(file);
                            //                goto error_handler;
                            //            }
                            //        }
                            //        catch (Exception ex)
                            //        {
                            //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + fileNameCheck + " " + " Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);

                            //            fileName = System.IO.Path.GetFileName(file);
                            //            destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                            //            System.IO.File.Copy(file, destUnprocessedFolder, true);
                            //            File.Delete(file);
                                       
                            //            goto error_handler;
                            //        }
                            //    }
                            //}
                            //else
                            //{
                            //    fileName = System.IO.Path.GetFileName(file);
                            //    destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                            //    System.IO.File.Copy(file, destUnprocessedFolder, true);
                            //    File.Delete(file);
                            //    goto error_handler;
                            //}
                            ///
                        }
                        else
                        {
                            goto error_handler;
                        }
                        successfileName = System.IO.Path.GetFileName(file);
                        destSuccessfulFile = System.IO.Path.Combine(LocalSuccessfulFolder, successfileName);
                        System.IO.File.Copy(file, destSuccessfulFile, true);
                        File.Delete(file);

                        error_handler:;
                    }
                    catch (Exception ex)
                    {
                        StyId = catchid;
                        if (lstStatus.Count > 0)
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + fileNameCheck + " " + " Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                            StyleIds.Add(StyId);
                            try
                            {
                                if (lstStatus.Any(i => i.StartsWith("unsuccess")))
                                {
                                    fileName = System.IO.Path.GetFileName(file);
                                    destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                                    System.IO.File.Copy(file, destUnsuccessfulFile, true);
                                    File.Delete(file);
                                }
                                else if (lstStatus.Any(i => i.StartsWith("unprocess")))
                                {
                                    fileName = System.IO.Path.GetFileName(file);
                                    destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                    System.IO.File.Copy(file, destUnprocessedFolder, true);
                                    File.Delete(file);
                                }
                            }
                            catch (Exception e)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + fileNameCheck + " " + " Error : " + e.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);

                                fileName = System.IO.Path.GetFileName(file);
                                destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                System.IO.File.Copy(file, destUnprocessedFolder, true);
                                File.Delete(file);

                            }
                        }
                        else
                        {
                            successfileName = System.IO.Path.GetFileName(file);
                            destSuccessfulFile = System.IO.Path.Combine(LocalSuccessfulFolder, successfileName);
                            System.IO.File.Copy(file, destSuccessfulFile, true);
                            File.Delete(file);
                        }
                    }
                }

                #region Deleted Styles
                foreach (var s in StyleIds)
                {
                    StyleOverviewDeleteRequestRoot deleteReqPayload = new StyleOverviewDeleteRequestRoot();

                    deleteReqPayload.styleIds = new List<int>()
                                        {
                                            s
                                        };
                    deleteReqPayload.userId = userId;
                    deleteReqPayload.notificationMessageKey = "DELETED_STYLE_OVERVIEW";
                    deleteReqPayload.modifyId = userId;
                    deleteReqPayload.schema = schema;

                    ExecuteAPI<StyleOverviewDeleteRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleOverviewDeleteRequestRoot>(
                                    APIList.STYLE_DATA_DELETE,
                                    deleteReqPayload,
                                    AppConfigValues.headers
                                );
                    System.Threading.Thread.Sleep(8000);
                    string response = request.GetResponseJson();

                    StyleOverviewDeleteResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleOverviewDeleteResponseRoot>(response);
                    if (responseJSON.deletedIds.Count == 0)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filecheck + " " + "Style imported with partial data due to error.For error please check log file and style is unable to delete because it is used in other section. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                    }
                }
                #endregion Deleted Styles
            }
            catch (Exception e)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filecheck + " " + " Error : " + e.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                foreach (var s in StyleIds)
                {
                    StyleOverviewDeleteRequestRoot deleteReqPayload = new StyleOverviewDeleteRequestRoot();

                    deleteReqPayload.styleIds = new List<int>()
                                        {
                                            s
                                        };
                    deleteReqPayload.userId = userId;
                    deleteReqPayload.notificationMessageKey = "DELETED_STYLE_OVERVIEW";
                    deleteReqPayload.modifyId = userId;
                    deleteReqPayload.schema = schema;

                    ExecuteAPI<StyleOverviewDeleteRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleOverviewDeleteRequestRoot>(
                                    APIList.STYLE_DATA_DELETE,
                                    deleteReqPayload,
                                    AppConfigValues.headers
                                );
                    System.Threading.Thread.Sleep(8000);
                    string response = request.GetResponseJson();

                    StyleOverviewDeleteResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleOverviewDeleteResponseRoot>(response);
                    if (responseJSON.deletedIds.Count == 0)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filecheck + " " + "Style imported with partial data due to error.For error please check log file and style is unable to delete because it is used in other section. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                    }
                }
            }
        }
    }
}