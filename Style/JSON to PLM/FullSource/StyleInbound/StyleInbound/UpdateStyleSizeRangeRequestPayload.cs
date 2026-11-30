using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleSize.Save.Request;
using ProductDevelopmentCL.StyleSize.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewCL.OData.FetchReportData.StyleData;

namespace StyleInbound
{
    public class UpdateStyleSizeRangeRequestPayload
    {
        StyleSizeMapper stylesizemapp = new StyleSizeMapper();
        SizeRangeMapper sizeRangeMapper = new SizeRangeMapper();
        TempIDGeneration tempIDGeneration = new TempIDGeneration();
        SizeMapper sizeMapper = new SizeMapper();
        StyleInfo styleOverviewInfo = new StyleInfo();
        public string UpdateStyleSizesRangeInfo(string filename, string filecontents, int msgcheck)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleUpdateLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            string successErrorMsgOverview = "Error: Style (Updated Information) cannot be imported.";
            List<string> lstSizeRangeError = new List<string>();
            string lastSizerange = "";
            int DeserializeFlag = 1;

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                DeserializeFlag = 2;
                if (msgcheck == 1)
                {
                    return "unprocess";
                }

                if (Inbound.StyleSizeRanges == null || Inbound.StyleSizeRanges.Count == 0)
                {
                    return "Blank_or_Empty";
                }

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);

                int? styleId = 0;
                int logflag = 0;
                string Rowversion = "";
                int key = 0;
                int sizeranId = 0;

