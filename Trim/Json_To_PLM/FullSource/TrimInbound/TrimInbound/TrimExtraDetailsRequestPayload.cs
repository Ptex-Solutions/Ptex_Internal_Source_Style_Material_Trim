using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimExtra.Request;
using ProductDevelopmentCL.TrimExtra.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrimInbound.TrimInboundClasses;
using ViewCL.OData.TrimRespose;

namespace TrimInbound
{
    public class TrimExtraDetailsRequestPayload
    {
        List<string> lst = new List<string>();
        private int logflag = 0;
        public string Trimextradetails(string filename, string filecontents, int trimId)
        {
            GenericLookupMapper glMapper = new GenericLookupMapper();
            TrimExtradetailsmapper extradetailsInfo = new TrimExtradetailsmapper();
            int DeserializeFlag = 1;
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string ErrormsgTrimFailed = "Error: Trim cannot be imported.Error in TrimExtradetails section ";
            try
            {
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                DeserializeFlag = 2;
                int key = 0;
                OTrimDataGetResponseRoot trimResponseData;
                int tempKey = 0;
                //int trimId = 0;

                string trimCode = "";
                string trimName = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Name").Value);

                ExecuteODataAPI apiCallerInsert1 = new ExecuteAPICL.ExecuteODataAPI(
                              APIList.ODATA2_TRIM_GET,
                              AppConfigValues.headers,
                              "?$filter= Id eq " + trimId
                          );
                trimResponseData = apiCallerInsert1.GetResponse<OTrimDataGetResponseRoot>();

                foreach (var deleted in trimResponseData.value)
                {
                    if (deleted.IsDeleted == 0)
                    {
                        trimCode = deleted.Code;
                        break;
                    }
                }

                //trimId = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.Id;
                var extradetailsData = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.Id;

                TrimExtradetailsSaveRequestRoot requestPayload = new TrimExtradetailsSaveRequestRoot();
                requestPayload.TrimConstId = Convert.ToInt32(extradetailsData);


                List<TrimInboundClasses.TrimExtradetails> trimextradetailsIp = inbound.ExtraDetails;
                List<ProductDevelopmentCL.TrimExtra.Request.Extradetailstrim> lstTrimExtradetails = new List<ProductDevelopmentCL.TrimExtra.Request.Extradetailstrim>();

                foreach (var details in trimextradetailsIp)
                {
                    ProductDevelopmentCL.TrimExtra.Request.Extradetailstrim trimdetails = new ProductDevelopmentCL.TrimExtra.Request.Extradetailstrim();
                    //var extradetailsData = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.Id;
                    var rowversion = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.RowVersionText;
                    List<FieldValue> TrimextradetailsFieldValues = new List<FieldValue>();

                    //FieldValue TrimextradetailsIb = new FieldValue();
                    trimdetails.Key = Convert.ToInt32(extradetailsData);
                    trimdetails.RowVersionText = rowversion;

                    //FieldValueInbound extradetailsCode = details.FieldValues.Find(p => p.FieldName == "Placement");
                    //FieldValue extradetailsCodeIb = new FieldValue()
                    //{
                    //    FieldName = "Placement",
                    //    Value = extradetailsCode == null || string.IsNullOrEmpty(Convert.ToString(extradetailsCode.Value)) ? null : extradetailsCode.Value
                    //};
                    //TrimextradetailsFieldValues.Add(extradetailsCodeIb);

                    TrimextradetailsFieldValues.Add(new FieldValue()
                    {
                        FieldName = "TrimId",
                        Value = trimId
                    });

                    TrimextradetailsFieldValues.Add(new FieldValue()
                    {
                        FieldName = "RowVersionText",
                        Value = rowversion
                    });

                    TrimextradetailsFieldValues.Add(new FieldValue()
                    {
                        FieldName = "ModifyId",
                        Value = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.ModifyId
                    });

                    TrimextradetailsFieldValues.Add(new FieldValue()
                    {
                        FieldName = "ModifyDate",
                        Value = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.ModifyDate
                    });

                    List<SubEntity> lstextradetailsObj = new List<SubEntity>();
                    #region validations
                    #region Embconst
                    SubEntity TrimextradetailsSubEntityIb = new SubEntity();
                    TrimextradetailsSubEntityIb.key = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.TrimConstEmbId;
                    // TrimextradetailsSubEntityIb.tempKey = Convert.ToString(tempKey);
                    TrimextradetailsSubEntityIb.subEntity = "TrimConstEmb";
                    List<FieldValue> trimextradetailsSubEntityFieldValues = new List<FieldValue>();
                    FieldValueInbound RepeatTypeIb = details.FieldValues.Find(p => p.FieldName == "RepeatType");
                    var varRepeatTypeId = RepeatTypeIb == null || string.IsNullOrEmpty(Convert.ToString(RepeatTypeIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(RepeatTypeIb.Value), 85).ID);//"Repeat Type" Ref Id=85
                    if (varRepeatTypeId == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Extradetails - " + "Error : RepeatType  Dropdown value is incorrect" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvRepeatType = new FieldValue()
                        {
                            FieldName = "RepeatTypeId",
                            Value = varRepeatTypeId
                        };
                        trimextradetailsSubEntityFieldValues.Add(fvRepeatType);
                    }

                    FieldValueInbound RepeatWidthUOMIb = details.FieldValues.Find(p => p.FieldName == "RepeatWidthUOM");
                    var varRepeatWidthUOMId = RepeatWidthUOMIb == null || string.IsNullOrEmpty(Convert.ToString(RepeatWidthUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(RepeatWidthUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varRepeatWidthUOMId == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Extradetails - " + "Error : RepeatWidthUOM  Dropdown value is incorrect" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvRepeatWidthUOM = new FieldValue()
                        {
                            FieldName = "RepWidthUOMId",
                            Value = varRepeatWidthUOMId
                        };
                        trimextradetailsSubEntityFieldValues.Add(fvRepeatWidthUOM);
                    }

                    FieldValueInbound RepeatHeightUOMIb = details.FieldValues.Find(p => p.FieldName == "RepeatHeightUOM");
                    var varRepeatHeightUOMId = RepeatHeightUOMIb == null || string.IsNullOrEmpty(Convert.ToString(RepeatHeightUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(RepeatHeightUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varRepeatHeightUOMId == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Extradetails - " + "Error : RepeatHeightUOM  Dropdown value is incorrect" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvRepeatHeightUOM1 = new FieldValue()
                        {
                            FieldName = "RepHeightUOMId",
                            Value = varRepeatHeightUOMId
                        };
                        trimextradetailsSubEntityFieldValues.Add(fvRepeatHeightUOM1);
                    }

                    FieldValueInbound EmbroideryBackingIb = details.FieldValues.Find(p => p.FieldName == "EmbroideryBacking");
                    var vaEmbroideryBackingId = EmbroideryBackingIb == null || string.IsNullOrEmpty(Convert.ToString(EmbroideryBackingIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(EmbroideryBackingIb.Value), 86).ID);//"Embroidery Backing" Ref Id=86
                    if (vaEmbroideryBackingId == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Extradetails - " + "Error : EmbroideryBacking  Dropdown value is incorrect" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fEmbroideryBacking = new FieldValue()
                        {
                            FieldName = "EmbroideryBacking",
                            Value = vaEmbroideryBackingId
                        };
                        trimextradetailsSubEntityFieldValues.Add(fEmbroideryBacking);
                    }


                    FieldValueInbound PrintTypeIb = details.FieldValues.Find(p => p.FieldName == "PrintType");
                    var vaPrintTypeId = PrintTypeIb == null || string.IsNullOrEmpty(Convert.ToString(PrintTypeIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PrintTypeIb.Value), 88).ID);//"Print Type" Ref Id=88
                    if (vaPrintTypeId == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Extradetails - " + "Error : PrintType  Dropdown value is incorrect" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fPrintType = new FieldValue()
                        {
                            FieldName = "PrintType",
                            Value = vaPrintTypeId
                        };
                        trimextradetailsSubEntityFieldValues.Add(fPrintType);
                    }


                    FieldValueInbound PrintMethodIb = details.FieldValues.Find(p => p.FieldName == "PrintMethod");
                    var vaPrintMethodId = PrintMethodIb == null || string.IsNullOrEmpty(Convert.ToString(PrintMethodIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PrintMethodIb.Value), 87).ID);//"Print Method" Ref Id=87
                    if (vaPrintMethodId == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Extradetails - " + "Error : PrintMethod  Dropdown value is incorrect" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue faPrintMethod = new FieldValue()
                        {
                            FieldName = "PrintMethod",
                            Value = vaPrintMethodId
                        };
                        trimextradetailsSubEntityFieldValues.Add(faPrintMethod);
                    }


                    FieldValueInbound RepeatHeightIb = details.FieldValues.Find(p => p.FieldName == "RepeatHeight");
                    FieldValue fvRepeatHeight = new FieldValue()
                    {
                        FieldName = "RepHeight",
                        Value = RepeatHeightIb.Value
                    };
                    trimextradetailsSubEntityFieldValues.Add(fvRepeatHeight);

                    FieldValueInbound RepWidthIb = details.FieldValues.Find(p => p.FieldName == "RepeatWidth");
                    FieldValue fvRepWidth = new FieldValue()
                    {
                        FieldName = "RepWidth",
                        Value = RepWidthIb.Value
                    };
                    trimextradetailsSubEntityFieldValues.Add(fvRepWidth);

                    FieldValueInbound NumColorsIb = details.FieldValues.Find(p => p.FieldName == "NumColors");
                    FieldValue fvNumColors = new FieldValue()
                    {
                        FieldName = "NumColors",
                        Value = NumColorsIb.Value
                    };
                    trimextradetailsSubEntityFieldValues.Add(fvNumColors);
                    FieldValue fvIsDeleted = new FieldValue()
                    {
                        FieldName = "IsDeleted",
                        Value = 0
                    };
                    trimextradetailsSubEntityFieldValues.Add(fvIsDeleted);
                    FieldValue fvTrimEMBConstId = new FieldValue()
                    {
                        FieldName = "TrimConstId",
                        Value = Convert.ToInt32(extradetailsData)
                    };
                    trimextradetailsSubEntityFieldValues.Add(fvTrimEMBConstId);
                    TrimextradetailsSubEntityIb.fieldValues = trimextradetailsSubEntityFieldValues;
                    lstextradetailsObj.Add(TrimextradetailsSubEntityIb);
                    #endregion Embconst
                    //code Changed by Vinay
                    #region Yarn
                    foreach (var constembyarn in details.SubEntities.FindAll(x => x.subEntity == "TrimConstEmbYarn"))
                    {
                        SubEntity TrimextradetailsConstEmbYarnIb = new SubEntity();
                        TrimextradetailsConstEmbYarnIb.key = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.TrimConstEmbId;
                        //TrimConstEmbYarn
                        TrimextradetailsConstEmbYarnIb.subEntity = "TrimConstEmbYarn";
                        List<FieldValue> trimextradetailsConstEmbYarnFieldValues = new List<FieldValue>();
                        FieldValueInbound NameIb = constembyarn.FieldValues.Find(p => p.FieldName == "YarnName");
                        FieldValue fvName = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = NameIb.Value
                        };
                        trimextradetailsConstEmbYarnFieldValues.Add(fvName);

                        FieldValueInbound CountIb = constembyarn.FieldValues.Find(p => p.FieldName == "YarnCount");
                        FieldValue fvCount = new FieldValue()
                        {
                            FieldName = "Count",
                            Value = CountIb.Value
                        };
                        trimextradetailsConstEmbYarnFieldValues.Add(fvCount);

                        FieldValueInbound SizeIb = constembyarn.FieldValues.Find(p => p.FieldName == "Size");
                        FieldValue fvSize = new FieldValue()
                        {
                            FieldName = "Size",
                            Value = SizeIb.Value
                        };
                        trimextradetailsConstEmbYarnFieldValues.Add(fvSize);

                        FieldValueInbound FiberContentsIb = constembyarn.FieldValues.Find(p => p.FieldName == "FiberContents");
                        FieldValue fvFibCont = new FieldValue()
                        {
                            FieldName = "FibCont",
                            Value = FiberContentsIb.Value
                        };
                        trimextradetailsConstEmbYarnFieldValues.Add(fvFibCont);

                        FieldValueInbound FinishIb = constembyarn.FieldValues.Find(p => p.FieldName == "Finish");
                        if (string.IsNullOrEmpty(FinishIb.Value.ToString()))
                        {
                            FieldValue fvfinish = new FieldValue()
                            {
                                FieldName = "Finish",
                                Value = FinishIb.Value
                            };
                            trimextradetailsConstEmbYarnFieldValues.Add(fvfinish);
                        }
                        else
                        {
                            var finishval = glMapper.GetByName(FinishIb.Value.ToString(), 30).ID;//Finish Ref Id=30
                            if (finishval == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Extra Details - " + "Error : In Yarn Finish is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvfinish = new FieldValue()
                                {
                                    FieldName = "Finish",
                                    Value = finishval
                                };
                                trimextradetailsConstEmbYarnFieldValues.Add(fvfinish);
                            }
                        }
                        FieldValue fvTrimEMBYarnConstId = new FieldValue()
                        {
                            FieldName = "TrimConstId",
                            Value = Convert.ToInt32(extradetailsData)
                        };
                        trimextradetailsConstEmbYarnFieldValues.Add(fvTrimEMBYarnConstId);
                        TrimextradetailsConstEmbYarnIb.fieldValues = trimextradetailsConstEmbYarnFieldValues;
                        lstextradetailsObj.Add(TrimextradetailsConstEmbYarnIb);
                    }
                    #endregion Yarn
                    //Code changed by Vinay for stitch
                    #region Stitch
                    foreach (var constembstitch in details.SubEntities.FindAll(x => x.subEntity == "TrimConstEmbStitch"))
                    {
                        SubEntity TrimextradetailsConstEmbStitchIb = new SubEntity();
                        TrimextradetailsConstEmbStitchIb.key = extradetailsInfo.GetExtradetailsRowversionText(Convert.ToInt32(trimId)).column.TrimConstEmbId;
                        //TrimConstEmbYarn
                        TrimextradetailsConstEmbStitchIb.subEntity = "TrimConstEmbStitch";
                        List<FieldValue> trimextradetailsConstEmbStitchFieldValues = new List<FieldValue>();
                        FieldValueInbound StitchTypeIb = constembstitch.FieldValues.Find(p => p.FieldName == "StitchType");
                        if (string.IsNullOrEmpty(StitchTypeIb.Value.ToString()))
                        {
                            FieldValue fvStitchType = new FieldValue()
                            {
                                FieldName = "StitchType",
                                Value = StitchTypeIb.Value
                            };
                            trimextradetailsConstEmbStitchFieldValues.Add(fvStitchType);
                        }
                        else
                        {
                            var StitchTypeval = glMapper.GetByName(StitchTypeIb.Value.ToString(), 89).ID;//"Stitch Type" Ref Id=89
                            if (StitchTypeval == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Extra Details - " + "Error : In Stitch Type is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvStitchType = new FieldValue()
                                {
                                    FieldName = "StitchType",
                                    Value = StitchTypeval
                                };
                                trimextradetailsConstEmbStitchFieldValues.Add(fvStitchType);
                            }
                        }
                        FieldValueInbound LocationIb = constembstitch.FieldValues.Find(p => p.FieldName == "Location");
                        FieldValue fvlocation = new FieldValue()
                        {
                            FieldName = "Location",
                            Value = LocationIb.Value
                        };
                        trimextradetailsConstEmbStitchFieldValues.Add(fvlocation);


                        FieldValueInbound Name1Ib = constembstitch.FieldValues.Find(p => p.FieldName == "StitchName");
                        FieldValue fvname = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = Name1Ib.Value
                        };
                        trimextradetailsConstEmbStitchFieldValues.Add(fvname);

                        FieldValueInbound Count1Ib = constembstitch.FieldValues.Find(p => p.FieldName == "StitchCount");
                        FieldValue fvcount = new FieldValue()
                        {
                            FieldName = "Count",
                            Value = Count1Ib.Value
                        };
                        trimextradetailsConstEmbStitchFieldValues.Add(fvcount);

                        FieldValue fvTrimEmbstitichConstId = new FieldValue()
                        {
                            FieldName = "TrimConstId",
                            Value = Convert.ToInt32(extradetailsData)
                        };
                        trimextradetailsConstEmbStitchFieldValues.Add(fvTrimEmbstitichConstId);
                        TrimextradetailsConstEmbStitchIb.fieldValues = trimextradetailsConstEmbStitchFieldValues;
                        lstextradetailsObj.Add(TrimextradetailsConstEmbStitchIb);
                    }

                    #endregion Stitch
                    #endregion validations
                    trimdetails.fieldValues = TrimextradetailsFieldValues;
                    trimdetails.SubEntities = lstextradetailsObj;

                    if (trimdetails.fieldValues != null)
                    {
                        lstTrimExtradetails.Add(trimdetails);
                    }
                }
                requestPayload.ExtraDetails = lstTrimExtradetails;
                requestPayload.modifyId = userId;
                requestPayload.createId = userId;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_TRIM_EXTRADETAILS";
                requestPayload.schema = schema;
                requestPayload.moduleCode = Convert.ToString(trimCode);
                requestPayload.moduleName = Convert.ToString(trimName);
                requestPayload.moduleId = Convert.ToInt32(trimId);

                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<TrimExtradetailsSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimExtradetailsSaveRequestRoot>(
                            APIList.TRIM_EXTRADETAILS_SAVE,
                            requestPayload,
                            AppConfigValues.headers
                        );
                    string response = request.GetResponseJson();

                    TrimExtradetailsSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimExtradetailsSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: trim cannot be imported.Error in Extra details section because extra details  API has given error message :" + responseJSON.exception.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    lst.Add(response);
                    return "success";
                }
                //End:;

            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Extradetails." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
            }
        }
    }
}
