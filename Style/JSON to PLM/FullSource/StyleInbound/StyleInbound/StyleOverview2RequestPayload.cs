using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleOverview2.Save.Request;
using ProductDevelopmentCL.StyleOverview2.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;

namespace StyleInbound
{
    public class StyleOverview2RequestPayload
    {
        StyleInfo styleOverviewInfo = new StyleInfo();
        GenericLookupMapper glMapper = new GenericLookupMapper();
        StyleOverview2Mapper StyleOverview2Mapper = new StyleOverview2Mapper();
        StyleOverview2SaveRequestRoot requestPayload = new StyleOverview2SaveRequestRoot();
        Helper helper = new Helper();
        public string StyleOverview2(string filename, string filecontents, int msgcheck, int id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            //string successErrorMsgOverview = "Style Imported successfully. Error while saving Overview2 information ";
            string successErrorMsgOverview = "Error: Style cannot be imported.Error while saving Overview2 information ";

            string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
            string destUnprocessedFolder = string.Empty;

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                StyleOverview2Inbound lstStyleoverview2IB = Inbound.StyleOverview2;

                if (msgcheck == 1)
                {
                    return "unsuccess";
                }

                if (Inbound.StyleOverview2 == null)
                {
                    return "Blank_or_Empty";
                }
                else if (Inbound.StyleOverview2.subentities == null || Inbound.StyleOverview2.subentities.Count == 0 || Inbound.StyleOverview2 == null)
                {
                    return "Blank_or_Empty";
                }

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);