                ODataStyleGetResponseRoot DataStyleGetResponseRoot;
                ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                           APIList.ODATA2_STYLE_GET,
                           AppConfigValues.headers,
                           "?$filter= IsDeleted eq 0 and Stylecode eq '" + styleCode + "'&$expand=STYLESIZERANGES($expand=SizeRange,StyleSizes($expand=Size))"
                       );
                DataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();

                foreach (var deleted in DataStyleGetResponseRoot.value)
                {
                    if (deleted.IsDeleted == 0)
                    {
                        styleId = deleted.StyleId;
                        break;
                    }
                }

                StyleSizeSaveRequestRoot requestPayload = new StyleSizeSaveRequestRoot();
                requestPayload.styleSizeRanges = new List<StyleSizeRange>();
                requestPayload.styleId = Convert.ToInt32(styleId);
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_STYLE_SIZES";
                requestPayload.moduleCode = Convert.ToString(styleCode);
                requestPayload.moduleName = Convert.ToString(styleName);
                requestPayload.moduleId = Convert.ToInt32(styleId);

                List<StyleSizeRangeInbound> lstSizeRangeIb = Inbound.StyleSizeRanges;

                List<string> sizerange = new List<string>();
                foreach (var checksizerangecode in lstSizeRangeIb)
                {
                    var SizeRange = checksizerangecode.FieldValues.Find(p => p.FieldName == "Size Range").Value;
                    sizerange.Add(Convert.ToString(SizeRange));
                }
                if (sizerange.Distinct().Count() != sizerange.Count())
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + " " + filename + " " + successErrorMsgOverview + "Error while saving size information(SizeRange should be Unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }

                foreach (var styleSizeFieldvalues in lstSizeRangeIb)
                {
                    int AllSizeFlag = 0;

                    StyleSizeRange ObjtrimSizeRange = new StyleSizeRange();
                    List<FieldValue> styleFieldValuesOp = new List<FieldValue>();
                    FieldValueInbound SizeRangeCodeIb = styleSizeFieldvalues.FieldValues.Find(p => p.FieldName == "Size Range");
                    if (SizeRangeCodeIb.Value == "" || SizeRangeCodeIb.Value == null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information(Size Range cannot be blank or invalid: " + SizeRangeCodeIb.Value + ")." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //goto End;
                        return "unprocess";
                    }
                    else
                    {
                        var varSizeRangeCode = sizeRangeMapper.GetByName(Convert.ToString(SizeRangeCodeIb.Value)).ID;
                        if (varSizeRangeCode == -99999999)
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information (Size Range cannot be blank or invalid: " + SizeRangeCodeIb.Value + ")." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            //goto End;
                            return "unprocess";
                        }
                        else
                        {
                            sizeranId = varSizeRangeCode;
                            var data = stylesizemapp.styleSizeData(styleId);
                            if (data != null)
                            {
                                var sizerngid = data.Where(p => p.column.SizeRangeId == sizeranId).ToList();
                                if (sizerngid.Count() > 0)
                                {
                                    var sizes = styleSizeFieldvalues.SubEntities.FindAll(p => p.SubEntity == "StyleSizes");
                                    foreach (var vara in sizes)
                                    {
                                        var nullsizecode = vara.FieldValues.Find(p => p.FieldName == "SizeCode");
                                        if (nullsizecode != null || !string.IsNullOrEmpty(Convert.ToString(nullsizecode.Value)))
                                        {
                                            var sizeexist = sizerngid.SelectMany(x => x.column.StyleSizes.Select(p => p.SizeName).ToList());
                                            if (sizeexist.Contains(nullsizecode.Value))
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information(SizeCode should be unique or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                goto End;
                                            }
                                        }
                                        else
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information(SizeCode cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            goto End;
                                        }
                                    }

                                    if (data != null)
                                    {
                                        ObjtrimSizeRange.key = sizerngid.Select(p => p.column.StyleSizeRangeId).FirstOrDefault();
                                        ObjtrimSizeRange.rowVersionText = sizerngid.Select(p => p.column.RowVersionText).FirstOrDefault();
                                        lastSizerange = Convert.ToString(SizeRangeCodeIb.Value);

                                        FieldValue styleStyleId = new FieldValue()
                                        {
                                            FieldName = "StyleId",
                                            Value = Convert.ToString(styleId)
                                        };
                                        styleFieldValuesOp.Add(styleStyleId);


                                        FieldValue SizeRangeCode = new FieldValue()
                                        {
                                            FieldName = "SizeRangeId",
                                            Value = varSizeRangeCode
                                        };
                                        styleFieldValuesOp.Add(SizeRangeCode);

                                        FieldValue RowVersionText = new FieldValue()
                                        {
                                            FieldName = "RowVersionText",
                                            Value = ObjtrimSizeRange.rowVersionText
                                        };
                                        styleFieldValuesOp.Add(RowVersionText);

                                        FieldValue fvTempId = new FieldValue()
                                        {
                                            FieldName = "TempId",
                                            Value = (tempIDGeneration.GetTempID())
                                        };
                                        styleFieldValuesOp.Add(fvTempId);
                                    }
                                }
                                else
                                {
                                    ObjtrimSizeRange.key = Convert.ToInt32(key);
                                    lastSizerange = Convert.ToString(SizeRangeCodeIb.Value);

                                    FieldValue styleStyleId = new FieldValue()
                                    {
                                        FieldName = "StyleId",
                                        Value = Convert.ToString(styleId)
                                    };
                                    styleFieldValuesOp.Add(styleStyleId);

                                    sizeranId = varSizeRangeCode;
                                    FieldValue SizeRangeCode = new FieldValue()
                                    {
                                        FieldName = "SizeRangeId",
                                        Value = varSizeRangeCode
                                    };
                                    styleFieldValuesOp.Add(SizeRangeCode);

                                    FieldValue fvTempId = new FieldValue()
                                    {
                                        FieldName = "TempId",
                                        Value = (tempIDGeneration.GetTempID())
                                    };
                                    styleFieldValuesOp.Add(fvTempId);

                                }
                                #region size rng instert code

                                if (styleFieldValuesOp.Exists(p => p.FieldName == "SizeRangeId"))
                                {
                                    List<SubEntity> lsttrimSubEntityOp = new List<SubEntity>();
                                    var varSizeRangeData = sizeRangeMapper.GetSizes_From_SizeRangeBySizerangeName(Convert.ToString(SizeRangeCodeIb.Value)).column.SizeRangeValues;
                                    var allSizeCodeInfo = styleSizeFieldvalues.SubEntities.FindAll(p => p.SubEntity == "StyleSizes");
                                    var allSizeCodeList = allSizeCodeInfo.SelectMany(i => i.FieldValues).ToList();

                                    var allSizeCode = allSizeCodeList.Where(i => i.FieldName == "SizeCode").Select(i => i.Value).ToList();
                                    var allSizeCodeCount = allSizeCode.Count;
                                    var allSizeCodeDistinctCount = allSizeCode.Distinct().Count();
                                    int sizecodeflag = 0;
                                    if (allSizeCode.Contains(""))
                                    {
                                        sizecodeflag = 1;
                                    }

                                    if (allSizeCodeCount != allSizeCodeDistinctCount && sizecodeflag == 0)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information(Sizes should be unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        int SizeCodeNullAllFlag = 0;
                                        var sizes = styleSizeFieldvalues.SubEntities.FindAll(p => p.SubEntity == "StyleSizes");
                                        foreach (var vara in sizes)
                                        {
                                            var nullsizecode = vara.FieldValues.Find(p => p.FieldName == "SizeCode");
                                            if (nullsizecode == null || string.IsNullOrEmpty(Convert.ToString(nullsizecode.Value)))
                                            {
                                                SizeCodeNullAllFlag = 1;
                                            }
                                        }

                                        if (SizeCodeNullAllFlag == 1)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information(SizeCode cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            goto End;
                                        }
                                        else
                                        {
                                            foreach (var stylesub in styleSizeFieldvalues.SubEntities.FindAll(p => p.SubEntity == "StyleSizes"))
                                            {
                                                SubEntity objtrimSubEntityOp = new SubEntity();
                                                List<FieldValue> styleSubentitiesFieldvalues = new List<FieldValue>();
                                                objtrimSubEntityOp.key = Convert.ToInt32(key);
                                                objtrimSubEntityOp.subEntity = "StyleSizes";

                                                FieldValueInbound SizeCodeIb = stylesub.FieldValues.Find(p => p.FieldName == "SizeCode");
                                                if (varSizeRangeData.Exists(p => p.SizeName.ToString().ToUpper().Equals(Convert.ToString(SizeCodeIb.Value).ToUpper())))
                                                {
                                                    var varSizeCode = varSizeRangeData.Find(p => p.SizeName.ToString().ToUpper().Equals(Convert.ToString(SizeCodeIb.Value).ToUpper())).SizeId;
                                                    FieldValue fvSizeCode = new FieldValue()
                                                    {
                                                        FieldName = "SizeId",
                                                        Value = varSizeCode
                                                    };
                                                    styleSubentitiesFieldvalues.Add(fvSizeCode);
                                                }
                                                else
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving size information(SizeCode cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    goto End;
                                                }

                                                FieldValue styleSizeRangeId = new FieldValue()
                                                {
                                                    FieldName = "StyleSizeRangeId",
                                                    Value = Convert.ToInt32(key)
                                                };
                                                styleSubentitiesFieldvalues.Add(styleSizeRangeId);


                                                FieldValue styleTempId = new FieldValue()
                                                {
                                                    FieldName = "TempId",
                                                    Value = (tempIDGeneration.GetTempID())
                                                };
                                                styleSubentitiesFieldvalues.Add(styleTempId);

                                                FieldValue styleStyleIdIb = new FieldValue()
                                                {
                                                    FieldName = "StyleId",
                                                    Value = requestPayload.styleId
                                                };
                                                styleSubentitiesFieldvalues.Add(styleStyleIdIb);

                                                objtrimSubEntityOp.fieldValues = styleSubentitiesFieldvalues;
                                                lsttrimSubEntityOp.Add(objtrimSubEntityOp);
                                            }
                                        }
                                        ObjtrimSizeRange.subEntities = (lsttrimSubEntityOp);
                                    }
                                }
                                #endregion
                            }
                            ObjtrimSizeRange.fieldValues = styleFieldValuesOp;
                            requestPayload.styleSizeRanges.Add(ObjtrimSizeRange);
                            End:;
                        }
                    }
                }
                requestPayload.schema = schema;
                if (logflag == 1)
                {
                    return "unprocess";
                }
                else if (requestPayload.styleSizeRanges.Count() == 0)
                {
                    return "success";
                }
                else
                {
                    /* Create API caller */
                    ExecuteAPI<StyleSizeSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleSizeSaveRequestRoot>(
                        APIList.STYLE_SIZES_SAVE,
                        requestPayload,
                        AppConfigValues.headers
                    );

                    string response = request.GetResponseJson();

                    StyleSizeSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleSizeSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Style imported sucessfully, Error in Size section because Size API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unprocess";
                    }
                    return "success";
                }
            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : " + "Incorrect Json file format" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error : " + ex.Message + " in Update Style Sizes." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
            //return "success";
        }
    }
}
