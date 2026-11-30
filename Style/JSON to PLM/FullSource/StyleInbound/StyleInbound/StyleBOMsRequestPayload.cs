using CommonCL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.BOM.Save.Request;
using StyleInbound.StyleInboundClasses;
using static StyleInbound.EnumCollections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExecuteAPICL;
using ProductDevelopmentCL.BOM.Save.Response;
using ViewCL.OData.TrimRespose;
using ViewCL.OData.Response;
using ViewCL.OData.FetchReportData.StyleData;

namespace StyleInbound
{
    public class StyleBOMsRequestPayload
    {
        //string imgType = "BOIM";
        //ImageRequestPayloadClass imgRequest = new ImageRequestPayloadClass();
        DataDictionaryClass datadictionary = new DataDictionaryClass();

        public string StyleBOMs(string filename, string filecontents, int msgcheck, int id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string StyleBomlinkedStatus = System.Configuration.ConfigurationManager.AppSettings["StyleBomOnTheFly"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string StyleStatus = System.Configuration.ConfigurationManager.AppSettings["StyleStatus"].ToString();
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            //string successErrorMsgOverview = "Style imported sucessfully,";
            string successErrorMsgOverview = "Error: Style cannot be imported. ";
            string WarningErrorMsg = "Warning: Style imported sucessfully, ";
            string WarningErrorMsgBOM = "Warning: Error in BOM Information ";
            int DeserializeFlag = 1;
            List<string> attacodeList = new List<string>() { datadictionary.DicAttachmentCode["StyleBOMLine"] };

            string firstBOMNumber = "";

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                if (Inbound.StyleBom == null || Inbound.StyleBom.Count == 0 || string.IsNullOrEmpty(Convert.ToString(Inbound.StyleBom)))
                {
                    return "Blank_or_Empty";
                }
                DeserializeFlag = 2;

                if (msgcheck == 1)
                {
                    return "unsuccess";
                }

                SettingsMapperWithModule settingsMapper = new SettingsMapperWithModule();
                GenericLookupMapper glMapper = new GenericLookupMapper();
                CurrencyMapper currencyMapper = new CurrencyMapper();
                StyleInfo styleOverviewInfo = new StyleInfo();
                PartnerMapper supplierMapper = new PartnerMapper();
                TempIDGeneration tempIDGeneration = new TempIDGeneration();
                StyleBomsMapper Boms = new StyleBomsMapper();
                EnumCollections enumGetValue = new EnumCollections();
                StyleBOMSaveRequestRoot requestPayload = new StyleBOMSaveRequestRoot();
                ColorInfo colorInfo = new ColorInfo();
                //ColorMapper colormapper = new ColorMapper();
                //StyleBomMaterialOverviewMapper styleBom_Materailmapper = new StyleBomMaterialOverviewMapper();
                TrimOverViewMapper styleBom_trimmapper = new TrimOverViewMapper();
                StyleBOOGetInfoMapper stylebooinfomapper = new StyleBOOGetInfoMapper();
                

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);
                int logflag = 0;

                int? styleId = id;//styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) BOM." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                var bomdetailsVal = settingsMapper.SettingsMapper_WithModuleKey("bomdetails");
                if (bomdetailsVal != null)
                {
                    requestPayload.settings = new Settings
                    {
                        key = "bomdetails",
                        value = bomdetailsVal
                    };
                }
                requestPayload.StyleBOMs = new List<StyleBOM>();
                requestPayload.StyleId = Convert.ToInt32(styleId);
                requestPayload.moduleCode = Convert.ToString(styleCode);
                requestPayload.moduleName = Convert.ToString(styleName);


                List<StyleBomInbound> lstStyleBomsIb = Inbound.StyleBom;

                int ismainflag = 0;
                int IsMAinYes = 0;
                int forloopcount = 0;
                string componenttype = "Material";
                string versionName = "Version";

                foreach (var ForIsMain in lstStyleBomsIb)
                {
                    FieldValueInbound StyleIsMainIb = ForIsMain.FieldValues.Find(p => p.FieldName == "IsMain");
                    var IsMain = StyleIsMainIb == null || string.IsNullOrEmpty(Convert.ToString(StyleIsMainIb.Value)) ? null : StyleIsMainIb.Value;
                    if (StyleIsMainIb == null || string.IsNullOrEmpty(Convert.ToString(StyleIsMainIb.Value)))
                    {
                        FieldValue IsMain2 = new FieldValue()
                        {
                            FieldName = "IsMain",
                            Value = null
                        };
                    }
                    else if (Convert.ToString(IsMain).ToUpper() == "YES")
                    {
                        if (ismainflag == 0)
                        {

                            ismainflag = 1;
                        }
                        else if (ismainflag == 1)
                        {
                            ismainflag = 2;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving some BOM information (Only one BOM Main Version can be tagged as 1)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else if (Convert.ToString(IsMain).ToUpper() == "NO") { }
                    else
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving some BOM information (IsMain in BOM section should be 0 or 1)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }

          
                #region StyleBOMsFieldValues
                int Count = 0;
                int versionName1 = 0;
                Double num1 = 0;
                foreach (var styleBOMsFieldvalues in lstStyleBomsIb)
                {
                    forloopcount++;
                    StyleBOM ObjStyleBoms = new StyleBOM();
                    List<FieldValue> styleFieldValuesOp = new List<FieldValue>();
                    var key = Boms.GetStyleBombyStyleId(Convert.ToInt32(styleId));

                    if (ismainflag == 0 && forloopcount == 1)
                    {
                        FieldValue IsMain1 = new FieldValue()
                        {
                            FieldName = "IsMain",
                            Value = 1
                        };
                        styleFieldValuesOp.Add(IsMain1);

                        int bomcreatecount1 = 0;
                    startBomCreate1:;
                        var bomrow1 = key.FirstOrDefault();
                        if (bomrow1 != null && bomrow1.column != null && bomrow1.column.Id != 0 && bomrow1.column.RowVersionText != "" && bomrow1.column.RowVersionText != null)
                        {
                            ObjStyleBoms.Key = bomrow1.column.Id;
                            ObjStyleBoms.RowVersionText = bomrow1.column.RowVersionText;
                        }
                        else
                        {
                            if (bomcreatecount1 < 3)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " (BOM create page: BOM Id and RowVersionText not found)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                bomcreatecount1++;
                                key = Boms.GetStyleBombyStyleId(Convert.ToInt32(styleId));
                                goto startBomCreate1;
                            }
                        }
                    }
                    else
                    {
                        FieldValueInbound StyleIsMainIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "IsMain");
                        var IsMain = StyleIsMainIb == null || string.IsNullOrEmpty(Convert.ToString(StyleIsMainIb.Value)) ? null : StyleIsMainIb.Value;
                        if (Convert.ToString(IsMain).ToUpper() == Convert.ToString("YES"))
                        {
                            IsMAinYes++;
                        }
                        else
                        {
                            if (Convert.ToString(IsMain).ToUpper() == Convert.ToString("NO"))
                            {
                                FieldValue IsMain2 = new FieldValue()
                                {
                                    FieldName = "IsMain",
                                    Value = 0
                                };
                                styleFieldValuesOp.Add(IsMain2);
                                ObjStyleBoms.Key = 0;
                            }
                            //else
                            //{
                            //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style cannot be imported,Error while saving some BOM information (IsMain in BOM section should be 0 or 1)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            //}
                        }
                        if (IsMAinYes < 2)
                        {
                            if (IsMain != null)
                            {
                                if (Convert.ToString(IsMain).ToUpper() == Convert.ToString("NO"))
                                {
                                    FieldValue IsMain2 = new FieldValue()
                                    {
                                        FieldName = "IsMain",
                                        Value = 0
                                    };
                                    styleFieldValuesOp.Add(IsMain2);
                                    ObjStyleBoms.Key = 0;
                                }
                                else if (Convert.ToString(IsMain).ToUpper() == Convert.ToString("YES"))
                                {
                                    FieldValue IsMain1 = new FieldValue()
                                    {
                                        FieldName = "IsMain",
                                        Value = 1
                                    };
                                    styleFieldValuesOp.Add(IsMain1);

                                    int bomcreatecount2 = 0;
                                startBomCreate2:;
                                    var bomrow2 = key.FirstOrDefault();
                                    if (bomrow2 != null && bomrow2.column != null && bomrow2.column.Id != 0 && bomrow2.column.RowVersionText != "" && bomrow2.column.RowVersionText != null)
                                    {
                                        ObjStyleBoms.Key = bomrow2.column.Id;
                                        ObjStyleBoms.RowVersionText = bomrow2.column.RowVersionText;
                                    }
                                    else
                                    {
                                        if (bomcreatecount2 < 3)
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " (BOM create page: BOM Id and RowVersionText not found)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            bomcreatecount2++;
                                            key = Boms.GetStyleBombyStyleId(Convert.ToInt32(styleId));
                                            goto startBomCreate2;
                                        }
                                    }
                                }
                                else
                                {
                                    FieldValue IsMain2 = new FieldValue()
                                    {
                                        FieldName = "IsMain",
                                        Value = 0
                                    };
                                    styleFieldValuesOp.Add(IsMain2);
                                    ObjStyleBoms.Key = 0;
                                }
                            }
                            else
                            {
                                FieldValue IsMain1 = new FieldValue()
                                {
                                    FieldName = "IsMain",
                                    Value = 0
                                };
                                styleFieldValuesOp.Add(IsMain1);
                                ObjStyleBoms.Key = 0;
                            }
                        }
                        else
                        {
                            FieldValue IsMain1 = new FieldValue()
                            {
                                FieldName = "IsMain",
                                Value = 0
                            };
                            styleFieldValuesOp.Add(IsMain1);
                            ObjStyleBoms.Key = 0;
                        }
                    }

                    FieldValue styleStyleId = new FieldValue()
                    {
                        FieldName = "StyleId",
                        Value = Convert.ToString(styleId)
                    };
                    styleFieldValuesOp.Add(styleStyleId);

                    StyleBomlineColorwayMapper stylecolorwayIdmapper = new StyleBomlineColorwayMapper();

                    versionName1++;
                    FieldValueInbound StyleNameIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "Name");
                    if (StyleNameIb == null || String.IsNullOrEmpty(Convert.ToString(StyleNameIb.Value)))
                    {
                        for (int i = 0; i < versionName1; i++)
                        {
                            var VersionName = "VersionName" + versionName1;
                        }
                        FieldValue styleNameIb = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = versionName + " " + versionName1
                        };
                        styleFieldValuesOp.Add(styleNameIb);
                    }
                    else
                    {
                        FieldValue styleNameIb = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = Convert.ToString(StyleNameIb.Value)
                        };
                        styleFieldValuesOp.Add(styleNameIb);
                    }

                    FieldValue styleRowVersionText = new FieldValue()
                    {
                        FieldName = "RowVersionText",
                        Value = ObjStyleBoms.RowVersionText
                    };
                    styleFieldValuesOp.Add(styleRowVersionText);

                    FieldValueInbound styleStatusIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "Status");
                    var varStatus = styleStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleStatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                    if (styleStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleStatusIb.Value)))
                    {
                        FieldValue styleStatus = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID),//Workflow Status Ref Id=5
                        };
                        styleFieldValuesOp.Add(styleStatus);
                    }
                    else if (varStatus == -99999999 || varStatus == null)
                    {
                        //logflag = 1;
                        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Status value is incorrect) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        FieldValue styleStatus = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID),//Workflow Status Ref Id=5
                        };
                        styleFieldValuesOp.Add(styleStatus);
                    }
                    else
                    {
                        FieldValue styleStatus = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = varStatus
                        };
                        styleFieldValuesOp.Add(styleStatus);
                    }

                    //FieldValueInbound IsLockedIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "IsLocked");
                    //var styleIsLockedIb = IsLockedIb == null || string.IsNullOrEmpty(Convert.ToString(IsLockedIb.Value)) ? null : IsLockedIb.Value;
                    //FieldValue styleIsLocked = new FieldValue()
                    //{
                    //    FieldName = "IsLocked",
                    //    Value = styleIsLockedIb
                    //};
                    //styleFieldValuesOp.Add(styleIsLocked);

                    FieldValueInbound VersionNoIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "VersionNo");
                    var styleVersionNo = VersionNoIb == null || string.IsNullOrEmpty(Convert.ToString(VersionNoIb.Value)) ? null : VersionNoIb.Value;
                    FieldValue VersionNo = new FieldValue()
                    {
                        FieldName = "VersionNo",
                        Value = styleVersionNo
                    };
                    styleFieldValuesOp.Add(VersionNo);

                    FieldValueInbound NotesIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "Notes");
                    var styleNotes = NotesIb == null || string.IsNullOrEmpty(Convert.ToString(NotesIb.Value)) ? null : NotesIb.Value;
                    if (styleNotes == null)
                    {
                        FieldValue Note = new FieldValue()
                        {
                            FieldName = "Notes",
                            Value = styleNotes
                        };
                        styleFieldValuesOp.Add(Note);
                    }
                    else
                    {
                        if (styleNotes.ToString().Length > 1024)
                        {
                            FieldValue Note = new FieldValue()
                            {
                                FieldName = "Notes",
                                Value = styleNotes.ToString().Substring(0, 1024)
                            };
                            styleFieldValuesOp.Add(Note);
                        }
                        else
                        {
                            FieldValue Note = new FieldValue()
                            {
                                FieldName = "Notes",
                                Value = styleNotes
                            };
                            styleFieldValuesOp.Add(Note);
                        }
                    }

                    FieldValueInbound BOOVersionIb = styleBOMsFieldvalues.FieldValues.Find(p => p.FieldName == "BOOVersion");
                    var varOperations = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                    if (varOperations == null)
                    {
                        FieldValue BOOVersion = new FieldValue()
                        {
                            FieldName = "BOOVersion",
                            Value = null
                        };
                        styleFieldValuesOp.Add(BOOVersion);
                    }
                    else
                    {
                        int operationidcount = 0;
                    startOperation:;
                        if (varOperations != null && varOperations.column != null && varOperations.column.Id != 0 && varOperations.column.RowVersionText != "" && varOperations.column.RowVersionText != null)
                        {
                            FieldValue StyleBOO = new FieldValue()
                            {
                                FieldName = "StyleBOO",
                                Value = new BomValuesInbound()
                                {
                                    IsMain = varOperations.column.IsMain,
                                    SamTotal = Convert.ToInt32(varOperations.column.SamTotal),
                                    RowVersionText = varOperations.column.RowVersionText,
                                    Name = varOperations.column.Name,
                                    CurrencyId = varOperations.column.CurrencyId,
                                    StyleId = varOperations.column.StyleId,
                                    StatusId = varOperations.column.StatusId,
                                }
                            };
                            styleFieldValuesOp.Add(StyleBOO);

                            FieldValue BOOVersion = new FieldValue()
                            {
                                FieldName = "BOOVersion",
                                Value = varOperations.column.Id
                            };
                            styleFieldValuesOp.Add(BOOVersion);
                        }
                        else
                        {
                            if (operationidcount < 3)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "(In bom line Operations: BOO Id and RowVersionText not found)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                operationidcount++;
                                varOperations = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                goto startOperation;
                            }
                        }
                    }


                    ObjStyleBoms.FieldValues = styleFieldValuesOp;
                    requestPayload.StyleBOMs.Add(ObjStyleBoms);
                    #endregion

                    #region styleSubEntities

                    List<SubEntity> lststyleSubEntityOp = new List<SubEntity>();

                    int Count1 = 0;
                    int Key = 0;
                    int seq = 0;
                    int Quantity = 0;


                    foreach (var stylesub in styleBOMsFieldvalues.SubEntities.FindAll(p => p.SubEntity == "BOMLine"))
                    {
                        List<string> lsterrorBOMLine = new List<string>();

                        List<FieldValue> styleSubentitiesFieldvalues = new List<FieldValue>();
                        SubEntity objstyleSubEntityOp = new SubEntity();
                        objstyleSubEntityOp.key = Convert.ToInt32(Key);
                        objstyleSubEntityOp.subEntity = "BOMLine";

                        FieldValueInbound COMTYPE1 = stylesub.FieldValues.Find(p => p.FieldName == "Component Type");
                        var COMTYPE = COMTYPE1 == null || String.IsNullOrEmpty(Convert.ToString(COMTYPE1.Value)) ? null : COMTYPE1.Value;
                        if (Convert.ToString(COMTYPE).ToUpper() == "STYLE")
                        {
                            COMTYPE = componentTypeBOM.Style;
                        }
                        else if (Convert.ToString(COMTYPE).ToUpper() == "TRIM")
                        {
                            COMTYPE = componentTypeBOM.Trim;
                        }
                        else if (Convert.ToString(COMTYPE).ToUpper() == "MATERIAL")
                        {
                            COMTYPE = componentTypeBOM.Material;
                        }
                        else if (COMTYPE == null || String.IsNullOrEmpty(Convert.ToString(COMTYPE)))
                        {
                            COMTYPE = componenttype;
                        }
                        else
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(ComponentType dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }


                        int num;
                        bool isNum;
                        seq = seq + 10;
                        FieldValueInbound SeqIb = stylesub.FieldValues.Find(p => p.FieldName == "Sequence");
                        SeqIb = null;
                        if (SeqIb == null || string.IsNullOrEmpty(Convert.ToString(SeqIb.Value)))
                        {
                            FieldValue fvSeq = new FieldValue()
                            {
                                FieldName = "Sequence",
                                Value = seq
                            };
                            styleSubentitiesFieldvalues.Add(fvSeq);
                        }
                        else
                        {
                            isNum = Int32.TryParse(Convert.ToString(SeqIb.Value), out num);
                            if (!isNum || Convert.ToDouble(SeqIb.Value) < 0)
                            {
                                //logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + " Error while creating Material Bom Line (Seq value should be positive integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvSeq = new FieldValue()
                                {
                                    FieldName = "Sequence",
                                    Value = Convert.ToInt32(SeqIb.Value)
                                    //Value = seq
                                };
                                styleSubentitiesFieldvalues.Add(fvSeq);
                            }
                        }

                        FieldValueInbound firstCodeIb = stylesub.FieldValues.Find(p => p.FieldName == "Number");
                        var varfirstCode = firstCodeIb == null || string.IsNullOrEmpty(Convert.ToString(firstCodeIb.Value)) ? null : Convert.ToString(firstCodeIb.Value);
                        if (String.IsNullOrEmpty(Convert.ToString(firstCodeIb.Value)))
                        {
                            firstBOMNumber = "";
                        }
                        else
                        {

                            firstBOMNumber = varfirstCode;
                        }

                        #region Material
                        string BOMNumber = "";
                        if (Convert.ToString(COMTYPE).ToUpper() == "MATERIAL".ToUpper())
                        {
                            var Codecheck = stylesub.FieldValues.Find(p => p.FieldName == "Number").Value;
                            if (Codecheck != null)
                            {
                                ODataGetResponseRoot materialResponseData;
                                ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                                                        APIList.ODATA2_MATERIAL_GET,
                                                        AppConfigValues.headers,
                                                        "?$filter= IsDeleted eq 0 and Materialcode eq '" + Codecheck + "'" + "&$expand=MaterialConst($expand=MaterialConstFinish,MaterialConstContent),MaterialSuppliers,Supplier"
                                                        );
                                materialResponseData = apiCallerInsert.GetResponse<ODataGetResponseRoot>();

                                var materialCode = materialResponseData.value.Select(p => p.MaterialCode).FirstOrDefault();
                                if (materialCode != null || !string.IsNullOrEmpty(Convert.ToString(materialCode)))
                                {
                                    //var MaterialData = styleBom_Materailmapper.GetStyleBomMaterialOverviewByCode(materialCode);
                                    //if (MaterialData != null || !string.IsNullOrEmpty(Convert.ToString(MaterialData)))
                                    //{
                                    #region Material Data from PLM if material is available in Material library

                                    //    var IsChemicalWarningcheck = MaterialData.column.IsChemicalWarning;
                                    //    if (IsChemicalWarningcheck == null)
                                    //    {
                                    //        FieldValue IsChemicalWarning = new FieldValue()
                                    //        {
                                    //            FieldName = "IsChemicalWarning",
                                    //            Value = 0
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(IsChemicalWarning);
                                    //    }
                                    //    else
                                    //    {
                                    //        FieldValue IsChemicalWarning = new FieldValue()
                                    //        {
                                    //            FieldName = "IsChemicalWarning",
                                    //            Value = MaterialData.column.IsChemicalWarning
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(IsChemicalWarning);
                                    //    }

                                    //    var notescheck = MaterialData.column.Notes;
                                    //    var notes = notescheck == null || string.IsNullOrEmpty(notescheck) ? null : notescheck;
                                    //    if (notes == null)
                                    //    {
                                    //        FieldValue Note = new FieldValue()
                                    //        {
                                    //            FieldName = "Notes",
                                    //            Value = ""
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(Note);
                                    //    }
                                    //    else
                                    //    {
                                    //        FieldValue Note = new FieldValue()
                                    //        {
                                    //            FieldName = "Notes",
                                    //            Value = notes
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(Note);
                                    //    }

                                    //    var ObjectIdcheck = MaterialData.column.MaterialId;
                                    //    FieldValue ObjectId = new FieldValue()
                                    //    {
                                    //        FieldName = "ObjectId",
                                    //        Value = ObjectIdcheck
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(ObjectId);

                                    //    FieldValue CostIndicator = new FieldValue()
                                    //    {
                                    //        FieldName = "IsCostIndicator",
                                    //        Value = true
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(CostIndicator);

                                    //    FieldValueInbound MainLineIb = stylesub.FieldValues.Find(p => p.FieldName == "Main");
                                    //    if (MainLineIb == null || string.IsNullOrEmpty(Convert.ToString(MainLineIb.Value)))
                                    //    {
                                    //        FieldValue main1 = new FieldValue()
                                    //        {
                                    //            FieldName = "IsMainLine",
                                    //            Value = false
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(main1);
                                    //    }
                                    //    else if (Convert.ToString(MainLineIb.Value).ToUpper() == "YES")
                                    //    {
                                    //        FieldValue main1 = new FieldValue()
                                    //        {
                                    //            FieldName = "IsMainLine",
                                    //            Value = true
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(main1);
                                    //    }
                                    //    else if (Convert.ToString(MainLineIb.Value).ToUpper() == "NO")
                                    //    {
                                    //        FieldValue main1 = new FieldValue()
                                    //        {
                                    //            FieldName = "IsMainLine",
                                    //            Value = false
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(main1);
                                    //    }
                                    //    else
                                    //    {
                                    //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving BOM information(BOMLine in BOM section should be Yes or No)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                    //        FieldValue main1 = new FieldValue()
                                    //        {
                                    //            FieldName = "IsMainLine",
                                    //            Value = false
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(main1);
                                    //    }

                                    //    FieldValue Code = new FieldValue()
                                    //    {
                                    //        FieldName = "Code",
                                    //        Value = MaterialData.column.MaterialCode

                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Code);
                                    //    BOMNumber = MaterialData.column.MaterialCode;

                                    //    FieldValue Name = new FieldValue()
                                    //    {
                                    //        FieldName = "Name",
                                    //        Value = MaterialData.column.MaterialName
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Name);

                                    //    FieldValue Description = new FieldValue()
                                    //    {
                                    //        FieldName = "Description",
                                    //        Value = MaterialData.column.Description
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Description);


                                    //    FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                    //    var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                    //    if (varCompositionIndicator == null)
                                    //    {
                                    //        FieldValue CompositionIndicator = new FieldValue()
                                    //        {
                                    //            FieldName = "IsExportAllowed",
                                    //            Value = false
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //    }
                                    //    else
                                    //    {
                                    //        if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                    //        {
                                    //            FieldValue CompositionIndicator = new FieldValue()
                                    //            {
                                    //                FieldName = "IsExportAllowed",
                                    //                Value = true
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //        }
                                    //        else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                    //        {
                                    //            FieldValue CompositionIndicator = new FieldValue()
                                    //            {
                                    //                FieldName = "IsExportAllowed",
                                    //                Value = false
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //        }
                                    //    }


                                    //    FieldValue ComponentType = new FieldValue()
                                    //    {
                                    //        FieldName = "ComponentType",
                                    //        Value = Convert.ToInt32(componentTypeBOM.Material)
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(ComponentType);

                                    //    FieldValue MainCategory = new FieldValue()
                                    //    {
                                    //        FieldName = "MainCategoryId",
                                    //        Value = MaterialData.column.MainCategoryId
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(MainCategory);

                                    //    FieldValue CategoryGroup = new FieldValue()
                                    //    {
                                    //        FieldName = "ComponentCategoryGroupId",
                                    //        Value = MaterialData.column.CategoryGroupId
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(CategoryGroup);

                                    //    FieldValue Category = new FieldValue()
                                    //    {
                                    //        FieldName = "CategoryId",
                                    //        Value = MaterialData.column.CategoryId
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Category);


                                    //    FieldValue Composition = new FieldValue()
                                    //    {
                                    //        FieldName = "Composition",
                                    //        Value = MaterialData.column.Composition
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Composition);

                                    //    FieldValue styleStatus = new FieldValue()
                                    //    {
                                    //        FieldName = "Status",
                                    //        Value = MaterialData.column.Status
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(styleStatus);

                                    //    int? qtyuom = 0;
                                    //    double matwest = 0;
                                    //    double? matpurchprice = 0;
                                    //    int? matcurr = 0;
                                    //    var materialsupplierdata = MaterialData.column.MaterialSuppliers;
                                    //    if (materialsupplierdata != null)
                                    //    {
                                    //        foreach (var mainsup in materialsupplierdata)
                                    //        {
                                    //            var main = mainsup.IsMain;
                                    //            if (main == 1)
                                    //            {
                                    //                FieldValue Supplier = new FieldValue()
                                    //                {
                                    //                    FieldName = "SupplierId",
                                    //                    Value = MaterialData.column.SupplierId
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(Supplier);


                                    //                FieldValue QuantityUOM = new FieldValue()
                                    //                {
                                    //                    FieldName = "QuantityUOMId",
                                    //                    Value = mainsup.PriceUOMId
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    //                qtyuom = mainsup.PriceUOMId;

                                    //                FieldValue Currency = new FieldValue()
                                    //                {
                                    //                    FieldName = "CurrencyId",
                                    //                    Value = mainsup.PurcCurrId
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(Currency);
                                    //                matcurr = mainsup.PurcCurrId;

                                    //                FieldValue PurchasePrice = new FieldValue()
                                    //                {
                                    //                    FieldName = "PurchasePrice",
                                    //                    Value = mainsup.PurcPrice
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    //                matpurchprice = mainsup.PurcPrice;


                                    //                FieldValue SupplierName = new FieldValue()
                                    //                {
                                    //                    FieldName = "SupplierName",
                                    //                    Value = mainsup.SupplierName
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(SupplierName);


                                    //            }
                                    //        }
                                    //    }


                                    //    FieldValue WastePercent = new FieldValue()
                                    //    {
                                    //        FieldName = "WastePercent",
                                    //        Value = MaterialData.column.WastePercent
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(WastePercent);
                                    //    matwest = MaterialData.column.WastePercent;

                                    //    FieldValue Placement = new FieldValue()
                                    //    {
                                    //        FieldName = "Placement",
                                    //        Value = MaterialData.column.MaterialConst.Placement
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Placement);

                                    //    FieldValue FreeFieldCert = new FieldValue()
                                    //    {
                                    //        FieldName = "FreeFieldCert",
                                    //        Value = MaterialData.column.FreeFieldCert
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(FreeFieldCert);


                                    //    #region not material library part in bom line 

                                    //    if (matwest == 0 || matwest == null)
                                    //    {
                                    //        FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                    //        if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                    //        {
                                    //            FieldValue WastePercentot = new FieldValue()
                                    //            {
                                    //                FieldName = "WastePercent",
                                    //                Value = 0.00
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(WastePercentot);
                                    //        }
                                    //        else
                                    //        {
                                    //            isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                    //            if (!isNum)
                                    //            {
                                    //                logflag = 1;
                                    //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            }
                                    //            else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                    //            {
                                    //                logflag = 1;
                                    //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            }
                                    //            else
                                    //            {
                                    //                var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                    //                if (Convert.ToDouble(WastePercentIb1) >= 101)
                                    //                {
                                    //                    logflag = 1;
                                    //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //                }
                                    //                else
                                    //                {
                                    //                    FieldValue WastePercentot = new FieldValue()
                                    //                    {
                                    //                        FieldName = "WastePercent",
                                    //                        Value = Convert.ToDouble(WastePercentIb.Value)
                                    //                    };
                                    //                    styleSubentitiesFieldvalues.Add(WastePercentot);
                                    //                }
                                    //            }
                                    //        }
                                    //    }



                                    //    FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                    //    var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                    //    if (varPart == -99999999)
                                    //    {
                                    //        logflag = 1;
                                    //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //    }
                                    //    else
                                    //    {
                                    //        FieldValue Part = new FieldValue()
                                    //        {
                                    //            FieldName = "Part",
                                    //            Value = varPart
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(Part);
                                    //    }


                                    //    FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    //    if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    //    {
                                    //        FieldValue Quantity1 = new FieldValue()
                                    //        {
                                    //            FieldName = "Quantity",
                                    //            Value = 0.00
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(Quantity1);
                                    //    }
                                    //    else
                                    //    {
                                    //        isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                    //        decimal value;
                                    //        if (!isNum)
                                    //        {
                                    //            logflag = 1;
                                    //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //        }
                                    //        if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                    //        {
                                    //            if (value < 0)
                                    //            {
                                    //                logflag = 1;
                                    //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            }
                                    //            else
                                    //            {
                                    //                FieldValue Quantity1 = new FieldValue()
                                    //                {
                                    //                    FieldName = "Quantity",
                                    //                    Value = value
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(Quantity1);
                                    //            }
                                    //        }
                                    //        else
                                    //        {
                                    //            FieldValue Quantity1 = new FieldValue()
                                    //            {
                                    //                FieldName = "Quantity",
                                    //                Value = Convert.ToDouble(QuantityIb.Value)
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(Quantity1);
                                    //        }
                                    //    }

                                    //    FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                    //    var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                    //    if (varBOMLineStatus == -99999999)
                                    //    {
                                    //        logflag = 1;
                                    //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //        FieldValue BOMLineStatus = new FieldValue()
                                    //        {
                                    //            FieldName = "BOMLineStatus",
                                    //            Value = null
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    //    }
                                    //    else
                                    //    {
                                    //        FieldValue BOMLineStatus = new FieldValue()
                                    //        {
                                    //            FieldName = "BOMLineStatus",
                                    //            Value = varBOMLineStatus
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    //    }


                                    //    FieldValue FromLibrary = new FieldValue()
                                    //    {
                                    //        FieldName = "FromLibrary",
                                    //        Value = 1
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(FromLibrary);

                                    //    FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                    //    var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                    //    if (varOperation == null)
                                    //    {
                                    //        FieldValue Operation = new FieldValue()
                                    //        {
                                    //            FieldName = "BOLOperationId",
                                    //            Value = null
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(Operation);
                                    //    }
                                    //    else
                                    //    {
                                    //        var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                    //        if (styleid == null)
                                    //        {
                                    //            FieldValue Operation = new FieldValue()
                                    //            {
                                    //                FieldName = "BOLOperationId",
                                    //                Value = null
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(Operation);
                                    //        }
                                    //        else
                                    //        {
                                    //            FieldValue Operation = new FieldValue()
                                    //            {
                                    //                FieldName = "BOLOperationId",
                                    //                Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(Operation);
                                    //        }
                                    //    }

                                    //    // checking from material library 

                                    //    if (qtyuom == 0 || qtyuom == null)
                                    //    {
                                    //        FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                    //        var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                    //        if (varQuantityUOM == -99999999)
                                    //        {
                                    //            logflag = 1;
                                    //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            FieldValue QuantityUOM = new FieldValue()
                                    //            {
                                    //                FieldName = "QuantityUOMId",
                                    //                Value = null
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                    //        }
                                    //        else
                                    //        {
                                    //            FieldValue QuantityUOM = new FieldValue()
                                    //            {
                                    //                FieldName = "QuantityUOMId",
                                    //                Value = varQuantityUOM
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    //        }
                                    //    }



                                    //    FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                    //    if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                    //    {
                                    //        FieldValue CostPrice = new FieldValue()
                                    //        {
                                    //            FieldName = "CostPrice",
                                    //            Value = 0.00
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(CostPrice);
                                    //    }
                                    //    else
                                    //    {
                                    //        isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                    //        if (!isNum)
                                    //        {
                                    //            logflag = 1;
                                    //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //        }
                                    //        else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                    //        {
                                    //            logflag = 1;
                                    //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //        }
                                    //        else
                                    //        {
                                    //            FieldValue CostPrice = new FieldValue()
                                    //            {
                                    //                FieldName = "CostPrice",
                                    //                Value = Convert.ToDouble(CostPriceIb.Value)
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(CostPrice);
                                    //        }
                                    //    }

                                    //    if (matpurchprice == 0 || matpurchprice == null)
                                    //    {
                                    //        FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                    //        if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                    //        {
                                    //            FieldValue PurchasePrice = new FieldValue()
                                    //            {
                                    //                FieldName = "PurchasePrice",
                                    //                Value = 0.00
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    //        }
                                    //        else
                                    //        {
                                    //            isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                    //            if (!isNum)
                                    //            {
                                    //                logflag = 1;
                                    //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            }
                                    //            else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                    //            {
                                    //                logflag = 1;
                                    //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //            }
                                    //            else
                                    //            {
                                    //                FieldValue PurchasePrice = new FieldValue()
                                    //                {
                                    //                    FieldName = "PurchasePrice",
                                    //                    Value = Convert.ToDouble(PurchasePriceIb.Value)
                                    //                };
                                    //                styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    //            }
                                    //        }
                                    //    }


                                    //    FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                    //    var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                    //    FieldValue Construction = new FieldValue()
                                    //    {
                                    //        FieldName = "ConstructionId",
                                    //        Value = varConstruction
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(Construction);

                                    //    if (matcurr == 0 || matcurr == null)
                                    //    {
                                    //        FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                    //        var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                    //        if (varCurrency == -99999999)
                                    //        {
                                    //            logflag = 1;
                                    //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Currency dropdown value is incorrect) material. " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                    //        }
                                    //        else
                                    //        {
                                    //            FieldValue Currency = new FieldValue()
                                    //            {
                                    //                FieldName = "CurrencyId",
                                    //                Value = varCurrency
                                    //            };
                                    //            styleSubentitiesFieldvalues.Add(Currency);
                                    //        }
                                    //    }
                                    //    #endregion
                                    #endregion
                                    //}
                                    #region Material Data from PLM if material is available in Material library
                                    var IsChemicalWarningcheck = materialResponseData.value.Select(p => p.IsChemicalWarning).FirstOrDefault();
                                    if (IsChemicalWarningcheck == null)
                                    {
                                        FieldValue IsChemicalWarning = new FieldValue()
                                        {
                                            FieldName = "IsChemicalWarning",
                                            Value = 0
                                        };
                                        styleSubentitiesFieldvalues.Add(IsChemicalWarning);
                                    }
                                    else
                                    {
                                        FieldValue IsChemicalWarning = new FieldValue()
                                        {
                                            FieldName = "IsChemicalWarning",
                                            Value = materialResponseData.value.Select(p => p.IsChemicalWarning).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(IsChemicalWarning);
                                    }



                                    var ObjectIdcheck = materialResponseData.value.Select(p => p.MaterialId).FirstOrDefault();
                                    FieldValue ObjectId = new FieldValue()
                                    {
                                        FieldName = "ObjectId",
                                        Value = ObjectIdcheck
                                    };
                                    styleSubentitiesFieldvalues.Add(ObjectId);

                                    FieldValue CostIndicator = new FieldValue()
                                    {
                                        FieldName = "IsCostIndicator",
                                        Value = true
                                    };
                                    styleSubentitiesFieldvalues.Add(CostIndicator);

                                    FieldValueInbound MainLineIb = stylesub.FieldValues.Find(p => p.FieldName == "Main");
                                    if (MainLineIb == null || string.IsNullOrEmpty(Convert.ToString(MainLineIb.Value)))
                                    {
                                        FieldValue main1 = new FieldValue()
                                        {
                                            FieldName = "IsMainLine",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(main1);
                                    }
                                    else if (Convert.ToString(MainLineIb.Value).ToUpper() == "YES")
                                    {
                                        FieldValue main1 = new FieldValue()
                                        {
                                            FieldName = "IsMainLine",
                                            Value = true
                                        };
                                        styleSubentitiesFieldvalues.Add(main1);
                                    }
                                    else if (Convert.ToString(MainLineIb.Value).ToUpper() == "NO")
                                    {
                                        FieldValue main1 = new FieldValue()
                                        {
                                            FieldName = "IsMainLine",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(main1);
                                    }
                                    else
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving BOM information(BOMLine in BOM section should be Yes or No)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        FieldValue main1 = new FieldValue()
                                        {
                                            FieldName = "IsMainLine",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(main1);
                                    }

                                    FieldValue Code = new FieldValue()
                                    {
                                        FieldName = "Code",
                                        Value = materialResponseData.value.Select(p => p.MaterialCode).FirstOrDefault()

                                    };
                                    styleSubentitiesFieldvalues.Add(Code);
                                    BOMNumber = materialResponseData.value.Select(p => p.MaterialCode).FirstOrDefault();

                                    FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                    var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                    if (varCompositionIndicator == null)
                                    {
                                        FieldValue CompositionIndicator = new FieldValue()
                                        {
                                            FieldName = "IsExportAllowed",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    }
                                    else
                                    {
                                        if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                        {
                                            FieldValue CompositionIndicator = new FieldValue()
                                            {
                                                FieldName = "IsExportAllowed",
                                                Value = true
                                            };
                                            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        }
                                        else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                        {
                                            FieldValue CompositionIndicator = new FieldValue()
                                            {
                                                FieldName = "IsExportAllowed",
                                                Value = false
                                            };
                                            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        }
                                    }

                                    FieldValue ComponentType = new FieldValue()
                                    {
                                        FieldName = "ComponentType",
                                        Value = Convert.ToInt32(componentTypeBOM.Material)
                                    };
                                    styleSubentitiesFieldvalues.Add(ComponentType);

                                    FieldValue MainCategory = new FieldValue()
                                    {
                                        FieldName = "MainCategoryId",
                                        Value = materialResponseData.value.Select(p => p.MainCategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(MainCategory);

                                    FieldValue CategoryGroup = new FieldValue()
                                    {
                                        FieldName = "ComponentCategoryGroupId",
                                        Value = materialResponseData.value.Select(p => p.CategoryGroupId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(CategoryGroup);

                                    FieldValue Category = new FieldValue()
                                    {
                                        FieldName = "CategoryId",
                                        Value = materialResponseData.value.Select(p => p.CategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(Category);

                                    var matcont = materialResponseData.value.Select(p => p.MaterialConst).ToList();
                                    if (matcont != null)
                                    {
                                        List<string> Listallcomp = new List<string>();
                                        foreach (var datamatcomp in matcont)
                                        {
                                            foreach (var perc in datamatcomp)
                                            {
                                                if (perc.MaterialConstContent != null)
                                                {
                                                    var c1 = perc.MaterialConstContent.Select(p => p.ContPercent1).FirstOrDefault();
                                                    if (c1 != null && c1 != 0)
                                                    {
                                                        var comp1 = perc.MaterialConstContent.Select(x => x.GLContentTypeId1).FirstOrDefault();
                                                        var comp1data = glMapper.GetByID(Convert.ToInt32(comp1), 11).Name;//Component Type Ref Id=11

                                                        var layer1 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer1data = layer1 == null || string.IsNullOrEmpty(Convert.ToString(layer1)) ? null : glMapper.GetByID(Convert.ToInt32(layer1), 130).Name;//Layer Ref Id=130
                                                        if (layer1data != null)
                                                        {
                                                            Listallcomp.Add(c1 + "% " + comp1data + layer1data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c1 + "% " + comp1data);
                                                        }

                                                    }

                                                    var c2 = perc.MaterialConstContent.Select(p => p.ContPercent2).FirstOrDefault();
                                                    if (c2 != null && c2 != 0)
                                                    {
                                                        var comp2 = perc.MaterialConstContent.Select(x => x.GLContentTypeId2).FirstOrDefault();
                                                        var comp2data = glMapper.GetByID(Convert.ToInt32(comp2), 11).Name;//Component Type Ref Id=11

                                                        var layer2 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer2data = layer2 == null || string.IsNullOrEmpty(Convert.ToString(layer2)) ? null : glMapper.GetByID(Convert.ToInt32(layer2), 130).Name;//Layer Ref Id=130
                                                        if (layer2data != null)
                                                        {
                                                            Listallcomp.Add(c2 + "% " + comp2data + layer2data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c2 + "% " + comp2data);
                                                        }
                                                    }

                                                    var c3 = perc.MaterialConstContent.Select(p => p.ContPercent3).FirstOrDefault();
                                                    if (c3 != null && c3 != 0)
                                                    {
                                                        var comp3 = perc.MaterialConstContent.Select(x => x.GLContentTypeId3).FirstOrDefault();
                                                        var comp3data = glMapper.GetByID(Convert.ToInt32(comp3), 11).Name;//Component Type Ref Id=11

                                                        var layer3 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer3data = layer3 == null || string.IsNullOrEmpty(Convert.ToString(layer3)) ? null : glMapper.GetByID(Convert.ToInt32(layer3), 130).Name;//Layer Ref Id=130
                                                        if (layer3data != null)
                                                        {
                                                            Listallcomp.Add(c3 + "% " + comp3data + layer3data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c3 + "% " + comp3data);
                                                        }

                                                    }

                                                    var c4 = perc.MaterialConstContent.Select(p => p.ContPercent4).FirstOrDefault();
                                                    if (c4 != null && c4 != 0)
                                                    {
                                                        var comp4 = perc.MaterialConstContent.Select(x => x.GLContentTypeId4).FirstOrDefault();
                                                        var comp4data = glMapper.GetByID(Convert.ToInt32(comp4), 11).Name;//Component Type Ref Id=11

                                                        var layer4 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer4data = layer4 == null || string.IsNullOrEmpty(Convert.ToString(layer4)) ? null : glMapper.GetByID(Convert.ToInt32(layer4), 130).Name;//Layer Ref Id=130
                                                        if (layer4data != null)
                                                        {
                                                            Listallcomp.Add(c4 + "% " + comp4data + layer4data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c4 + "% " + comp4data);

                                                        }
                                                    }

                                                    var c5 = perc.MaterialConstContent.Select(p => p.ContPercent5).FirstOrDefault();
                                                    if (c5 != null && c5 != 0)
                                                    {
                                                        var comp5 = perc.MaterialConstContent.Select(x => x.GLContentTypeId5).FirstOrDefault();
                                                        var comp5data = glMapper.GetByID(Convert.ToInt32(comp5), 11).Name;//Component Type Ref Id=11

                                                        var layer5 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer5data = layer5 == null || string.IsNullOrEmpty(Convert.ToString(layer5)) ? null : glMapper.GetByID(Convert.ToInt32(layer5), 130).Name;//Layer Ref Id=130
                                                        if (layer5data != null)
                                                        {
                                                            Listallcomp.Add(c5 + "% " + comp5data + layer5data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c5 + "% " + comp5data);
                                                        }
                                                    }

                                                    var c6 = perc.MaterialConstContent.Select(p => p.ContPercent6).FirstOrDefault();
                                                    if (c6 != null && c6 != 0)
                                                    {
                                                        var comp6 = perc.MaterialConstContent.Select(x => x.GLContentTypeId6).FirstOrDefault();
                                                        var comp6data = glMapper.GetByID(Convert.ToInt32(comp6), 11).Name;//Component Type Ref Id=11

                                                        var layer6 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer6data = layer6 == null || string.IsNullOrEmpty(Convert.ToString(layer6)) ? null : glMapper.GetByID(Convert.ToInt32(layer6), 130).Name;//Layer Ref Id=130
                                                        if (layer6data != null)
                                                        {
                                                            Listallcomp.Add(c6 + "% " + comp6data + layer6data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c6 + "% " + comp6data);
                                                        }
                                                    }

                                                    var c7 = perc.MaterialConstContent.Select(p => p.ContPercent7).FirstOrDefault();
                                                    if (c7 != null && c7 != 0)
                                                    {
                                                        var comp7 = perc.MaterialConstContent.Select(x => x.GLContentTypeId7).FirstOrDefault();
                                                        var comp7data = glMapper.GetByID(Convert.ToInt32(comp7), 11).Name;//Component Type Ref Id=11

                                                        var layer7 = perc.MaterialConstContent.Select(x => x.GLLayerId1).FirstOrDefault();
                                                        var layer7data = layer7 == null || string.IsNullOrEmpty(Convert.ToString(layer7)) ? null : glMapper.GetByID(Convert.ToInt32(layer7), 130).Name;//Layer Ref Id=130
                                                        if (layer7data != null)
                                                        {
                                                            Listallcomp.Add(c7 + "% " + comp7data + layer7data);
                                                        }
                                                        else
                                                        {
                                                            Listallcomp.Add(c7 + "% " + comp7data);
                                                        }
                                                    }
                                                }
                                            }

                                            if (Listallcomp != null)
                                            {
                                                FieldValue Composition = new FieldValue()
                                                {
                                                    FieldName = "Composition",
                                                    Value = string.Join(",", Listallcomp)
                                                };
                                                styleSubentitiesFieldvalues.Add(Composition);
                                            }


                                            var matplacments = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                            var materialplacment = matplacments.Value == null || string.IsNullOrEmpty(Convert.ToString(matplacments.Value)) ? null : matplacments.Value;
                                            if (materialplacment == null)
                                            {
                                                FieldValue Placement = new FieldValue()
                                                {
                                                    FieldName = "Placement",
                                                    Value = datamatcomp.Select(p => p.Placement).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(Placement);
                                            }
                                            else
                                            {
                                                FieldValue Placement = new FieldValue()
                                                {
                                                    FieldName = "Placement",
                                                    Value = materialplacment
                                                };
                                                styleSubentitiesFieldvalues.Add(Placement);
                                            }
                                        }
                                    }


                                    FieldValue styleStatus = new FieldValue()
                                    {
                                        FieldName = "Status",
                                        Value = materialResponseData.value.Select(p => p.Status).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(styleStatus);


                                    var materialsupplierdata = materialResponseData.value.Select(p => p.MaterialSuppliers).ToList();
                                    if (materialsupplierdata != null)
                                    {
                                        foreach (var mainsup in materialsupplierdata)
                                        {
                                            //var main = mainsup.Select(p=>.IsMain);
                                            //if (main == 1)
                                            //{
                                            if (mainsup.Count > 0)
                                            {
                                                var suppid = mainsup.Select(p => p.SupplierId).FirstOrDefault();
                                                FieldValue Supplier = new FieldValue()
                                                {
                                                    FieldName = "SupplierId",
                                                    Value = suppid == 0 || String.IsNullOrEmpty(Convert.ToString(suppid)) ? null : Convert.ToString(suppid)
                                                };
                                                styleSubentitiesFieldvalues.Add(Supplier);

                                                //qtyuom = mainsup.Select(p => p.PriceUOMId).FirstOrDefault();
                                                #region fetching data from json if not perent then fetching from library 
                                                FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                                var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                                if (varQuantityUOM == -99999999)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    FieldValue QuantityUOM = new FieldValue()
                                                    {
                                                        FieldName = "QuantityUOMId",
                                                        Value = null
                                                    };
                                                    styleSubentitiesFieldvalues.Add(QuantityUOM);

                                                }
                                                else if (varQuantityUOM == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)))
                                                {
                                                    FieldValue QuantityUOM = new FieldValue()
                                                    {
                                                        FieldName = "QuantityUOMId",
                                                        Value = mainsup.Select(p => p.PriceUOMId).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(QuantityUOM);
                                                }
                                                else
                                                {
                                                    FieldValue QuantityUOM = new FieldValue()
                                                    {
                                                        FieldName = "QuantityUOMId",
                                                        Value = varQuantityUOM
                                                    };
                                                    styleSubentitiesFieldvalues.Add(QuantityUOM);
                                                }

                                                //matcurr = mainsup.Select(p => p.PurcCurrId).FirstOrDefault();

                                                //FieldValue PurchasePrice = new FieldValue()
                                                //{
                                                //    FieldName = "PurchasePrice",
                                                //    Value = mainsup.Select(p => p.PurcPrice).FirstOrDefault()
                                                //};
                                                //styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                //matpurchprice = mainsup.Select(p => p.PurcPrice).FirstOrDefault();

                                                FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                                if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                                {
                                                    FieldValue PurchasePrice = new FieldValue()
                                                    {
                                                        FieldName = "PurchasePrice",
                                                        Value = mainsup.Select(p => p.PurcPrice).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                }
                                                else
                                                {
                                                    isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                                    if (!isNum)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else
                                                    {
                                                        FieldValue PurchasePrice = new FieldValue()
                                                        {
                                                            FieldName = "PurchasePrice",
                                                            Value = Convert.ToDouble(PurchasePriceIb.Value)
                                                        };
                                                        styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                    }
                                                }

                                                FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                                var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                                if (varCurrency == -99999999)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Currency dropdown value is incorrect) material. " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                                }
                                                else if (CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)))
                                                {
                                                    FieldValue Currency = new FieldValue()
                                                    {
                                                        FieldName = "CurrencyId",
                                                        Value = mainsup.Select(p => p.PurcCurrId).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Currency);
                                                }
                                                else
                                                {
                                                    FieldValue Currency = new FieldValue()
                                                    {
                                                        FieldName = "CurrencyId",
                                                        Value = varCurrency
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Currency);
                                                }
                                                #endregion

                                                FieldValue SupplierName = new FieldValue()
                                                {
                                                    FieldName = "SupplierName",
                                                    Value = mainsup.Select(p => p.Name).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(SupplierName);
                                                //Changes done by Vinay on 22122023
                                                FieldValue SupplierCode = new FieldValue()
                                                {
                                                    FieldName = "SupplierCode",
                                                    Value = mainsup.Select(p => p.Code).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(SupplierCode);
                                                //Changes done by Vinay on 22122023
                                            }

                                        }
                                    }


                                    #region fetching data from json if not perent then fetching from library 

                                    FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    {
                                        FieldValue Quantity1 = new FieldValue()
                                        {
                                            FieldName = "Quantity",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(Quantity1);
                                    }

                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                        decimal value;
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                        {
                                            if (value < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = value
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                        else
                                        {
                                            if (logflag == 1)
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = Convert.ToDouble(QuantityIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                    }



                                    FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                    if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                    {
                                        FieldValue WastePercentot = new FieldValue()
                                        {
                                            FieldName = "WastePercent",
                                            Value = materialResponseData.value.Select(p => p.WastePercent).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(WastePercentot);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                            if (Convert.ToDouble(WastePercentIb1) >= 101)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue WastePercentot = new FieldValue()
                                                {
                                                    FieldName = "WastePercent",
                                                    Value = Convert.ToDouble(WastePercentIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(WastePercentot);
                                            }
                                        }
                                    }
                                    var Qnt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                    var Wst = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WastePercent").Select(p => p.Value).FirstOrDefault();

                                    var quentity = Convert.ToDouble(Wst);
                                    var Wasteper = Convert.ToDouble(Qnt);

                                    if (Qnt != null && Wst != null)
                                    {

                                        FieldValue WasteQty = new FieldValue()
                                        {
                                            FieldName = "WasteQty",

                                            Value = ((quentity / 100) * Wasteper)

                                        };

                                        styleSubentitiesFieldvalues.Add(WasteQty);
                                    }


                                    // var Qunty = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                    var WasteQunt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WasteQty").Select(p => p.Value).FirstOrDefault();

                                    var QUNTITY = Convert.ToDouble(Qnt);
                                    var WasteQnt = Convert.ToDouble(WasteQunt);


                                    if (QUNTITY != null && WasteQnt != null)
                                    {
                                        FieldValue GrossQuantity = new FieldValue()
                                        {
                                            FieldName = "GrossQuantity",

                                            Value = QUNTITY + WasteQnt

                                        };
                                        styleSubentitiesFieldvalues.Add(GrossQuantity);

                                    }



                                    #endregion

                                    FieldValue FreeFieldCert = new FieldValue()
                                    {
                                        FieldName = "FreeFieldCert",
                                        Value = materialResponseData.value.Select(p => p.FreeFieldCert).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(FreeFieldCert);


                                    #region not material library part in bom line (Fetching data from json)

                                    var matname = stylesub.FieldValues.Find(p => p.FieldName == "Name");
                                    if (matname == null || string.IsNullOrEmpty(Convert.ToString(matname.Value)))
                                    {
                                        FieldValue Name = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = materialResponseData.value.Select(p => p.MaterialName).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Name);
                                    }
                                    else
                                    {
                                        FieldValue Name = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = matname.Value
                                        };
                                        styleSubentitiesFieldvalues.Add(Name);
                                    }

                                    var matdesc = stylesub.FieldValues.Find(p => p.FieldName == "Description");
                                    if (matdesc == null || string.IsNullOrEmpty(Convert.ToString(matdesc.Value)))
                                    {
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = materialResponseData.value.Select(p => p.Description).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);
                                    }
                                    else
                                    {
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = matdesc.Value

                                        };
                                        styleSubentitiesFieldvalues.Add(Description);
                                    }

                                    var notescheck = stylesub.FieldValues.Find(p => p.FieldName == "Notes");
                                    var notes = notescheck.Value == null || string.IsNullOrEmpty(Convert.ToString(notescheck.Value)) ? null : notescheck.Value;
                                    if (notes == null)
                                    {
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = materialResponseData.value.Select(p => p.Notes).First()
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);
                                    }
                                    else
                                    {
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = notes
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);
                                    }





                                    FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                    var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                    if (varPart == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue Part = new FieldValue()
                                        {
                                            FieldName = "Part",
                                            Value = varPart
                                        };
                                        styleSubentitiesFieldvalues.Add(Part);
                                    }





                                    FieldValueInbound WeightUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight UOM");
                                    var varWeightUOM = WeightUOMIb == null || string.IsNullOrEmpty(Convert.ToString(WeightUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(WeightUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                    if (varWeightUOM == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        FieldValue QuantityUOM = new FieldValue()
                                        {
                                            FieldName = "WeightUOMId",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM);

                                    }
                                    else
                                    {
                                        FieldValue QuantityUOM = new FieldValue()
                                        {
                                            FieldName = "WeightUOMId",
                                            Value = varWeightUOM
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    }



                                    FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                    var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                    if (varBOMLineStatus == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        FieldValue BOMLineStatus = new FieldValue()
                                        {
                                            FieldName = "BOMLineStatus",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    }
                                    else
                                    {
                                        FieldValue BOMLineStatus = new FieldValue()
                                        {
                                            FieldName = "BOMLineStatus",
                                            Value = varBOMLineStatus
                                        };
                                        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    }


                                    FieldValue FromLibrary = new FieldValue()
                                    {
                                        FieldName = "FromLibrary",
                                        Value = 1
                                    };
                                    styleSubentitiesFieldvalues.Add(FromLibrary);

                                    FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                    var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                    if (varOperation == null)
                                    {
                                        FieldValue Operation = new FieldValue()
                                        {
                                            FieldName = "BOLOperationId",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(Operation);
                                    }
                                    else
                                    {
                                        var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                        if (styleid == null)
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                        else
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                    }


                                    FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                    if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                    {
                                        FieldValue CostPrice = new FieldValue()
                                        {
                                            FieldName = "CostPrice",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(CostPrice);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue CostPrice = new FieldValue()
                                            {
                                                FieldName = "CostPrice",
                                                Value = Convert.ToDouble(CostPriceIb.Value)
                                            };
                                            styleSubentitiesFieldvalues.Add(CostPrice);
                                        }
                                    }


                                    FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                    var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                    FieldValue Construction = new FieldValue()
                                    {
                                        FieldName = "ConstructionId",
                                        Value = varConstruction
                                    };
                                    styleSubentitiesFieldvalues.Add(Construction);


                                    #endregion Material Data from PLM if material is available in Material library
                                    #endregion
                                }
                                else
                                {
                                    if (StyleBomlinkedStatus.ToUpper() == "YES")
                                    {
                                        #region Material Data from Json
                                        FieldValueInbound CodeIb = stylesub.FieldValues.Find(p => p.FieldName == "Number");

                                        var varCode = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : Convert.ToString(CodeIb.Value);
                                        if (String.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                                        {
                                            FieldValue Code = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = ""
                                            };
                                            styleSubentitiesFieldvalues.Add(Code);
                                        }
                                        else
                                        {
                                            FieldValue Code = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = varCode
                                            };
                                            styleSubentitiesFieldvalues.Add(Code);
                                            BOMNumber = varCode;
                                        }


                                        FieldValueInbound CostIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Indicator");
                                        var varCostIndicator = CostIndicatorIb == null || string.IsNullOrEmpty(Convert.ToString(CostIndicatorIb.Value)) ? null : CostIndicatorIb.Value;
                                        if (Convert.ToString(varCostIndicator).ToUpper() == "YES")
                                        {
                                            FieldValue CostIndicator = new FieldValue()
                                            {
                                                FieldName = "IsCostIndicator",
                                                Value = CostIndicatorTypeBOM.True
                                            };
                                            styleSubentitiesFieldvalues.Add(CostIndicator);
                                        }
                                        else
                                        {
                                            FieldValue CostIndicator = new FieldValue()
                                            {
                                                FieldName = "IsCostIndicator",
                                                Value = CostIndicatorTypeBOM.False
                                            };
                                            styleSubentitiesFieldvalues.Add(CostIndicator);

                                        }


                                        FieldValueInbound MainLineIb = stylesub.FieldValues.Find(p => p.FieldName == "Main");
                                        if (MainLineIb == null || string.IsNullOrEmpty(Convert.ToString(MainLineIb.Value)))
                                        {
                                            FieldValue main1 = new FieldValue()
                                            {
                                                FieldName = "IsMainLine",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(main1);
                                        }
                                        else if (Convert.ToString(MainLineIb.Value).ToUpper() == "YES")
                                        {
                                            FieldValue main1 = new FieldValue()
                                            {
                                                FieldName = "IsMainLine",
                                                Value = true
                                            };
                                            styleSubentitiesFieldvalues.Add(main1);
                                        }
                                        else if (Convert.ToString(MainLineIb.Value).ToUpper() == "NO")
                                        {
                                            FieldValue main1 = new FieldValue()
                                            {
                                                FieldName = "IsMainLine",
                                                Value = false
                                            };
                                            styleSubentitiesFieldvalues.Add(main1);
                                        }
                                        else
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving BOM information(BOMLine in BOM section should be Yes or No)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                            FieldValue main1 = new FieldValue()
                                            {
                                                FieldName = "IsMainLine",
                                                Value = false
                                            };
                                            styleSubentitiesFieldvalues.Add(main1);
                                        }



                                        FieldValueInbound NameIb = stylesub.FieldValues.Find(p => p.FieldName == "Name");
                                        if (String.IsNullOrEmpty(Convert.ToString(NameIb.Value)))
                                        {
                                            if (!String.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                                            {
                                                FieldValue Name = new FieldValue()
                                                {
                                                    FieldName = "Name",
                                                    Value = CodeIb.Value
                                                };
                                                styleSubentitiesFieldvalues.Add(Name);
                                            }
                                            else
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Name cannot be blank in BOM LINE)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }
                                        else
                                        {
                                            FieldValue Name = new FieldValue()
                                            {
                                                FieldName = "Name",
                                                Value = NameIb.Value
                                            };
                                            styleSubentitiesFieldvalues.Add(Name);
                                        }

                                        FieldValueInbound DescriptionIb = stylesub.FieldValues.Find(p => p.FieldName == "Description");
                                        var varDescription = DescriptionIb == null || String.IsNullOrEmpty(Convert.ToString(DescriptionIb.Value)) ? null : DescriptionIb.Value;
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = varDescription
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);


                                        FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                        var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                        if (varCompositionIndicator == null)
                                        {
                                            FieldValue CompositionIndicator = new FieldValue()
                                            {
                                                FieldName = "IsExportAllowed",
                                                Value = false
                                            };
                                            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        }
                                        else
                                        {
                                            if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                            {
                                                FieldValue CompositionIndicator = new FieldValue()
                                                {
                                                    FieldName = "IsExportAllowed",
                                                    Value = true
                                                };
                                                styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                            }
                                            else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                            {
                                                FieldValue CompositionIndicator = new FieldValue()
                                                {
                                                    FieldName = "IsExportAllowed",
                                                    Value = false
                                                };
                                                styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                            }
                                        }


                                        FieldValueInbound Notes = stylesub.FieldValues.Find(p => p.FieldName == "Notes");
                                        var varNotes = Notes == null || string.IsNullOrEmpty(Convert.ToString(Notes.Value)) ? null : Notes.Value;
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = varNotes
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);


                                        FieldValueInbound ComponentTypeIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Component Type");
                                        var ComponentTypeIb = ComponentTypeIb1 == null || String.IsNullOrEmpty(Convert.ToString(ComponentTypeIb1.Value)) ? null : ComponentTypeIb1.Value;
                                        if (Convert.ToString(ComponentTypeIb) == "Material")
                                        {
                                            FieldValue ComponentType = new FieldValue()
                                            {
                                                FieldName = "ComponentType",
                                                Value = Convert.ToInt32(componentTypeBOM.Material)
                                            };
                                            styleSubentitiesFieldvalues.Add(ComponentType);
                                        }
                                        else
                                        {
                                            FieldValue ComponentType = new FieldValue()
                                            {
                                                FieldName = "ComponentType",
                                                Value = 1
                                            };
                                            styleSubentitiesFieldvalues.Add(ComponentType);
                                        }

                                        FieldValueInbound MainCategoryIb = stylesub.FieldValues.Find(p => p.FieldName == "Main Category");
                                        var varMainCategory = MainCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(MainCategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MainCategoryIb.Value), 70).ID);//Material Main Category Ref Id=70
                                        if (varMainCategory == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(MainCategory dropdown value is incorrect)material. " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        else
                                        {
                                            FieldValue MainCategory = new FieldValue()
                                            {
                                                FieldName = "MainCategoryId",
                                                Value = varMainCategory
                                            };
                                            styleSubentitiesFieldvalues.Add(MainCategory);
                                        }

                                        FieldValueInbound CategoryGroupIb = stylesub.FieldValues.Find(p => p.FieldName == "Category Group");
                                        var varCategoryGroup = CategoryGroupIb == null || string.IsNullOrEmpty(Convert.ToString(CategoryGroupIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CategoryGroupIb.Value), 71).ID);//Material Category Group Ref Id=71
                                        if (varCategoryGroup == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "(CategoryGroup dropdown value is incorrect) material. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue CategoryGroup = new FieldValue()
                                            {
                                                FieldName = "ComponentCategoryGroupId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(CategoryGroup);

                                        }
                                        else
                                        {
                                            FieldValue CategoryGroup = new FieldValue()
                                            {
                                                FieldName = "ComponentCategoryGroupId",
                                                Value = varCategoryGroup
                                            };
                                            styleSubentitiesFieldvalues.Add(CategoryGroup);
                                        }

                                        FieldValueInbound CategoryIb = stylesub.FieldValues.Find(p => p.FieldName == "Category");
                                        var varCategory = CategoryIb == null || string.IsNullOrEmpty(Convert.ToString(CategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CategoryIb.Value), 7).ID);//Material Category Ref Id=7
                                        if (varCategory == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "(Category dropdown value is incorrect) material. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue Category = new FieldValue()
                                            {
                                                FieldName = "CategoryId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Category);
                                        }
                                        else
                                        {
                                            FieldValue Category = new FieldValue()
                                            {
                                                FieldName = "CategoryId",
                                                Value = varCategory
                                            };
                                            styleSubentitiesFieldvalues.Add(Category);
                                        }

                                        FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                        var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//Bom Line Status Ref Id=218
                                        if (varBOMLineStatus == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue BOMLineStatus = new FieldValue()
                                            {
                                                FieldName = "BOMLineStatus",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                        }
                                        else
                                        {
                                            FieldValue BOMLineStatus = new FieldValue()
                                            {
                                                FieldName = "BOMLineStatus",
                                                Value = varBOMLineStatus
                                            };
                                            styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                        }

                                        FieldValueInbound PlacementIb = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                        var varPlacement = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value;
                                        FieldValue Placement = new FieldValue()
                                        {
                                            FieldName = "Placement",
                                            Value = varPlacement
                                        };
                                        styleSubentitiesFieldvalues.Add(Placement);

                                        FieldValueInbound CompositionIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition");
                                        var varComposition = CompositionIb == null || string.IsNullOrEmpty(Convert.ToString(CompositionIb.Value)) ? null : CompositionIb.Value;
                                        FieldValue Composition = new FieldValue()
                                        {
                                            FieldName = "Composition",
                                            Value = varComposition
                                        };
                                        styleSubentitiesFieldvalues.Add(Composition);

                                        FieldValueInbound FreeFieldCertIb = stylesub.FieldValues.Find(p => p.FieldName == "Certificate");
                                        var varFreeFieldCert = FreeFieldCertIb == null || string.IsNullOrEmpty(Convert.ToString(FreeFieldCertIb.Value)) ? null : FreeFieldCertIb.Value;
                                        FieldValue FreeFieldCert = new FieldValue()
                                        {
                                            FieldName = "FreeFieldCert",
                                            Value = varFreeFieldCert
                                        };
                                        styleSubentitiesFieldvalues.Add(FreeFieldCert);

                                        FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                        var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                        if (varOperation == null)
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                        else
                                        {
                                            var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                            if (styleid == null)
                                            {
                                                FieldValue Operation = new FieldValue()
                                                {
                                                    FieldName = "BOLOperationId",
                                                    Value = null
                                                };
                                                styleSubentitiesFieldvalues.Add(Operation);
                                            }
                                            else
                                            {
                                                FieldValue Operation = new FieldValue()
                                                {
                                                    FieldName = "BOLOperationId",
                                                    Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(Operation);
                                            }
                                        }

                                        FieldValueInbound SupplierIb = stylesub.FieldValues.Find(p => p.FieldName == "Supplier");
                                        var varSupplier = SupplierIb == null || string.IsNullOrEmpty(Convert.ToString(SupplierIb.Value)) ? null : supplierMapper.GetByName(Convert.ToString(SupplierIb.Value));
                                        if (varSupplier == null)
                                        {
                                            ////logflag = 1;
                                            ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Supplier dropdown is incorrect). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue Supplier = new FieldValue()
                                            {
                                                FieldName = "SupplierId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Supplier);

                                        }
                                        else
                                        {
                                            FieldValue Supplier = new FieldValue()
                                            {
                                                FieldName = "SupplierId",
                                                Value = varSupplier.ID
                                            };
                                            styleSubentitiesFieldvalues.Add(Supplier);

                                            FieldValue SupplierName = new FieldValue()
                                            {
                                                FieldName = "SupplierName",
                                                Value = varSupplier.Name
                                            };
                                            styleSubentitiesFieldvalues.Add(SupplierName);

                                            FieldValue SupplierCode = new FieldValue()
                                            {
                                                FieldName = "SupplierCode",
                                                Value = varSupplier.Code
                                            };
                                            styleSubentitiesFieldvalues.Add(SupplierCode);
                                        }

                                        FieldValueInbound StatusIb = stylesub.FieldValues.Find(p => p.FieldName == "Status");
                                        var varStatusbl = StatusIb == null || string.IsNullOrEmpty(Convert.ToString(StatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(StatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                                        if (StatusIb == null || string.IsNullOrEmpty(Convert.ToString(StatusIb.Value)))
                                        {
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID)//Workflow Status Ref Id=5
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }
                                        else if (varStatusbl == -99999999 || varStatusbl == null)
                                        {
                                            ////logflag = 1;
                                            ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID)//Workflow Status Ref Id=5
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }
                                        else
                                        {
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = varStatusbl
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }

                                        FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                        if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                        {
                                            FieldValue Quantity1 = new FieldValue()
                                            {
                                                FieldName = "Quantity",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(Quantity1);
                                        }

                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                            decimal value;
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                            }
                                            if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                            {
                                                if (value < 0)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue Quantity1 = new FieldValue()
                                                    {
                                                        FieldName = "Quantity",
                                                        Value = value
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Quantity1);
                                                }
                                            }
                                            else
                                            {
                                                if (logflag == 1)
                                                {
                                                    FieldValue Quantity1 = new FieldValue()
                                                    {
                                                        FieldName = "Quantity",
                                                        Value = Convert.ToDouble(QuantityIb.Value)
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Quantity1);
                                                }
                                            }
                                        }


                                        FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                        var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                        if (varQuantityUOM == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "QuantityUOMId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }
                                        else
                                        {
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "QuantityUOMId",
                                                Value = varQuantityUOM
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }

                                        FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                        if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                        {
                                            FieldValue CostPrice = new FieldValue()
                                            {
                                                FieldName = "CostPrice",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(CostPrice);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue CostPrice = new FieldValue()
                                                {
                                                    FieldName = "CostPrice",
                                                    Value = Convert.ToDouble(CostPriceIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(CostPrice);
                                            }
                                        }

                                        FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                        if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                        {
                                            FieldValue WastePercent = new FieldValue()
                                            {
                                                FieldName = "WastePercent",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(WastePercent);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                                if (Convert.ToDouble(WastePercentIb1) >= 101)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue WastePercent = new FieldValue()
                                                    {
                                                        FieldName = "WastePercent",
                                                        Value = Convert.ToDouble(WastePercentIb.Value)
                                                    };
                                                    styleSubentitiesFieldvalues.Add(WastePercent);
                                                }
                                            }
                                        }
                                        var Qnt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                        var Wst = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Waste %").Select(p => p.Value).FirstOrDefault();

                                        var quentity = Convert.ToDouble(Wst);
                                        var Wasteper = Convert.ToDouble(Qnt);

                                        if (Qnt != null && Wst != null)
                                        {

                                            FieldValue WasteQty = new FieldValue()
                                            {
                                                FieldName = "WasteQty",

                                                Value = ((quentity / 100) * Wasteper)

                                            };

                                            styleSubentitiesFieldvalues.Add(WasteQty);
                                        }


                                        // var Qunty = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                        var WasteQunt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WasteQty").Select(p => p.Value).FirstOrDefault();

                                        var QUNTITY = Convert.ToDouble(Qnt);
                                        var WasteQnt = Convert.ToDouble(WasteQunt);


                                        if (QUNTITY != null && WasteQnt != null)
                                        {
                                            FieldValue GrossQuantity = new FieldValue()
                                            {
                                                FieldName = "GrossQuantity",

                                                Value = QUNTITY + WasteQnt

                                            };
                                            styleSubentitiesFieldvalues.Add(GrossQuantity);

                                        }


                                        FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                        var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                        if (varCurrency == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Currency dropdown value is incorrect) material. " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        else
                                        {
                                            FieldValue Currency = new FieldValue()
                                            {
                                                FieldName = "CurrencyId",
                                                Value = varCurrency
                                            };
                                            styleSubentitiesFieldvalues.Add(Currency);
                                        }

                                        FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                        if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                        {
                                            FieldValue PurchasePrice = new FieldValue()
                                            {
                                                FieldName = "PurchasePrice",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue PurchasePrice = new FieldValue()
                                                {
                                                    FieldName = "PurchasePrice",
                                                    Value = Convert.ToDouble(PurchasePriceIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(PurchasePrice);
                                            }
                                        }

                                        FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                        var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                        FieldValue Construction = new FieldValue()
                                        {
                                            FieldName = "ConstructionId",
                                            Value = varConstruction
                                        };
                                        styleSubentitiesFieldvalues.Add(Construction);


                                        FieldValueInbound WeightIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight");
                                        if (WeightIb == null || string.IsNullOrEmpty(Convert.ToString(WeightIb.Value)))
                                        {
                                            FieldValue Weight1 = new FieldValue()
                                            {
                                                FieldName = "Weight",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(Weight1);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(WeightIb.Value), out num1);
                                            decimal value;
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Weight should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            if (decimal.TryParse(Convert.ToString(WeightIb.Value), out value) == true)
                                            {
                                                if (value < 0)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Weight cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue Weight1 = new FieldValue()
                                                    {
                                                        FieldName = "Weight",
                                                        Value = value
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Weight1);
                                                }
                                            }
                                            else
                                            {
                                                FieldValue Weight1 = new FieldValue()
                                                {
                                                    FieldName = "Weight",
                                                    Value = Convert.ToDouble(WeightIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Weight1);
                                            }
                                        }


                                        FieldValueInbound WeightUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight UOM");
                                        var varWeightUOM = WeightUOMIb == null || string.IsNullOrEmpty(Convert.ToString(WeightUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(WeightUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                        if (varWeightUOM == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "WeightUOMId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }
                                        else
                                        {
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "WeightUOMId",
                                                Value = varWeightUOM
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);
                                        }



                                        FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                        var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                        if (varPart == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue Part = new FieldValue()
                                            {
                                                FieldName = "Part",
                                                Value = varPart
                                            };
                                            styleSubentitiesFieldvalues.Add(Part);
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(" + Codecheck + " not avaiable in Material Library)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        goto end;
                                    }
                                }
                            }
                        }
                        #endregion

                        #region Style
                        if (Convert.ToString(COMTYPE).ToUpper() == "STYLE".ToUpper())
                        {
                            var stylenumber = stylesub.FieldValues.Find(p => p.FieldName == "Number").Value;
                            if (stylenumber != null)
                            {
                                ODataStyleGetResponseRoot OdataStyleGetResponseRoot;
                                ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                                              APIList.ODATA2_STYLE_GET,
                                              AppConfigValues.headers,
                                              "?$filter= IsDeleted eq 0 and Stylecode eq '" + stylenumber + "'" + "&$expand=StyleSuppliers"
                                          );
                                OdataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();
                                if (OdataStyleGetResponseRoot.value.Count() != 0)
                                {
                                    //var StyleCode = OdataStyleGetResponseRoot.value.Select(p => p.StyleCode).FirstOrDefault();
                                    //var styledata = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(StyleCode));
                                    //if (styledata != null || !string.IsNullOrEmpty(Convert.ToString(styledata)))
                                    //{
                                    #region Style data fetch from style library 
                                    ////var IsChemicalWarningcheck = styledata.column.IsChemicalWarning;
                                    ////if (IsChemicalWarningcheck == null)
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsChemicalWarning",
                                    ////        Value = 0
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsChemicalWarning",
                                    ////        Value = styledata.column.IsChemicalWarning
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}

                                    ////FieldValue main1 = new FieldValue()
                                    ////{
                                    ////    FieldName = "IsMainLine",
                                    ////    Value = false
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(main1);


                                    ////var ObjectIdcheck = styledata.column.StyleId;
                                    ////FieldValue ObjectId = new FieldValue()
                                    ////{
                                    ////    FieldName = "ObjectId",
                                    ////    Value = ObjectIdcheck
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(ObjectId);


                                    ////var costIndicatorcheck = styledata.column.IsCostIndicator;
                                    ////if (costIndicatorcheck == null)
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsCostIndicator",
                                    ////        Value = true
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsCostIndicator",
                                    ////        Value = styledata.column.IsCostIndicator
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}

                                    ////FieldValue Code = new FieldValue()
                                    ////{
                                    ////    FieldName = "Code",
                                    ////    Value = styledata.column.StyleCode

                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Code);
                                    ////BOMNumber = styledata.column.Code;

                                    ////FieldValue Name = new FieldValue()
                                    ////{
                                    ////    FieldName = "Name",
                                    ////    Value = styledata.column.Name
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Name);

                                    ////FieldValue Description = new FieldValue()
                                    ////{
                                    ////    FieldName = "Description",
                                    ////    Value = styledata.column.Description
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Description);

                                    //////FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                    //////var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                    //////if (varCompositionIndicator == null)
                                    //////{
                                    //////    FieldValue CompositionIndicator = new FieldValue()
                                    //////    {
                                    //////        FieldName = "IsExportAllowed",
                                    //////        Value = false
                                    //////    };
                                    //////    styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //////}
                                    //////else
                                    //////{
                                    //////    if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                    //////    {
                                    //////        FieldValue CompositionIndicator = new FieldValue()
                                    //////        {
                                    //////            FieldName = "IsExportAllowed",
                                    //////            Value = true
                                    //////        };
                                    //////        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //////    }
                                    //////    else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                    //////    {
                                    //////        FieldValue CompositionIndicator = new FieldValue()
                                    //////        {
                                    //////            FieldName = "IsExportAllowed",
                                    //////            Value = false
                                    //////        };
                                    //////        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //////    }
                                    //////}

                                    ////FieldValue ComponentType = new FieldValue()
                                    ////{
                                    ////    FieldName = "ComponentType",
                                    ////    Value = Convert.ToInt32(componentTypeBOM.Style)
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(ComponentType);


                                    ////FieldValue MainCategory = new FieldValue()
                                    ////{
                                    ////    FieldName = "MainCategoryId",
                                    ////    Value = styledata.column.CategoryId
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(MainCategory);

                                    ////FieldValue CategoryGroup = new FieldValue()
                                    ////{
                                    ////    FieldName = "ComponentCategoryGroupId",
                                    ////    Value = styledata.column.SubCategoryId
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(CategoryGroup);


                                    ////FieldValue Category = new FieldValue()
                                    ////{
                                    ////    FieldName = "CategoryId",
                                    ////    Value = styledata.column.ProductSubSubCategoryId
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Category);


                                    //////FieldValue Composition = new FieldValue()
                                    //////{
                                    //////    FieldName = "Composition",
                                    //////    Value = styledata.column.Composition
                                    //////};
                                    //////styleSubentitiesFieldvalues.Add(Composition);




                                    ////FieldValue styleStatus = new FieldValue()
                                    ////{
                                    ////    FieldName = "Status",
                                    ////    Value = styledata.column.Status
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(styleStatus);

                                    ////int? qtyuom = 0;
                                    ////FieldValue QuantityUOM = new FieldValue()
                                    ////{
                                    ////    FieldName = "QuantityUOMId",
                                    ////    Value = styledata.column.UOMId
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    ////qtyuom = styledata.column.UOMId;

                                    ////FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                    ////if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                    ////{
                                    ////    FieldValue WastePercent = new FieldValue()
                                    ////    {
                                    ////        FieldName = "WastePercent",
                                    ////        Value = 0.00
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(WastePercent);
                                    ////}
                                    ////else
                                    ////{
                                    ////    isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                    ////    if (!isNum)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                    ////        if (Convert.ToDouble(WastePercentIb1) >= 101)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else
                                    ////        {
                                    ////            FieldValue WastePercent = new FieldValue()
                                    ////            {
                                    ////                FieldName = "WastePercent",
                                    ////                Value = Convert.ToDouble(WastePercentIb.Value)
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(WastePercent);
                                    ////        }
                                    ////    }
                                    ////}



                                    ////double stywest = 0;
                                    ////double? stypurchprice = 0;
                                    ////int? stycurr = 0;

                                    ////var stylesupplierdata = styledata.column.StyleSuppliers;
                                    ////if (stylesupplierdata != null)
                                    ////{
                                    ////    foreach (var mainsup in stylesupplierdata)
                                    ////    {
                                    ////        var t = mainsup.IsMain;
                                    ////        if (t == 1)
                                    ////        {
                                    ////            FieldValue Currency = new FieldValue()
                                    ////            {
                                    ////                FieldName = "CurrencyId",
                                    ////                Value = mainsup.PurchasePriceCurrencyId
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(Currency);
                                    ////            stycurr = mainsup.PurchasePriceCurrencyId;

                                    ////            FieldValue Supplier = new FieldValue()
                                    ////            {
                                    ////                FieldName = "SupplierId",
                                    ////                Value = styledata.column.SupplierId
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(Supplier);

                                    ////            FieldValue PurchasePrice = new FieldValue()
                                    ////            {
                                    ////                FieldName = "PurchasePrice",
                                    ////                Value = mainsup.PurchasePrice
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    ////            stypurchprice = mainsup.PurchasePrice;

                                    ////            FieldValue SupplierName = new FieldValue()
                                    ////            {
                                    ////                FieldName = "SupplierName",
                                    ////                Value = mainsup.SupplierName
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(SupplierName);

                                    ////        }
                                    ////    }
                                    ////}


                                    ////FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                    ////var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                    ////FieldValue Construction = new FieldValue()
                                    ////{
                                    ////    FieldName = "ConstructionId",
                                    ////    Value = varConstruction
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Construction);

                                    ////FieldValueInbound PlacementIb = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                    ////var varPlacement = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value;
                                    ////FieldValue Placement = new FieldValue()
                                    ////{
                                    ////    FieldName = "Placement",
                                    ////    Value = varPlacement
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Placement);


                                    ////FieldValueInbound FreeFieldCertIb = stylesub.FieldValues.Find(p => p.FieldName == "Certificate");
                                    ////var varFreeFieldCert = FreeFieldCertIb == null || string.IsNullOrEmpty(Convert.ToString(FreeFieldCertIb.Value)) ? null : FreeFieldCertIb.Value;
                                    ////FieldValue FreeFieldCert = new FieldValue()
                                    ////{
                                    ////    FieldName = "FreeFieldCert",
                                    ////    Value = varFreeFieldCert
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(FreeFieldCert);

                                    ////#region not trim library part in bom line 

                                    ////FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                    ////var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                    ////if (varPart == -99999999)
                                    ////{
                                    ////    logflag = 1;
                                    ////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue Part = new FieldValue()
                                    ////    {
                                    ////        FieldName = "Part",
                                    ////        Value = varPart
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Part);
                                    ////}


                                    ////FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    ////if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    ////{
                                    ////    FieldValue Quantity1 = new FieldValue()
                                    ////    {
                                    ////        FieldName = "Quantity",
                                    ////        Value = 0.00
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Quantity1);
                                    ////}

                                    ////else
                                    ////{
                                    ////    isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                    ////    decimal value;
                                    ////    if (!isNum)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                    ////    {
                                    ////        if (value < 0)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else
                                    ////        {
                                    ////            FieldValue Quantity1 = new FieldValue()
                                    ////            {
                                    ////                FieldName = "Quantity",
                                    ////                Value = value
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(Quantity1);
                                    ////        }
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue Quantity1 = new FieldValue()
                                    ////        {
                                    ////            FieldName = "Quantity",
                                    ////            Value = Convert.ToDouble(QuantityIb.Value)
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Quantity1);

                                    ////    }
                                    ////}

                                    ////FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                    ////var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                    ////if (varBOMLineStatus == -99999999)
                                    ////{
                                    ////    logflag = 1;
                                    ////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    FieldValue BOMLineStatus = new FieldValue()
                                    ////    {
                                    ////        FieldName = "BOMLineStatus",
                                    ////        Value = null
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue BOMLineStatus = new FieldValue()
                                    ////    {
                                    ////        FieldName = "BOMLineStatus",
                                    ////        Value = varBOMLineStatus
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    ////}


                                    ////FieldValue FromLibrary = new FieldValue()
                                    ////{
                                    ////    FieldName = "FromLibrary",
                                    ////    Value = 1
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(FromLibrary);

                                    ////FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                    ////var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                    ////if (varOperation == null)
                                    ////{
                                    ////    FieldValue Operation = new FieldValue()
                                    ////    {
                                    ////        FieldName = "BOLOperationId",
                                    ////        Value = null
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Operation);
                                    ////}
                                    ////else
                                    ////{
                                    ////    var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                    ////    if (styleid == null)
                                    ////    {
                                    ////        FieldValue Operation = new FieldValue()
                                    ////        {
                                    ////            FieldName = "BOLOperationId",
                                    ////            Value = null
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Operation);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue Operation = new FieldValue()
                                    ////        {
                                    ////            FieldName = "BOLOperationId",
                                    ////            Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Operation);
                                    ////    }
                                    ////}

                                    ////if (qtyuom == 0 || qtyuom == null)
                                    ////{
                                    ////    FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                    ////    var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                    ////    if (varQuantityUOM == -99999999)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        FieldValue QuantityUOM1 = new FieldValue()
                                    ////        {
                                    ////            FieldName = "QuantityUOMId",
                                    ////            Value = null
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(QuantityUOM1);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue QuantityUOM1 = new FieldValue()
                                    ////        {
                                    ////            FieldName = "QuantityUOMId",
                                    ////            Value = varQuantityUOM
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(QuantityUOM1);
                                    ////    }
                                    ////}


                                    ////FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                    ////if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                    ////{
                                    ////    FieldValue CostPrice = new FieldValue()
                                    ////    {
                                    ////        FieldName = "CostPrice",
                                    ////        Value = 0.00
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostPrice);
                                    ////}

                                    ////else
                                    ////{
                                    ////    isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                    ////    if (!isNum)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue CostPrice = new FieldValue()
                                    ////        {
                                    ////            FieldName = "CostPrice",
                                    ////            Value = Convert.ToDouble(CostPriceIb.Value)
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(CostPrice);
                                    ////    }
                                    ////}


                                    ////if (stycurr == 0 || stycurr == null)
                                    ////{
                                    ////    FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                    ////    var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                    ////    if (varCurrency == -99999999)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Currency dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue Currency = new FieldValue()
                                    ////        {
                                    ////            FieldName = "CurrencyId",
                                    ////            Value = varCurrency
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Currency);
                                    ////    }
                                    ////}

                                    ////if (stypurchprice == 0 || stypurchprice == null)
                                    ////{
                                    ////    FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                    ////    if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                    ////    {
                                    ////        FieldValue PurchasePrice = new FieldValue()
                                    ////        {
                                    ////            FieldName = "PurchasePrice",
                                    ////            Value = 0.00
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                    ////        if (!isNum)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else
                                    ////        {
                                    ////            FieldValue PurchasePrice = new FieldValue()
                                    ////            {
                                    ////                FieldName = "PurchasePrice",
                                    ////                Value = Convert.ToDouble(PurchasePriceIb.Value)
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    ////        }
                                    ////    }
                                    ////}
                                    ////#endregion
                                    #endregion
                                    //}
                                    #region Style data fetch from style library 

                                    FieldValue main1 = new FieldValue()
                                    {
                                        FieldName = "IsMainLine",
                                        Value = false
                                    };
                                    styleSubentitiesFieldvalues.Add(main1);


                                    var ObjectIdcheck = OdataStyleGetResponseRoot.value.Select(p => p.StyleId).FirstOrDefault();
                                    FieldValue ObjectId = new FieldValue()
                                    {
                                        FieldName = "ObjectId",
                                        Value = ObjectIdcheck
                                    };
                                    styleSubentitiesFieldvalues.Add(ObjectId);


                                    //var costIndicatorcheck = styledata.column.IsCostIndicator;
                                    //if (costIndicatorcheck == null)
                                    //{
                                    FieldValue CostIndicator = new FieldValue()
                                    {
                                        FieldName = "IsCostIndicator",
                                        Value = true
                                    };
                                    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    //}
                                    //else
                                    //{
                                    //    FieldValue CostIndicator = new FieldValue()
                                    //    {
                                    //        FieldName = "IsCostIndicator",
                                    //        Value = styledata.column.IsCostIndicator
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    //}

                                    FieldValue Code = new FieldValue()
                                    {
                                        FieldName = "Code",
                                        Value = OdataStyleGetResponseRoot.value.Select(p => p.StyleCode).FirstOrDefault()

                                    };
                                    styleSubentitiesFieldvalues.Add(Code);
                                    BOMNumber = OdataStyleGetResponseRoot.value.Select(p => p.StyleCode).FirstOrDefault();

                                    //FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                    //var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                    //if (varCompositionIndicator == null)
                                    //{
                                    //    FieldValue CompositionIndicator = new FieldValue()
                                    //    {
                                    //        FieldName = "IsExportAllowed",
                                    //        Value = false
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //}
                                    //else
                                    //{
                                    //    if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                    //    {
                                    //        FieldValue CompositionIndicator = new FieldValue()
                                    //        {
                                    //            FieldName = "IsExportAllowed",
                                    //            Value = true
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //    }
                                    //    else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                    //    {
                                    //        FieldValue CompositionIndicator = new FieldValue()
                                    //        {
                                    //            FieldName = "IsExportAllowed",
                                    //            Value = false
                                    //        };
                                    //        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    //    }
                                    //}

                                    FieldValue ComponentType = new FieldValue()
                                    {
                                        FieldName = "ComponentType",
                                        Value = Convert.ToInt32(componentTypeBOM.Style)
                                    };
                                    styleSubentitiesFieldvalues.Add(ComponentType);


                                    FieldValue MainCategory = new FieldValue()
                                    {
                                        FieldName = "MainCategoryId",
                                        Value = OdataStyleGetResponseRoot.value.Select(p => p.CategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(MainCategory);

                                    FieldValue CategoryGroup = new FieldValue()
                                    {
                                        FieldName = "ComponentCategoryGroupId",
                                        Value = OdataStyleGetResponseRoot.value.Select(p => p.SubCategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(CategoryGroup);


                                    FieldValue Category = new FieldValue()
                                    {
                                        FieldName = "CategoryId",
                                        Value = OdataStyleGetResponseRoot.value.Select(p => p.ProductSubSubCategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(Category);


                                    //FieldValue Composition = new FieldValue()
                                    //{
                                    //    FieldName = "Composition",
                                    //    Value = styledata.column.Composition
                                    //};
                                    //styleSubentitiesFieldvalues.Add(Composition);

                                    FieldValue styleStatus = new FieldValue()
                                    {
                                        FieldName = "Status",
                                        Value = OdataStyleGetResponseRoot.value.Select(p => p.Status).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(styleStatus);

                                    int? qtyuom = 0;

                                    #region fetching data from JSON If not, retrieving from the library
                                    FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                    var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                    if (varQuantityUOM == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        FieldValue QuantityUOM1 = new FieldValue()
                                        {
                                            FieldName = "QuantityUOMId",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM1);
                                    }
                                    else if (varQuantityUOM == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)))
                                    {
                                        FieldValue QuantityUOM = new FieldValue()
                                        {
                                            FieldName = "QuantityUOMId",
                                            Value = OdataStyleGetResponseRoot.value.Select(p => p.UOMId).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    }
                                    else
                                    {
                                        FieldValue QuantityUOM1 = new FieldValue()
                                        {
                                            FieldName = "QuantityUOMId",
                                            Value = varQuantityUOM
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM1);
                                    }



                                    #endregion


                                    double stywest = 0;
                                    double? stypurchprice = 0;
                                    int? stycurr = 0;

                                    var stylesupplierdata = OdataStyleGetResponseRoot.value.Select(p => p.StyleSuppliers).ToList();
                                    if (stylesupplierdata != null)
                                    {
                                        foreach (var mainsup in stylesupplierdata)
                                        {
                                            if (mainsup.Count > 0)
                                            {
                                                FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                                var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                                if (varCurrency == -99999999)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Currency dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                                }
                                                else if (varCurrency == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)))
                                                {
                                                    FieldValue Currency = new FieldValue()
                                                    {
                                                        FieldName = "CurrencyId",
                                                        Value = mainsup.Select(p => p.PurchasePriceCurrencyId).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Currency);
                                                }
                                                else
                                                {
                                                    FieldValue Currency = new FieldValue()
                                                    {
                                                        FieldName = "CurrencyId",
                                                        Value = varCurrency
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Currency);
                                                }

                                                var suppid = OdataStyleGetResponseRoot.value.Select(p => p.SupplierId).FirstOrDefault();
                                                FieldValue Supplier = new FieldValue()
                                                {
                                                    FieldName = "SupplierId",
                                                    Value = suppid == 0 || String.IsNullOrEmpty(Convert.ToString(suppid)) ? null : Convert.ToString(suppid)
                                                };
                                                styleSubentitiesFieldvalues.Add(Supplier);


                                                FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                                if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                                {
                                                    FieldValue PurchasePrice = new FieldValue()
                                                    {
                                                        FieldName = "PurchasePrice",
                                                        Value = mainsup.Select(p => p.PurchasePrice).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                }
                                                else
                                                {
                                                    isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                                    if (!isNum)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else
                                                    {
                                                        FieldValue PurchasePrice = new FieldValue()
                                                        {
                                                            FieldName = "PurchasePrice",
                                                            Value = Convert.ToDouble(PurchasePriceIb.Value)
                                                        };
                                                        styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                    }
                                                }

                                                FieldValue SupplierName = new FieldValue()
                                                {
                                                    FieldName = "SupplierName",
                                                    Value = mainsup.Select(p => p.SupplierName).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(SupplierName);
                                                //Changes done by Vinay on 22122023
                                                FieldValue SupplierCode = new FieldValue()
                                                {
                                                    FieldName = "SupplierCode",
                                                    Value = mainsup.Select(p => p.Code).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(SupplierCode);
                                                //Changes done by Vinay on 22122023
                                            }

                                        }
                                    }

                                    #region not Style library part in bom line 

                                    FieldValueInbound Stylename = stylesub.FieldValues.Find(p => p.FieldName == "Name");
                                    var varStylename = Stylename.Value == null || string.IsNullOrEmpty(Convert.ToString(Stylename.Value)) ? null : Stylename.Value;
                                    if (varStylename == null)
                                    {
                                        FieldValue Name = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = OdataStyleGetResponseRoot.value.Select(p => p.Name).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Name);
                                    }
                                    else
                                    {
                                        FieldValue Name = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = varStylename
                                        };
                                        styleSubentitiesFieldvalues.Add(Name);
                                    }

                                    FieldValueInbound StyleDesc = stylesub.FieldValues.Find(p => p.FieldName == "Description");
                                    var varStyleDesc = StyleDesc.Value == null || string.IsNullOrEmpty(Convert.ToString(StyleDesc.Value)) ? null : StyleDesc.Value;
                                    if (varStyleDesc == null)
                                    {
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = OdataStyleGetResponseRoot.value.Select(p => p.Description).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);
                                    }
                                    else
                                    {
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = varStyleDesc
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);
                                    }

                                    FieldValueInbound StyleNotes = stylesub.FieldValues.Find(p => p.FieldName == "Notes");
                                    var varStyleNotes = StyleNotes.Value == null || string.IsNullOrEmpty(Convert.ToString(StyleNotes.Value)) ? null : StyleNotes.Value;
                                    if (varStyleNotes == null)
                                    {
                                        FieldValue Notes = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = OdataStyleGetResponseRoot.value.Select(p => p.Remark).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Notes);
                                    }
                                    else
                                    {
                                        FieldValue Notes = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = varStyleNotes
                                        };
                                        styleSubentitiesFieldvalues.Add(Notes);
                                    }

                                    FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    {
                                        FieldValue Quantity1 = new FieldValue()
                                        {
                                            FieldName = "Quantity",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(Quantity1);
                                    }

                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                        decimal value;
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                        {
                                            if (value < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = value
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                        else
                                        {
                                            if (logflag == 1)
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = Convert.ToDouble(QuantityIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                    }



                                    FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                    if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                    {
                                        FieldValue WastePercentot = new FieldValue()
                                        {
                                            FieldName = "WastePercent",
                                            Value = OdataStyleGetResponseRoot.value.Select(p => p.WastePercent).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(WastePercentot);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                            if (Convert.ToDouble(WastePercentIb1) >= 101)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue WastePercentot = new FieldValue()
                                                {
                                                    FieldName = "WastePercent",
                                                    Value = Convert.ToDouble(WastePercentIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(WastePercentot);
                                            }
                                        }
                                    }
                                    var Qnt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                    var Wsp = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WastePercent").Select(p => p.Value).FirstOrDefault();

                                    var quentity = Convert.ToDouble(Qnt);
                                    var Wasteper = Convert.ToDouble(Wsp);

                                    if (Qnt != null && Wsp != null)
                                    {

                                        FieldValue WasteQty = new FieldValue()
                                        {
                                            FieldName = "WasteQty",

                                            Value = ((quentity / 100) * Wasteper)

                                        };

                                        styleSubentitiesFieldvalues.Add(WasteQty);
                                    }


                                    // var Qunty = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                    var WasteQunte = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WasteQty").Select(p => p.Value).FirstOrDefault();

                                    var QUNTITI = Convert.ToDouble(Qnt);
                                    var WasteQnti = Convert.ToDouble(WasteQunte);


                                    if (QUNTITI != null && WasteQnti != null)
                                    {
                                        FieldValue GrossQuantity = new FieldValue()
                                        {
                                            FieldName = "GrossQuantity",

                                            Value = QUNTITI + WasteQnti

                                        };
                                        styleSubentitiesFieldvalues.Add(GrossQuantity);

                                    }



                                    FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                    var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                    FieldValue Construction = new FieldValue()
                                    {
                                        FieldName = "ConstructionId",
                                        Value = varConstruction
                                    };
                                    styleSubentitiesFieldvalues.Add(Construction);

                                    FieldValueInbound PlacementIb = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                    var varPlacement = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value;
                                    FieldValue Placement = new FieldValue()
                                    {
                                        FieldName = "Placement",
                                        Value = varPlacement
                                    };
                                    styleSubentitiesFieldvalues.Add(Placement);


                                    FieldValueInbound FreeFieldCertIb = stylesub.FieldValues.Find(p => p.FieldName == "Certificate");
                                    var varFreeFieldCert = FreeFieldCertIb == null || string.IsNullOrEmpty(Convert.ToString(FreeFieldCertIb.Value)) ? null : FreeFieldCertIb.Value;
                                    FieldValue FreeFieldCert = new FieldValue()
                                    {
                                        FieldName = "FreeFieldCert",
                                        Value = varFreeFieldCert
                                    };
                                    styleSubentitiesFieldvalues.Add(FreeFieldCert);



                                    FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                    var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                    if (varPart == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue Part = new FieldValue()
                                        {
                                            FieldName = "Part",
                                            Value = varPart
                                        };
                                        styleSubentitiesFieldvalues.Add(Part);
                                    }


                                    FieldValueInbound QuantityI = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    {
                                        FieldValue Quantity1 = new FieldValue()
                                        {
                                            FieldName = "Quantity",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(Quantity1);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                        decimal value;
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                        {
                                            if (value < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = value
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                        else
                                        {
                                            FieldValue Quantity1 = new FieldValue()
                                            {
                                                FieldName = "Quantity",
                                                Value = Convert.ToDouble(QuantityIb.Value)
                                            };
                                            styleSubentitiesFieldvalues.Add(Quantity1);

                                        }
                                    }

                                    FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                    var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                    if (varBOMLineStatus == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        FieldValue BOMLineStatus = new FieldValue()
                                        {
                                            FieldName = "BOMLineStatus",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    }
                                    else
                                    {
                                        FieldValue BOMLineStatus = new FieldValue()
                                        {
                                            FieldName = "BOMLineStatus",
                                            Value = varBOMLineStatus
                                        };
                                        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    }


                                    FieldValue FromLibrary = new FieldValue()
                                    {
                                        FieldName = "FromLibrary",
                                        Value = 1
                                    };
                                    styleSubentitiesFieldvalues.Add(FromLibrary);

                                    FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                    var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                    if (varOperation == null)
                                    {
                                        FieldValue Operation = new FieldValue()
                                        {
                                            FieldName = "BOLOperationId",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(Operation);
                                    }
                                    else
                                    {
                                        var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                        if (styleid == null)
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                        else
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                    }

                                    FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                    if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                    {
                                        FieldValue CostPrice = new FieldValue()
                                        {
                                            FieldName = "CostPrice",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(CostPrice);
                                    }

                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue CostPrice = new FieldValue()
                                            {
                                                FieldName = "CostPrice",
                                                Value = Convert.ToDouble(CostPriceIb.Value)
                                            };
                                            styleSubentitiesFieldvalues.Add(CostPrice);
                                        }
                                    }
                                    #endregion
                                    #endregion
                                }
                                else
                                {
                                    if (StyleBomlinkedStatus.ToUpper() == "YES")
                                    {
                                        #region style fetch from json file
                                        FieldValueInbound CostIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Indicator");
                                        var varCostIndicator = CostIndicatorIb == null || string.IsNullOrEmpty(Convert.ToString(CostIndicatorIb.Value)) ? null : CostIndicatorIb.Value;
                                        if (Convert.ToString(varCostIndicator).ToUpper() == "YES")
                                        {
                                            FieldValue CostIndicator = new FieldValue()
                                            {
                                                FieldName = "IsCostIndicator",
                                                Value = CostIndicatorTypeBOM.True
                                            };
                                            styleSubentitiesFieldvalues.Add(CostIndicator);
                                        }
                                        else
                                        {
                                            FieldValue CostIndicator = new FieldValue()
                                            {
                                                FieldName = "IsCostIndicator",
                                                Value = CostIndicatorTypeBOM.False
                                            };
                                            styleSubentitiesFieldvalues.Add(CostIndicator);
                                        }


                                        //FieldValueInbound MainLineIb = stylesub.FieldValues.Find(p => p.FieldName == "Main");
                                        //if (MainLineIb == null || string.IsNullOrEmpty(Convert.ToString(MainLineIb.Value)))
                                        //{
                                        //    FieldValue main1 = new FieldValue()
                                        //    {
                                        //        FieldName = "IsMainLine",
                                        //        Value = null
                                        //    };
                                        //    styleSubentitiesFieldvalues.Add(main1);
                                        //}
                                        //else if (Convert.ToString(MainLineIb.Value).ToUpper() == "YES")
                                        //{
                                        //    FieldValue main1 = new FieldValue()
                                        //    {
                                        //        FieldName = "IsMainLine",
                                        //        Value = true
                                        //    };
                                        //    styleSubentitiesFieldvalues.Add(main1);
                                        //}
                                        //else if (Convert.ToString(MainLineIb.Value).ToUpper() == "NO")
                                        //{
                                        //    FieldValue main1 = new FieldValue()
                                        //    {
                                        //        FieldName = "IsMainLine",
                                        //        Value = false
                                        //    };
                                        //    styleSubentitiesFieldvalues.Add(main1);
                                        //}
                                        //else
                                        //{
                                        //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving BOM information(BOMLine in BOM section should be Yes or No)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        //    FieldValue main1 = new FieldValue()
                                        //    {
                                        //        FieldName = "IsMainLine",
                                        //        Value = false
                                        //    };
                                        //    styleSubentitiesFieldvalues.Add(main1);
                                        //}

                                        FieldValue main1 = new FieldValue()
                                        {
                                            FieldName = "IsMainLine",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(main1);

                                        FieldValueInbound CodeIb = stylesub.FieldValues.Find(p => p.FieldName == "Number");
                                        var varCode = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : Convert.ToString(CodeIb.Value);
                                        if (String.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                                        {
                                            FieldValue Code = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = ""
                                            };
                                            styleSubentitiesFieldvalues.Add(Code);
                                        }
                                        else
                                        {
                                            FieldValue Code = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = varCode
                                            };
                                            styleSubentitiesFieldvalues.Add(Code);
                                            BOMNumber = varCode;
                                        }

                                        FieldValueInbound NameIb = stylesub.FieldValues.Find(p => p.FieldName == "Name");
                                        if (String.IsNullOrEmpty(Convert.ToString(NameIb.Value)))
                                        {
                                            if (!String.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                                            {
                                                FieldValue Name = new FieldValue()
                                                {
                                                    FieldName = "Name",
                                                    Value = CodeIb.Value
                                                };
                                                styleSubentitiesFieldvalues.Add(Name);
                                            }
                                            else
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Name cannot be blank in BOM LINE)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }
                                        else
                                        {
                                            FieldValue Name = new FieldValue()
                                            {
                                                FieldName = "Name",
                                                Value = NameIb.Value
                                            };
                                            styleSubentitiesFieldvalues.Add(Name);
                                        }

                                        FieldValueInbound DescriptionIb = stylesub.FieldValues.Find(p => p.FieldName == "Description");
                                        var varDescription = DescriptionIb == null || String.IsNullOrEmpty(Convert.ToString(DescriptionIb.Value)) ? null : DescriptionIb.Value;
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = varDescription
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);


                                        //FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                        //var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                        //if (varCompositionIndicator == null)
                                        //{
                                        //    FieldValue CompositionIndicator = new FieldValue()
                                        //    {
                                        //        FieldName = "IsExportAllowed",
                                        //        Value = false
                                        //    };
                                        //    styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        //}
                                        //else
                                        //{
                                        //    if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                        //    {
                                        //        FieldValue CompositionIndicator = new FieldValue()
                                        //        {
                                        //            FieldName = "IsExportAllowed",
                                        //            Value = true
                                        //        };
                                        //        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        //    }
                                        //    else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                        //    {
                                        //        FieldValue CompositionIndicator = new FieldValue()
                                        //        {
                                        //            FieldName = "IsExportAllowed",
                                        //            Value = false
                                        //        };
                                        //        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        //    }
                                        //}

                                        FieldValueInbound Notes = stylesub.FieldValues.Find(p => p.FieldName == "Notes");
                                        var varNotes = Notes == null || string.IsNullOrEmpty(Convert.ToString(Notes.Value)) ? null : Notes.Value;
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = varNotes
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);


                                        FieldValueInbound ComponentTypeIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Component Type");
                                        var ComponentTypeIb = ComponentTypeIb1 == null || String.IsNullOrEmpty(Convert.ToString(ComponentTypeIb1.Value)) ? null : ComponentTypeIb1.Value;
                                        if (Convert.ToString(ComponentTypeIb).ToUpper() == "STYLE")
                                        {
                                            FieldValue ComponentType = new FieldValue()
                                            {
                                                FieldName = "ComponentType",
                                                Value = Convert.ToInt32(componentTypeBOM.Style)
                                            };
                                            styleSubentitiesFieldvalues.Add(ComponentType);
                                        }
                                        //else
                                        //{
                                        //    FieldValue ComponentType = new FieldValue()
                                        //    {
                                        //        FieldName = "ComponentType",
                                        //        Value = 2
                                        //    };
                                        //    styleSubentitiesFieldvalues.Add(ComponentType);
                                        //}

                                        FieldValueInbound MainCategoryIb = stylesub.FieldValues.Find(p => p.FieldName == "Main Category");
                                        var varMainCategory = MainCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(MainCategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MainCategoryIb.Value), 51).ID);//Product Category Ref Id=51
                                        if (varMainCategory == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(MainCategory dropdown value is incorrect)style. " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        else
                                        {
                                            FieldValue MainCategory = new FieldValue()
                                            {
                                                FieldName = "MainCategoryId",
                                                Value = varMainCategory
                                            };
                                            styleSubentitiesFieldvalues.Add(MainCategory);
                                        }

                                        FieldValueInbound CategoryGroupIb = stylesub.FieldValues.Find(p => p.FieldName == "Category Group");
                                        var varCategoryGroup = CategoryGroupIb == null || string.IsNullOrEmpty(Convert.ToString(CategoryGroupIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CategoryGroupIb.Value), 65).ID);//Product Subcategory Ref Id=65
                                        if (varCategoryGroup == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CategoryGroup dropdown value is incorrect) style. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue CategoryGroup = new FieldValue()
                                            {
                                                FieldName = "ComponentCategoryGroupId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(CategoryGroup);

                                        }
                                        else
                                        {
                                            FieldValue CategoryGroup = new FieldValue()
                                            {
                                                FieldName = "ComponentCategoryGroupId",
                                                Value = varCategoryGroup
                                            };
                                            styleSubentitiesFieldvalues.Add(CategoryGroup);
                                        }

                                        FieldValueInbound CategoryIb = stylesub.FieldValues.Find(p => p.FieldName == "Category");
                                        var varCategory = CategoryIb == null || string.IsNullOrEmpty(Convert.ToString(CategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CategoryIb.Value), 69).ID);//Product Subsubcategory Ref Id=69
                                        if (varCategory == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Category dropdown value is incorrect)style. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue Category = new FieldValue()
                                            {
                                                FieldName = "CategoryId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Category);
                                        }
                                        else
                                        {
                                            FieldValue Category = new FieldValue()
                                            {
                                                FieldName = "CategoryId",
                                                Value = varCategory
                                            };
                                            styleSubentitiesFieldvalues.Add(Category);
                                        }

                                        FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                        var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                        if (varBOMLineStatus == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(BOM Line Status dropdown value is incorrect)style. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue BOMLineStatus = new FieldValue()
                                            {
                                                FieldName = "BOMLineStatus",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                        }
                                        else
                                        {
                                            FieldValue BOMLineStatus = new FieldValue()
                                            {
                                                FieldName = "BOMLineStatus",
                                                Value = varBOMLineStatus
                                            };
                                            styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                        }

                                        FieldValueInbound PlacementIb = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                        var varPlacement = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value;
                                        FieldValue Placement = new FieldValue()
                                        {
                                            FieldName = "Placement",
                                            Value = varPlacement
                                        };
                                        styleSubentitiesFieldvalues.Add(Placement);

                                        FieldValueInbound CompositionIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition");
                                        var varComposition = CompositionIb == null || string.IsNullOrEmpty(Convert.ToString(CompositionIb.Value)) ? null : CompositionIb.Value;
                                        FieldValue Composition = new FieldValue()
                                        {
                                            FieldName = "Composition",
                                            Value = varComposition
                                        };
                                        styleSubentitiesFieldvalues.Add(Composition);

                                        FieldValueInbound FreeFieldCertIb = stylesub.FieldValues.Find(p => p.FieldName == "Certificate");
                                        var varFreeFieldCert = FreeFieldCertIb == null || string.IsNullOrEmpty(Convert.ToString(FreeFieldCertIb.Value)) ? null : FreeFieldCertIb.Value;
                                        FieldValue FreeFieldCert = new FieldValue()
                                        {
                                            FieldName = "FreeFieldCert",
                                            Value = varFreeFieldCert
                                        };
                                        styleSubentitiesFieldvalues.Add(FreeFieldCert);

                                        FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                        var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                        if (varOperation == null)
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                        else
                                        {
                                            var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                            if (styleid == null)
                                            {
                                                FieldValue Operation = new FieldValue()
                                                {
                                                    FieldName = "BOLOperationId",
                                                    Value = null
                                                };
                                                styleSubentitiesFieldvalues.Add(Operation);
                                            }
                                            else
                                            {
                                                FieldValue Operation = new FieldValue()
                                                {
                                                    FieldName = "BOLOperationId",
                                                    Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(Operation);
                                            }
                                        }

                                        FieldValueInbound SupplierIb = stylesub.FieldValues.Find(p => p.FieldName == "Supplier");
                                        var varSupplier = SupplierIb == null || string.IsNullOrEmpty(Convert.ToString(SupplierIb.Value)) ? null : supplierMapper.GetByName(Convert.ToString(SupplierIb.Value));
                                        if (varSupplier == null)
                                        {
                                            ////logflag = 1;
                                            ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Supplier dropdown is incorrect). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue Supplier = new FieldValue()
                                            {
                                                FieldName = "SupplierId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Supplier);

                                        }
                                        else
                                        {
                                            FieldValue Supplier = new FieldValue()
                                            {
                                                FieldName = "SupplierId",
                                                Value = varSupplier.ID
                                            };
                                            styleSubentitiesFieldvalues.Add(Supplier);

                                            FieldValue SupplierName = new FieldValue()
                                            {
                                                FieldName = "SupplierName",
                                                Value = varSupplier.Name
                                            };
                                            styleSubentitiesFieldvalues.Add(SupplierName);

                                            FieldValue SupplierCode = new FieldValue()
                                            {
                                                FieldName = "SupplierCode",
                                                Value = varSupplier.Code
                                            };
                                            styleSubentitiesFieldvalues.Add(SupplierCode);
                                        }

                                        FieldValueInbound StatusIb = stylesub.FieldValues.Find(p => p.FieldName == "Status");
                                        var varStatusbl = StatusIb == null || string.IsNullOrEmpty(Convert.ToString(StatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(StatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                                        if (StatusIb == null || string.IsNullOrEmpty(Convert.ToString(StatusIb.Value)))
                                        {
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID)//Workflow Status Ref Id=5
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }
                                        else if (varStatusbl == -99999999 || varStatusbl == null)
                                        {
                                            ////logflag = 1;
                                            ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID)//Workflow Status Ref Id=5
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }
                                        else
                                        {
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = varStatusbl
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }

                                        FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                        if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                        {
                                            FieldValue Quantity1 = new FieldValue()
                                            {
                                                FieldName = "Quantity",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(Quantity1);
                                        }

                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                            decimal value;
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                            {
                                                if (value < 0)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue Quantity1 = new FieldValue()
                                                    {
                                                        FieldName = "Quantity",
                                                        Value = value
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Quantity1);
                                                }
                                            }
                                            else
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = Convert.ToDouble(QuantityIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);

                                            }
                                        }

                                        FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                        if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                        {
                                            FieldValue WastePercent = new FieldValue()
                                            {
                                                FieldName = "WastePercent",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(WastePercent);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                                if (Convert.ToDouble(WastePercentIb1) >= 101)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue WastePercent = new FieldValue()
                                                    {
                                                        FieldName = "WastePercent",
                                                        Value = Convert.ToDouble(WastePercentIb.Value)
                                                    };
                                                    styleSubentitiesFieldvalues.Add(WastePercent);
                                                }
                                            }
                                        }


                                        var Qnt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                        var Wst = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Waste %").Select(p => p.Value).FirstOrDefault();

                                        var quentity = Convert.ToDouble(Wst);
                                        var Wasteper = Convert.ToDouble(Qnt);

                                        if (Qnt != null && Wst != null)
                                        {

                                            FieldValue WasteQty = new FieldValue()
                                            {
                                                FieldName = "WasteQty",

                                                Value = ((quentity / 100) * Wasteper)

                                            };

                                            styleSubentitiesFieldvalues.Add(WasteQty);
                                        }


                                        // var Qunty = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                        var WasteQunt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WasteQty").Select(p => p.Value).FirstOrDefault();

                                        var QUNTITY = Convert.ToDouble(Qnt);
                                        var WasteQnt = Convert.ToDouble(WasteQunt);


                                        if (QUNTITY != null && WasteQnt != null)
                                        {
                                            FieldValue GrossQuantity = new FieldValue()
                                            {
                                                FieldName = "GrossQuantity",

                                                Value = QUNTITY + WasteQnt

                                            };
                                            styleSubentitiesFieldvalues.Add(GrossQuantity);

                                        }


                                        FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                        var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                        if (varQuantityUOM == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "QuantityUOMId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }
                                        else
                                        {
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "QuantityUOMId",
                                                Value = varQuantityUOM
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }

                                        FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                        if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                        {
                                            FieldValue CostPrice = new FieldValue()
                                            {
                                                FieldName = "CostPrice",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(CostPrice);
                                        }

                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue CostPrice = new FieldValue()
                                                {
                                                    FieldName = "CostPrice",
                                                    Value = Convert.ToDouble(CostPriceIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(CostPrice);
                                            }
                                        }

                                        FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                        var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                        if (varCurrency == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Currency dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        else
                                        {
                                            FieldValue Currency = new FieldValue()
                                            {
                                                FieldName = "CurrencyId",
                                                Value = varCurrency
                                            };
                                            styleSubentitiesFieldvalues.Add(Currency);
                                        }

                                        FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                        if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                        {
                                            FieldValue PurchasePrice = new FieldValue()
                                            {
                                                FieldName = "PurchasePrice",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue PurchasePrice = new FieldValue()
                                                {
                                                    FieldName = "PurchasePrice",
                                                    Value = Convert.ToDouble(PurchasePriceIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(PurchasePrice);
                                            }
                                        }

                                        FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                        var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                        FieldValue Construction = new FieldValue()
                                        {
                                            FieldName = "ConstructionId",
                                            Value = varConstruction
                                        };
                                        styleSubentitiesFieldvalues.Add(Construction);


                                        FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                        var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                        if (varPart == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue Part = new FieldValue()
                                            {
                                                FieldName = "Part",
                                                Value = varPart
                                            };
                                            styleSubentitiesFieldvalues.Add(Part);
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(" + stylenumber + " not avaiable in Style Library)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        goto end;
                                    }
                                }
                            }
                        }
                        #endregion

                        #region Trim
                        string trimplcmnt = "";
                        if (Convert.ToString(COMTYPE).ToUpper() == "TRIM".ToUpper())
                        {
                            var TrimNumbeer = stylesub.FieldValues.Find(p => p.FieldName == "Number").Value;
                            if (TrimNumbeer != null || !string.IsNullOrEmpty(Convert.ToString(TrimNumbeer)))
                            {
                                OTrimDataGetResponseRoot ODataTrimDataGetResponseRoot;
                                ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                                               APIList.ODATA2_TRIM_GET,
                                               AppConfigValues.headers,
                                               "?$filter= IsDeleted eq 0 and code eq '" + TrimNumbeer + "'" + "&$expand=TrimConst($expand=TrimConstCont),TrimSupplier"
                                           );
                                ODataTrimDataGetResponseRoot = apiCallerInsert.GetResponse<OTrimDataGetResponseRoot>();
                                var trimcode = ODataTrimDataGetResponseRoot.value.Select(p => p.Code).FirstOrDefault();
                                if (trimcode != null || !string.IsNullOrEmpty(Convert.ToString(trimcode)))
                                {
                                    //var Trimdata = styleBom_trimmapper.GetTrimOverviewById(trimid);
                                    //if (Trimdata != null || !string.IsNullOrEmpty(Convert.ToString(Trimdata)))
                                    //{
                                    #region Trim Data from library if trim is available in plm

                                    ////var IsChemicalWarningcheck = Trimdata.column.IsChemicalWarning;
                                    ////if (IsChemicalWarningcheck == null)
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsChemicalWarning",
                                    ////        Value = 0
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsChemicalWarning",
                                    ////        Value = Trimdata.column.IsChemicalWarning
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}

                                    ////var notescheck = Trimdata.column.Notes;
                                    ////var notes = notescheck == null || string.IsNullOrEmpty(notescheck) ? null : notescheck;
                                    ////if (notes == null)
                                    ////{
                                    ////    FieldValue Note = new FieldValue()
                                    ////    {
                                    ////        FieldName = "Notes",
                                    ////        Value = ""
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Note);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue Note = new FieldValue()
                                    ////    {
                                    ////        FieldName = "Notes",
                                    ////        Value = notes
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Note);
                                    ////}


                                    //////var FreeField1check = Trimdata.column.FreeField1;
                                    //////if (FreeField1check == null)
                                    //////{
                                    //////    FieldValue FreeField1 = new FieldValue()
                                    //////    {
                                    //////        FieldName = "FreeField1",
                                    //////        Value = ""
                                    //////    };
                                    //////    styleSubentitiesFieldvalues.Add(FreeField1);
                                    //////}
                                    //////else
                                    //////{
                                    //////    FieldValue FreeField1 = new FieldValue()
                                    //////    {
                                    //////        FieldName = "FreeField1",
                                    //////        Value = FreeField1check
                                    //////    };
                                    //////    styleSubentitiesFieldvalues.Add(FreeField1);
                                    //////}

                                    ////var ObjectIdcheck = Trimdata.column.Id;
                                    ////FieldValue ObjectId = new FieldValue()
                                    ////{
                                    ////    FieldName = "ObjectId",
                                    ////    Value = ObjectIdcheck
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(ObjectId);

                                    ////var costIndicatorcheck = Trimdata.column.IsCostIndicator;
                                    ////if (costIndicatorcheck == null)
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsCostIndicator",
                                    ////        Value = true
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue CostIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsCostIndicator",
                                    ////        Value = Trimdata.column.IsCostIndicator
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostIndicator);
                                    ////}


                                    ////var main1check = Trimdata.column.IsMainLine;
                                    ////if (main1check == null)
                                    ////{
                                    ////    FieldValue main1 = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsMainLine",
                                    ////        Value = false
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(main1);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue main1 = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsMainLine",
                                    ////        Value = Trimdata.column.IsMainLine
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(main1);
                                    ////}

                                    ////FieldValue Code = new FieldValue()
                                    ////{
                                    ////    FieldName = "Code",
                                    ////    Value = Trimdata.column.Code

                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Code);
                                    ////BOMNumber = Trimdata.column.Code;

                                    ////FieldValue Name = new FieldValue()
                                    ////{
                                    ////    FieldName = "Name",
                                    ////    Value = Trimdata.column.Name
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Name);


                                    ////FieldValue Description = new FieldValue()
                                    ////{
                                    ////    FieldName = "Description",
                                    ////    Value = Trimdata.column.Description
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Description);

                                    ////var CompositionIndicatorcheck = Trimdata.column.IsExportAllowed;
                                    ////if (CompositionIndicatorcheck == null)
                                    ////{
                                    ////    FieldValue CompositionIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsExportAllowed",
                                    ////        Value =
                                    ////        false
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue CompositionIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsExportAllowed",
                                    ////        Value = Trimdata.column.IsExportAllowed
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    ////}


                                    ////FieldValue ComponentType = new FieldValue()
                                    ////{
                                    ////    FieldName = "ComponentType",
                                    ////    Value = Convert.ToInt32(componentTypeBOM.Trim)
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(ComponentType);

                                    ////FieldValue MainCategory = new FieldValue()
                                    ////{
                                    ////    FieldName = "MainCategoryId",
                                    ////    Value = Trimdata.column.MainCategoryId
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(MainCategory);

                                    ////FieldValue CategoryGroup = new FieldValue()
                                    ////{
                                    ////    FieldName = "ComponentCategoryGroupId",
                                    ////    Value = Trimdata.column.CategoryGroup
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(CategoryGroup);

                                    ////FieldValue Category = new FieldValue()
                                    ////{
                                    ////    FieldName = "CategoryId",
                                    ////    Value = Trimdata.column.TrimCategory
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Category);


                                    ////FieldValue Composition = new FieldValue()
                                    ////{
                                    ////    FieldName = "Composition",
                                    ////    Value = Trimdata.column.Composition
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Composition);

                                    ////FieldValue styleStatus = new FieldValue()
                                    ////{
                                    ////    FieldName = "Status",
                                    ////    Value = Trimdata.column.Status
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(styleStatus);

                                    //////FieldValue QuantityUOM = new FieldValue()
                                    //////{
                                    //////    FieldName = "QuantityUOMId",
                                    //////    Value = Trimdata.column.QuantityUOMId
                                    //////};
                                    //////styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    ////double trimwast = 0;
                                    ////FieldValue WastePercent = new FieldValue()
                                    ////{
                                    ////    FieldName = "WastePercent",
                                    ////    Value = Trimdata.column.WastePercent
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(WastePercent);
                                    ////trimwast = Trimdata.column.WastePercent;

                                    ////int? qtyuom = 0;
                                    ////double? trimpurchprice = 0;
                                    ////int? trimcurr = 0;
                                    ////var trimsupplierdata = Trimdata.column.TrimSupplier;
                                    ////if (trimsupplierdata != null)
                                    ////{
                                    ////    foreach (var mainsup in trimsupplierdata)
                                    ////    {
                                    ////        var t = mainsup.IsMain;
                                    ////        if (t == 1)
                                    ////        {
                                    ////            FieldValue Currency = new FieldValue()
                                    ////            {
                                    ////                FieldName = "CurrencyId",
                                    ////                Value = mainsup.PurchasePriceCurrencyId
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(Currency);
                                    ////            trimcurr = mainsup.PurchasePriceCurrencyId;


                                    ////            FieldValue PurchasePrice = new FieldValue()
                                    ////            {
                                    ////                FieldName = "PurchasePrice",
                                    ////                Value = mainsup.PurchasePrice
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    ////            trimpurchprice = mainsup.PurchasePrice;

                                    ////            FieldValue Supplier = new FieldValue()
                                    ////            {
                                    ////                FieldName = "SupplierId",
                                    ////                Value = Trimdata.column.SupplierId
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(Supplier);

                                    ////            FieldValue SupplierName = new FieldValue()
                                    ////            {
                                    ////                FieldName = "SupplierName",
                                    ////                Value = mainsup.SupplierTrimName
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(SupplierName);

                                    ////            qtyuom = mainsup.PriceUOMId;
                                    ////        }
                                    ////    }
                                    ////}

                                    ////FieldValue Construction = new FieldValue()
                                    ////{
                                    ////    FieldName = "ConstructionId",
                                    ////    Value = Trimdata.column.TrimConst.ConstructionId
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Construction);

                                    ////FieldValue Placement = new FieldValue()
                                    ////{
                                    ////    FieldName = "Placement",
                                    ////    Value = Trimdata.column.TrimConst.Placement
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(Placement);

                                    ////FieldValue FreeFieldCert = new FieldValue()
                                    ////{
                                    ////    FieldName = "FreeFieldCert",
                                    ////    Value = Trimdata.column.FreeFieldCert
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(FreeFieldCert);

                                    ////#region not trim library part in bom line 

                                    ////FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                    ////var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                    ////if (varCompositionIndicator == null)
                                    ////{
                                    ////    FieldValue CompositionIndicator = new FieldValue()
                                    ////    {
                                    ////        FieldName = "IsExportAllowed",
                                    ////        Value = false
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    ////}
                                    ////else
                                    ////{
                                    ////    if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                    ////    {
                                    ////        FieldValue CompositionIndicator = new FieldValue()
                                    ////        {
                                    ////            FieldName = "IsExportAllowed",
                                    ////            Value = true
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    ////    }
                                    ////    else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                    ////    {
                                    ////        FieldValue CompositionIndicator = new FieldValue()
                                    ////        {
                                    ////            FieldName = "IsExportAllowed",
                                    ////            Value = false
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    ////    }
                                    ////}

                                    ////FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                    ////var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                    ////if (varPart == -99999999)
                                    ////{
                                    ////    logflag = 1;
                                    ////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue Part = new FieldValue()
                                    ////    {
                                    ////        FieldName = "Part",
                                    ////        Value = varPart
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Part);
                                    ////}


                                    ////FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    ////if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    ////{
                                    ////    FieldValue Quantity1 = new FieldValue()
                                    ////    {
                                    ////        FieldName = "Quantity",
                                    ////        Value = 0.00
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Quantity1);
                                    ////}

                                    ////else
                                    ////{
                                    ////    isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                    ////    decimal value;
                                    ////    if (!isNum)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                    ////    {
                                    ////        if (value < 0)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else
                                    ////        {
                                    ////            FieldValue Quantity1 = new FieldValue()
                                    ////            {
                                    ////                FieldName = "Quantity",
                                    ////                Value = value
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(Quantity1);
                                    ////        }
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue Quantity1 = new FieldValue()
                                    ////        {
                                    ////            FieldName = "Quantity",
                                    ////            Value = Convert.ToDouble(QuantityIb.Value)
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Quantity1);

                                    ////    }
                                    ////}

                                    ////FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                    ////var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                    ////if (varBOMLineStatus == -99999999)
                                    ////{
                                    ////    logflag = 1;
                                    ////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    FieldValue BOMLineStatus = new FieldValue()
                                    ////    {
                                    ////        FieldName = "BOMLineStatus",
                                    ////        Value = null
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    ////}
                                    ////else
                                    ////{
                                    ////    FieldValue BOMLineStatus = new FieldValue()
                                    ////    {
                                    ////        FieldName = "BOMLineStatus",
                                    ////        Value = varBOMLineStatus
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    ////}


                                    ////FieldValue FromLibrary = new FieldValue()
                                    ////{
                                    ////    FieldName = "FromLibrary",
                                    ////    Value = 1
                                    ////};
                                    ////styleSubentitiesFieldvalues.Add(FromLibrary);

                                    ////FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                    ////var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                    ////if (varOperation == null)
                                    ////{
                                    ////    FieldValue Operation = new FieldValue()
                                    ////    {
                                    ////        FieldName = "BOLOperationId",
                                    ////        Value = null
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(Operation);
                                    ////}
                                    ////else
                                    ////{
                                    ////    var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                    ////    if (styleid == null)
                                    ////    {
                                    ////        FieldValue Operation = new FieldValue()
                                    ////        {
                                    ////            FieldName = "BOLOperationId",
                                    ////            Value = null
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Operation);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue Operation = new FieldValue()
                                    ////        {
                                    ////            FieldName = "BOLOperationId",
                                    ////            Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Operation);
                                    ////    }
                                    ////}

                                    ////if (qtyuom == 0 || qtyuom == null)
                                    ////{
                                    ////    FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                    ////    var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                    ////    if (varQuantityUOM == -99999999)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        FieldValue QuantityUOM = new FieldValue()
                                    ////        {
                                    ////            FieldName = "QuantityUOMId",
                                    ////            Value = null
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue QuantityUOM = new FieldValue()
                                    ////        {
                                    ////            FieldName = "QuantityUOMId",
                                    ////            Value = varQuantityUOM
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(QuantityUOM);

                                    ////    }
                                    ////}


                                    ////FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                    ////if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                    ////{
                                    ////    FieldValue CostPrice = new FieldValue()
                                    ////    {
                                    ////        FieldName = "CostPrice",
                                    ////        Value = 0.00
                                    ////    };
                                    ////    styleSubentitiesFieldvalues.Add(CostPrice);
                                    ////}

                                    ////else
                                    ////{
                                    ////    isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                    ////    if (!isNum)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue CostPrice = new FieldValue()
                                    ////        {
                                    ////            FieldName = "CostPrice",
                                    ////            Value = Convert.ToDouble(CostPriceIb.Value)
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(CostPrice);
                                    ////    }
                                    ////}

                                    ////if (trimcurr == 0 || trimcurr == null)
                                    ////{
                                    ////    FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                    ////    var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                    ////    if (varCurrency == -99999999)
                                    ////    {
                                    ////        logflag = 1;
                                    ////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Currency dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        FieldValue Currency = new FieldValue()
                                    ////        {
                                    ////            FieldName = "CurrencyId",
                                    ////            Value = varCurrency
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(Currency);
                                    ////    }
                                    ////}

                                    ////if (trimpurchprice == 0 || trimpurchprice == null)
                                    ////{
                                    ////    FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                    ////    if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                    ////    {
                                    ////        FieldValue PurchasePrice = new FieldValue()
                                    ////        {
                                    ////            FieldName = "PurchasePrice",
                                    ////            Value = 0.00
                                    ////        };
                                    ////        styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    ////    }
                                    ////    else
                                    ////    {
                                    ////        isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                    ////        if (!isNum)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                    ////        {
                                    ////            logflag = 1;
                                    ////            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    ////        }
                                    ////        else
                                    ////        {
                                    ////            FieldValue PurchasePrice = new FieldValue()
                                    ////            {
                                    ////                FieldName = "PurchasePrice",
                                    ////                Value = Convert.ToDouble(PurchasePriceIb.Value)
                                    ////            };
                                    ////            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                    ////        }
                                    ////    }
                                    ////}
                                    ///#endregion
                                    #endregion
                                    //}

                                    #region Trim Data from library if trim is available in plm

                                    var IsChemicalWarningcheck = ODataTrimDataGetResponseRoot.value.Select(p => p.IsChemicalWarning).FirstOrDefault();
                                    if (IsChemicalWarningcheck == null)
                                    {
                                        FieldValue IsChemicalWarning = new FieldValue()
                                        {
                                            FieldName = "IsChemicalWarning",
                                            Value = 0
                                        };
                                        styleSubentitiesFieldvalues.Add(IsChemicalWarning);
                                    }
                                    else
                                    {
                                        FieldValue IsChemicalWarning = new FieldValue()
                                        {
                                            FieldName = "IsChemicalWarning",
                                            Value = ODataTrimDataGetResponseRoot.value.Select(p => p.IsChemicalWarning).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(IsChemicalWarning);
                                    }

                                    //var FreeField1check = Trimdata.column.FreeField1;
                                    //if (FreeField1check == null)
                                    //{
                                    //    FieldValue FreeField1 = new FieldValue()
                                    //    {
                                    //        FieldName = "FreeField1",
                                    //        Value = ""
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(FreeField1);
                                    //}
                                    //else
                                    //{
                                    //    FieldValue FreeField1 = new FieldValue()
                                    //    {
                                    //        FieldName = "FreeField1",
                                    //        Value = FreeField1check
                                    //    };
                                    //    styleSubentitiesFieldvalues.Add(FreeField1);
                                    //}

                                    var ObjectIdcheck = ODataTrimDataGetResponseRoot.value.Select(p => p.Id).FirstOrDefault();
                                    FieldValue ObjectId = new FieldValue()
                                    {
                                        FieldName = "ObjectId",
                                        Value = ObjectIdcheck
                                    };
                                    styleSubentitiesFieldvalues.Add(ObjectId);


                                    FieldValue CostIndicator = new FieldValue()
                                    {
                                        FieldName = "IsCostIndicator",
                                        Value = true
                                    };
                                    styleSubentitiesFieldvalues.Add(CostIndicator);

                                    FieldValue Code = new FieldValue()
                                    {
                                        FieldName = "Code",
                                        Value = ODataTrimDataGetResponseRoot.value.Select(p => p.Code).FirstOrDefault()

                                    };
                                    styleSubentitiesFieldvalues.Add(Code);
                                    BOMNumber = ODataTrimDataGetResponseRoot.value.Select(p => p.Code).FirstOrDefault();



                                    FieldValue ComponentType = new FieldValue()
                                    {
                                        FieldName = "ComponentType",
                                        Value = Convert.ToInt32(componentTypeBOM.Trim)
                                    };
                                    styleSubentitiesFieldvalues.Add(ComponentType);

                                    FieldValue MainCategory = new FieldValue()
                                    {
                                        FieldName = "MainCategoryId",
                                        Value = ODataTrimDataGetResponseRoot.value.Select(p => p.MainCategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(MainCategory);

                                    FieldValue CategoryGroup = new FieldValue()
                                    {
                                        FieldName = "ComponentCategoryGroupId",
                                        Value = ODataTrimDataGetResponseRoot.value.Select(p => p.CategoryGroupId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(CategoryGroup);

                                    FieldValue Category = new FieldValue()
                                    {
                                        FieldName = "CategoryId",
                                        Value = ODataTrimDataGetResponseRoot.value.Select(p => p.TrimCategoryId).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(Category);

                                    FieldValue styleStatus = new FieldValue()
                                    {
                                        FieldName = "Status",
                                        Value = ODataTrimDataGetResponseRoot.value.Select(p => p.Status).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(styleStatus);

                                    FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                    if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                    {
                                        FieldValue WastePercent = new FieldValue()
                                        {
                                            FieldName = "WastePercent",
                                            Value = ODataTrimDataGetResponseRoot.value.Select(p => p.WastePercent).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(WastePercent);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                            if (Convert.ToDouble(WastePercentIb1) >= 101)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue WastePercent = new FieldValue()
                                                {
                                                    FieldName = "WastePercent",
                                                    Value = Convert.ToDouble(WastePercentIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(WastePercent);
                                            }
                                        }
                                    }
                                    FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                    if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                    {
                                        FieldValue Quantity1 = new FieldValue()
                                        {
                                            FieldName = "Quantity",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(Quantity1);
                                    }

                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                        decimal value;
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                        {
                                            if (value < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = value
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                        else
                                        {
                                            if (logflag == 1)
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = Convert.ToDouble(QuantityIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);
                                            }
                                        }
                                    }

                                    var Qnt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                    var Wst = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WastePercent").Select(p => p.Value).FirstOrDefault();

                                    var quentity = Convert.ToDouble(Wst);
                                    var Wasteper = Convert.ToDouble(Qnt);

                                    if (Qnt != null && Wst != null)
                                    {

                                        FieldValue WasteQty = new FieldValue()
                                        {
                                            FieldName = "WasteQty",
                                            Value = ((quentity / 100) * Wasteper)

                                        };

                                        styleSubentitiesFieldvalues.Add(WasteQty);
                                    }


                                    // var Qunty = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                    var WasteQunt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WasteQty").Select(p => p.Value).FirstOrDefault();

                                    var QUNTITY = Convert.ToDouble(Qnt);
                                    var WasteQnt = Convert.ToDouble(WasteQunt);


                                    if (QUNTITY != null && WasteQnt != null)
                                    {
                                        FieldValue GrossQuantity = new FieldValue()
                                        {
                                            FieldName = "GrossQuantity",
                                            Value = QUNTITY + WasteQnt

                                        };
                                        styleSubentitiesFieldvalues.Add(GrossQuantity);

                                    }





                                    var trimsupplierdata = ODataTrimDataGetResponseRoot.value.Select(p => p.TrimSupplier).ToList();
                                    if (trimsupplierdata != null)
                                    {
                                        foreach (var mainsup in trimsupplierdata)
                                        {
                                            if (mainsup.Count > 0)
                                            {
                                                //changes done by Vinay on 31072023
                                                FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                                var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                                if (varQuantityUOM == -99999999)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    FieldValue QuantityUOM = new FieldValue()
                                                    {
                                                        FieldName = "QuantityUOMId",
                                                        Value = null
                                                    };
                                                    styleSubentitiesFieldvalues.Add(QuantityUOM);
                                                }
                                                else if (varQuantityUOM == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)))
                                                {
                                                    FieldValue QuantityUOM = new FieldValue()
                                                    {
                                                        FieldName = "QuantityUOMId",
                                                        Value = mainsup.Select(p => p.PriceUOMId).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(QuantityUOM);
                                                }
                                                else
                                                {
                                                    FieldValue QuantityUOM = new FieldValue()
                                                    {
                                                        FieldName = "QuantityUOMId",
                                                        Value = varQuantityUOM
                                                    };
                                                    styleSubentitiesFieldvalues.Add(QuantityUOM);

                                                }
                                                //changes done by Vinay on 31072023


                                                FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                                var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                                if (varCurrency == -99999999)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Currency dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                                }
                                                else if (varCurrency == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)))
                                                {
                                                    FieldValue Currency = new FieldValue()
                                                    {
                                                        FieldName = "CurrencyId",
                                                        Value = mainsup.Select(p => p.PurchasePriceCurrencyId).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Currency);
                                                }
                                                else
                                                {
                                                    FieldValue Currency = new FieldValue()
                                                    {
                                                        FieldName = "CurrencyId",
                                                        Value = varCurrency
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Currency);
                                                }

                                                FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                                if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                                {
                                                    FieldValue PurchasePrice = new FieldValue()
                                                    {
                                                        FieldName = "PurchasePrice",
                                                        Value = mainsup.Select(p => p.PurchasePrice).FirstOrDefault()
                                                    };
                                                    styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                }
                                                else
                                                {
                                                    isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                                    if (!isNum)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else
                                                    {
                                                        FieldValue PurchasePrice = new FieldValue()
                                                        {
                                                            FieldName = "PurchasePrice",
                                                            Value = Convert.ToDouble(PurchasePriceIb.Value)
                                                        };
                                                        styleSubentitiesFieldvalues.Add(PurchasePrice);
                                                    }
                                                }

                                                var suppid = mainsup.Select(p => p.SupplierId).FirstOrDefault();
                                                FieldValue Supplier = new FieldValue()
                                                {
                                                    FieldName = "SupplierId",
                                                    Value = suppid == 0 || String.IsNullOrEmpty(Convert.ToString(suppid)) ? null : Convert.ToString(suppid)
                                                };
                                                styleSubentitiesFieldvalues.Add(Supplier);

                                                FieldValue SupplierName = new FieldValue()
                                                {
                                                    FieldName = "SupplierName",
                                                    Value = mainsup.Select(p => p.SupplierTrimName).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(SupplierName);
                                                //Changes done by Vinay 22122023
                                                var supcode = supplierMapper.GetByID(suppid);
                                                FieldValue SupplierCode = new FieldValue()
                                                {
                                                    FieldName = "SupplierCode",
                                                    Value = supcode.Code//mainsup.Select(p => p.SupplierTrimCode).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(SupplierCode);
                                                //}
                                            }
                                        }
                                    }

                                    FieldValue FreeFieldCert = new FieldValue()
                                    {
                                        FieldName = "FreeFieldCert",
                                        Value = ODataTrimDataGetResponseRoot.value.Select(p => p.FreeFieldCert).FirstOrDefault()
                                    };
                                    styleSubentitiesFieldvalues.Add(FreeFieldCert);

                                    var trimconst = ODataTrimDataGetResponseRoot.value.Select(p => p.TrimConst).ToList();
                                    if (trimconst != null || trimconst.Count > 0)
                                    {
                                        List<string> Listallcomp = new List<string>();
                                        foreach (var datacost in trimconst)
                                        {
                                            if (datacost.TrimConstCont != null)
                                            {
                                                var c1 = datacost.TrimConstCont.ContentPercent1;
                                                if (c1 != null)
                                                {
                                                    var comp1 = datacost.TrimConstCont.ContentType1;
                                                    var comp1data = glMapper.GetByID(Convert.ToInt32(comp1), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c1 + "% " + comp1data);
                                                }

                                                var c2 = datacost.TrimConstCont.ContentPercent2;
                                                if (c2 != null)
                                                {
                                                    var comp2 = datacost.TrimConstCont.ContentType2;
                                                    var comp2data = glMapper.GetByID(Convert.ToInt32(comp2), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c2 + "% " + comp2data);
                                                }

                                                var c3 = datacost.TrimConstCont.ContentPercent3;
                                                if (c3 != null)
                                                {
                                                    var comp3 = datacost.TrimConstCont.ContentType3;
                                                    var comp3data = glMapper.GetByID(Convert.ToInt32(comp3), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c3 + "% " + comp3data);
                                                }

                                                var c4 = datacost.TrimConstCont.ContentPercent4;
                                                if (c4 != null)
                                                {
                                                    var comp4 = datacost.TrimConstCont.ContentType4;
                                                    var comp4data = glMapper.GetByID(Convert.ToInt32(comp4), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c4 + "% " + comp4data);
                                                }

                                                var c5 = datacost.TrimConstCont.ContentPercent5;
                                                if (c5 != null)
                                                {
                                                    var comp5 = datacost.TrimConstCont.ContentType5;
                                                    var comp5data = glMapper.GetByID(Convert.ToInt32(comp5), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c5 + "% " + comp5data);
                                                }

                                                var c6 = datacost.TrimConstCont.ContentPercent6;
                                                if (c6 != null)
                                                {
                                                    var comp6 = datacost.TrimConstCont.ContentType6;
                                                    var comp6data = glMapper.GetByID(Convert.ToInt32(comp6), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c6 + "% " + comp6data);
                                                }

                                                var c7 = datacost.TrimConstCont.ContentPercent7;
                                                if (c7 != null)
                                                {
                                                    var comp7 = datacost.TrimConstCont.ContentType7;
                                                    var comp7data = glMapper.GetByID(Convert.ToInt32(comp7), 11).Name;//Component Type Ref Id=11
                                                    Listallcomp.Add(c7 + "% " + comp7data);
                                                }
                                            }

                                            FieldValue Construction = new FieldValue()
                                            {
                                                FieldName = "ConstructionId",
                                                Value = datacost.ConstructionId
                                            };
                                            styleSubentitiesFieldvalues.Add(Construction);


                                            var trimplc = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                            var trimplcs = trimplc.Value == null || string.IsNullOrEmpty(Convert.ToString(trimplc.Value)) ? null : trimplc.Value;
                                            if (trimplcs == null)
                                            {
                                                FieldValue Placement = new FieldValue()
                                                {
                                                    FieldName = "Placement",
                                                    Value = datacost.Placement
                                                };
                                                styleSubentitiesFieldvalues.Add(Placement);
                                            }
                                            else
                                            {
                                                FieldValue Placement = new FieldValue()
                                                {
                                                    FieldName = "Placement",
                                                    Value = trimplcs
                                                };
                                                styleSubentitiesFieldvalues.Add(Placement);
                                            }

                                            trimplcmnt = datacost.Placement;
                                        }

                                        if (Listallcomp.Count > 0 || Listallcomp != null)
                                        {
                                            FieldValue Composition = new FieldValue()
                                            {
                                                FieldName = "Composition",
                                                Value = string.Join(",", Listallcomp)
                                            };
                                            styleSubentitiesFieldvalues.Add(Composition);
                                        }

                                    }

                                    #region not trim library part in bom line 

                                    FieldValue main1 = new FieldValue()
                                    {
                                        FieldName = "IsMainLine",
                                        Value = false
                                    };
                                    styleSubentitiesFieldvalues.Add(main1);

                                    FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                    var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                    if (varCompositionIndicator == null)
                                    {
                                        FieldValue CompositionIndicator = new FieldValue()
                                        {
                                            FieldName = "IsExportAllowed",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                    }
                                    else
                                    {
                                        if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                        {
                                            FieldValue CompositionIndicator = new FieldValue()
                                            {
                                                FieldName = "IsExportAllowed",
                                                Value = true
                                            };
                                            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        }
                                        else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                        {
                                            FieldValue CompositionIndicator = new FieldValue()
                                            {
                                                FieldName = "IsExportAllowed",
                                                Value = false
                                            };
                                            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        }
                                    }

                                    var trimname = stylesub.FieldValues.Find(p => p.FieldName == "Name");
                                    var vartrimname = trimname.Value == null || string.IsNullOrEmpty(Convert.ToString(trimname.Value)) ? null : trimname.Value;
                                    if (vartrimname == null)
                                    {
                                        FieldValue Name = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = ODataTrimDataGetResponseRoot.value.Select(p => p.Name).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Name);
                                    }
                                    else
                                    {
                                        FieldValue Name = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = vartrimname
                                        };
                                        styleSubentitiesFieldvalues.Add(Name);
                                    }

                                    var trimDescription = stylesub.FieldValues.Find(p => p.FieldName == "Description");
                                    var vartrimDescription = trimDescription.Value == null || string.IsNullOrEmpty(Convert.ToString(trimDescription.Value)) ? null : trimDescription.Value;
                                    if (vartrimDescription == null)
                                    {
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = ODataTrimDataGetResponseRoot.value.Select(p => p.Description).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);
                                    }
                                    else
                                    {
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = vartrimDescription
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);
                                    }

                                    var notescheck = stylesub.FieldValues.Find(p => p.FieldName == "Notes");
                                    var notes = notescheck.Value == null || string.IsNullOrEmpty(Convert.ToString(notescheck.Value)) ? null : notescheck.Value;
                                    if (notes == null)
                                    {
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = ODataTrimDataGetResponseRoot.value.Select(p => p.Notes).FirstOrDefault()
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);
                                    }
                                    else
                                    {
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = notes
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);
                                    }

                                    FieldValueInbound trimWeightIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight");
                                    if (trimWeightIb == null || string.IsNullOrEmpty(Convert.ToString(trimWeightIb.Value)))
                                    {
                                        FieldValue Weight1 = new FieldValue()
                                        {
                                            FieldName = "Weight",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(Weight1);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(trimWeightIb.Value), out num1);
                                        decimal value;
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Weight should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        if (decimal.TryParse(Convert.ToString(trimWeightIb.Value), out value) == true)
                                        {
                                            if (value < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Weight cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue Weight1 = new FieldValue()
                                                {
                                                    FieldName = "Weight",
                                                    Value = value
                                                };
                                                styleSubentitiesFieldvalues.Add(Weight1);
                                            }
                                        }
                                        else
                                        {
                                            FieldValue Weight1 = new FieldValue()
                                            {
                                                FieldName = "Weight",
                                                Value = Convert.ToDouble(trimWeightIb.Value)
                                            };
                                            styleSubentitiesFieldvalues.Add(Weight1);
                                        }
                                    }


                                    FieldValueInbound trimWeightUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight UOM");
                                    var vartrimWeightUOM = trimWeightUOMIb == null || string.IsNullOrEmpty(Convert.ToString(trimWeightUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(trimWeightUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                    if (vartrimWeightUOM == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        FieldValue QuantityUOM = new FieldValue()
                                        {
                                            FieldName = "WeightUOMId",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM);

                                    }
                                    else
                                    {
                                        FieldValue QuantityUOM = new FieldValue()
                                        {
                                            FieldName = "WeightUOMId",
                                            Value = vartrimWeightUOM
                                        };
                                        styleSubentitiesFieldvalues.Add(QuantityUOM);
                                    }




                                    FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                    var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                    if (varPart == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue Part = new FieldValue()
                                        {
                                            FieldName = "Part",
                                            Value = varPart
                                        };
                                        styleSubentitiesFieldvalues.Add(Part);
                                    }








                                    FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                    var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                    if (varBOMLineStatus == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(BOM Line Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        FieldValue BOMLineStatus = new FieldValue()
                                        {
                                            FieldName = "BOMLineStatus",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    }
                                    else
                                    {
                                        FieldValue BOMLineStatus = new FieldValue()
                                        {
                                            FieldName = "BOMLineStatus",
                                            Value = varBOMLineStatus
                                        };
                                        styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                    }


                                    FieldValue FromLibrary = new FieldValue()
                                    {
                                        FieldName = "FromLibrary",
                                        Value = 1
                                    };
                                    styleSubentitiesFieldvalues.Add(FromLibrary);

                                    FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                    var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                    if (varOperation == null)
                                    {
                                        FieldValue Operation = new FieldValue()
                                        {
                                            FieldName = "BOLOperationId",
                                            Value = null
                                        };
                                        styleSubentitiesFieldvalues.Add(Operation);
                                    }
                                    else
                                    {
                                        var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                        if (styleid == null)
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                        else
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                    }


                                    FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                    if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                    {
                                        FieldValue CostPrice = new FieldValue()
                                        {
                                            FieldName = "CostPrice",
                                            Value = 0.00
                                        };
                                        styleSubentitiesFieldvalues.Add(CostPrice);
                                    }
                                    else
                                    {
                                        isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                        if (!isNum)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue CostPrice = new FieldValue()
                                            {
                                                FieldName = "CostPrice",
                                                Value = Convert.ToDouble(CostPriceIb.Value)
                                            };
                                            styleSubentitiesFieldvalues.Add(CostPrice);
                                        }
                                    }

                                    #endregion
                                    #endregion
                                }
                                else
                                {
                                    if (StyleBomlinkedStatus.ToUpper() == "YES")
                                    {
                                        #region Trim Data from library if trim is not available in plm

                                        FieldValueInbound CostIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Indicator");
                                        var varCostIndicator = CostIndicatorIb == null || string.IsNullOrEmpty(Convert.ToString(CostIndicatorIb.Value)) ? null : CostIndicatorIb.Value;
                                        if (Convert.ToString(varCostIndicator).ToUpper() == "YES")
                                        {
                                            FieldValue CostIndicator = new FieldValue()
                                            {
                                                FieldName = "IsCostIndicator",
                                                Value = CostIndicatorTypeBOM.True
                                            };
                                            styleSubentitiesFieldvalues.Add(CostIndicator);
                                        }
                                        else
                                        {
                                            FieldValue CostIndicator = new FieldValue()
                                            {
                                                FieldName = "IsCostIndicator",
                                                Value = CostIndicatorTypeBOM.False
                                            };
                                            styleSubentitiesFieldvalues.Add(CostIndicator);
                                        }

                                        FieldValue main1 = new FieldValue()
                                        {
                                            FieldName = "IsMainLine",
                                            Value = false
                                        };
                                        styleSubentitiesFieldvalues.Add(main1);


                                        FieldValueInbound CodeIb = stylesub.FieldValues.Find(p => p.FieldName == "Number");
                                        var varCode = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : Convert.ToString(CodeIb.Value);
                                        if (String.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                                        {
                                            FieldValue Code = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = ""
                                            };
                                            styleSubentitiesFieldvalues.Add(Code);
                                        }
                                        else
                                        {
                                            FieldValue Code = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = varCode
                                            };
                                            styleSubentitiesFieldvalues.Add(Code);
                                            BOMNumber = varCode;
                                        }

                                        FieldValueInbound NameIb = stylesub.FieldValues.Find(p => p.FieldName == "Name");
                                        if (String.IsNullOrEmpty(Convert.ToString(NameIb.Value)))
                                        {
                                            if (!String.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                                            {
                                                FieldValue Name = new FieldValue()
                                                {
                                                    FieldName = "Name",
                                                    Value = CodeIb.Value
                                                };
                                                styleSubentitiesFieldvalues.Add(Name);
                                            }
                                            else
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Name cannot be blank in BOM LINE)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }
                                        else
                                        {
                                            FieldValue Name = new FieldValue()
                                            {
                                                FieldName = "Name",
                                                Value = NameIb.Value
                                            };
                                            styleSubentitiesFieldvalues.Add(Name);
                                        }

                                        FieldValueInbound DescriptionIb = stylesub.FieldValues.Find(p => p.FieldName == "Description");
                                        var varDescription = DescriptionIb == null || String.IsNullOrEmpty(Convert.ToString(DescriptionIb.Value)) ? null : DescriptionIb.Value;
                                        FieldValue Description = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = varDescription
                                        };
                                        styleSubentitiesFieldvalues.Add(Description);


                                        FieldValueInbound CompositionIndicatorIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition Indicator");
                                        var varCompositionIndicator = CompositionIndicatorIb == null || String.IsNullOrEmpty(Convert.ToString(CompositionIndicatorIb.Value)) ? null : CompositionIndicatorIb.Value;
                                        if (varCompositionIndicator == null)
                                        {
                                            FieldValue CompositionIndicator = new FieldValue()
                                            {
                                                FieldName = "IsExportAllowed",
                                                Value = false
                                            };
                                            styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                        }
                                        else
                                        {
                                            if (varCompositionIndicator.ToString().ToUpper() == "YES")
                                            {
                                                FieldValue CompositionIndicator = new FieldValue()
                                                {
                                                    FieldName = "IsExportAllowed",
                                                    Value = true
                                                };
                                                styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                            }
                                            else if (varCompositionIndicator.ToString().ToUpper() == "NO")
                                            {
                                                FieldValue CompositionIndicator = new FieldValue()
                                                {
                                                    FieldName = "IsExportAllowed",
                                                    Value = false
                                                };
                                                styleSubentitiesFieldvalues.Add(CompositionIndicator);
                                            }
                                        }

                                        FieldValueInbound Notes = stylesub.FieldValues.Find(p => p.FieldName == "Notes");
                                        var varNotes = Notes == null || string.IsNullOrEmpty(Convert.ToString(Notes.Value)) ? null : Notes.Value;
                                        FieldValue Note = new FieldValue()
                                        {
                                            FieldName = "Notes",
                                            Value = varNotes
                                        };
                                        styleSubentitiesFieldvalues.Add(Note);


                                        FieldValueInbound ComponentTypeIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Component Type");
                                        var ComponentTypeIb = ComponentTypeIb1 == null || String.IsNullOrEmpty(Convert.ToString(ComponentTypeIb1.Value)) ? null : ComponentTypeIb1.Value;
                                        if (Convert.ToString(ComponentTypeIb).ToUpper() == "TRIM")
                                        {
                                            FieldValue ComponentType = new FieldValue()
                                            {
                                                FieldName = "ComponentType",
                                                Value = Convert.ToInt32(componentTypeBOM.Trim)
                                            };
                                            styleSubentitiesFieldvalues.Add(ComponentType);
                                        }


                                        FieldValueInbound MainCategoryIb = stylesub.FieldValues.Find(p => p.FieldName == "Main Category");
                                        var varMainCategory = MainCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(MainCategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MainCategoryIb.Value), 82).ID);// Trim Main Category Ref Id=82
                                        if (varMainCategory == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(MainCategory dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        else
                                        {
                                            FieldValue MainCategory = new FieldValue()
                                            {
                                                FieldName = "MainCategoryId",
                                                Value = varMainCategory
                                            };
                                            styleSubentitiesFieldvalues.Add(MainCategory);
                                        }

                                        FieldValueInbound CategoryGroupIb = stylesub.FieldValues.Find(p => p.FieldName == "Category Group");
                                        var varCategoryGroup = CategoryGroupIb == null || string.IsNullOrEmpty(Convert.ToString(CategoryGroupIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CategoryGroupIb.Value), 83).ID);//Trim Category Group Ref Id=83
                                        if (varCategoryGroup == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CategoryGroup dropdown value is incorrect) trim. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue CategoryGroup = new FieldValue()
                                            {
                                                FieldName = "ComponentCategoryGroupId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(CategoryGroup);

                                        }
                                        else
                                        {
                                            FieldValue CategoryGroup = new FieldValue()
                                            {
                                                FieldName = "ComponentCategoryGroupId",
                                                Value = varCategoryGroup
                                            };
                                            styleSubentitiesFieldvalues.Add(CategoryGroup);
                                        }

                                        FieldValueInbound CategoryIb = stylesub.FieldValues.Find(p => p.FieldName == "Category");
                                        var varCategory = CategoryIb == null || string.IsNullOrEmpty(Convert.ToString(CategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CategoryIb.Value), 8).ID);//Trim Category Ref Id=8
                                        if (varCategory == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Category dropdown value is incorrect) trim. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue Category = new FieldValue()
                                            {
                                                FieldName = "CategoryId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Category);
                                        }
                                        else
                                        {
                                            FieldValue Category = new FieldValue()
                                            {
                                                FieldName = "CategoryId",
                                                Value = varCategory
                                            };
                                            styleSubentitiesFieldvalues.Add(Category);
                                        }

                                        FieldValueInbound BOMLineStatusIb = stylesub.FieldValues.Find(p => p.FieldName == "BOM Line Status");
                                        var varBOMLineStatus = BOMLineStatusIb == null || string.IsNullOrEmpty(Convert.ToString(BOMLineStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(BOMLineStatusIb.Value), 218).ID);//BOM Line Status Ref Id=218
                                        if (varBOMLineStatus == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(BOM Line Status dropdown value is incorrect)trim. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue BOMLineStatus = new FieldValue()
                                            {
                                                FieldName = "BOMLineStatus",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                        }
                                        else
                                        {
                                            FieldValue BOMLineStatus = new FieldValue()
                                            {
                                                FieldName = "BOMLineStatus",
                                                Value = varBOMLineStatus
                                            };
                                            styleSubentitiesFieldvalues.Add(BOMLineStatus);
                                        }

                                        FieldValueInbound PlacementIb = stylesub.FieldValues.Find(p => p.FieldName == "Placement");
                                        var varPlacement = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value;
                                        FieldValue Placement = new FieldValue()
                                        {
                                            FieldName = "Placement",
                                            Value = varPlacement
                                        };
                                        styleSubentitiesFieldvalues.Add(Placement);

                                        FieldValueInbound CompositionIb = stylesub.FieldValues.Find(p => p.FieldName == "Composition");
                                        var varComposition = CompositionIb == null || string.IsNullOrEmpty(Convert.ToString(CompositionIb.Value)) ? null : CompositionIb.Value;
                                        FieldValue Composition = new FieldValue()
                                        {
                                            FieldName = "Composition",
                                            Value = varComposition
                                        };
                                        styleSubentitiesFieldvalues.Add(Composition);

                                        FieldValueInbound FreeFieldCertIb = stylesub.FieldValues.Find(p => p.FieldName == "Certificate");
                                        var varFreeFieldCert = FreeFieldCertIb == null || string.IsNullOrEmpty(Convert.ToString(FreeFieldCertIb.Value)) ? null : FreeFieldCertIb.Value;
                                        FieldValue FreeFieldCert = new FieldValue()
                                        {
                                            FieldName = "FreeFieldCert",
                                            Value = varFreeFieldCert
                                        };
                                        styleSubentitiesFieldvalues.Add(FreeFieldCert);

                                        FieldValueInbound OperationIb = stylesub.FieldValues.Find(p => p.FieldName == "Operation");
                                        var varOperation = OperationIb == null || string.IsNullOrEmpty(Convert.ToString(OperationIb.Value)) ? null : OperationIb.Value;
                                        if (varOperation == null)
                                        {
                                            FieldValue Operation = new FieldValue()
                                            {
                                                FieldName = "BOLOperationId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Operation);
                                        }
                                        else
                                        {
                                            var styleid = stylebooinfomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));
                                            if (styleid == null)
                                            {
                                                FieldValue Operation = new FieldValue()
                                                {
                                                    FieldName = "BOLOperationId",
                                                    Value = null
                                                };
                                                styleSubentitiesFieldvalues.Add(Operation);
                                            }
                                            else
                                            {
                                                FieldValue Operation = new FieldValue()
                                                {
                                                    FieldName = "BOLOperationId",
                                                    Value = styleid.column.StyleBOLOperation.Select(p => p.Id).FirstOrDefault()
                                                };
                                                styleSubentitiesFieldvalues.Add(Operation);
                                            }
                                        }

                                        FieldValueInbound SupplierIb = stylesub.FieldValues.Find(p => p.FieldName == "Supplier");
                                        var varSupplier = SupplierIb == null || string.IsNullOrEmpty(Convert.ToString(SupplierIb.Value)) ? null : supplierMapper.GetByName(Convert.ToString(SupplierIb.Value));
                                        if (varSupplier == null)
                                        {
                                            ////logflag = 1;
                                            ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Supplier dropdown is incorrect). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue Supplier = new FieldValue()
                                            {
                                                FieldName = "SupplierId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(Supplier);

                                        }
                                        else
                                        {
                                            FieldValue Supplier = new FieldValue()
                                            {
                                                FieldName = "SupplierId",
                                                Value = varSupplier.ID
                                            };
                                            styleSubentitiesFieldvalues.Add(Supplier);

                                            FieldValue SupplierName = new FieldValue()
                                            {
                                                FieldName = "SupplierName",
                                                Value = varSupplier.Name
                                            };
                                            styleSubentitiesFieldvalues.Add(SupplierName);

                                            FieldValue SupplierCode = new FieldValue()
                                            {
                                                FieldName = "SupplierCode",
                                                Value = varSupplier.Code
                                            };
                                            styleSubentitiesFieldvalues.Add(SupplierCode);
                                        }

                                        FieldValueInbound StatusIb = stylesub.FieldValues.Find(p => p.FieldName == "Status");
                                        var varStatusbl = StatusIb == null || string.IsNullOrEmpty(Convert.ToString(StatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(StatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                                        if (StatusIb == null || string.IsNullOrEmpty(Convert.ToString(StatusIb.Value)))
                                        {
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID)//Workflow Status Ref Id=5
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }
                                        else if (varStatusbl == -99999999 || varStatusbl == null)
                                        {
                                            ////logflag = 1;
                                            ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Status dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = ((int?)glMapper.GetByName(StyleStatus, 5).ID)//Workflow Status Ref Id=5
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }
                                        else
                                        {
                                            FieldValue styleStatus = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = varStatusbl
                                            };
                                            styleSubentitiesFieldvalues.Add(styleStatus);
                                        }

                                        FieldValueInbound QuantityIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity");
                                        if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                                        {
                                            FieldValue Quantity1 = new FieldValue()
                                            {
                                                FieldName = "Quantity",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(Quantity1);
                                        }

                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                                            decimal value;
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Quantity should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            if (decimal.TryParse(Convert.ToString(QuantityIb.Value), out value) == true)
                                            {
                                                if (value < 0)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Quantity cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue Quantity1 = new FieldValue()
                                                    {
                                                        FieldName = "Quantity",
                                                        Value = value
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Quantity1);
                                                }
                                            }
                                            else
                                            {
                                                FieldValue Quantity1 = new FieldValue()
                                                {
                                                    FieldName = "Quantity",
                                                    Value = Convert.ToDouble(QuantityIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Quantity1);

                                            }
                                        }

                                        FieldValueInbound WastePercentIb = stylesub.FieldValues.Find(p => p.FieldName == "Waste %");
                                        if (WastePercentIb == null || string.IsNullOrEmpty(Convert.ToString(WastePercentIb.Value)))
                                        {
                                            FieldValue WastePercent = new FieldValue()
                                            {
                                                FieldName = "WastePercent",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(WastePercent);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(WastePercentIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(WastePercentIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                var WastePercentIb1 = stylesub.FieldValues.Find(p => p.FieldName == "Waste %").Value;
                                                if (Convert.ToDouble(WastePercentIb1) >= 101)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Waste percentage should be less than 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue WastePercent = new FieldValue()
                                                    {
                                                        FieldName = "WastePercent",
                                                        Value = Convert.ToDouble(WastePercentIb.Value)
                                                    };
                                                    styleSubentitiesFieldvalues.Add(WastePercent);
                                                }
                                            }
                                        }


                                        var Qnt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                        var Wst = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Waste %").Select(p => p.Value).FirstOrDefault();

                                        var quentity = Convert.ToDouble(Wst);
                                        var Wasteper = Convert.ToDouble(Qnt);

                                        if (Qnt != null && Wst != null)
                                        {

                                            FieldValue WasteQty = new FieldValue()
                                            {
                                                FieldName = "WasteQty",

                                                Value = ((quentity / 100) * Wasteper)

                                            };

                                            styleSubentitiesFieldvalues.Add(WasteQty);
                                        }


                                        // var Qunty = styleSubentitiesFieldvalues.Where(p => p.FieldName == "Quantity").Select(p => p.Value).FirstOrDefault();
                                        var WasteQunt = styleSubentitiesFieldvalues.Where(p => p.FieldName == "WasteQty").Select(p => p.Value).FirstOrDefault();

                                        var QUNTITY = Convert.ToDouble(Qnt);
                                        var WasteQnt = Convert.ToDouble(WasteQunt);


                                        if (QUNTITY != null && WasteQnt != null)
                                        {
                                            FieldValue GrossQuantity = new FieldValue()
                                            {
                                                FieldName = "GrossQuantity",

                                                Value = QUNTITY + WasteQnt

                                            };
                                            styleSubentitiesFieldvalues.Add(GrossQuantity);

                                        }



                                        FieldValueInbound QuantityUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                                        var varQuantityUOM = QuantityUOMIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(QuantityUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                        if (varQuantityUOM == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "QuantityUOMId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }
                                        else
                                        {
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "QuantityUOMId",
                                                Value = varQuantityUOM
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }

                                        FieldValueInbound CostPriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Cost Price");
                                        if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                                        {
                                            FieldValue CostPrice = new FieldValue()
                                            {
                                                FieldName = "CostPrice",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(CostPrice);
                                        }

                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice should be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(CostPriceIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(CostPrice cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue CostPrice = new FieldValue()
                                                {
                                                    FieldName = "CostPrice",
                                                    Value = Convert.ToDouble(CostPriceIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(CostPrice);
                                            }
                                        }



                                        FieldValueInbound CurrencyIb = stylesub.FieldValues.Find(p => p.FieldName == "Currency");
                                        var varCurrency = CurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(CurrencyIb.Value)) ? null : (int?)currencyMapper.GetByName(Convert.ToString(CurrencyIb.Value)).ID;
                                        if (varCurrency == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Currency dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                        }
                                        else
                                        {
                                            FieldValue Currency = new FieldValue()
                                            {
                                                FieldName = "CurrencyId",
                                                Value = varCurrency
                                            };
                                            styleSubentitiesFieldvalues.Add(Currency);
                                        }

                                        FieldValueInbound PurchasePriceIb = stylesub.FieldValues.Find(p => p.FieldName == "Purchase Price");
                                        if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                                        {
                                            FieldValue PurchasePrice = new FieldValue()
                                            {
                                                FieldName = "PurchasePrice",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(PurchasePrice);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num1);
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToDouble(PurchasePriceIb.Value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Purchase Price cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue PurchasePrice = new FieldValue()
                                                {
                                                    FieldName = "PurchasePrice",
                                                    Value = Convert.ToDouble(PurchasePriceIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(PurchasePrice);
                                            }
                                        }

                                        FieldValueInbound ConstructionIb = stylesub.FieldValues.Find(p => p.FieldName == "Construction");
                                        var varConstruction = ConstructionIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIb.Value)) ? null : ConstructionIb.Value;
                                        FieldValue Construction = new FieldValue()
                                        {
                                            FieldName = "ConstructionId",
                                            Value = varConstruction
                                        };
                                        styleSubentitiesFieldvalues.Add(Construction);


                                        FieldValueInbound PartIb = stylesub.FieldValues.Find(p => p.FieldName == "Part");
                                        var varPart = PartIb == null || string.IsNullOrEmpty(Convert.ToString(PartIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PartIb.Value), 111).ID);//Part Ref Id=111
                                        if (varPart == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Part dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue Part = new FieldValue()
                                            {
                                                FieldName = "Part",
                                                Value = varPart
                                            };
                                            styleSubentitiesFieldvalues.Add(Part);
                                        }

                                        FieldValueInbound trimWeightIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight");
                                        if (trimWeightIb == null || string.IsNullOrEmpty(Convert.ToString(trimWeightIb.Value)))
                                        {
                                            FieldValue Weight1 = new FieldValue()
                                            {
                                                FieldName = "Weight",
                                                Value = 0.00
                                            };
                                            styleSubentitiesFieldvalues.Add(Weight1);
                                        }
                                        else
                                        {
                                            isNum = Double.TryParse(Convert.ToString(trimWeightIb.Value), out num1);
                                            decimal value;
                                            if (!isNum)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information (Weight should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            if (decimal.TryParse(Convert.ToString(trimWeightIb.Value), out value) == true)
                                            {
                                                if (value < 0)
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(Weight cannot be negative). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                                else
                                                {
                                                    FieldValue Weight1 = new FieldValue()
                                                    {
                                                        FieldName = "Weight",
                                                        Value = value
                                                    };
                                                    styleSubentitiesFieldvalues.Add(Weight1);
                                                }
                                            }
                                            else
                                            {
                                                FieldValue Weight1 = new FieldValue()
                                                {
                                                    FieldName = "Weight",
                                                    Value = Convert.ToDouble(trimWeightIb.Value)
                                                };
                                                styleSubentitiesFieldvalues.Add(Weight1);
                                            }
                                        }


                                        FieldValueInbound trimWeightUOMIb = stylesub.FieldValues.Find(p => p.FieldName == "Weight UOM");
                                        var vartrimWeightUOM = trimWeightUOMIb == null || string.IsNullOrEmpty(Convert.ToString(trimWeightUOMIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(trimWeightUOMIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                                        if (vartrimWeightUOM == -99999999)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsgBOM + " (QuantityUOM dropdown value is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "WeightUOMId",
                                                Value = null
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);

                                        }
                                        else
                                        {
                                            FieldValue QuantityUOM = new FieldValue()
                                            {
                                                FieldName = "WeightUOMId",
                                                Value = vartrimWeightUOM
                                            };
                                            styleSubentitiesFieldvalues.Add(QuantityUOM);
                                        }



                                        #endregion
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving BOM information(" + TrimNumbeer + " not avaiable in Trim Library)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        goto end;
                                    }
                                }
                            }
                        }
                        #endregion

                        FieldValue TempIdBom = new FieldValue()
                        {
                            FieldName = "TempId",
                            Value = (tempIDGeneration.GetTempID() + BOMNumber + seq)
                        };
                        styleSubentitiesFieldvalues.Add(TempIdBom);

                        objstyleSubEntityOp.subEntities = new List<SubEntity>();

                        #region styleBomline size range
                        //var getsizerangedata = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode));
                        var getsizerangedata = styleOverviewInfo.GetAllStyleInfoBom(id);
                        if (Convert.ToString(COMTYPE).ToUpper() == "STYLE".ToUpper())
                        {
                            // SubEntity lst_subentities_sizerang = new SubEntity();
                            SubEntity obj_SubEntity_BOMLineSizeRange = new SubEntity();

                            var Sizerange = stylesub.FieldValues.Find(p => p.FieldName == "Style Size Range").Value;
                            var Sizes = stylesub.FieldValues.Find(p => p.FieldName == "Style Size Code").Value;

                            #region StyleSize range added in bomlin
                            if (Sizerange == null || string.IsNullOrEmpty(Convert.ToString(Sizerange)))
                            {

                            }
                            else
                            {
                                var sizescount = Sizes.ToString().Split(',').ToList();

                                if (getsizerangedata != null || !string.IsNullOrEmpty(Convert.ToString(getsizerangedata)))
                                {
                                    if (getsizerangedata.column.StyleSizeRanges != null)
                                    {
                                        var bomlinesizecode = getsizerangedata.column.StyleSizeRanges.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(Sizerange).ToUpper());
                                        if (bomlinesizecode != null || !string.IsNullOrEmpty(Convert.ToString(bomlinesizecode)))
                                        {
                                            obj_SubEntity_BOMLineSizeRange.key = 0;
                                            obj_SubEntity_BOMLineSizeRange.subEntity = "BOMLineSizeRange";
                                            List<FieldValue> BOMLineSizeRange_FieldValues = new List<FieldValue>();

                                            FieldValue SizeRangeId = new FieldValue()
                                            {
                                                FieldName = "SizeRangeId",
                                                Value = bomlinesizecode.Select(p => p.SizeRangeId).FirstOrDefault()
                                            };
                                            BOMLineSizeRange_FieldValues.Add(SizeRangeId);

                                            FieldValue ModuleId = new FieldValue()
                                            {
                                                FieldName = "ModuleId",
                                                Value = 1
                                            };
                                            BOMLineSizeRange_FieldValues.Add(ModuleId);

                                            FieldValue IsCompSizeRange = new FieldValue()
                                            {
                                                FieldName = "IsCompSizeRange",
                                                Value = false
                                            };
                                            BOMLineSizeRange_FieldValues.Add(IsCompSizeRange);

                                            List<SubEntity> lst_SubEntities_BOMLineSize = new List<SubEntity>();

                                            var getsizeedata = getsizerangedata.column.StyleSizeRanges.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(Sizerange).ToUpper()).Select(p => p.StyleSizes).ToList();

                                            if (getsizeedata != null || !string.IsNullOrEmpty(Convert.ToString(getsizeedata)) || getsizeedata.Count > 0)
                                            {
                                                foreach (var sizecheck in sizescount)
                                                {
                                                    var qq = bomlinesizecode.Select(p => p.StyleSizes.Where(i => i.Size.SizeCode == sizecheck).Select(l => l.SizeId));
                                                    foreach (var checkingstyle in getsizeedata)
                                                    {
                                                        foreach (var sizeidcheck in checkingstyle)
                                                        {
                                                            var t = sizeidcheck.Size.Name;
                                                            if (t == sizecheck)
                                                            {
                                                                SubEntity obj_SubEntity_BOMLineSize = new SubEntity();
                                                                obj_SubEntity_BOMLineSize.key = 0;
                                                                obj_SubEntity_BOMLineSize.subEntity = "BOMLineSize";

                                                                List<FieldValue> BOMLineSize_FieldValues = new List<FieldValue>();
                                                                FieldValue BOMLineSizeRangeId = new FieldValue()
                                                                {
                                                                    FieldName = "BOMLineSizeRangeId",
                                                                    Value = 0
                                                                };
                                                                BOMLineSize_FieldValues.Add(BOMLineSizeRangeId);

                                                                FieldValue SizeId = new FieldValue()
                                                                {
                                                                    FieldName = "SizeId",
                                                                    Value = sizeidcheck.Size.SizeId
                                                                };
                                                                BOMLineSize_FieldValues.Add(SizeId);

                                                                obj_SubEntity_BOMLineSize.fieldValues = BOMLineSize_FieldValues;
                                                                lst_SubEntities_BOMLineSize.Add(obj_SubEntity_BOMLineSize);
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                                obj_SubEntity_BOMLineSizeRange.fieldValues = BOMLineSizeRange_FieldValues;
                                                obj_SubEntity_BOMLineSizeRange.subEntities = lst_SubEntities_BOMLineSize;
                                                objstyleSubEntityOp.subEntities.Add(obj_SubEntity_BOMLineSizeRange);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion

                            #region style Component Size range added in bomline 
                            //SubEntity lst_subentities_sizerang1 = new SubEntity();
                            SubEntity obj_SubEntity_BOMLineSizeRange1 = new SubEntity();

                            var CompSizerange = stylesub.FieldValues.Find(p => p.FieldName == "Component Size Range").Value;
                            var CompSizes = stylesub.FieldValues.Find(p => p.FieldName == "Component Size Code").Value;
                            if (CompSizerange == null || string.IsNullOrEmpty(Convert.ToString(CompSizerange)))
                            {

                            }
                            else
                            {
                                var compgetsizerangedata = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(firstBOMNumber));
                                if (compgetsizerangedata != null || !string.IsNullOrEmpty(Convert.ToString(compgetsizerangedata)))
                                {
                                    if (compgetsizerangedata.column.StyleSizeRanges != null)
                                    {
                                        var compbomlinesizecode = compgetsizerangedata.column.StyleSizeRanges.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(CompSizerange).ToUpper());
                                        if (compbomlinesizecode != null || !string.IsNullOrEmpty(Convert.ToString(compbomlinesizecode)))
                                        {
                                            obj_SubEntity_BOMLineSizeRange1.key = 0;
                                            obj_SubEntity_BOMLineSizeRange1.subEntity = "BOMLineSizeRange";
                                            List<FieldValue> BOMLineSizeRange_FieldValues = new List<FieldValue>();

                                            FieldValue SizeRangeId = new FieldValue()
                                            {
                                                FieldName = "SizeRangeId",
                                                Value = compbomlinesizecode.Select(p => p.SizeRangeId).FirstOrDefault()
                                            };
                                            BOMLineSizeRange_FieldValues.Add(SizeRangeId);

                                            FieldValue ModuleId = new FieldValue()
                                            {
                                                FieldName = "ModuleId",
                                                Value = 1
                                            };
                                            BOMLineSizeRange_FieldValues.Add(ModuleId);

                                            FieldValue IsCompSizeRange = new FieldValue()
                                            {
                                                FieldName = "IsCompSizeRange",
                                                Value = true
                                            };
                                            BOMLineSizeRange_FieldValues.Add(IsCompSizeRange);

                                            List<SubEntity> lst_SubEntities_BOMLineSize = new List<SubEntity>();

                                            var getsizeedata1 = compgetsizerangedata.column.StyleSizeRanges.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(CompSizerange).ToUpper()).Select(p => p.StyleSizes).ToList();

                                            if (getsizeedata1 != null || !string.IsNullOrEmpty(Convert.ToString(getsizeedata1)) || getsizeedata1.Count > 0)
                                            {
                                                foreach (var checkingstyle in getsizeedata1)
                                                {
                                                    foreach (var sizeidcheck in checkingstyle)
                                                    {
                                                        var t = sizeidcheck.Size.Name;
                                                        if (t == Convert.ToString(CompSizes))
                                                        {
                                                            SubEntity obj_SubEntity_BOMLineSize = new SubEntity();
                                                            obj_SubEntity_BOMLineSize.key = 0;
                                                            obj_SubEntity_BOMLineSize.subEntity = "BOMLineSize";

                                                            List<FieldValue> BOMLineSize_FieldValues = new List<FieldValue>();
                                                            FieldValue BOMLineSizeRangeId = new FieldValue()
                                                            {
                                                                FieldName = "BOMLineSizeRangeId",
                                                                Value = 0
                                                            };
                                                            BOMLineSize_FieldValues.Add(BOMLineSizeRangeId);

                                                            FieldValue SizeId = new FieldValue()
                                                            {
                                                                FieldName = "SizeId",
                                                                Value = sizeidcheck.Size.SizeId
                                                            };
                                                            BOMLineSize_FieldValues.Add(SizeId);

                                                            obj_SubEntity_BOMLineSize.fieldValues = BOMLineSize_FieldValues;
                                                            lst_SubEntities_BOMLineSize.Add(obj_SubEntity_BOMLineSize);
                                                            break;
                                                        }
                                                    }
                                                }
                                                obj_SubEntity_BOMLineSizeRange1.fieldValues = BOMLineSizeRange_FieldValues;
                                                obj_SubEntity_BOMLineSizeRange1.subEntities = lst_SubEntities_BOMLineSize;
                                                objstyleSubEntityOp.subEntities.Add(obj_SubEntity_BOMLineSizeRange1);
                                            }
                                        }
                                    }
                                }
                            }

                            #endregion
                        }
                        #endregion styleBomline size range

                        #region trimBomline size range 
                        if (Convert.ToString(COMTYPE).ToUpper() == "TRIM".ToUpper())
                        {
                            //SubEntity lst_subentities_sizerang = new SubEntity();
                            SubEntity obj_SubEntity_BOMLineSizeRange = new SubEntity();


                            var Sizerange = stylesub.FieldValues.Find(p => p.FieldName == "Style Size Range").Value;
                            var Sizes = stylesub.FieldValues.Find(p => p.FieldName == "Style Size Code").Value;

                            #region StyleSize range added in bomlin
                            if (Sizerange == null || string.IsNullOrEmpty(Convert.ToString(Sizerange)) || Sizes == null || string.IsNullOrEmpty(Convert.ToString(Sizes)))
                            {

                            }
                            else
                            {
                                var sizescount = Sizes.ToString().Split(',').ToList();
                                //var getsizerangedata = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode));
                                if (getsizerangedata != null || !string.IsNullOrEmpty(Convert.ToString(getsizerangedata)))
                                {
                                    if (getsizerangedata.column.StyleSizeRanges != null)
                                    {
                                        var bomlinesizecode = getsizerangedata.column.StyleSizeRanges.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(Sizerange).ToUpper());
                                        if (bomlinesizecode != null || !string.IsNullOrEmpty(Convert.ToString(bomlinesizecode)))
                                        {
                                            obj_SubEntity_BOMLineSizeRange.key = 0;
                                            obj_SubEntity_BOMLineSizeRange.subEntity = "BOMLineSizeRange";
                                            List<FieldValue> BOMLineSizeRange_FieldValues = new List<FieldValue>();

                                            FieldValue SizeRangeId = new FieldValue()
                                            {
                                                FieldName = "SizeRangeId",
                                                Value = bomlinesizecode.Select(p => p.SizeRangeId).FirstOrDefault()
                                            };
                                            BOMLineSizeRange_FieldValues.Add(SizeRangeId);

                                            FieldValue ModuleId = new FieldValue()
                                            {
                                                FieldName = "ModuleId",
                                                Value = 1
                                            };
                                            BOMLineSizeRange_FieldValues.Add(ModuleId);

                                            FieldValue IsCompSizeRange = new FieldValue()
                                            {
                                                FieldName = "IsCompSizeRange",
                                                Value = false
                                            };
                                            BOMLineSizeRange_FieldValues.Add(IsCompSizeRange);

                                            List<SubEntity> lst_SubEntities_BOMLineSize = new List<SubEntity>();

                                            var getsizeedata = getsizerangedata.column.StyleSizeRanges.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(Sizerange).ToUpper()).Select(p => p.StyleSizes).ToList();

                                            if (getsizeedata != null || !string.IsNullOrEmpty(Convert.ToString(getsizeedata)) || getsizeedata.Count > 0)
                                            {
                                                foreach (var sizecheck in sizescount)
                                                {
                                                    var qq = bomlinesizecode.Select(p => p.StyleSizes.Where(i => i.Size.SizeCode.ToUpper() == sizecheck.ToUpper()).Select(l => l.SizeId));
                                                    foreach (var checkingstyle in getsizeedata)
                                                    {
                                                        foreach (var sizeidcheck in checkingstyle)
                                                        {
                                                            var t = sizeidcheck.Size.Name;
                                                            if (t.ToUpper() == sizecheck.ToUpper())
                                                            {
                                                                SubEntity obj_SubEntity_BOMLineSize = new SubEntity();
                                                                obj_SubEntity_BOMLineSize.key = 0;
                                                                obj_SubEntity_BOMLineSize.subEntity = "BOMLineSize";

                                                                List<FieldValue> BOMLineSize_FieldValues = new List<FieldValue>();
                                                                FieldValue BOMLineSizeRangeId = new FieldValue()
                                                                {
                                                                    FieldName = "BOMLineSizeRangeId",
                                                                    Value = 0
                                                                };
                                                                BOMLineSize_FieldValues.Add(BOMLineSizeRangeId);

                                                                FieldValue SizeId = new FieldValue()
                                                                {
                                                                    FieldName = "SizeId",
                                                                    Value = sizeidcheck.Size.SizeId
                                                                };
                                                                BOMLineSize_FieldValues.Add(SizeId);

                                                                obj_SubEntity_BOMLineSize.fieldValues = BOMLineSize_FieldValues;
                                                                lst_SubEntities_BOMLineSize.Add(obj_SubEntity_BOMLineSize);
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                                obj_SubEntity_BOMLineSizeRange.fieldValues = BOMLineSizeRange_FieldValues;
                                                obj_SubEntity_BOMLineSizeRange.subEntities = lst_SubEntities_BOMLineSize;
                                                objstyleSubEntityOp.subEntities.Add(obj_SubEntity_BOMLineSizeRange);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion

                            #region trim component size range added in bomline
                            //SubEntity lst_subentities_sizerang1 = new SubEntity();
                            SubEntity obj_SubEntity_BOMLineSizeRange1 = new SubEntity();

                            var CompSizerange = stylesub.FieldValues.Find(p => p.FieldName == "Component Size Range").Value;
                            var CompSizes = stylesub.FieldValues.Find(p => p.FieldName == "Component Size Code").Value;
                            if (CompSizerange == null || string.IsNullOrEmpty(Convert.ToString(CompSizerange)) || CompSizes == null || string.IsNullOrEmpty(Convert.ToString(CompSizes)))
                            {

                            }
                            else
                            {
                                var compgetsizerangedata = styleBom_trimmapper.GetTrimOverviewByCode(Convert.ToString(firstBOMNumber));
                                if (compgetsizerangedata != null || !string.IsNullOrEmpty(Convert.ToString(compgetsizerangedata)))
                                {
                                    if (compgetsizerangedata.column.TrimSizeRange != null)
                                    {
                                        var compbomlinesizecode = compgetsizerangedata.column.TrimSizeRange.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(CompSizerange).ToUpper());
                                        if (compbomlinesizecode != null || !string.IsNullOrEmpty(Convert.ToString(compbomlinesizecode)))
                                        {
                                            obj_SubEntity_BOMLineSizeRange1.key = 0;
                                            obj_SubEntity_BOMLineSizeRange1.subEntity = "BOMLineSizeRange";
                                            List<FieldValue> BOMLineSizeRange_FieldValues = new List<FieldValue>();

                                            FieldValue SizeRangeId = new FieldValue()
                                            {
                                                FieldName = "SizeRangeId",
                                                Value = compbomlinesizecode.Select(p => p.SizeRangeId).FirstOrDefault()
                                            };
                                            BOMLineSizeRange_FieldValues.Add(SizeRangeId);

                                            FieldValue ModuleId = new FieldValue()
                                            {
                                                FieldName = "ModuleId",
                                                Value = 1
                                            };
                                            BOMLineSizeRange_FieldValues.Add(ModuleId);

                                            FieldValue IsCompSizeRange = new FieldValue()
                                            {
                                                FieldName = "IsCompSizeRange",
                                                Value = true
                                            };
                                            BOMLineSizeRange_FieldValues.Add(IsCompSizeRange);

                                            List<SubEntity> lst_SubEntities_BOMLineSize = new List<SubEntity>();

                                            var getsizeedata1 = compgetsizerangedata.column.TrimSizeRange.Where(p => p.SizeRange.Name.ToUpper() == Convert.ToString(CompSizerange).ToUpper()).Select(p => p.TrimSizes).ToList();

                                            if (getsizeedata1 != null || !string.IsNullOrEmpty(Convert.ToString(getsizeedata1)) || getsizeedata1.Count > 0)
                                            {
                                                foreach (var checkingstyle in getsizeedata1)
                                                {
                                                    foreach (var sizeidcheck in checkingstyle)
                                                    {
                                                        var t = sizeidcheck.Size.Name;
                                                        if (t.ToUpper() == Convert.ToString(CompSizes).ToUpper())
                                                        {
                                                            SubEntity obj_SubEntity_BOMLineSize = new SubEntity();
                                                            obj_SubEntity_BOMLineSize.key = 0;
                                                            obj_SubEntity_BOMLineSize.subEntity = "BOMLineSize";

                                                            List<FieldValue> BOMLineSize_FieldValues = new List<FieldValue>();
                                                            FieldValue BOMLineSizeRangeId = new FieldValue()
                                                            {
                                                                FieldName = "BOMLineSizeRangeId",
                                                                Value = 0
                                                            };
                                                            BOMLineSize_FieldValues.Add(BOMLineSizeRangeId);

                                                            FieldValue SizeId = new FieldValue()
                                                            {
                                                                FieldName = "SizeId",
                                                                Value = sizeidcheck.Size.SizeId
                                                            };
                                                            BOMLineSize_FieldValues.Add(SizeId);

                                                            obj_SubEntity_BOMLineSize.fieldValues = BOMLineSize_FieldValues;
                                                            lst_SubEntities_BOMLineSize.Add(obj_SubEntity_BOMLineSize);
                                                            break;
                                                        }
                                                    }
                                                }
                                                obj_SubEntity_BOMLineSizeRange1.fieldValues = BOMLineSizeRange_FieldValues;
                                                obj_SubEntity_BOMLineSizeRange1.subEntities = lst_SubEntities_BOMLineSize;
                                                objstyleSubEntityOp.subEntities.Add(obj_SubEntity_BOMLineSizeRange1);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion trim component size range added in bomline
                        }
                        #endregion trimBomline size range 

                        #region innerSubentities(Bomline)
                        int sequence = 0;
                        int flag = 0;
                        var subBOMLineCellColorwaysIb = stylesub.FieldValues.Find(p => p.FieldName == "Style Color Code").Value;
                        //objstyleSubEntityOp.subEntities = new List<SubEntity>();
                        var colorcodelist = subBOMLineCellColorwaysIb.ToString().Split(';').ToList();

                        #region old data
                        foreach (var BOMLineCellColorwaySub in colorcodelist)
                        {
                            SubEntity BOMLineColorwayValueSubEntity = new SubEntity();
                            List<SubEntity> lstsub = new List<SubEntity>();
                            List<FieldValue> BOMLineSizeRangeValuesSubentitiesFieldvalues = new List<FieldValue>();
                            BOMLineColorwayValueSubEntity.key = Convert.ToInt32(Key);
                            BOMLineColorwayValueSubEntity.subEntity = "BOMLineCellColorways";

                            //FieldValueInbound StyleColorwayIdIdIb = BOMLineCellColorwaySub.Value.Find(p => p.FieldName == "StyleColorwayCode");
                            var StyleColorwayIdIdIb = BOMLineCellColorwaySub.ToString().Split(',').First();
                            if (String.IsNullOrEmpty(Convert.ToString((StyleColorwayIdIdIb))))
                            {
                                FieldValue StyleColorwayId1 = new FieldValue()
                                {
                                    FieldName = "StyleColorwayId",
                                    Value = StyleColorwayIdIdIb
                                };
                                BOMLineSizeRangeValuesSubentitiesFieldvalues.Add(StyleColorwayId1);
                                goto record_not_insert_inbomline;
                            }
                            else
                            {
                                var styleColorwayId = stylecolorwayIdmapper.StyleBomlineCellColorwayMapper(Convert.ToInt32(styleId));
                                if (styleColorwayId != null)
                                {
                                    foreach (var sty in styleColorwayId)
                                    {
                                        flag = 1;
                                        var colorcode = sty.column.Code;
                                        if (colorcode.ToUpper() == Convert.ToString(StyleColorwayIdIdIb).ToUpper())
                                        {
                                            int? codeexist = sty.column.StyleColorwayId;
                                            FieldValue StyleColorwayId1 = new FieldValue()
                                            {
                                                FieldName = "StyleColorwayId",
                                                Value = codeexist
                                            };
                                            BOMLineSizeRangeValuesSubentitiesFieldvalues.Add(StyleColorwayId1);
                                            break;
                                        }
                                        else
                                        {
                                            flag = 2;

                                        }
                                    }
                                    if (flag == 2)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving some BOM information(Style colorway code in BOMLineCellColorways section is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        goto record_not_insert_inbomline;
                                    }
                                }
                                if (styleColorwayId.Count == 0)
                                {
                                    logflag = 1;
                                    //Style imported sucessfully,Error while saving some BOM information(Color addedin Style color code is not available in this style).
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving some BOM information(Colorway Not Available In This Style)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    goto record_not_insert_inbomline;
                                }
                            }


                            FieldValue TempId = new FieldValue()
                            {
                                FieldName = "TempId",
                                Value = (tempIDGeneration.GetTempID())
                            };
                            BOMLineSizeRangeValuesSubentitiesFieldvalues.Add(TempId);
                            BOMLineColorwayValueSubEntity.fieldValues = (BOMLineSizeRangeValuesSubentitiesFieldvalues);

                            #endregion BOMLineCellColorways

                            #region BOMLineColorways
                            SubEntity BOMLineColorwaysSubentity = new SubEntity();
                            SubEntity BOMLineColorwayValuesSubentity = new SubEntity();


                            //foreach (var styleColoways in subBOMLineCellColorwaysIb)
                            //{

                            //SubEntitiesInbound SubBOMLineColorways = BOMLineCellColorwaySub.SubEntities.Find(p => p.SubEntity == "BOMLineColorways");
                            List<FieldValue> BOMLineColorwaysFieldvaluesobj = new List<FieldValue>();
                            BOMLineColorwaysSubentity.subEntity = "BOMLineColorways";

                            //FieldValueInbound CodeIb = BOMLineCellColorwaySub.FieldValues.Find(p => p.FieldName == "BOMLineCellColorwayCode");
                            var CodeIb = BOMLineCellColorwaySub.ToString().Split(',').Last();//FieldValues.Find(p => p.FieldName == "BOMLineCellColorwayCode");
                            if (String.IsNullOrEmpty(Convert.ToString(CodeIb)))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving some BOM information(Style colorway code in BOMLineCellColorways section is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }

                            var varCode = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb)) ? null : CodeIb;
                            var Color = colorInfo.GetColorInfoByCode(Convert.ToString(varCode));

                            if (Color != null)
                            {
                                FieldValue Code = new FieldValue()
                                {
                                    FieldName = "Code",
                                    Value = Color.column.Code
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(Code);
                                object styleRedValueIb = Color.column.RedValue;
                                var varRedValue = styleRedValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleRedValueIb)) ? null : styleRedValueIb;
                                FieldValue styleRedValue = new FieldValue()
                                {
                                    FieldName = "RedValue",
                                    Value = varRedValue
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleRedValue);

                                object styleColorrngIdIb = Color.column.Id;
                                var varstyleColorrngIdIb = styleColorrngIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorrngIdIb)) ? null : styleColorrngIdIb;
                                FieldValue styleColorrngId = new FieldValue()
                                {
                                    FieldName = "ColorrngId",
                                    Value = varstyleColorrngIdIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleColorrngId);

                                object styleMagentaValueIb = Color.column.MagentaValue;
                                var varstyleMagentaValueIb = styleMagentaValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleMagentaValueIb)) ? null : styleMagentaValueIb;
                                FieldValue styleMagentaValue = new FieldValue()
                                {
                                    FieldName = "MagentaValue",
                                    Value = varstyleMagentaValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleMagentaValue);

                                object NameIb = Color.column.Name;
                                var varNameIb = NameIb == null || string.IsNullOrEmpty(Convert.ToString(NameIb)) ? null : NameIb;
                                FieldValue styleBomColorName = new FieldValue()
                                {
                                    FieldName = "Name",
                                    Value = varNameIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleBomColorName);

                                object styleGreenValueIb = Color.column.GreenValue;
                                var varGreenValueIb = styleGreenValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleGreenValueIb)) ? null : styleGreenValueIb;
                                FieldValue styleGreenValue = new FieldValue()
                                {
                                    FieldName = "GreenValue",
                                    Value = varGreenValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleGreenValue);

                                object styleCyanValueIb = Color.column.CyanValue;
                                var varCyanValueIb = styleCyanValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleCyanValueIb)) ? null : styleCyanValueIb;
                                FieldValue styleCyanValue = new FieldValue()
                                {
                                    FieldName = "CyanValue",
                                    Value = varCyanValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleCyanValue);

                                object styleNRFCodeIb = Color.column.NRFCode;
                                var varNRFCodeIb = styleNRFCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleNRFCodeIb)) ? null : styleNRFCodeIb;
                                FieldValue styleNRFCode = new FieldValue()
                                {
                                    FieldName = "NRFCode",
                                    Value = varNRFCodeIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleNRFCode);

                                object styleBValueIb = Color.column.BValue;
                                var varBValueIb = styleBValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleBValueIb)) ? null : styleBValueIb;
                                FieldValue styleBValue = new FieldValue()
                                {
                                    FieldName = "BValue",
                                    Value = varBValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleBValue);

                                object styleAValueIb = Color.column.AValue;
                                var varAValueIb = styleAValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleAValueIb)) ? null : styleAValueIb;
                                FieldValue styleAValue = new FieldValue()
                                {
                                    FieldName = "AValue",
                                    Value = varAValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleAValue);

                                object styleStatus = Color.column.Status;
                                var varStatusIb = styleStatus == null || string.IsNullOrEmpty(Convert.ToString(styleStatus)) ? null : styleStatus;
                                FieldValue styleStatus1 = new FieldValue()
                                {
                                    FieldName = "Status",
                                    Value = varStatusIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleStatus1);

                                object styleKeyValueIb = Color.column.KeyValue;
                                var varKeyValueIb = styleKeyValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleKeyValueIb)) ? null : styleKeyValueIb;
                                FieldValue styleKeyValue = new FieldValue()
                                {
                                    FieldName = "KeyValue",
                                    Value = varKeyValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleKeyValue);

                                object styleAltNameIb = Color.column.AltName;
                                var varAltNameIb = styleAltNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleAltNameIb)) ? null : styleAltNameIb;
                                FieldValue styleAltName = new FieldValue()
                                {
                                    FieldName = "AltName",
                                    Value = varAltNameIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleAltName);

                                object styleHexValueIb = Color.column.HexValue;
                                var varHexValueIb = styleHexValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleHexValueIb)) ? null : styleHexValueIb;
                                FieldValue styleHexValue = new FieldValue()
                                {
                                    FieldName = "HexValue",
                                    Value = varHexValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleHexValue);

                                object styleBlueValueIb = Color.column.BlueValue;
                                var varBlueValueIb = styleBlueValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleBlueValueIb)) ? null : styleBlueValueIb;
                                FieldValue styleBlueValue = new FieldValue()
                                {
                                    FieldName = "BlueValue",
                                    Value = varBlueValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleBlueValue);

                                object styleTypeIb = Color.column.Type;
                                var varTypeIb = styleTypeIb == null || string.IsNullOrEmpty(Convert.ToString(styleTypeIb)) ? null : styleTypeIb;
                                if (Convert.ToString(varTypeIb) == "Print")
                                {
                                    FieldValue styleType = new FieldValue()
                                    {
                                        FieldName = "Type",
                                        Value = colorTypesEnum.Print //colorTypesEnum.Print
                                    };
                                    BOMLineColorwaysFieldvaluesobj.Add(styleType);

                                }
                                else if (Convert.ToString(varTypeIb) == "Combination")
                                {
                                    FieldValue styleType = new FieldValue()
                                    {
                                        FieldName = "Type",
                                        Value = colorTypesEnum.Combination
                                    };
                                    BOMLineColorwaysFieldvaluesobj.Add(styleType);
                                }
                                else
                                {
                                    FieldValue styleType = new FieldValue()
                                    {
                                        FieldName = "Type",
                                        Value = colorTypesEnum.Single
                                    };
                                    BOMLineColorwaysFieldvaluesobj.Add(styleType);
                                }


                                object styleLightValueIb = Color.column.LightValue;
                                var varLightValueIb = styleLightValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleLightValueIb)) ? null : styleLightValueIb;
                                FieldValue styleLightValue = new FieldValue()
                                {
                                    FieldName = "LightValue",
                                    Value = varLightValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleLightValue);

                                object stylePantoneCodeIb = Color.column.PantoneCode;
                                var varPantoneCodeIb = stylePantoneCodeIb == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCodeIb)) ? null : stylePantoneCodeIb;
                                FieldValue stylePantoneCode = new FieldValue()
                                {
                                    FieldName = "PantoneCode",
                                    Value = varPantoneCodeIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(stylePantoneCode);

                                object styleDescriptionIb = Color.column.Description;
                                var varDescriptionIb = styleDescriptionIb == null || string.IsNullOrEmpty(Convert.ToString(styleDescriptionIb)) ? null : styleDescriptionIb;
                                FieldValue styleDescription = new FieldValue()
                                {
                                    FieldName = "Description",
                                    Value = varDescriptionIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleDescription);

                                object styleYellowValueIb = Color.column.YellowValue;
                                var varYellowValueIb = styleYellowValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleYellowValueIb)) ? null : styleYellowValueIb;
                                FieldValue styleYellowValue = new FieldValue()
                                {
                                    FieldName = "YellowValue",
                                    Value = varYellowValueIb
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleYellowValue);

                                FieldValue styleTempId = new FieldValue()
                                {
                                    FieldName = "TempId",
                                    Value = (tempIDGeneration.GetTempID())
                                };
                                BOMLineColorwaysFieldvaluesobj.Add(styleTempId);


                                #region BOMLineColorwayValues
                                object styleTypeIb1 = Color.column.Type;
                                colorTypesEnum type;
                                Enum.TryParse<colorTypesEnum>(Convert.ToString(styleTypeIb1), out type);

                                colorTypesEnum colorType = type;

                                List<FieldValue> BOMLineColorwayValuesFieldvaluesobj = new List<FieldValue>();
                                if (colorType == colorTypesEnum.Combination)
                                {
                                    BOMLineColorwayValuesSubentity.subEntity = "BOMLineColorwayValues";

                                    FieldValue BOMLineColorwayValuesCode = new FieldValue()
                                    {
                                        FieldName = "Code",
                                        Value = varCode
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(BOMLineColorwayValuesCode);

                                    FieldValue styleRedValuecontent = new FieldValue()
                                    {
                                        FieldName = "RedValue",
                                        Value = styleRedValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleRedValuecontent);

                                    FieldValue styleMagentaValuecontent = new FieldValue()
                                    {
                                        FieldName = "MagentaValue",
                                        Value = varstyleMagentaValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleMagentaValuecontent);

                                    FieldValue styleBomColorNamecontent = new FieldValue()
                                    {
                                        FieldName = "Name",
                                        Value = varNameIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleBomColorNamecontent);

                                    FieldValue styleGreenValuecontent = new FieldValue()
                                    {
                                        FieldName = "GreenValue",
                                        Value = varGreenValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleGreenValuecontent);

                                    FieldValue styleCyanValuecontent = new FieldValue()
                                    {
                                        FieldName = "CyanValue",
                                        Value = varCyanValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleCyanValuecontent);

                                    FieldValue styleNRFCodecontent = new FieldValue()
                                    {
                                        FieldName = "NRFCode",
                                        Value = varNRFCodeIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleNRFCodecontent);

                                    FieldValue styleBValuecontent = new FieldValue()
                                    {
                                        FieldName = "BValue",
                                        Value = varBValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleBValuecontent);

                                    FieldValue styleAValuecontent = new FieldValue()
                                    {
                                        FieldName = "AValue",
                                        Value = varAValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleAValuecontent);

                                    FieldValue styleKeyValuecontent = new FieldValue()
                                    {
                                        FieldName = "KeyValue",
                                        Value = varKeyValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleKeyValuecontent);

                                    FieldValue styleAltNamecontent = new FieldValue()
                                    {
                                        FieldName = "AltName",
                                        Value = varAltNameIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleAltNamecontent);

                                    FieldValue styleHexValuecontent = new FieldValue()
                                    {
                                        FieldName = "HexValue",
                                        Value = varHexValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleHexValuecontent);

                                    FieldValue styleBlueValuecontent = new FieldValue()
                                    {
                                        FieldName = "BlueValue",
                                        Value = varBlueValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleBlueValuecontent);


                                    FieldValue styleLightValuecontent = new FieldValue()
                                    {
                                        FieldName = "LightValue",
                                        Value = varLightValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleLightValuecontent);

                                    FieldValue stylePantoneCodecontent = new FieldValue()
                                    {
                                        FieldName = "PantoneCode",
                                        Value = varPantoneCodeIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(stylePantoneCodecontent);

                                    FieldValue styleDescriptioncontent = new FieldValue()
                                    {
                                        FieldName = "Description",
                                        Value = varDescriptionIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleDescriptioncontent);

                                    FieldValue styleYellowValuecontent = new FieldValue()
                                    {
                                        FieldName = "YellowValue",
                                        Value = varYellowValueIb
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleYellowValuecontent);

                                    FieldValue styleTempIdcontent = new FieldValue()
                                    {
                                        FieldName = "TempId",
                                        Value = (tempIDGeneration.GetTempID())
                                    };
                                    BOMLineColorwayValuesFieldvaluesobj.Add(styleTempIdcontent);


                                    sequence = sequence + 1;
                                    FieldValueInbound SeqIb1 = new FieldValueInbound();
                                    if (SeqIb1 == null || string.IsNullOrEmpty(Convert.ToString(SeqIb1.Value)))
                                    {
                                        FieldValue fvSeq = new FieldValue()
                                        {
                                            FieldName = "Sequence",
                                            Value = sequence
                                        };
                                        BOMLineColorwayValuesFieldvaluesobj.Add(fvSeq);
                                    }
                                    else
                                    {
                                        isNum = Int32.TryParse(Convert.ToString(SeqIb1.Value), out num);
                                        if (!isNum || Convert.ToDouble(SeqIb1.Value) < 0)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " Error while creating Material Bom Line (Seq value should be positive integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            FieldValue fvSeq = new FieldValue()
                                            {
                                                FieldName = "Sequence",
                                                Value = Convert.ToInt32(SeqIb1.Value)
                                            };
                                            BOMLineColorwayValuesFieldvaluesobj.Add(fvSeq);
                                        }
                                    }
                                }
                                BOMLineColorwayValuesSubentity.fieldValues = (BOMLineColorwayValuesFieldvaluesobj);
                                #endregion BOMLineColorwayValues
                            }
                            #endregion BOMLineColorways

                            BOMLineColorwayValueSubEntity.fieldValues = BOMLineSizeRangeValuesSubentitiesFieldvalues;
                            BOMLineColorwayValueSubEntity.subEntities = (lstsub);
                            BOMLineColorwaysSubentity.subEntities = new List<SubEntity>();
                            BOMLineColorwaysSubentity.fieldValues = (BOMLineColorwaysFieldvaluesobj);
                            BOMLineColorwaysSubentity.subEntities.Add(BOMLineColorwayValuesSubentity);
                            BOMLineColorwayValueSubEntity.subEntities.Add(BOMLineColorwaysSubentity);

                            objstyleSubEntityOp.fieldValues = BOMLineSizeRangeValuesSubentitiesFieldvalues;

                            objstyleSubEntityOp.subEntities.Add(BOMLineColorwayValueSubEntity);

                        record_not_insert_inbomline:;
                        }

                        #endregion

                        objstyleSubEntityOp.fieldValues = styleSubentitiesFieldvalues;

                        lststyleSubEntityOp.Add(objstyleSubEntityOp);
                    #endregion innerSubentities(Bomline) 
                    end:;
                    }


                    int mainlineflag = 0;
                    int mainlinecheckflag = 0;
                    List<SubEntity> NewlststyleSubEntityOp = new List<SubEntity>();
                    List<SubEntity> OtherNewlststyleSubEntityOp = new List<SubEntity>();
                    // SubEntity lstLast1 = new SubEntity();
                    if (lststyleSubEntityOp.LastOrDefault() != null)
                    {
                        foreach (var checkmain in lststyleSubEntityOp)
                        {
                            var lastcheckmain = checkmain.fieldValues.Find(p => p.FieldName == "IsMainLine");
                            if (lastcheckmain != null)
                            {
                                if (Convert.ToBoolean(lastcheckmain.Value) == true)
                                {
                                    mainlineflag++;
                                    if (mainlineflag > 1)
                                    {
                                        mainlinecheckflag = 1;
                                    }
                                }
                            }
                        }
                        if (mainlinecheckflag == 1)
                        {
                            if (logflag == 0)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningErrorMsg + "Error while saving some BOM information(Only one MainLine can be tagged as 1)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            foreach (var CheckBOMLINE in lststyleSubEntityOp)
                            {
                                var component = CheckBOMLINE.fieldValues.Find(p => p.FieldName == "ComponentType").Value;
                                if (Convert.ToInt32(component) == 1)
                                {
                                    CheckBOMLINE.fieldValues.RemoveAll(p => p.FieldName == "IsMainLine");
                                    NewlststyleSubEntityOp.Add(CheckBOMLINE);
                                }
                                else
                                {
                                    OtherNewlststyleSubEntityOp.Add(CheckBOMLINE);
                                }
                            }
                            foreach (SubEntity varcheck in NewlststyleSubEntityOp)
                            {
                                var MatComp = varcheck.fieldValues.RemoveAll(p => p.FieldName == "IsMainLine");
                            }
                            NewlststyleSubEntityOp.LastOrDefault().fieldValues.Add(new FieldValue()
                            {
                                FieldName = "IsMainLine",
                                Value = true
                            });
                            lststyleSubEntityOp.Clear();
                            lststyleSubEntityOp = (OtherNewlststyleSubEntityOp);
                            foreach (var var in NewlststyleSubEntityOp)
                            {
                                lststyleSubEntityOp.Add(var);
                            }
                        }
                    }
                    ObjStyleBoms.SubEntities = (lststyleSubEntityOp);
                }
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_STYLE_BOM";
                requestPayload.schema = schema;

                if (logflag == 1)
                {
                    return "unsuccess";
                }

                ExecuteAPI<StyleBOMSaveRequestRoot> request = new ExecuteAPI<StyleBOMSaveRequestRoot>(
                APIList.STYLE_BOM_SAVE,
                requestPayload,
                AppConfigValues.headers);

                string response = request.GetResponseJson();

                StyleBOMSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleBOMSaveResponseRoot>(response);
                if (responseJSON.exception != null)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error in BOM section because BOM API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                #region bomline image

                ////////if (!string.IsNullOrEmpty(responseJSON.styleBOMDto[0].rowVersionText))
                ////////{
                ////////    /*Upload image*/
                ////////    //int sampleid = responseJSON.styleMeasurementDto.styleMeasSampleDto[0].id;
                ////////    //if (imagePresentFlag == 0)
                ////////    //{
                ////////    //    setDefualtImg = true;
                ////////    //}
                ////////    //else if (imagePresentFlag == 1)
                ////////    //{
                ////////    //    setDefualtImg = false;
                ////////    //}
                ////////    //SampleImageUpload imgUplaod = new SampleImageUpload();
                ////////    //imgUplaod.uploadSampleImage(styleId, sampleid, setDefualtImg);

                ////////    var BOMLineData = responseJSON.styleBOMDto[0].bomLineDto;
                ////////    if (BOMLineData != null)
                ////////    {
                ////////        //FilterImagesWithSpecialCharClass filter = new FilterImagesWithSpecialCharClass();
                ////////        //filter.FilterImages();
                ////////        BOMImageUpload bomImgUplaod = new BOMImageUpload();
                ////////        foreach (var bomlinedata in BOMLineData)
                ////////        {
                ////////            int bomlineId = bomlinedata.id;
                ////////            bomImgUplaod.ImgUplaodBOM(imgType, bomlineId, styleId, styleCode, attacodeList[0], altProductCode, seasonCode);
                ////////        }

                ////////        //ImportAttachmentInStyleClass attachmentImportObj = new ImportAttachmentInStyleClass();
                ////////        //attachmentImportObj.styleAttachmentImport(styleId, styleCode);
                ////////        AttachmentBOMImportClass attachmentImportObj = new AttachmentBOMImportClass();
                ////////        attachmentImportObj.importBOMAttachment(styleId, styleCode, altProductCode, seasonCode);
                ////////    }
                ////////}
                #endregion
            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in style BOM." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
            }
            return "success";
        }
    }
}