                int logflag = 0;
                //int? styleId = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                int? styleId = id;
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)) || styleId == null)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) Overview2." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    requestPayload.key = Convert.ToString(styleId);
                    requestPayload.moduleCode = Convert.ToString(styleCode);
                    requestPayload.moduleName = Convert.ToString(styleName);

                }
                requestPayload.RowVersionText = "";

                #region StyleOverview2Fieldvalues

                requestPayload.fieldValues = new List<object>();

                #endregion StyleOverview2Fieldvalues

                #region StyleCostingSubFieldvalues
                List<SubEntity> styleSubEntity = new List<SubEntity>();
                int seq = 0;

                int key = 0;
                if (Inbound.StyleOverview2.subentities.Exists(p => p.SubEntity == "StyleDictionary"))
                {
                    List<SubEntity> lstSubenties = new List<SubEntity>();
                    foreach (var StyleDictSub in Inbound.StyleOverview2.subentities.FindAll(p => p.SubEntity == "StyleDictionary"))
                    {
                        SubEntity objstyleSubentityIB = new SubEntity();
                        objstyleSubentityIB.subEntity = "StyleDictionary";
                        List<FieldValue> styleStyleDictionarySubentitiesFieldvalues = new List<FieldValue>();

                        var styleDictCodeIb = StyleDictSub.FieldValues.Find(p => p.FieldName == "Code");
                        if (styleDictCodeIb == null || String.IsNullOrEmpty(Convert.ToString(styleDictCodeIb.Value)))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Dictionary code cannot be blank or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        else
                        {
                            var DictionaryInfo = StyleOverview2Mapper.StyleOverview2DictionaryGetAll(Convert.ToString(styleDictCodeIb.Value));
                            if (DictionaryInfo != null)
                            {
                                List<object> lstDuplicateDicCodeCheck = new List<object>();
                                foreach (var Dictinary in Inbound.StyleOverview2.subentities.FindAll(p => p.SubEntity == "StyleDictionary"))
                                {
                                    var DicCode = Dictinary.FieldValues.Find(p => p.FieldName == "Code");
                                    if (lstDuplicateDicCodeCheck.Contains(Convert.ToString(DicCode.Value)))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Dictionary code should be unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        return "unsuccess";
                                    }
                                    else
                                    {
                                        lstDuplicateDicCodeCheck.Add(Convert.ToString(DicCode.Value));
                                    }
                                }

                                seq = seq + 10;
                                key--;

                                objstyleSubentityIB.key = key;


                                FieldValueInbound DictionaryCodeIb = StyleDictSub.FieldValues.Find(p => p.FieldName == "Code");
                                var styleDictionaryCodeIb = DictionaryCodeIb.Value == null || string.IsNullOrEmpty(Convert.ToString(DictionaryCodeIb.Value)) ? null : DictionaryCodeIb.Value;
                                FieldValue DictionaryCode1 = new FieldValue()
                                {
                                    FieldName = "DictionaryCode",
                                    Value = styleDictionaryCodeIb
                                };
                                styleStyleDictionarySubentitiesFieldvalues.Add(DictionaryCode1);


                                //FieldValueInbound SeqIb = StyleDictSub.FieldValues.Find(p=>p.FieldName=="");
                                //if (SeqIb == null || string.IsNullOrEmpty(Convert.ToString(SeqIb.Value)))
                                //{
                                FieldValue fvSeq = new FieldValue()
                                {
                                    FieldName = "Seq",
                                    Value = seq
                                };
                                styleStyleDictionarySubentitiesFieldvalues.Add(fvSeq);
                                //}
                                //else
                                //{
                                //    isNum = Int32.TryParse(Convert.ToString(SeqIb.Value), out num);
                                //    if (!isNum || Convert.ToDouble(SeqIb.Value) < 0)
                                //    {
                                //        logflag = 1;
                                //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " "+ successErrorMsgOverview + " Error while creating Material Bom Line (Seq value should be positive integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //    }
                                //    else
                                //    {
                                //        FieldValue fvSeq = new FieldValue()
                                //        {
                                //            FieldName = "Seq",
                                //            Value = Convert.ToInt32(SeqIb.Value)
                                //        };
                                //        styleStyleDictionarySubentitiesFieldvalues.Add(fvSeq);
                                //    }
                                //}

                                FieldValue ObjId = new FieldValue()
                                {
                                    FieldName = "ObjId",
                                    Value = requestPayload.key
                                };
                                styleStyleDictionarySubentitiesFieldvalues.Add(ObjId);

                                //FieldValueInbound DictionaryNameIb = StyleDictSub.FieldValues.Find(p => p.FieldName == "DictionaryName");
                                //var styleDictionaryNameIb = DictionaryNameIb.Value == null || string.IsNullOrEmpty(Convert.ToString(DictionaryNameIb.Value)) ? null : DictionaryNameIb.Value;
                                //if (styleDictionaryNameIb == null)
                                //{
                                //    logflag = 1;
                                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Dictionary name cannot be blank or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                //}
                                //else
                                //{
                                FieldValue DictionaryName = new FieldValue()
                                {
                                    FieldName = "DictionaryName",
                                    Value = DictionaryInfo.column.Name
                                };
                                styleStyleDictionarySubentitiesFieldvalues.Add(DictionaryName);
                                //}


                                FieldValue DictId = new FieldValue()
                                {
                                    FieldName = "DictId",
                                    Value = DictionaryInfo.column.Id
                                };
                                styleStyleDictionarySubentitiesFieldvalues.Add(DictId);

                                FieldValue Description = new FieldValue()
                                {
                                    FieldName = "DictionaryDescription",
                                    Value = DictionaryInfo.column.Description
                                };
                                styleStyleDictionarySubentitiesFieldvalues.Add(Description);

                                var DictionaryFeatureTypeIb = DictionaryInfo.column.GlFeatId;
                                //if (Convert.ToInt32(DictionaryFeatureTypeIb) == 0)
                                    if (DictionaryFeatureTypeIb == Convert.ToString(0))
                                    {
                                    FieldValue DictionaryFeatureType1 = new FieldValue()
                                    {
                                        FieldName = "DictionaryFeatureType",
                                        Value = ""
                                    };
                                    styleStyleDictionarySubentitiesFieldvalues.Add(DictionaryFeatureType1);
                                }
                                else
                                {
                                    //var varDictionaryFeatureType1 = DictionaryFeatureTypeIb == null || String.IsNullOrEmpty(Convert.ToString(DictionaryFeatureTypeIb)) ? null : (glMapper.GetByID(Convert.ToInt32(DictionaryFeatureTypeIb), "Feature Type").Code);
                                    var varDictionaryFeatureType = DictionaryFeatureTypeIb == null || String.IsNullOrEmpty(Convert.ToString(DictionaryFeatureTypeIb)) ? null : (helper.GetMultiValueId(Convert.ToString(DictionaryFeatureTypeIb), 131, "Genericlookup"));//Feature Type Ref Id=131
                                    FieldValue DictionaryFeatureType = new FieldValue()
                                    {
                                        FieldName = "DictionaryFeatureType",
                                        Value = varDictionaryFeatureType
                                    };
                                    styleStyleDictionarySubentitiesFieldvalues.Add(DictionaryFeatureType);
                                }
                            }
                            else
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Dictionary code cannot be blank or invalid)" + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                        }
                        objstyleSubentityIB.fieldValues = (styleStyleDictionarySubentitiesFieldvalues);
                        lstSubenties.Add(objstyleSubentityIB);
                    }
                    #endregion
                    requestPayload.subentities = (lstSubenties);
                    requestPayload.modifyId = userId;
                    requestPayload.userId = userId;
                    requestPayload.notificationMessageKey = "";
                    requestPayload.schema = schema;
                }
                else
                {
                    return "Blank_or_Empty";
                }

                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<StyleOverview2SaveRequestRoot> request = new ExecuteAPI<StyleOverview2SaveRequestRoot>
                    (APIList.STYLE_DICTIONARY_SAVE,
                    requestPayload,
                    AppConfigValues.headers);
                    string response = request.GetResponseJson();

                    StyleOverview2SaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleOverview2SaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported.Error in overview2 section because Overview2 API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    return "success";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("  failed.");
                if (ex.Message.Contains(" Error converting value") || ex.Message.Contains("After parsing a value an unexpected character was encountered"))
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format" + " in StyleOverview2." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in StyleOverview2." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
        }
    }
}