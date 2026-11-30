using CommonCL;
using ExecuteAPICL;
//using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimOverview.Save.Request;
using ProductDevelopmentCL.TrimOverview.Save.Response;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using TrimInbound.ExtendedFieldInboundClasses;
using TrimInbound.TrimInboundClasses;
using ViewCL.OData.TrimRespose;

namespace TrimInbound
{
    public class TrimInfoRequestPayload
    {
        List<string> lst = new List<string>();
        TrimOverviewSaveRequestRoot requestPayload = new TrimOverviewSaveRequestRoot();
        GenericLookupMapper glMapper = new GenericLookupMapper();
        PartnerMapper supMapper = new PartnerMapper();
        CurrencyMapper CurrencyMapper = new CurrencyMapper();
        ItemTypeMapper itemtypeMapper = new ItemTypeMapper();
        UserMapper userMapper = new UserMapper();
        AutoGenerateIDMapper autoidMapper = new AutoGenerateIDMapper();
        TrimOverViewMapper trimOverViewMapper = new TrimOverViewMapper();
        Helper helper = new Helper();
        //PartnerMapper supplierMapper = new PartnerMapper();
        ExtendedFieldsMapper EXc = new ExtendedFieldsMapper();
        SupplierDetailListMapper supplierDetailListMapper = new SupplierDetailListMapper();

        /*Trim overview data save */

        public string TrimInfo(string filename, string filecontents)
        {

            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            int? CreatedBy_UserId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CreatedBy_UserId"]);
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            int IDGeneraterCode = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["IDGeneraterCode"]);
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string trmStatus = System.Configuration.ConfigurationManager.AppSettings["TrimStatus"].ToString();
            string ExtendedFieldJson = System.Configuration.ConfigurationManager.AppSettings["ExtendedFieldJson"].ToString();
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int key = 0;
            int logflag = 0;
            int DeserializeFlag = 1;
            bool isNum;
            decimal num2;

            double num1;
            string doubleQuotation = "\"";
            string backslash = "\\";
            string specialCharacters = @"'\;";
            string ErrormsgTrimFailed = "Error: Trim cannot be imported.Error in overview section";
            string successWarningMsgOverview = "Warning: Trim imported.Error while saving ";

            int count = 0;
        start:;
            try
            {
                int ModuleId = 3;
                string ObjectId = "0";
                AutoGenerateIDGetInfoMapper infogetidgen = new AutoGenerateIDGetInfoMapper();
                var dat = infogetidgen.TrimAutoIddInfo(ModuleId, ObjectId);
                var idgenlookup1 = dat.lookupField1;//.Replace(" ", "").ToString();

                var idgenlookup2 = dat.lookupField2;//.Replace(" ", "");
                var datnumber = dat.autoNumberVal.ToList();

                Dictionary<string, string> dict2 = new Dictionary<string, string>();
                Dictionary<string, string> Finaldict = new Dictionary<string, string>();
                Dictionary<string, string> lstnumberval = new Dictionary<string, string>();
                Dictionary<string, string> lookup2 = new Dictionary<string, string>();

                foreach (var numberval in datnumber.Where(a => a.formatTypeName == "Contextual Value").OrderBy(x => x.seq))
                {
                    var type = glMapper.GetbyRefId(numberval.fieldId.Value).LookupType;//numberval.fieldId
                    var idcodename = "Code";
                    if (numberval.codeNameId == 1)
                    {
                        idcodename = "Name";
                    }
                    lstnumberval.Add(type, idcodename);
                }

                TrimInboundClasses.FieldValueInbound fieldvalueip = new TrimInboundClasses.FieldValueInbound();
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                DeserializeFlag = 2;
                {
                    if (inbound == null)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "Error : File can not be blank or incorrect JSON format." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                }
                requestPayload.Key = Convert.ToString(key);
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "CREATED_TRIM_OVERVIEW";
                requestPayload.modifyId = userId;
                requestPayload.ModifyId=Convert.ToString(userId);

                /* Trim Info - Overview */
                List<FieldValueInbound> TrimInfoFieldValuesJson = inbound.TrimOverview.FieldValues;
                List<FieldValue> TrimInfoFieldValues = new List<FieldValue>();

                #region fieldValues
                /* Trim Code */


                if (IDGeneraterCode == 1)
                {
                    FieldValue fvTrimCode = new FieldValue()
                    {
                        FieldName = "Code",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(fvTrimCode);
                }
                else
                {
                    FieldValueInbound CodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Number");
                    char[] specialCharactersArray = specialCharacters.ToCharArray();
                    int index = (Convert.ToString(CodeIb.Value)).IndexOfAny(specialCharactersArray);
                    if (index != -1)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + @"(Trim number contain one of the following special character[! @ # % ^ & / : * ? < > |" + " " + doubleQuotation + " " + backslash + " ])." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsucess";
                    }

                    char[] doubleQuotationArray = doubleQuotation.ToCharArray();
                    int doubleQuotationindex = (Convert.ToString(CodeIb.Value)).IndexOfAny(doubleQuotationArray);
                    if (doubleQuotationindex != -1)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + @"(Trim number contain one of the following special character[! @ # % ^ & / : * ? < > |" + " " + doubleQuotation + " " + backslash + " ])." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsucess";
                    }

                    char[] backslashArray = backslash.ToCharArray();
                    int backslashindex = (Convert.ToString(CodeIb.Value)).IndexOfAny(backslashArray);
                    if (backslashindex != -1)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + @"(Trim number contain one of the following special character[! @ # % ^ & / : * ? < > |" + " " + doubleQuotation + " " + backslash + " ])." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsucess";
                    }
                    if (CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Trim code is mandatory." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        var triminfo = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(CodeIb.Value));
                        if (triminfo != null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Trim Code Already Exist." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        else
                        {
                            FieldValueInbound fvcodeIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Number");
                            FieldValue fvTrimCode = new FieldValue()
                            {
                                FieldName = "Code",
                                Value = Convert.ToString(fvcodeIdIb.Value).Length > 50 ? Convert.ToString(fvcodeIdIb.Value).Substring(0, 50) : Convert.ToString(fvcodeIdIb.Value)
                            };
                            TrimInfoFieldValues.Add(fvTrimCode);
                        }
                    }
                    requestPayload.moduleCode = Convert.ToString(CodeIb.Value);
                    requestPayload.moduleName = Convert.ToString(CodeIb.Value);
                }
                /*Trim MaterialType */
                FieldValueInbound MaterialTypeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MaterialType");
                var materialid = MaterialTypeIb == null || string.IsNullOrEmpty(Convert.ToString(MaterialTypeIb.Value)) ? null : glMapper.GetByName(Convert.ToString(MaterialTypeIb.Value), 31); // "Material Type" Ref ID=31
                var varMaterialType = MaterialTypeIb == null || string.IsNullOrEmpty(Convert.ToString(MaterialTypeIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MaterialTypeIb.Value), 31).ID); // "Material Type" Ref ID=31
                if (varMaterialType == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Material Type  Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvMaterialType = new FieldValue()
                    {
                        FieldName = "MaterialType",
                        Value = varMaterialType
                    };
                    TrimInfoFieldValues.Add(fvMaterialType);
                }

                //if (materialid != null)
                //{
                foreach (var IdgenMaterialtype in lstnumberval)
                {
                    if (IdgenMaterialtype.Key == "Material Type")
                    {
                        if (materialid != null)
                        {
                            if (IdgenMaterialtype.Key.Equals(materialid.LookupType))
                            {
                                if (IdgenMaterialtype.Value.Contains("Code"))
                                {
                                    dict2.Add(materialid.LookupType, materialid.Code);
                                    lookup2.Add("MaterialType", materialid.ID.ToString());

                                }
                                else
                                {
                                    dict2.Add(materialid.LookupType, materialid.Name);
                                    lookup2.Add("MaterialType", materialid.ID.ToString());

                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Material Type", "");
                            lookup2.Add("MaterialType", "".ToString());
                        }
                        break;
                    }
                }
                //}

                /* Trim Name */
                FieldValueInbound NameIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Name");
                if (NameIb == null || string.IsNullOrEmpty(Convert.ToString(NameIb.Value)))
                {
                    FieldValue fvTrimName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(fvTrimName);
                }
                else
                {
                    FieldValue fvTrimName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = Convert.ToString(NameIb.Value).Length > 1024 ? Convert.ToString(NameIb.Value).Substring(0, 1024) : Convert.ToString(NameIb.Value)
                    };
                    TrimInfoFieldValues.Add(fvTrimName);
                }

                /*Trim SeasonId */
                FieldValueInbound fvSeasonIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Season");
                var da = fvSeasonIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvSeasonIdIb.Value)) ? null : glMapper.GetByName(Convert.ToString(fvSeasonIdIb.Value), 58);
                var varSeasonId = fvSeasonIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvSeasonIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvSeasonIdIb.Value), 58).ID);// "Season" Ref ID=58
                if (varSeasonId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Season Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvSeason = new FieldValue()
                    {
                        FieldName = "SeasonId",
                        Value = varSeasonId
                    };
                    TrimInfoFieldValues.Add(fvSeason);
                }
                //if (da != null)
                //{
                foreach (var Idgenseas in lstnumberval)
                {
                    if (Idgenseas.Key == "Season")
                    {
                        if (da != null)
                        {
                            if (Idgenseas.Key.Equals(da.LookupType))
                            {
                                if (Idgenseas.Value.Contains("Code"))
                                {
                                    dict2.Add(da.LookupType, da.Code);
                                    lookup2.Add("SeasonId", da.ID.ToString());
                                }
                                else
                                {
                                    dict2.Add(da.LookupType, da.Name);
                                    lookup2.Add("SeasonId", da.ID.ToString());
                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Season", "");
                            lookup2.Add("SeasonId", "".ToString());
                        }
                        break;
                    }

                }
                //}


                /* Trim Description */
                FieldValueInbound DescriptionIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Description");
                if (DescriptionIb == null || string.IsNullOrEmpty(Convert.ToString(DescriptionIb.Value)))
                {
                    FieldValue fvDescription = new FieldValue()
                    {
                        FieldName = "Description",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(fvDescription);
                }
                else
                {
                    FieldValue fvDescription = new FieldValue()
                    {
                        FieldName = "Description",
                        Value = DescriptionIb == null || string.IsNullOrEmpty(Convert.ToString(DescriptionIb.Value)) ? null : (Convert.ToString(DescriptionIb.Value).Length > 1024 ? Convert.ToString(DescriptionIb.Value).Substring(0, 1024) : Convert.ToString(DescriptionIb.Value))
                    };
                    TrimInfoFieldValues.Add(fvDescription);
                }

                /* Brand Id */
                FieldValueInbound fvBrandIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Brand");
                var varBrandId = fvBrandIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvBrandIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvBrandIdIb.Value), 1).ID);// "Brand" Ref ID=1
                var brand = fvBrandIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvBrandIdIb.Value)) ? null : glMapper.GetByName(Convert.ToString(fvBrandIdIb.Value), 1);// "Brand" Ref ID=1
                if (varBrandId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Brand Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvBrandId = new FieldValue()
                    {
                        FieldName = "BrandId",
                        Value = varBrandId
                    };
                    TrimInfoFieldValues.Add(fvBrandId);
                }

                foreach (var Idgenbrand in lstnumberval)
                {
                    if (Idgenbrand.Key == "Brand")
                    {
                        if (brand != null)
                        {
                            if (Idgenbrand.Key.Equals(brand.LookupType))
                            {
                                if (Idgenbrand.Value.Contains("Code"))
                                {
                                    dict2.Add(brand.LookupType, brand.Code);

                                    lookup2.Add("BrandId", brand.ID.ToString());
                                }
                                else
                                {
                                    dict2.Add(brand.LookupType, brand.Name);
                                    lookup2.Add("BrandId", brand.ID.ToString());
                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Brand", "");
                            lookup2.Add("BrandId", "".ToString());
                        }
                        break;
                    }
                }



                FieldValueInbound trimStatusIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Status");
                var varStatus = trimStatusIb == null || string.IsNullOrEmpty(Convert.ToString(trimStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(trimStatusIb.Value), 5).ID);// "Workflow Status" Ref ID=5
                if (varStatus == null || string.IsNullOrEmpty(Convert.ToString(varStatus)))
                {
                    if (Convert.ToString(trmStatus) == null || string.IsNullOrEmpty(Convert.ToString(trmStatus)))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Status invalid in config file)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        var varConfigStatus = (int?)glMapper.GetByName(Convert.ToString(trmStatus), 5).ID;// "Workflow Status" Ref ID=5
                        if (varConfigStatus == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Status invalid in config file)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvStatus = new FieldValue()
                            {
                                FieldName = "Status",
                                Value = varConfigStatus
                            };
                            TrimInfoFieldValues.Add(fvStatus);
                        }
                    }
                }
                else if (varStatus == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Status Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvStatus = new FieldValue()
                    {
                        FieldName = "Status",
                        Value = varStatus
                    };
                    TrimInfoFieldValues.Add(fvStatus);
                }

                /*Trim DivisionId */
                FieldValueInbound fvDivisionIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Division");
                var varDivisionId = fvDivisionIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvDivisionIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvDivisionIdIb.Value), 90).ID);// "Division" Ref ID=90

                var divid = fvDivisionIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvDivisionIdIb.Value)) ? null : glMapper.GetByName(Convert.ToString(fvDivisionIdIb.Value), 90);// "Division" Ref ID=90
                if (varDivisionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Division Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvDivisionId = new FieldValue()
                    {
                        FieldName = "DivisionId",
                        Value = varDivisionId
                    };
                    TrimInfoFieldValues.Add(fvDivisionId);
                }

                foreach (var Idgendivid in lstnumberval)
                {
                    if (Idgendivid.Key == "Division")
                    {
                        if (divid != null)
                        {
                            if (Idgendivid.Key.Equals(divid.LookupType))
                            {
                                if (Idgendivid.Value.Contains("Code"))
                                {
                                    dict2.Add(divid.LookupType, divid.Code);
                                    lookup2.Add("DivisionId", divid.ID.ToString());
                                }
                                else
                                {
                                    dict2.Add(divid.LookupType, divid.Name);
                                    lookup2.Add("DivisionId", divid.ID.ToString());
                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Division", "");
                            lookup2.Add("DivisionId", "".ToString());
                        }
                        break;
                    }
                }


                /*Trim MainCategoryId */
                FieldValueInbound fvMainCategoryIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MainCategory");
                var varMainCategoryId = fvMainCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvMainCategoryIdIb.Value), 82).ID);//"Trim Main Category" Ref ID =82
                var maincatId = fvMainCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainCategoryIdIb.Value)) ? null : glMapper.GetByName(Convert.ToString(fvMainCategoryIdIb.Value), 82);//"Trim Main Category" Ref ID =82
                if (varMainCategoryId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (MainCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvMainCategoryId = new FieldValue()
                    {
                        FieldName = "MainCategoryId",
                        Value = varMainCategoryId
                    };
                    TrimInfoFieldValues.Add(fvMainCategoryId);
                }

                //if (maincatId != null)
                //{
                foreach (var IdgenmaincatId in lstnumberval)
                {
                    if (IdgenmaincatId.Key == "Trim Main Category")
                    {
                        if (maincatId != null)
                        {
                            if (IdgenmaincatId.Key.Equals(maincatId.LookupType))
                            {
                                if (IdgenmaincatId.Value.Contains("Code"))
                                {
                                    dict2.Add(maincatId.LookupType, maincatId.Code);
                                    lookup2.Add("MainCategoryId", maincatId.ID.ToString());
                                }
                                else
                                {
                                    dict2.Add(maincatId.LookupType, maincatId.Name);
                                    lookup2.Add("MainCategoryId", maincatId.ID.ToString());

                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Trim Main Category", "");
                            lookup2.Add("MainCategoryId", "".ToString());
                        }
                        break;
                    }

                }

                //}

                FieldValueInbound TrimCategoryIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Category");
                var IDTrimCategory = TrimCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(TrimCategoryIb.Value)) ? null : glMapper.GetByName(Convert.ToString(TrimCategoryIb.Value), 8);
                var varTrimCategory = TrimCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(TrimCategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(TrimCategoryIb.Value), 8).ID);//"Trim Category" Ref ID =8
                var varTrimCategoryCode = TrimCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(TrimCategoryIb.Value)) ? null : (glMapper.GetByName(Convert.ToString(TrimCategoryIb.Value), 8).Code);
                if (varTrimCategory == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Category Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvTrimCategory = new FieldValue()
                    {
                        FieldName = "TrimCategory",
                        Value = varTrimCategory
                    };
                    TrimInfoFieldValues.Add(fvTrimCategory);
                }

                //if (IDTrimCategory != null)
                //{
                foreach (var IdgenIDTrimCategory in lstnumberval)
                {
                    if (IdgenIDTrimCategory.Key == "Trim Category")
                    {
                        if (IDTrimCategory != null)
                        {
                            if (IdgenIDTrimCategory.Key.Equals(IDTrimCategory.LookupType))
                            {
                                if (IdgenIDTrimCategory.Value.Contains("Code"))
                                {
                                    dict2.Add(IDTrimCategory.LookupType, IDTrimCategory.Code);
                                    lookup2.Add("TrimCategory", IDTrimCategory.ID.ToString());
                                }
                                else
                                {
                                    dict2.Add(IDTrimCategory.LookupType, IDTrimCategory.Name);
                                    lookup2.Add("TrimCategory", IDTrimCategory.ID.ToString());
                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Trim Category", "");
                            lookup2.Add("TrimCategory", "".ToString());
                        }
                        break;
                    }

                }

                //}
                /*Trim CategoryGroup */
                FieldValueInbound fvCategoryGroupIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "CategoryGroup");
                var varCategoryGroup = fvCategoryGroupIb == null || string.IsNullOrEmpty(Convert.ToString(fvCategoryGroupIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvCategoryGroupIb.Value), 83).ID);//"Trim Category Group" Ref ID =83
                var trimmid = fvCategoryGroupIb == null || string.IsNullOrEmpty(Convert.ToString(fvCategoryGroupIb.Value)) ? null : glMapper.GetByName(Convert.ToString(fvCategoryGroupIb.Value), 83);//"Trim Category Group" Ref ID =83
                if (varCategoryGroup == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Category Group Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvCategoryGroup = new FieldValue()
                    {
                        FieldName = "CategoryGroup",
                        Value = varCategoryGroup
                    };
                    TrimInfoFieldValues.Add(fvCategoryGroup);
                }


                //if (trimmid != null)
                //{
                foreach (var Idgentrimmid in lstnumberval)
                {
                    if (Idgentrimmid.Key == "Trim Category Group")
                    {
                        if (trimmid != null)
                        {
                            if (Idgentrimmid.Key.Equals(trimmid.LookupType))
                            {
                                if (Idgentrimmid.Value.Contains("Code"))
                                {
                                    dict2.Add(trimmid.LookupType, trimmid.Code);
                                    lookup2.Add("CategoryGroup", trimmid.ID.ToString());

                                }
                                else
                                {
                                    dict2.Add(trimmid.LookupType, trimmid.Name);
                                    lookup2.Add("CategoryGroup", trimmid.ID.ToString());
                                }
                            }
                        }
                        else
                        {
                            dict2.Add("Trim Category Group", "");
                            lookup2.Add("CategoryGroup", "".ToString());
                        }
                        break;
                    }
                }

                //}

                /*Trim QuantityUOMId */
                FieldValueInbound fvQuantityUOMIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "QuantityUOM");
                var varQuantityUOMId = fvQuantityUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvQuantityUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvQuantityUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                if (varQuantityUOMId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Quantity UOM  Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvQuantityUOM = new FieldValue()
                    {
                        FieldName = "QuantityUOMId",
                        Value = varQuantityUOMId
                    };
                    TrimInfoFieldValues.Add(fvQuantityUOM);
                }

                /*Material deliveriesId */
                FieldValueInbound fvdeliveriesIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Deliveries");
                var vadeliveryId = fvdeliveriesIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvdeliveriesIdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvdeliveriesIdIb.Value), 76, "Genericlookup"));//Deliveries Ref Id=76
                if (vadeliveryId == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Delivery Drop Down lookup value is not matching." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (vadeliveryId == "" || vadeliveryId == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "DeliveriesIdList",
                        Value = vadeliveryId
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue materialDelivery = new FieldValue()
                    {
                        FieldName = "DeliveriesIdList",
                        // Value = vadeliveryId
                        Value = Array.ConvertAll(vadeliveryId.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(materialDelivery);
                }

                /*Trim UserDefinedField1 */
                FieldValueInbound fvUserDefinedField1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField1");
                var varfvUserDefinedField1 = fvUserDefinedField1Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField1Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField1Ib.Value), 119).ID);//"Trim User Defined Field 1" Ref Id=119
                if (varfvUserDefinedField1 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField1 = new FieldValue()
                    {
                        FieldName = "UserDefinedField1",
                        Value = varfvUserDefinedField1
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField1);
                }

                /*Trim UserDefinedField2 */
                FieldValueInbound fvUserDefinedField2Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField2");
                var varfvUserDefinedField2 = fvUserDefinedField2Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField2Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField2Ib.Value), 120).ID);//"Trim User Defined Field 2" Ref Id=120
                if (varfvUserDefinedField2 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField2 = new FieldValue()
                    {
                        FieldName = "UserDefinedField2",
                        Value = varfvUserDefinedField2
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField2);
                }

                /*Trim UserDefinedField3 */
                FieldValueInbound fvUserDefinedField3Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField3");
                var varfvUserDefinedField3 = fvUserDefinedField3Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField3Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField3Ib.Value), 160).ID);//"Trim User Defined Field 3" Ref Id=160
                if (varfvUserDefinedField3 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField3 = new FieldValue()
                    {
                        FieldName = "UserDefinedField3",
                        Value = varfvUserDefinedField3
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField3);
                }

                /*Trim UserDefinedField4 */
                FieldValueInbound fvUserDefinedField4Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField4");
                var varfvUserDefinedField4 = fvUserDefinedField4Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField4Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField4Ib.Value), 161).ID);//"Trim User Defined Field 4" Ref Id=161
                if (varfvUserDefinedField4 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField4 = new FieldValue()
                    {
                        FieldName = "UserDefinedField4",
                        Value = varfvUserDefinedField4
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField4);
                }

                /*Trim UserDefinedField8 */
                FieldValueInbound fvUserDefinedField8Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField8");
                var varfvUserDefinedField8 = fvUserDefinedField8Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField8Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField8Ib.Value), 180).ID);//"Trim User Defined Field 8" Ref ID=180
                if (varfvUserDefinedField8 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 8 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField8 = new FieldValue()
                    {
                        FieldName = "UserDefinedField08",
                        Value = varfvUserDefinedField8
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField8);
                }

                /*Trim UserDefinedField9 */
                FieldValueInbound fvUserDefinedField9Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField9");
                var varfvUserDefinedField9 = fvUserDefinedField9Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField9Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField9Ib.Value), 181).ID);//"Trim User Defined Field 9" Ref ID=181
                if (varfvUserDefinedField9 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 9 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField9 = new FieldValue()
                    {
                        FieldName = "UserDefinedField09",
                        Value = varfvUserDefinedField9
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField9);
                }

                /*Trim UserDefinedField10 */
                FieldValueInbound fvUserDefinedField10Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField10");
                var varfvUserDefinedField10 = fvUserDefinedField10Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField10Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField10Ib.Value), 182).ID);//"Trim User Defined Field 10" Ref ID=182
                if (varfvUserDefinedField10 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 10 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField10 = new FieldValue()
                    {
                        FieldName = "UserDefinedField10",
                        Value = varfvUserDefinedField10
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField10);
                }

                /*Trim UserDefinedField11 */
                FieldValueInbound fvUserDefinedField11Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField11");
                var varfvUserDefinedField11 = fvUserDefinedField11Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField11Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField11Ib.Value), 183).ID);//"Trim User Defined Field 11" Ref ID=183
                if (varfvUserDefinedField11 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 11 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvfvUserDefinedField11 = new FieldValue()
                    {
                        FieldName = "UserDefinedField11",
                        Value = varfvUserDefinedField11
                    };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField11);
                }

                /*Material UserDefinedField12 */
                FieldValueInbound fvUserDefinedField12Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField12");
                var varUserDefinedField12 = fvUserDefinedField12Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField12Ib.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField12Ib.Value), 199, "Genericlookup"));//"Trim User Defined Field 12" Ref ID=199
                if (varUserDefinedField12 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField12 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varUserDefinedField12 == "" || varUserDefinedField12 == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "UserDefinedField12Ids",
                        Value = varUserDefinedField12
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue fvUserDefinedField12 = new FieldValue()
                    {
                        FieldName = "UserDefinedField12Ids",
                        Value = varUserDefinedField12
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField12);
                }

                /*Material UserDefinedField13 */
                FieldValueInbound fvUserDefinedField13Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField13");
                var varUserDefinedField13 = fvUserDefinedField13Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField13Ib.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField13Ib.Value), 200, "Genericlookup"));//"Trim User Defined Field 13" Ref ID=200
                if (varUserDefinedField13 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField13 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varUserDefinedField13 == "" || varUserDefinedField13 == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "UserDefinedField13Ids",
                        Value = varUserDefinedField13
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue fvUserDefinedField13 = new FieldValue()
                    {
                        FieldName = "UserDefinedField13Ids",
                        Value = varUserDefinedField13
                        //Value = Array.ConvertAll(varUserDefinedField13.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField13);
                }

                /*Material UserDefinedField14 */
                FieldValueInbound fvUserDefinedField14Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField14");
                var varUserDefinedField14 = fvUserDefinedField14Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField14Ib.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField14Ib.Value), 205, "Genericlookup"));//"Trim User Defined Field 14" Ref ID=205
                if (varUserDefinedField14 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField14 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varUserDefinedField14 == "" || varUserDefinedField14 == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "UserDefinedField14Ids",
                        Value = varUserDefinedField14
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue fvUserDefinedField14 = new FieldValue()
                    {
                        FieldName = "UserDefinedField14Ids",
                        Value = varUserDefinedField14
                        //Value = Array.ConvertAll(varUserDefinedField14.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField14);
                }


                /*Material UserDefinedField15 */
                FieldValueInbound fvUserDefinedField15Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField15");
                var varUserDefinedField15 = fvUserDefinedField15Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField15Ib.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField15Ib.Value), 206, "Genericlookup"));//"Trim User Defined Field 15" Ref ID=206
                if (varUserDefinedField15 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField15 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varUserDefinedField15 == "" || varUserDefinedField15 == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "UserDefinedField15Ids",
                        Value = varUserDefinedField15
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue fvUserDefinedField15 = new FieldValue()
                    {
                        FieldName = "UserDefinedField15Ids",
                        Value = varUserDefinedField15
                        //Value = Array.ConvertAll(varUserDefinedField15.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField15);
                }

                /*Material UserDefinedField16 */
                FieldValueInbound fvUserDefinedField16Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField16");
                var varUserDefinedField16 = fvUserDefinedField16Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField16Ib.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField16Ib.Value), 207, "Genericlookup"));//"Trim User Defined Field 16" Ref ID=207
                if (varUserDefinedField16 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField16 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varUserDefinedField16 == "" || varUserDefinedField16 == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "UserDefinedField16Ids",
                        Value = varUserDefinedField16
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue fvUserDefinedField16 = new FieldValue()
                    {
                        FieldName = "UserDefinedField16Ids",
                        Value = varUserDefinedField16
                        //Value = Array.ConvertAll(varUserDefinedField16.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField16);
                }

                /*Material UserDefinedField17 */
                FieldValueInbound fvUserDefinedField17Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField17");
                var varUserDefinedField17 = fvUserDefinedField17Ib == null || string.IsNullOrEmpty(Convert.ToString(fvUserDefinedField17Ib.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField17Ib.Value), 208, "Genericlookup"));//"Trim User Defined Field 17" Ref ID=208
                                                                                                                                                                                                                                                             //if (varUserDefinedField16 == Convert.ToString(-99999999))
                if (varUserDefinedField17 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField17 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varUserDefinedField17 == "" || varUserDefinedField17 == null)
                {
                    FieldValue fvUserDefinedField7 = new FieldValue()
                    {
                        FieldName = "UserDefinedField17Ids",
                        Value = varUserDefinedField17
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField7);
                }
                else
                {
                    FieldValue fvUserDefinedField17 = new FieldValue()
                    {
                        FieldName = "UserDefinedField17Ids",
                        Value = varUserDefinedField17
                        //Value = Array.ConvertAll(varUserDefinedField17.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField17);
                }
                /* Operational*/                        /* Added by Ravi 03-08-2026 */
                FieldValueInbound fvOperationalIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Operational");
                if (fvOperationalIb != null && fvOperationalIb.Value != null)
                {
                    FieldValue fvOperational = new FieldValue()
                    {
                        FieldName = "Operational",
                        Value = fvOperationalIb.Value
                    };

                    TrimInfoFieldValues.Add(fvOperational);
                }
                else
                {
                    FieldValue fvOperational = new FieldValue()
                    {
                        FieldName = "Operational",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(fvOperational);
                }
                /* Material FreeField1 */
                FieldValueInbound fvFreeField1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField1");
                FieldValue fvFreeField1 = new FieldValue()
                {
                    FieldName = "FreeField1",
                    Value = fvFreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(fvFreeField1Ib.Value)) ? null : (Convert.ToString(fvFreeField1Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField1Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField1Ib.Value))
                };
                TrimInfoFieldValues.Add(fvFreeField1);

                /* Material FreeField2 */
                FieldValueInbound fvFreeField2Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField2");
                FieldValue fvFreeField2 = new FieldValue()
                {
                    FieldName = "FreeField2",
                    Value = fvFreeField2Ib == null || string.IsNullOrEmpty(Convert.ToString(fvFreeField2Ib.Value)) ? null : (Convert.ToString(fvFreeField2Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField2Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField2Ib.Value))
                };
                TrimInfoFieldValues.Add(fvFreeField2);

                /* Material FreeField3 */
                FieldValueInbound fvFreeField3Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField3");
                FieldValue fvFreeField3 = new FieldValue()
                {
                    FieldName = "FreeField3",
                    Value = fvFreeField3Ib == null || string.IsNullOrEmpty(Convert.ToString(fvFreeField3Ib.Value)) ? null : (Convert.ToString(fvFreeField3Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField3Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField3Ib.Value))
                };
                TrimInfoFieldValues.Add(fvFreeField3);

                /* Material FreeField4 */
                FieldValueInbound fvFreeField4Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField4");
                FieldValue fvFreeField4 = new FieldValue()
                {
                    FieldName = "FreeField4",
                    Value = fvFreeField4Ib == null || string.IsNullOrEmpty(Convert.ToString(fvFreeField4Ib.Value)) ? null : (Convert.ToString(fvFreeField4Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField4Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField4Ib.Value))
                };
                TrimInfoFieldValues.Add(fvFreeField4);

                /*Trim Mill */
                FieldValueInbound MillIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Mill");
                var VarMill = MillIb == null || string.IsNullOrEmpty(Convert.ToString(MillIb.Value)) ? null : (int?)(supMapper.GetSupplierMillIdbyName(Convert.ToString(MillIb.Value)).ID);
                if (VarMill == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Mill Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvMill = new FieldValue()
                    {
                        FieldName = "SupplierMillId",
                        Value = VarMill
                    };
                    TrimInfoFieldValues.Add(fvMill);
                }

                /*ChemicalWarning */
                FieldValueInbound ChemicalWarningIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "ChemicalWarning");
                string chemicalwarming = ChemicalWarningIb == null || string.IsNullOrEmpty(ChemicalWarningIb.Value.ToString()) ? null : ChemicalWarningIb.Value.ToString();

                var IsIsChemicalWarningField = chemicalwarming;
                if (IsIsChemicalWarningField == null)
                {
                    IsIsChemicalWarningField = "0";
                }
                if (IsIsChemicalWarningField.ToUpper() == "YES")
                {
                    IsIsChemicalWarningField = "1";
                }
                else if (IsIsChemicalWarningField.ToUpper() == "NO")
                {
                    IsIsChemicalWarningField = "0";
                }

                FieldValue ChemicalWarningId = new FieldValue()
                {
                    FieldName = "IsChemicalWarning",
                    Value = IsIsChemicalWarningField
                };
                TrimInfoFieldValues.Add(ChemicalWarningId);

                /*CriticalMaterial */
                FieldValueInbound CriticalMaterialIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "CriticalMaterial");
                string criticalMaterial = CriticalMaterialIb == null || string.IsNullOrEmpty(CriticalMaterialIb.Value.ToString()) ? null : CriticalMaterialIb.Value.ToString();
                var IsCriticalMaterial = criticalMaterial;
                if (IsCriticalMaterial == null)
                {
                    IsCriticalMaterial = "0";
                }
                if (IsCriticalMaterial.ToUpper() == "YES")
                {
                    IsCriticalMaterial = "1";
                }
                else if (IsCriticalMaterial.ToUpper() == "NO")
                {
                    IsCriticalMaterial = "0";
                }

                FieldValue CriticalMaterialId = new FieldValue()
                {
                    FieldName = "IsCriticalMaterial",
                    Value = IsCriticalMaterial
                };
                TrimInfoFieldValues.Add(CriticalMaterialId);


                /* Material Subentities Waste */
                FieldValueInbound WastePercent1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Waste%");

                if (WastePercent1Ib == null || string.IsNullOrEmpty(Convert.ToString(WastePercent1Ib.Value)))
                {
                    FieldValue WastePercent = new FieldValue()
                    {
                        FieldName = "WastePercent",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(WastePercent);
                }
                else
                {
                    isNum = Decimal.TryParse(Convert.ToString(WastePercent1Ib.Value), out num2);
                    if (!isNum || Convert.ToDouble(WastePercent1Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (WastePercent should be greater than or equal to zero)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent1 = new FieldValue()
                        {
                            FieldName = "WastePercent",
                            Value = Convert.ToDouble(WastePercent1Ib.Value)
                        };
                        TrimInfoFieldValues.Add(ContPercent1);
                    }
                }

                /*Trim Certificate */
                FieldValueInbound CertificateIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Certificate");
                FieldValue fvCertificate = new FieldValue()
                {
                    FieldName = "FreeFieldCert",
                    Value = CertificateIb == null || string.IsNullOrEmpty(Convert.ToString(CertificateIb.Value)) ? null : (Convert.ToString(CertificateIb.Value).Length > 255 ? Convert.ToString(CertificateIb.Value).Substring(0, 255) : Convert.ToString(CertificateIb.Value))
                };
                TrimInfoFieldValues.Add(fvCertificate);

                /*item type */
                FieldValueInbound materialOpItemTempIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "ItemType");
                var varOpItemTemp = materialOpItemTempIdIb == null || string.IsNullOrEmpty(Convert.ToString(materialOpItemTempIdIb.Value)) ? null : (int?)(itemtypeMapper.GetByName(Convert.ToString(materialOpItemTempIdIb.Value)).ID);
                if (varOpItemTemp == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (ItemType Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    FieldValue materialOpItemTempId = new FieldValue()
                    {
                        FieldName = "OpItemTempId",
                        Value = varOpItemTemp
                    };
                    TrimInfoFieldValues.Add(materialOpItemTempId);
                }

                /* DateField1 */
                DateTimeFormatInfo dateFormat = new DateTimeFormatInfo();
                DateTime date1 = DateTime.MinValue;

                FieldValueInbound DateField1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "DateField1");
                if (DateField1Ib == null || string.IsNullOrEmpty(Convert.ToString(DateField1Ib.Value)))
                {
                    FieldValue DateField1 = new FieldValue()
                    {
                        FieldName = "DateField1",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(DateField1);
                }
                else
                {
                    if (DateTime.TryParseExact(Convert.ToString(DateField1Ib.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue DateField1 = new FieldValue()
                        {
                            FieldName = "DateField1",
                            Value = DateField1Ib.Value
                        };
                        TrimInfoFieldValues.Add(DateField1);
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (DateField1 is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }

                /* DateField2*/
                FieldValueInbound DateField2Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "DateField2");
                if (DateField2Ib == null || string.IsNullOrEmpty(Convert.ToString(DateField2Ib.Value)))
                {
                    FieldValue DateField2 = new FieldValue()
                    {
                        FieldName = "DateField2",
                        Value = null
                    };
                    TrimInfoFieldValues.Add(DateField2);
                }
                else
                {
                    if (DateTime.TryParseExact(Convert.ToString(DateField2Ib.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue DateField2 = new FieldValue()
                        {
                            FieldName = "DateField2",
                            Value = DateField2Ib.Value
                        };
                        TrimInfoFieldValues.Add(DateField2);
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (DateField2 is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }


                /* Material Hts code */
                FieldValueInbound materialHtsCodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "HTSCode");
                var varmaterialHtsCodeIb = materialHtsCodeIb == null || string.IsNullOrEmpty(Convert.ToString(materialHtsCodeIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(materialHtsCodeIb.Value), 98).ID);//HTS Ref Id=98
                if (varmaterialHtsCodeIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (HtsCode Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue materialHtsCode = new FieldValue()
                    {
                        FieldName = "HtsCode",
                        Value = varmaterialHtsCodeIb
                    };
                    TrimInfoFieldValues.Add(materialHtsCode);
                }

                ///* Material Subentities Placement */
                //FieldValueInbound PlacementIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Placement");
                //FieldValue Placement = new FieldValue()
                //{
                //    FieldName = "Placement",
                //    Value = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value
                //};
                //TrimInfoFieldValues.Add(Placement);

                /*Trim Notes */
                FieldValueInbound NotesIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Notes");
                FieldValue fvNotes = new FieldValue()
                {
                    FieldName = "Notes",
                    Value = NotesIb == null || string.IsNullOrEmpty(Convert.ToString(NotesIb.Value)) ? null : (Convert.ToString(NotesIb.Value).Length > 1024 ? Convert.ToString(NotesIb.Value).Substring(0, 1024) : Convert.ToString(NotesIb.Value))
                };
                TrimInfoFieldValues.Add(fvNotes);

                /* Material numeric value 1 */
                FieldValueInbound NumericValue1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "NumericValue1");
                if (NumericValue1Ib == null || string.IsNullOrEmpty(Convert.ToString(NumericValue1Ib.Value)))
                {
                    FieldValue fvNumericValue1 = new FieldValue()
                    {
                        FieldName = "NumericValue1",
                        Value = 0.00
                    };
                    TrimInfoFieldValues.Add(fvNumericValue1);
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(NumericValue1Ib.Value), out num1);
                    if (!isNum || (Convert.ToDouble(NumericValue1Ib.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " ((NumericValue1 should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvNumericValue1 = new FieldValue()
                        {
                            FieldName = "NumericValue1",
                            Value = Convert.ToDouble(NumericValue1Ib.Value)
                        };
                        TrimInfoFieldValues.Add(fvNumericValue1);
                    }
                }

                /*Trim Agent */
                FieldValueInbound AgentIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Agent");
                var VarAgent = AgentIb == null || string.IsNullOrEmpty(Convert.ToString(AgentIb.Value)) ? null : (int?)(supMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID);
                if (VarAgent == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Agent Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvAgent = new FieldValue()
                    {
                        FieldName = "SupplierAgentId",
                        Value = VarAgent
                    };
                    TrimInfoFieldValues.Add(fvAgent);
                }

                /*Trim Designer */
                FieldValueInbound DesignerIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Designer");
                var VarDesigner = DesignerIb == null || string.IsNullOrEmpty(Convert.ToString(DesignerIb.Value)) ? null : (int?)(userMapper.GetUserIdByName(Convert.ToString(DesignerIb.Value)).ID);
                if (VarDesigner == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Designer Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvDesigner = new FieldValue()
                    {
                        FieldName = "Designer",
                        Value = VarDesigner
                    };
                    TrimInfoFieldValues.Add(fvDesigner);
                }

                /*Trim Colorist */
                FieldValueInbound ColoristIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Colorist");
                var VarColorist = ColoristIb == null || string.IsNullOrEmpty(Convert.ToString(ColoristIb.Value)) ? null : (int?)(userMapper.GetUserIdByName(Convert.ToString(ColoristIb.Value)).ID);
                if (VarColorist == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Colorist Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvDesigner = new FieldValue()
                    {
                        FieldName = "Colorist",
                        Value = VarColorist
                    };
                    TrimInfoFieldValues.Add(fvDesigner);
                }

                /* Trim TrimSpecialist */
                FieldValueInbound fvTrimSpecialistIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "TrimMaster");
                var varfvTrimSpecialist = fvTrimSpecialistIb == null || string.IsNullOrEmpty(Convert.ToString(fvTrimSpecialistIb.Value)) ? null : (int?)(userMapper.GetUserIdByName(Convert.ToString(fvTrimSpecialistIb.Value)).ID);
                if (varfvTrimSpecialist == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (TrimMaster Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvTrimMaster = new FieldValue()
                    {
                        FieldName = "TrimSpecialist",
                        Value = varfvTrimSpecialist
                    };
                    TrimInfoFieldValues.Add(fvTrimMaster);
                }

                /* Trim TrimSpecialist */
                FieldValueInbound fvMainResponsibleIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MainResponsible");
                var varfvMainResponsible = fvMainResponsibleIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainResponsibleIb.Value)) ? null : (int?)(userMapper.GetUserIdByName(Convert.ToString(fvMainResponsibleIb.Value)).ID);
                if (varfvMainResponsible == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (MainResponsible Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvTrimMaster = new FieldValue()
                    {
                        FieldName = "ResponsibleId",
                        Value = varfvMainResponsible
                    };
                    TrimInfoFieldValues.Add(fvTrimMaster);
                }

                //DateTimeFormatInfo dateFormat = new DateTimeFormatInfo();
                //DateTime date1 = DateTime.MinValue;
                FieldValueInbound CreateDateIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "CreateDate");
                if (CreateDateIb == null || string.IsNullOrEmpty(Convert.ToString(CreateDateIb.Value)))
                {
                    FieldValue CreateDate = new FieldValue()
                    {
                        FieldName = "CreateDate",
                        Value = DateTime.UtcNow
                    };
                    TrimInfoFieldValues.Add(CreateDate);
                }
                else
                {
                    if (DateTime.TryParseExact(Convert.ToString(CreateDateIb.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue CreateDate = new FieldValue()
                        {
                            FieldName = "CreateDate",
                            Value = CreateDateIb.Value
                        };
                        TrimInfoFieldValues.Add(CreateDate);
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Create Date is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }

                FieldValueInbound fvCreateIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Createdby");
                var varfvCreateId = fvCreateIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvCreateIdIb.Value)) ? null : (int?)(userMapper.GetUserIdByName(Convert.ToString(fvCreateIdIb.Value)).ID);
                if (varfvCreateId == -99999999)
                {

                    //FieldValue fvCreateId = new FieldValue()
                    //{
                    //    FieldName = "CreateId",
                    //    Value = null
                    //};
                    //TrimInfoFieldValues.Add(fvCreateId);
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Created by Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvCreateId = new FieldValue()
                    {
                        FieldName = "CreateId",
                        Value = varfvCreateId
                    };
                    TrimInfoFieldValues.Add(fvCreateId);
                }

                /* Material Supplier */
                FieldValueInbound fvIsSetAsMainSupplierIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "IsSetAsMainSupplier");
                var varIsSetAsMainSupplier1 = fvIsSetAsMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(fvIsSetAsMainSupplierIb.Value)) ? null : fvIsSetAsMainSupplierIb.Value;
                if (varIsSetAsMainSupplier1 != null)
                {
                    FieldValue fvIsSetAsMainSupplier = new FieldValue()
                    {
                        FieldName = "IsSetAsMainSupplier",
                        Value = fvIsSetAsMainSupplierIb.Value
                    };
                    TrimInfoFieldValues.Add(fvIsSetAsMainSupplier);
                }


                /* Material Supplier */
                FieldValueInbound fvMainSupplierIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");
                var varsupplier = fvMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainSupplierIb.Value)) ? null : (int?)supMapper.GetSupplierIdbyName(Convert.ToString(fvMainSupplierIb.Value)).ID;
                FieldValue fvMainSupplier = new FieldValue()
                {
                    FieldName = "SupplierId",
                    Value = varsupplier
                };
                TrimInfoFieldValues.Add(fvMainSupplier);


                string ExtendedFieldData = File.ReadAllText(ExtendedFieldJson);
                ExendedFieldsRequestRoot extendedFieldsJSON = JsonConvert.DeserializeObject<ExendedFieldsRequestRoot>(ExtendedFieldData);
                List<FieldList> matInfofieldSubEntity_Code = new List<FieldList>();
                matInfofieldSubEntity_Code = extendedFieldsJSON.ExtendedFieldList;
                List<string> matInfoSubentitiesFieldvalues = new List<string>();
                foreach (var Exist_Name in matInfofieldSubEntity_Code)
                {
                    matInfoSubentitiesFieldvalues.Add(Exist_Name.FieldName);
                }
                foreach (var ext in matInfoSubentitiesFieldvalues)
                {
                    var fieldsmaterial = TrimInfoFieldValuesJson.Select(x => x.FieldName).ToList();
                    if (fieldsmaterial.Contains(ext))
                    {
                        FieldValueInbound fvMainextendedIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == ext);
                        var FieldType = matInfofieldSubEntity_Code.Where(x => x.FieldName == ext).Select(x => x.FieldType).FirstOrDefault();
                        var Extfiledid = matInfofieldSubEntity_Code.Where(x => x.FieldName == ext).Select(x => x.APIFIELDNAME).FirstOrDefault();
                        if (FieldType.ToUpper() == "Text".ToUpper())
                        {
                            FieldValue fvMainExtended = new FieldValue()
                            {
                                FieldName = Extfiledid,
                                Value = (Convert.ToString(fvMainextendedIb.Value))
                            };
                            TrimInfoFieldValues.Add(fvMainExtended);
                        }
                        else if (FieldType.ToUpper() == "Number".ToUpper())
                        {
                            isNum = Double.TryParse(Convert.ToString(fvMainextendedIb.Value), out num1);
                            if (!isNum || (Convert.ToDouble(fvMainextendedIb.Value) < 0))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " ((Extended Field value " + ext + " should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = Extfiledid,
                                    Value = fvMainextendedIb.Value
                                };
                                TrimInfoFieldValues.Add(fvMainExtended);
                            }
                        }
                        else if (FieldType.ToUpper() == "Date".ToUpper())
                        {
                            if (fvMainextendedIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainextendedIb)))
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = Extfiledid,
                                };
                                TrimInfoFieldValues.Add(fvMainExtended);
                            }
                            else
                            {
                                DateTime Date3 = Convert.ToDateTime(fvMainextendedIb.Value);
                                string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                if (DateTime.TryParseExact(Convert.ToString(dt), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                                {
                                    FieldValue fvExtended = new FieldValue()
                                    {
                                        FieldName = Extfiledid,
                                        Value = dt
                                    };
                                    TrimInfoFieldValues.Add(fvExtended);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(time extended field format is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    //return "unsuccess";
                                }
                            }
                        }
                        else if (FieldType.ToUpper() == "DropDown".ToUpper())
                        {
                            var mult = fvMainextendedIb.Value.ToString().Split(',').ToList();
                            List<int> extdrd = new List<int>();
                            if (mult.Count > 0)
                            {
                                foreach (var m in mult)
                                {
                                    var check_val = EXc.GetByName((Convert.ToString(m)), Extfiledid); //Extfiledid ext
                                    if (check_val == 0)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(Extended field " + ext + " DropDown Value is not matched)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        extdrd.Add(check_val);
                                    }

                                }
                                string extval = string.Join(",", extdrd);
                                //var check_val = EXc.GetByCode((Convert.ToString(fvMainextendedIb.Value)), ext);
                                if (Convert.ToString(extval) != null)
                                {
                                    FieldValue fvExtended = new FieldValue()
                                    {
                                        FieldName = Extfiledid,
                                        Value = extval
                                    };
                                    TrimInfoFieldValues.Add(fvExtended);
                                }
                            }
                        }
                        else if (FieldType.ToUpper() == "CheckBox".ToUpper())
                        {
                            var checkboxextended = fvMainextendedIb.Value == null ? "" : fvMainextendedIb.Value.ToString();
                            var Ischeckboxextended = checkboxextended;

                            if (string.IsNullOrEmpty(Ischeckboxextended))
                            {
                                Ischeckboxextended = "false";
                            }
                            else if (Ischeckboxextended.ToUpper() == "YES")
                            {
                                Ischeckboxextended = "true";
                            }
                            else if (Ischeckboxextended.ToUpper() == "NO")
                            {
                                Ischeckboxextended = "false";
                            }
                            else
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(CheckBox Extended Field Value is not matched)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            FieldValue fvExtended = new FieldValue()
                            {
                                FieldName = Extfiledid,
                                Value = Ischeckboxextended
                            };
                            TrimInfoFieldValues.Add(fvExtended);
                        }
                    }
                }
                #endregion fieldValues

                #region trimsubentities(Additional Information)
                SubEntityInbound trimConstsubentity = inbound.TrimOverview.SubEntities.Find(p => p.subEntity == "TrimConst");
                List<FieldValue> trimConstsubFieldValues = new List<FieldValue>();
                SubEntity trimConstSubEntity = new SubEntity();
                List<SubEntity> mainsubentities = new List<SubEntity>();
                trimConstSubEntity.key = key;
                trimConstSubEntity.subEntity = "TrimConst";
                double num;

                /* Trim Subentities Construction */
                /*Trim ConstructionId */
                FieldValueInbound ConstructionIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Construction");
                var varConstructionId = ConstructionIdIb == null || string.IsNullOrEmpty(Convert.ToString(ConstructionIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(ConstructionIdIb.Value), 75).ID);//Construction Ref Id=75
                if (varConstructionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Construction Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvConstructionId = new FieldValue()
                    {
                        FieldName = "ConstructionId",
                        Value = varConstructionId
                    };
                    trimConstsubFieldValues.Add(fvConstructionId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }

                /* Material Subentities Placement */
                FieldValueInbound PlacementIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Placement");
                FieldValue Placement = new FieldValue()
                {
                    FieldName = "Placement",
                    Value = PlacementIb == null || string.IsNullOrEmpty(Convert.ToString(PlacementIb.Value)) ? null : PlacementIb.Value
                };
                trimConstsubFieldValues.Add(Placement);
                trimConstSubEntity.fieldValues = trimConstsubFieldValues;

                /*Trim FinishId */
                FieldValueInbound FinishIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Finish");
                var varFinishId = FinishIdIb == null || string.IsNullOrEmpty(Convert.ToString(FinishIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(FinishIdIb.Value), 30).ID);//Finish Ref Id=30
                if (varFinishId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Finish Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {

                    FieldValue fvFinishId = new FieldValue()
                    {
                        FieldName = "FinishId",
                        Value = varFinishId
                    };
                    trimConstsubFieldValues.Add(fvFinishId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }

                /*Trim  Width*/
                FieldValueInbound WidthIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Width");
                if (WidthIb == null || string.IsNullOrEmpty(Convert.ToString(WidthIb.Value)))
                {
                    FieldValue fvWidth = new FieldValue()
                    {
                        FieldName = "Width",
                        Value = null
                    };
                    trimConstsubFieldValues.Add(fvWidth);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(WidthIb.Value), out num);
                    if (!isNum)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Width value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvWidth = new FieldValue()
                        {
                            FieldName = "Width",
                            Value = Convert.ToDouble(WidthIb.Value)
                        };
                        trimConstsubFieldValues.Add(fvWidth);
                        trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                    }
                }

                /*Trim WidthUOMId */
                FieldValueInbound WidthUOMIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "WidthUOM");
                var varWidthUOMId = WidthUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(WidthUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(WidthUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                if (varWidthUOMId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Width UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvWidthUOMId = new FieldValue()
                    {
                        FieldName = "WidthUOMId",
                        Value = varWidthUOMId
                    };
                    trimConstsubFieldValues.Add(fvWidthUOMId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }

                /*Trim Height */
                FieldValueInbound HeightIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Height");
                if (HeightIb == null || string.IsNullOrEmpty(Convert.ToString(HeightIb.Value)))
                {
                    FieldValue fvHeight = new FieldValue()
                    {
                        FieldName = "Height",
                        Value = null
                    };
                    trimConstsubFieldValues.Add(fvHeight);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(HeightIb.Value), out num);
                    if (!isNum)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Height value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvHeight = new FieldValue()
                        {
                            FieldName = "Height",
                            Value = Convert.ToDouble(HeightIb.Value)
                        };
                        trimConstsubFieldValues.Add(fvHeight);
                        trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                    }
                }

                /*Trim HeightUOMId */
                FieldValueInbound HeightUOMIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "HeightUOM");
                var varHeightUOMId = HeightUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(HeightUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(HeightUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17

                if (varHeightUOMId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Height UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvHeightUOMId = new FieldValue()
                    {
                        FieldName = "HeightUOMId",
                        Value = varHeightUOMId
                    };
                    trimConstsubFieldValues.Add(fvHeightUOMId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }

                FieldValueInbound LengthIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Length");
                if (LengthIb == null || string.IsNullOrEmpty(Convert.ToString(LengthIb.Value)))
                {
                    FieldValue fvLength = new FieldValue()
                    {
                        FieldName = "Length",
                        Value = null
                    };
                    trimConstsubFieldValues.Add(fvLength);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(LengthIb.Value), out num);
                    if (!isNum)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Length value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvLength = new FieldValue()
                        {
                            FieldName = "Length",
                            Value = Convert.ToDouble(LengthIb.Value)
                        };
                        trimConstsubFieldValues.Add(fvLength);
                        trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                    }
                }

                /*Trim LengthUOMId */
                FieldValueInbound LengthUOMIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "LengthUOM");
                var varLengthUOMId = LengthUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(LengthUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(LengthUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17

                if (varLengthUOMId == -99999999)
                {

                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Length UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvLengthUOMId = new FieldValue()
                    {
                        FieldName = "LengthUOMId",
                        Value = varLengthUOMId
                    };
                    trimConstsubFieldValues.Add(fvLengthUOMId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }

                FieldValueInbound WeightIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Weight");
                if (WeightIb == null || string.IsNullOrEmpty(Convert.ToString(WeightIb.Value)))
                {
                    FieldValue fvWeight = new FieldValue()
                    {
                        FieldName = "Weight",
                        Value = null
                    };
                    trimConstsubFieldValues.Add(fvWeight);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(WeightIb.Value), out num);
                    if (!isNum)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Weight value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvWeight = new FieldValue()
                        {
                            FieldName = "Weight",
                            Value = Convert.ToDouble(WeightIb.Value)
                        };
                        trimConstsubFieldValues.Add(fvWeight);
                        trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                    }
                }

                /*Trim WeightUOMId */
                FieldValueInbound WeightUOMIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "WeightUOM");
                var varWeightUOMId = WeightUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(WeightUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(WeightUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                if (varWeightUOMId == -99999999)
                {

                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Weight UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue fvWeightUOMId = new FieldValue()
                    {
                        FieldName = "WeightUOMId",
                        Value = varWeightUOMId
                    };
                    trimConstsubFieldValues.Add(fvWeightUOMId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }

                #region innerSubentities(Composition) 

                List<FieldValue> ConstContentsubFieldValues = new List<FieldValue>();
                SubEntity compositionSubEntity = new SubEntity();
                SubEntityInbound trimConstsubentitiesInnerSub = trimConstsubentity.SubEntities.Find(p => p.subEntity == "TrimConstCont");
                List<SubEntity> trimConstSubEntityinner = new List<SubEntity>();
                compositionSubEntity.subEntity = "TrimConstCont";

                ///*trim Subentities ContPercent1*/
                FieldValueInbound ContPercent1Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent1");
                if (ContPercent1Ib == null || string.IsNullOrEmpty(Convert.ToString(ContPercent1Ib.Value)))
                {
                    FieldValue ContPercent1 = new FieldValue()
                    {
                        FieldName = "ContentPercent1",
                        Value = null
                    };
                    ConstContentsubFieldValues.Add(ContPercent1);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                else
                {
                    isNum = Double.TryParse(Convert.ToString(ContPercent1Ib.Value), out num);
                    if (!isNum || Convert.ToDouble(ContPercent1Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 1 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent1 = new FieldValue()
                        {
                            FieldName = "ContentPercent1",
                            Value = Convert.ToDouble(ContPercent1Ib.Value)
                        };
                        ConstContentsubFieldValues.Add(ContPercent1);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }
                }

                ///*trim Subentities ContPercent2*/
                FieldValueInbound ContPercent2Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent2");
                if (ContPercent2Ib == null || string.IsNullOrEmpty(Convert.ToString(ContPercent2Ib.Value)))
                {
                    FieldValue ContPercent2 = new FieldValue()
                    {
                        FieldName = "ContentPercent2",
                        Value = null
                    };
                    ConstContentsubFieldValues.Add(ContPercent2);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                else
                {
                    isNum = Double.TryParse(Convert.ToString(ContPercent2Ib.Value), out num);
                    if (!isNum || Convert.ToDouble(ContPercent2Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 2 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent2 = new FieldValue()
                        {
                            FieldName = "ContentPercent2",
                            Value = Convert.ToDouble(ContPercent2Ib.Value)
                        };
                        ConstContentsubFieldValues.Add(ContPercent2);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }
                }

                ///*trim Subentities ContPercent3*/
                FieldValueInbound ContPercent3Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent3");
                if (ContPercent3Ib == null || string.IsNullOrEmpty(Convert.ToString(ContPercent3Ib.Value)))
                {
                    FieldValue ContPercent3 = new FieldValue()
                    {
                        FieldName = "ContentPercent3",
                        Value = null
                    };
                    ConstContentsubFieldValues.Add(ContPercent3);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                else
                {
                    isNum = Double.TryParse(Convert.ToString(ContPercent3Ib.Value), out num);
                    if (!isNum || Convert.ToDouble(ContPercent3Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 3 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent3 = new FieldValue()
                        {
                            FieldName = "ContentPercent3",
                            Value = Convert.ToDouble(ContPercent3Ib.Value)

                        };
                        ConstContentsubFieldValues.Add(ContPercent3);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }
                }

                ///*trim Subentities ContPercent4*/
                FieldValueInbound ContPercent4Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent4");
                if (ContPercent4Ib == null || string.IsNullOrEmpty(Convert.ToString(ContPercent4Ib.Value)))
                {
                    FieldValue ContPercent4 = new FieldValue()
                    {
                        FieldName = "ContentPercent4",
                        Value = null
                    };
                    ConstContentsubFieldValues.Add(ContPercent4);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                else
                {
                    isNum = Double.TryParse(Convert.ToString(ContPercent4Ib.Value), out num);
                    if (!isNum || Convert.ToDouble(ContPercent4Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 4 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent4 = new FieldValue()
                        {
                            FieldName = "ContentPercent4",
                            Value = Convert.ToDouble(ContPercent4Ib.Value)
                        };
                        ConstContentsubFieldValues.Add(ContPercent4);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }
                }

                ///*trim Subentities ContPercent5*/
                FieldValueInbound ContPercent5Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent5");
                if (ContPercent5Ib == null || string.IsNullOrEmpty(Convert.ToString(ContPercent5Ib.Value)))
                {
                    FieldValue ContPercent5 = new FieldValue()
                    {
                        FieldName = "ContentPercent5",
                        Value = null
                    };
                    ConstContentsubFieldValues.Add(ContPercent5);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                else
                {
                    isNum = Double.TryParse(Convert.ToString(ContPercent5Ib.Value), out num);
                    if (!isNum || Convert.ToDouble(ContPercent5Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 5 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent5 = new FieldValue()
                        {
                            FieldName = "ContentPercent5",
                            Value = Convert.ToDouble(ContPercent5Ib.Value)
                        };
                        ConstContentsubFieldValues.Add(ContPercent5);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }
                }

                ///*trim Subentities ContPercent6*/
                FieldValueInbound ContPercent6Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent6");
                if (ContPercent6Ib == null || string.IsNullOrEmpty(Convert.ToString(ContPercent6Ib.Value)))
                {
                    FieldValue ContPercent6 = new FieldValue()
                    {
                        FieldName = "ContentPercent6",
                        Value = null
                    };
                    ConstContentsubFieldValues.Add(ContPercent6);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                else
                {
                    isNum = Double.TryParse(Convert.ToString(ContPercent6Ib.Value), out num);
                    if (!isNum || Convert.ToDouble(ContPercent6Ib.Value) < 0)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 6 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue ContPercent6 = new FieldValue()
                        {
                            FieldName = "ContentPercent6",
                            Value = Convert.ToDouble(ContPercent6Ib.Value)
                        };
                        ConstContentsubFieldValues.Add(ContPercent6);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }
                }

                /* Trim Subentities GLContentTypeId1 */
                FieldValueInbound GLContentTypeId1Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentType1");
                var varGLContentTypeId1 = GLContentTypeId1Ib == null || string.IsNullOrEmpty(Convert.ToString(GLContentTypeId1Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(GLContentTypeId1Ib.Value), 11).ID);//Component Type Ref Id=11

                if (varGLContentTypeId1 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (ComponentType1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue GLContentTypeId1 = new FieldValue()
                    {
                        FieldName = "ContentType1",
                        Value = varGLContentTypeId1
                    };
                    ConstContentsubFieldValues.Add(GLContentTypeId1);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                /* Trim Subentities GLContentTypeId2 */
                FieldValueInbound GLContentTypeId2Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentType2");
                var varGLContentTypeId2 = GLContentTypeId2Ib == null || string.IsNullOrEmpty(Convert.ToString(GLContentTypeId2Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(GLContentTypeId2Ib.Value), 11).ID);//Component Type Ref Id=11

                if (varGLContentTypeId2 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (ComponentType2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue GLContentTypeId2 = new FieldValue()
                    {
                        FieldName = "ContentType2",
                        Value = varGLContentTypeId2
                    };
                    ConstContentsubFieldValues.Add(GLContentTypeId2);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }


                /* Trim Subentities GLContentTypeId3 */
                FieldValueInbound GLContentTypeId3Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentType3");
                var varGLContentTypeId3 = GLContentTypeId3Ib == null || string.IsNullOrEmpty(Convert.ToString(GLContentTypeId3Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(GLContentTypeId3Ib.Value), 11).ID);//Component Type Ref Id=11

                if (varGLContentTypeId3 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (ComponentType3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue GLContentTypeId3 = new FieldValue()
                    {
                        FieldName = "ContentType3",
                        Value = varGLContentTypeId3
                    };
                    ConstContentsubFieldValues.Add(GLContentTypeId3);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                /* Trim Subentities GLContentTypeId4 */
                FieldValueInbound GLContentTypeId4Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentType4");
                var varGLContentTypeId4 = GLContentTypeId4Ib == null || string.IsNullOrEmpty(Convert.ToString(GLContentTypeId4Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(GLContentTypeId4Ib.Value), 11).ID);//Component Type Ref Id=11

                if (varGLContentTypeId4 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (ComponentType4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue GLContentTypeId4 = new FieldValue()
                    {
                        FieldName = "ContentType4",
                        Value = varGLContentTypeId4
                    };
                    ConstContentsubFieldValues.Add(GLContentTypeId4);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                /* Trim Subentities GLContentTypeId5 */
                FieldValueInbound GLContentTypeId5Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentType5");
                var varGLContentTypeId5 = GLContentTypeId5Ib == null || string.IsNullOrEmpty(Convert.ToString(GLContentTypeId5Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(GLContentTypeId5Ib.Value), 11).ID);//Component Type Ref Id=11

                if (varGLContentTypeId5 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (ComponentType5 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue GLContentTypeId5 = new FieldValue()
                    {
                        FieldName = "ContentType5",
                        Value = varGLContentTypeId5
                    };
                    ConstContentsubFieldValues.Add(GLContentTypeId5);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }

                /* Trim Subentities GLContentTypeId6 */
                FieldValueInbound GLContentTypeId6Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentType6");
                var varGLContentTypeId6 = GLContentTypeId6Ib == null || string.IsNullOrEmpty(Convert.ToString(GLContentTypeId6Ib.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(GLContentTypeId6Ib.Value), 11).ID);//Component Type Ref Id=11

                if (varGLContentTypeId6 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (ComponentType6 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue GLContentTypeId6 = new FieldValue()
                    {
                        FieldName = "ContentType6",
                        Value = varGLContentTypeId6
                    };
                    ConstContentsubFieldValues.Add(GLContentTypeId6);
                    compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                }
                #endregion(Composition) 
                #endregion (Additional Information)

                requestPayload.SubEntities = new List<CommonCL.SubEntity>();
                trimConstSubEntityinner.Add(compositionSubEntity);
                trimConstSubEntity.subEntities = (trimConstSubEntityinner);
                requestPayload.FieldValues = TrimInfoFieldValues;
                requestPayload.SubEntities.Add(trimConstSubEntity);

                #region Commented by Vinay Because Handle in Excel to Json
                //object varContPercent1value = 0;
                //object varContPercent2value = 0;
                //object varContPercent3value = 0;
                //object varContPercent4value = 0;
                //object varContPercent5value = 0;
                //object varContPercent6value = 0;
                //object varContPercent7value = 0;

                #region Composition1

                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentPercent1")) == true)
                //{
                //    varContPercent1value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentPercent1").Value;

                //    bool varGLContentTypeId1exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType1");
                //    if (varGLContentTypeId1exist == true)
                //    {
                //        var varGLContentTypeId1value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType1").Value;

                //        if (varGLContentTypeId1value != null && varContPercent1value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 1 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId1value != null && Convert.ToDouble(varContPercent1value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 1 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId1value == null && Convert.ToDouble(varContPercent1value) > 0 && varContPercent1value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component  1 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent1value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 1 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent1value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 1 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //}
                #endregion Composition1

                #region Composition2

                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentPercent2")) == true)
                //{
                //    varContPercent2value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentPercent2").Value;

                //    bool varGLContentTypeId2exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType2");
                //    if (varGLContentTypeId2exist == true)
                //    {
                //        var varGLContentTypeId2value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType2").Value;

                //        if (varGLContentTypeId2value != null && varContPercent2value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 2 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId2value != null && Convert.ToDouble(varContPercent2value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 2 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId2value == null && Convert.ToDouble(varContPercent2value) > 0 && varContPercent2value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 2 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent2value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 2 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent2value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 2 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //}
                #endregion Composition2

                #region Composition3
                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentPercent3")) == true)
                //{
                //    varContPercent3value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentPercent3").Value;

                //    bool varGLContentTypeId3exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType3");
                //    if (varGLContentTypeId3exist == true)
                //    {
                //        var varGLContentTypeId3value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType3").Value;

                //        if (varGLContentTypeId3value != null && varContPercent3value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 3 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId3value != null && Convert.ToDouble(varContPercent3value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 3 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId3value == null && Convert.ToDouble(varContPercent3value) > 0 && varContPercent3value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 3 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent3value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 3 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent3value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 3 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //}
                #endregion Composition3

                #region Composition4
                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentPercent4")) == true)
                //{
                //    varContPercent4value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentPercent4").Value;

                //    bool varGLContentTypeId4exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType4");
                //    if (varGLContentTypeId4exist == true)
                //    {
                //        var varGLContentTypeId4value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType4").Value;

                //        if (varGLContentTypeId4value != null && varContPercent4value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 4 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId4value != null && Convert.ToDouble(varContPercent4value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 4 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId4value == null && Convert.ToDouble(varContPercent4value) > 0 && varContPercent4value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 4 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent4value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 4 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent4value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 4 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //}
                #endregion Composition4

                #region Composition5
                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentPercent5")) == true)
                //{
                //    varContPercent5value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentPercent5").Value;

                //    bool varGLContentTypeId5exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType5");
                //    if (varGLContentTypeId5exist == true)
                //    {
                //        var varGLContentTypeId5value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType5").Value;

                //        if (varGLContentTypeId5value != null && varContPercent5value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 5 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId5value != null && Convert.ToDouble(varContPercent5value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 5 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId5value == null && Convert.ToDouble(varContPercent5value) > 0 && varContPercent5value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 5 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent5value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 5 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent5value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 5 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //}
                #endregion Composition5

                #region Composition6
                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentPercent6")) == true)
                //{
                //    varContPercent6value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentPercent6").Value;

                //    bool varGLContentTypeId6exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType6");
                //    if (varGLContentTypeId6exist == true)
                //    {
                //        var varGLContentTypeId6value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType6").Value;

                //        if (varGLContentTypeId6value != null && varContPercent6value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 6 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId6value != null && Convert.ToDouble(varContPercent6value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 6 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId6value == null && Convert.ToDouble(varContPercent6value) > 0 && varContPercent6value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 6 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent6value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 6 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent6value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 6 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //}
                #endregion Composition6

                #region Composition7
                //if ((trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContPercent7")) == true)
                //{
                //    varContPercent7value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContPercent7").Value;

                //    bool varGLContentTypeId7exist = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Exists(j => j.FieldName == "ContentType7");
                //    if (varGLContentTypeId7exist == true)
                //    {
                //        var varGLContentTypeId7value = trimConstSubEntity.subEntities.Find(p => p.subEntity == "TrimConstCont").fieldValues.Find(j => j.FieldName == "ContentType7").Value;

                //        if (varGLContentTypeId7value != null && varContPercent7value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 7 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId7value != null && Convert.ToDouble(varContPercent7value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 7 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varGLContentTypeId7value == null && Convert.ToDouble(varContPercent7value) > 0 && varContPercent7value != null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 7 Type " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }

                //    else
                //    {
                //        if (Convert.ToDouble(varContPercent7value) <= 0)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 7 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //        else if (varContPercent7value == null)
                //        {
                //            logflag = 1;
                //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Value Component 7 % " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        }
                //    }
                //}
                #endregion Composition7
                //double sum = Convert.ToDouble(varContPercent1value) + Convert.ToDouble(varContPercent2value) + Convert.ToDouble(varContPercent3value) + Convert.ToDouble(varContPercent4value) + Convert.ToDouble(varContPercent5value) + Convert.ToDouble(varContPercent6value) + Convert.ToDouble(varContPercent7value);
                //if (sum % 100 != 0)
                //{
                //    logflag = 1;
                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Total component percentage should be in multiples of 100 " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //}
                #endregion Commented by Vinay Because Handle in Excel to Json

                object varWidthValue = 0;
                object varLength = 0;
                object varHeightValue = 0;
                object varWeightValue = 0;

                #region Width

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "Width")) == true)
                {
                    varWidthValue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "Width").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "WidthUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "WidthUOMId").Value;

                        if (varGLContentTypeId1value != null && varWidthValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Width value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varWidthValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Width value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varWidthValue) > 0 && varWidthValue != null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Width UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varWidthValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Width value should be Positive Numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varWidthValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Width value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Width

                #region Length

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "Length")) == true)
                {
                    varLength = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "Length").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "LengthUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "LengthUOMId").Value;

                        if (varGLContentTypeId1value != null && varLength == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Length value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varLength) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Length value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varLength) > 0 && varLength != null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Length UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varLength) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Length value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varLength == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Length value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Length

                #region Height

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "Height")) == true)
                {
                    varHeightValue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "Height").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "HeightUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "HeightUOMId").Value;

                        if (varGLContentTypeId1value != null && varHeightValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Height value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varHeightValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Height value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varHeightValue) > 0 && varHeightValue != null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Height UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varHeightValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Height value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varHeightValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Height value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Height

                #region Weight

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "Weight")) == true)
                {
                    varWeightValue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "Weight").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Exists(j => j.FieldName == "WeightUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "WeightUOMId").Value;

                        if (varGLContentTypeId1value != null && varWeightValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Weight value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varWeightValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Weight value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varWeightValue) > 0 && varWeightValue != null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Weight UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varWeightValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Weight value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varWeightValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Weight value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }

                #endregion Height
                //requestPayload.moduleId = Convert.ToInt32(key);
                requestPayload.modifyId = userId;
                requestPayload.ModifyId = Convert.ToString(userId);
                requestPayload.userId = userId;

                if (IDGeneraterCode == 1)
                {
                    foreach (var Fidict in lstnumberval)
                    {
                        if (dict2.Keys.Contains(Fidict.Key))
                        {
                            Finaldict.Add(Fidict.Key, dict2.Where(a => a.Key == Fidict.Key).Select(e => e.Value).FirstOrDefault());
                        }
                    }

                    List<string> Contextvalue = new List<string>();
                    foreach (var d in Finaldict.Values)
                    {
                        Contextvalue.Add(d);
                    }
                    string extxzval = string.Join(" \",\"", Contextvalue);
                    requestPayload.idGenContextVal = "[\"" + extxzval + "\"]";

                    List<string> Lookupidvalue = new List<string>();
                    List<FieldValue> TrimInfoFieldValueslook = new List<FieldValue>();

                    foreach (var d in lookup2.Values)
                    {
                        Lookupidvalue.Add(d);
                    }

                    var idgenlookup1value = "";
                    var idgenlookup2value = "";
                    string Lookupidvalues = string.Join(",", Lookupidvalue);
                    Lookupidvalues = string.Join(",", Lookupidvalue);
                    foreach (var id in lookup2)
                    {
                        if (id.Key.Replace(" ", "").Equals(idgenlookup1))
                        {
                            idgenlookup1value = lookup2.Where(a => a.Key == idgenlookup1).Select(f => f.Value).FirstOrDefault();
                        }

                        if (id.Key.Replace(" ", "").Equals(idgenlookup2))
                        {
                            idgenlookup2value = lookup2.Where(a => a.Key == idgenlookup2.ToString()).Select(f => f.Value).FirstOrDefault();
                        }
                    }
                    //requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":" + idgenlookup1value + "},{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":" + idgenlookup2value + "}]";
                    if ((string.IsNullOrEmpty(idgenlookup1)) && (idgenlookup2 == null || idgenlookup2 == ""))
                    {
                        requestPayload.idGenContextVal2 = "[]";
                    }
                    else if ((string.IsNullOrEmpty(idgenlookup1)))
                    {
                        if (idgenlookup2value == "")
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":null}]";
                        }
                        else
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":" + idgenlookup2value + "}]";
                        }




                    }
                    else if (idgenlookup2 == null || idgenlookup2 == "")
                    {
                        if (idgenlookup1value == "")
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":null}]";
                        }
                        else
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":" + idgenlookup1value + "}]";
                        }
                    }
                    else
                    {
                        if (idgenlookup1value == "" && idgenlookup2value == "")
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\": null},{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":null}]";
                        }
                        else if (idgenlookup1value == "")
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":null},{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":" + idgenlookup2value + "}]";
                        }
                        else if (idgenlookup2value == "")
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":" + idgenlookup1value + "},{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":null}]";
                        }
                        else
                        {
                            requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":" + idgenlookup1value + "},{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":" + idgenlookup2value + "}]";
                        }
                    }
                }
                else
                {
                    requestPayload.idGenContextVal = null;
                    requestPayload.idGenContextVal2 = null;
                    requestPayload.idGenVal = null;
                }
                requestPayload.schema = schema;
                requestPayload.locale = "en-US";

                if (logflag == 1)
                {
                    return "unsuccess over-view";
                }
                else
                {
                    /* Create API caller */
                    ExecuteAPI<TrimOverviewSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimOverviewSaveRequestRoot>(
                        APIList.TRIM_DATA_SAVE,
                        requestPayload,
                        AppConfigValues.headers
                    );
                    string response = request.GetResponseJson();

                    TrimOverviewSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimOverviewSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Trim cannot be imported.Error in overview section because Overview API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    int trimId = responseJSON.key;
                    lst.Add(response);
                    return "success" + "-" + trimId;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unexpected character encountered while parsing value"))
                {
                    if (count < 3)
                    {
                        count++;
                        Thread.Sleep(2000);
                        goto start;
                    }
                    else
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + " Error :" + ex.Message + "Time:-" + System.DateTime.Now + System.Environment.NewLine);
                    }
                }
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Overview." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
        }
        /*Trim overview data save */

        /*Trim overview data Update */
        public string TrimInfoUpdate(string filename, string filecontents, int trimId)
        {
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            int? CreatedBy_UserId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CreatedBy_UserId"]);
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int key = 0;
            int logflag = 0;
            int DeserializeFlag = 1;
            bool isNum;
            string doubleQuotation = "\"";
            string backslash = "\\";
            string specialCharacters = @"!@#%^&/:*?<>|";
            string ErrormsgTrimFailed = "Error: Trim cannot be imported.Error in overview section";
            string successWarningMsgOverview = "Warning: Trim imported.Error while saving ";
            //List<object> lstError_Overview_Update_sp = new List<object>();
            OTrimDataGetResponseRoot trimResponseData;
            //int? trimId = 0;
            string objectlog = string.Empty;

            int count = 0;
        start:;
            try
            {
                TrimInboundClasses.FieldValueInbound fieldvalueip = new TrimInboundClasses.FieldValueInbound();
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                DeserializeFlag = 2;
                {
                    if (inbound == null)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "Error : File can not be blank or incorrect JSON format." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess over-view";
                    }
                }

                string trimCode = "";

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
                //Changes done on 02092025 Vinay

                //int? trimId = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)) == null ? null : (int?)trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.Id;
                if (trimId == 0 || string.IsNullOrEmpty(Convert.ToString(trimId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " while saving heirarchy data (Herirachy not available for (Brand /Division or Trim Category/Category/category Group or Material type))," + "\n" + "due to which supplier not created." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                    return "unsuccess";
                }
                requestPayload.Key = Convert.ToString(trimId);
                var trimrowversiontext = trimOverViewMapper.GetTrimOverviewById(Convert.ToInt32(trimId)).column.RowVersionText;
                requestPayload.RowVersionText = trimrowversiontext;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_TRIM_OVERVIEW";
                requestPayload.modifyId = userId;

                /* Trim Info - Overview */
                List<FieldValueInbound> TrimInfoFieldValuesJson = inbound.TrimOverview.FieldValues;
                List<FieldValue> TrimInfoFieldValues = new List<FieldValue>();

                FieldValueInbound fvSupplierIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");  //supplier

                //var varsupplier = fvSupplierIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvSupplierIdIb.Value)) ? null : (int?)supplierMapper.GetSupplierIdbyName(Convert.ToString(fvSupplierIdIb.Value)).ID;

                int TrimSupplierId;
                //if ((trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.TrimSupplier.Exists(p => p.SupplierTrimCode == Convert.ToString(fvSupplierIdIb.Value)) == true))
                //{
                //    ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                //                APIList.ODATA_TRIM_GET,
                //                AppConfigValues.headers,
                //                "?$filter= code eq '" + trimCode + "'"
                //            );
                //    trimResponseData = apiCallerInsert.GetResponse<OTrimDataGetResponseRoot>();

                //    foreach (var deleted in trimResponseData.value)
                //    {
                //        if (deleted.IsDeleted == 0)
                //        {
                //            trimId = deleted.Id;
                //            break;
                //        }
                //    }


                //TrimSupplierId = Convert.ToInt32(trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.TrimSupplier.Find(p => p.SupplierTrimCode == Convert.ToString(fvSupplierIdIb.Value)).TrimSupplierId);

                string trimsuppid;
                trimsuppid = supMapper.GetSupplierIdbyName(Convert.ToString(fvSupplierIdIb.Value)).Code;

                var supptrimid = supplierDetailListMapper.GetTrimSupplierDetailListUpdate(trimId, Convert.ToString(trimsuppid)).column.TrimSupplierId;
                //}
                //else
                //{
                //    logflag = 1;
                //    return "success";
                //}

                #region (Additional Partner information)

                var varAllSupplierInformation = inbound.TrimOverview.SubEntities.FindAll(p => p.subEntity == "TrimSupplier");
                foreach (var varsup in varAllSupplierInformation)
                {
                    SubEntityInbound ObjTrimSuppliersubentity = inbound.TrimOverview.SubEntities.Find(p => p.subEntity == "TrimSupplier");
                    List<FieldValue> TrimSuppliersubFieldValues = new List<FieldValue>();
                    SubEntity trimSupSubEntity = new SubEntity();

                    trimSupSubEntity.key = Convert.ToInt32(supptrimid);
                    trimSupSubEntity.subEntity = "TrimSupplier";
                    double num;

                    var CodeSupplier = varsup.FieldValues.Find(i => i.FieldName == "SupplierCode");
                    var codeSup = CodeSupplier.Value;
                    FieldValueInbound CodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");
                    var codeInboud = CodeIb.Value;

                    if (codeSup.Equals(codeInboud))
                    {
                        /* Trim Subentities Construction */
                        /*Trim ConstructionId */
                        FieldValueInbound SupplierTrimCodeIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SupplierCode");  //supplier
                        var varSupplierTrimCode = SupplierTrimCodeIb == null || string.IsNullOrEmpty(Convert.ToString(SupplierTrimCodeIb.Value)) ? null : Convert.ToString(SupplierTrimCodeIb.Value);
                        if (varSupplierTrimCode == Convert.ToString(-99999999))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Construction Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            //FieldValue fvSupplierTrimCode = new FieldValue()
                            //{
                            //    FieldName = "SupplierTrimCode",
                            //    Value = varSupplierTrimCode
                            //    //Value = (supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).Code)
                            //};
                            //TrimSuppliersubFieldValues.Add(fvSupplierTrimCode);
                            //trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        /*SupplierId*/
                        var varSupplierId = SupplierTrimCodeIb == null || string.IsNullOrEmpty(Convert.ToString(SupplierTrimCodeIb.Value)) ? 0 : supMapper.GetSupplierIdbyName(Convert.ToString(SupplierTrimCodeIb.Value)).ID;
                        var suppcode = SupplierTrimCodeIb == null || string.IsNullOrEmpty(Convert.ToString(SupplierTrimCodeIb.Value)) ? "" : supMapper.GetSupplierIdbyName(Convert.ToString(SupplierTrimCodeIb.Value)).Code;
                        if (varSupplierTrimCode == Convert.ToString(-99999999))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Construction Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvSupplierId = new FieldValue()
                            {
                                FieldName = "SupplierId",
                                Value = varSupplierId
                            };
                            TrimSuppliersubFieldValues.Add(fvSupplierId);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        /*Trim IsSetAsMainSupplier */
                        FieldValueInbound IsSetAsMainSupplierIb1 = TrimInfoFieldValuesJson.Find(p => p.FieldName == "IsSetAsMainSupplier");
                        var varIsSetAsMainSupplier1 = IsSetAsMainSupplierIb1 == null || string.IsNullOrEmpty(Convert.ToString(IsSetAsMainSupplierIb1.Value)) ? null : IsSetAsMainSupplierIb1.Value;
                        if (varIsSetAsMainSupplier1 == null)
                        {
                            FieldValue fvIsSetAsMainSupplier = new FieldValue()
                            {
                                FieldName = "IsSetAsMainSupplier",
                                Value = varIsSetAsMainSupplier1
                            };
                            TrimSuppliersubFieldValues.Add(fvIsSetAsMainSupplier);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }
                        else
                        {
                            //var varIsSetAsMainSuppliertrue = Convert.ToString(IsSetAsMainSupplierIb1.Value).ToUpper() == "YES" ? true : false;
                            FieldValue fvIsSetAsMainSupplier = new FieldValue()
                            {
                                FieldName = "IsSetAsMainSupplier",
                                Value = varIsSetAsMainSupplier1
                            };
                            TrimSuppliersubFieldValues.Add(fvIsSetAsMainSupplier);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        FieldValue fvTrimId = new FieldValue()
                        {
                            FieldName = "TrimId",
                            Value = trimId
                        };
                        TrimSuppliersubFieldValues.Add(fvTrimId);
                        trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                        /*Trim FinishId */
                        FieldValueInbound CountryIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Country");
                        var varCountry = CountryIb == null || string.IsNullOrEmpty(Convert.ToString(CountryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CountryIb.Value), 3).ID);//Country Ref Id=3
                        if (varCountry == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            if (varCountry == null)
                            {
                                var consup = supMapper.SupplierGetByCode(suppcode);
                                var partnercountry = consup.column.CountryId == 0 ? null : consup.column.CountryId;
                                FieldValue fvCountry = new FieldValue()
                                {
                                    FieldName = "CountryId",
                                    Value = partnercountry
                                };
                                TrimSuppliersubFieldValues.Add(fvCountry);
                            }
                            else
                            {
                                FieldValue fvCountry = new FieldValue()
                                {
                                    FieldName = "CountryId",
                                    Value = varCountry
                                };
                                TrimSuppliersubFieldValues.Add(fvCountry);
                            }
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        /*Trim Agent */
                        FieldValueInbound AgentIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Agent");
                        var VarAgent = AgentIb == null || string.IsNullOrEmpty(Convert.ToString(AgentIb.Value)) ? null : (int?)(supMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID);
                        if (VarAgent == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Agent Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvAgent = new FieldValue()
                            {
                                FieldName = "SupplierAgentId",
                                Value = VarAgent
                            };
                            TrimSuppliersubFieldValues.Add(fvAgent);
                        }
                        trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                        /*Purchase Price*/
                        var PurchasePrice = "";
                        FieldValueInbound PurchasePriceIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "PurchasePrice");
                        if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                        {
                            FieldValue fvPurchasePrice = new FieldValue()
                            {
                                FieldName = "PurchasePrice",
                                Value = null
                            };
                            TrimSuppliersubFieldValues.Add(fvPurchasePrice);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            PurchasePrice = "0";
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num);
                            if (!isNum)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Purchase Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvPurchasePrice = new FieldValue()
                                {
                                    FieldName = "PurchasePrice",
                                    Value = Convert.ToDouble(PurchasePriceIb.Value)
                                };
                                TrimSuppliersubFieldValues.Add(fvPurchasePrice);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                            if (num == 0)
                            {
                                PurchasePrice = "0";
                            }
                            PurchasePrice = PurchasePriceIb.Value.ToString();
                        }

                        /*Trim varPurchasePriceCurrencyId */
                        FieldValueInbound PurchasePriceCurrencyIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                        var varPurchasePriceCurrencyId = PurchasePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceCurrencyIdIb.Value)) ? null : (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(PurchasePriceCurrencyIdIb.Value)).ID);
                        if (varPurchasePriceCurrencyId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            if (varPurchasePriceCurrencyId == null)
                            {
                                var consup = supMapper.SupplierGetByCode(suppcode);
                                var partnercurr = consup.column.CurrencyId;
                                //consup.column.CurrencyId==0 ? null : consup.column.CurrencyId;
                                if (partnercurr != 0 && PurchasePrice != "0")
                                {
                                    FieldValue fvPurchasePriceCurrencyId = new FieldValue()
                                    {
                                        FieldName = "PurchasePriceCurrencyId",
                                        Value = partnercurr
                                    };
                                    TrimSuppliersubFieldValues.Add(fvPurchasePriceCurrencyId);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                                else
                                {
                                    FieldValue fvPurchasePriceCurrencyId = new FieldValue()
                                    {
                                        FieldName = "PurchasePriceCurrencyId",
                                        Value = null
                                    };
                                    TrimSuppliersubFieldValues.Add(fvPurchasePriceCurrencyId);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }

                            }
                            else if (PurchasePrice != "0")
                            {
                                FieldValue fvPurchasePriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "PurchasePriceCurrencyId",
                                    Value = varPurchasePriceCurrencyId
                                };
                                TrimSuppliersubFieldValues.Add(fvPurchasePriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                            else
                            {
                                FieldValue fvPurchasePriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "PurchasePriceCurrencyId",
                                    Value = null
                                };
                                TrimSuppliersubFieldValues.Add(fvPurchasePriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                        }

                        /*Sample Price*/
                        var SamplePrice = "";
                        FieldValueInbound SampPriceIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampPrice");
                        if (SampPriceIb == null || string.IsNullOrEmpty(Convert.ToString(SampPriceIb.Value)))
                        {
                            FieldValue fvSampPrice = new FieldValue()
                            {
                                FieldName = "SampPrice",
                                Value = null
                            };
                            TrimSuppliersubFieldValues.Add(fvSampPrice);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            SamplePrice = "0";
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(SampPriceIb.Value), out num);
                            if (!isNum)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Samp Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvSampPrice = new FieldValue()
                                {
                                    FieldName = "SampPrice",
                                    Value = Convert.ToDouble(SampPriceIb.Value)
                                };
                                TrimSuppliersubFieldValues.Add(fvSampPrice);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                            if (num == 0)
                            {
                                SamplePrice = "0";
                            }
                            SamplePrice = SampPriceIb.Value.ToString();
                        }

                        /*Trim varSampPriceCurrencyId */
                        FieldValueInbound SampPriceCurrencyIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampPriceCurrencyId");
                        var varSampPriceCurrencyId = SampPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(SampPriceCurrencyIdIb.Value)) ? null : (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(SampPriceCurrencyIdIb.Value)).ID);
                        if (varSampPriceCurrencyId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Samp Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            if (varSampPriceCurrencyId == null)
                            {
                                var consup = supMapper.SupplierGetByCode(suppcode);
                                var partnercurr = consup.column.CurrencyId;//consup.column.CurrencyId==0 ? null : consup.column.CurrencyId;
                                if (partnercurr != 0 && SamplePrice != "0")
                                {
                                    FieldValue fvSampPriceCurrencyId = new FieldValue()
                                    {
                                        FieldName = "SampPriceCurrencyId",
                                        Value = partnercurr
                                    };
                                    TrimSuppliersubFieldValues.Add(fvSampPriceCurrencyId);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                                else
                                {
                                    FieldValue fvSampPriceCurrencyId = new FieldValue()
                                    {
                                        FieldName = "SampPriceCurrencyId",
                                        Value = null
                                    };
                                    TrimSuppliersubFieldValues.Add(fvSampPriceCurrencyId);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }

                            }
                            else if (SamplePrice != "0")
                            {
                                FieldValue fvSampPriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "SampPriceCurrencyId",
                                    Value = varSampPriceCurrencyId
                                };
                                TrimSuppliersubFieldValues.Add(fvSampPriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                            else
                            {
                                FieldValue fvSampPriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "SampPriceCurrencyId",
                                    Value = null
                                };
                                TrimSuppliersubFieldValues.Add(fvSampPriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                        }

                        /*MinOrderQty*/
                        FieldValueInbound MinOrderQtyIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "MinOrderQty");
                        if (MinOrderQtyIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyIb.Value)))
                        {
                            FieldValue fvMinOrderQty = new FieldValue()
                            {
                                FieldName = "MinOrderQty",
                                Value = null
                            };
                            TrimSuppliersubFieldValues.Add(fvMinOrderQty);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(MinOrderQtyIb.Value), out num);
                            if (!isNum)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Minimum Order Quantity value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvMinOrderQty = new FieldValue()
                                {
                                    FieldName = "MinOrderQty",
                                    Value = Convert.ToDouble(MinOrderQtyIb.Value)
                                };
                                TrimSuppliersubFieldValues.Add(fvMinOrderQty);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                        }


                        /*MinOrderQtyUOMId*/
                        FieldValueInbound MinOrderQtyUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Min.OrderQtyUOM");
                        var varMinOrderQtyUOMIdIb = MinOrderQtyUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17

                        if (varMinOrderQtyUOMIdIb == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvMinOrderQtyUOMId = new FieldValue()
                            {
                                FieldName = "MinOrderQtyUOMId",
                                Value = varMinOrderQtyUOMIdIb
                            };
                            TrimSuppliersubFieldValues.Add(fvMinOrderQtyUOMId);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        /*MinOrderQtyPerColor*/
                        FieldValueInbound MinOrderQtyPerColorIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "MinimumOrderQuantityPerColor");
                        if (MinOrderQtyPerColorIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyPerColorIb.Value)))
                        {
                            FieldValue fvMinOrderQtyPerColor = new FieldValue()
                            {
                                FieldName = "MinOrderQtyPerColor",
                                Value = null
                            };
                            TrimSuppliersubFieldValues.Add(fvMinOrderQtyPerColor);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(MinOrderQtyPerColorIb.Value), out num);
                            if (!isNum)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Minimum Order Quantity Per Color value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvMinOrderQtyPerColor = new FieldValue()
                                {
                                    FieldName = "MinOrderQtyPerColor",
                                    Value = Convert.ToDouble(MinOrderQtyPerColorIb.Value)
                                };
                                TrimSuppliersubFieldValues.Add(fvMinOrderQtyPerColor);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                        }

                        /*MinOrderQtyTypePerColorUOMId */
                        FieldValueInbound MinOrderQtyTypePerColorUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Min. Order Qty/Color UOM");
                        var varMinOrderQtyTypePerColorUOMId = MinOrderQtyTypePerColorUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyTypePerColorUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyTypePerColorUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17

                        if (varMinOrderQtyTypePerColorUOMId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Minimum Order Qty Type Per Color UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvMinOrderQtyTypePerColorUOMId = new FieldValue()
                            {
                                FieldName = "MinOrderQtyTypePerColorUOMId",
                                Value = varMinOrderQtyTypePerColorUOMId
                            };
                            TrimSuppliersubFieldValues.Add(fvMinOrderQtyTypePerColorUOMId);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        /*LeadTime*/
                        FieldValueInbound LeadTimeIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "LeadTime");
                        if (LeadTimeIb == null || string.IsNullOrEmpty(Convert.ToString(LeadTimeIb.Value)))
                        {
                            FieldValue fvLeadTimeIb = new FieldValue()
                            {
                                FieldName = "LeadTime",
                                Value = null
                            };
                            TrimSuppliersubFieldValues.Add(fvLeadTimeIb);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(LeadTimeIb.Value), out num);
                            if (!isNum)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Lead Time value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvLeadTime = new FieldValue()
                                {
                                    FieldName = "LeadTime",
                                    Value = Convert.ToDouble(LeadTimeIb.Value)
                                };
                                TrimSuppliersubFieldValues.Add(fvLeadTime);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                        }

                        /*LeadTimeUOMId */
                        FieldValueInbound LeadTimeUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "LeadTimeUOM");
                        var varLeadTimeUOMId = LeadTimeUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(LeadTimeUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(LeadTimeUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17

                        if (varLeadTimeUOMId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Lead Time UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvLeadTimeUOMId = new FieldValue()
                            {
                                FieldName = "LeadTimeUOMId",
                                Value = varLeadTimeUOMId
                            };
                            TrimSuppliersubFieldValues.Add(fvLeadTimeUOMId);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }

                        /*Trim PriceUOM */
                        FieldValueInbound fvPriceUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "PriceUOM");
                        var varPriceUOMId = fvPriceUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvPriceUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvPriceUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                        if (varPriceUOMId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : PriceUOM Drop Down lookup value is not matching in supplier" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvPriceUOMId = new FieldValue()
                            {
                                FieldName = "PriceUOMId",
                                Value = varPriceUOMId
                            };
                            TrimSuppliersubFieldValues.Add(fvPriceUOMId);
                        }
                        trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                        /*Trim UOM */
                        FieldValueInbound fvUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "UOM");
                        var varUOMId = fvPriceUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvPriceUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvPriceUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                        if (varUOMId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UOM Drop Down lookup value is not matching in supplier" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvPriceUOMId = new FieldValue()
                            {
                                FieldName = "UOMId",
                                Value = varUOMId
                            };
                            TrimSuppliersubFieldValues.Add(fvPriceUOMId);
                        }
                        trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                        /*Trim Sample Minimum Quantity*/
                        FieldValueInbound SampMinQtyIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampMinQty");
                        if (SampMinQtyIb == null || string.IsNullOrEmpty(Convert.ToString(SampMinQtyIb.Value)))
                        {
                            FieldValue fvSampMinQty = new FieldValue()
                            {
                                FieldName = "SampMinQty",
                                Value = null
                            };
                            TrimSuppliersubFieldValues.Add(fvSampMinQty);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(SampMinQtyIb.Value), out num);
                            if (!isNum)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Sample Minimum Quantity value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvSampMinQty = new FieldValue()
                                {
                                    FieldName = "SampMinQty",
                                    Value = Convert.ToDouble(SampMinQtyIb.Value)
                                };
                                TrimSuppliersubFieldValues.Add(fvSampMinQty);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                        }

                        /*Trim Sample Minimum Quantity UOM*/
                        FieldValueInbound SampMinQtyUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampMinQtyUOMId");
                        var varSampMinQtyUOMIdIb = SampMinQtyUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(SampMinQtyUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(SampMinQtyUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17

                        if (varSampMinQtyUOMIdIb == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Minimum Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvSampMinQtyUOMId = new FieldValue()
                            {
                                FieldName = "SampMinQtyUOMId",
                                Value = varSampMinQtyUOMIdIb
                            };
                            TrimSuppliersubFieldValues.Add(fvSampMinQtyUOMId);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        }



                        /*Trim Agent */
                        FieldValueInbound fvAgentIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Agent");
                        var VarAgent1 = fvAgentIb == null || string.IsNullOrEmpty(Convert.ToString(fvAgentIb.Value)) ? null : (int?)(supMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID);
                        if (VarAgent1 == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Agent Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue fvAgent = new FieldValue()
                            {
                                FieldName = "SupplierAgentId",
                                Value = VarAgent1
                            };
                            TrimSuppliersubFieldValues.Add(fvAgent);
                        }
                        trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                        requestPayload.SubEntities = new List<CommonCL.SubEntity>();
                        requestPayload.FieldValues = TrimInfoFieldValues;
                        requestPayload.SubEntities.Add(trimSupSubEntity);
                    }
                }

                #endregion

                object varSampMinQtyvalue = 0;
                object varMinOrderQtyvalue = 0;
                object varMinOrderQtyPerColorValue = 0;
                object varLeadTimeValue = 0;
                object varPurchasePricevalue = 0;
                object varSampPricevalue = 0;
                #region Minimum Order Quantity

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "MinOrderQty")) == true)
                {
                    varMinOrderQtyvalue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "MinOrderQty").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "MinOrderQtyUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "MinOrderQtyUOMId").Value;

                        if (varGLContentTypeId1value != null && varMinOrderQtyvalue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varMinOrderQtyvalue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varMinOrderQtyvalue) > 0 && varMinOrderQtyvalue != null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Sample Minimum Qty UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varMinOrderQtyvalue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varMinOrderQtyvalue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Minimum Order Quantity

                #region Sample Minimum Quantity
                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "SampMinQty")) == true)
                {
                    varSampMinQtyvalue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "SampMinQty").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "SampMinQtyUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "SampMinQtyUOMId").Value;

                        if (varGLContentTypeId1value != null && varSampMinQtyvalue == null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Sample Minimum Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varSampMinQtyvalue) <= 0 && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Sample Minimum Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varSampMinQtyvalue) > 0 && varSampMinQtyvalue != null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Sample Minimum Qty UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varMinOrderQtyvalue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varMinOrderQtyvalue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Sample Minimum Quantity

                #region Minimum Order Quantity Per Color

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "MinOrderQtyPerColor")) == true)
                {
                    varMinOrderQtyPerColorValue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "MinOrderQtyPerColor").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "MinOrderQtyTypePerColorUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "MinOrderQtyTypePerColorUOMId").Value;

                        if (varGLContentTypeId1value != null && varMinOrderQtyPerColorValue == null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Per Color Value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varMinOrderQtyPerColorValue) <= 0 && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Per Color Value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varMinOrderQtyPerColorValue) > 0 && varMinOrderQtyPerColorValue != null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Minimum Order Quantity Per Color UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varMinOrderQtyPerColorValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Per Color Value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varMinOrderQtyPerColorValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Minimum Order Quantity Per Color Value should be Positive Numeric Value). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Minimum Order Quantity Per Color

                #region Lead Time

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "LeadTime")) == true)
                {
                    varLeadTimeValue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "LeadTime").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "LeadTimeUOMId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "LeadTimeUOMId").Value;

                        if (varGLContentTypeId1value != null && varLeadTimeValue == null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Lead Time Value should be Positive Numeric Value).  " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varLeadTimeValue) <= 0 && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Lead Time Value should be Positive Numeric Value).  " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varLeadTimeValue) > 0 && varLeadTimeValue != null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Lead Time UOM " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varLeadTimeValue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Lead Time Value should be Positive Numeric Value).  " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varLeadTimeValue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Lead Time Value should be Positive Numeric Value).  " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Lead Time

                #region Purchase Price

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "PurchasePrice")) == true)
                {
                    varPurchasePricevalue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "PurchasePrice").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "PurchasePriceCurrencyId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "PurchasePriceCurrencyId").Value;

                        if (varGLContentTypeId1value != null && varPurchasePricevalue == null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Purchase Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varPurchasePricevalue) <= 0 && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Purchase Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varPurchasePricevalue) > 0 && varPurchasePricevalue != null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Purchase Price Currency " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varPurchasePricevalue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Purchase Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varPurchasePricevalue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Purchase Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Minimum Order Quantity

                #region Samp Price

                if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "SampPrice")) == true)
                {
                    varSampPricevalue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "SampPrice").Value;

                    bool varGLContentTypeId1exist = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Exists(j => j.FieldName == "SampPriceCurrencyId");
                    if (varGLContentTypeId1exist == true)
                    {
                        var varGLContentTypeId1value = requestPayload.SubEntities.Find(p => p.subEntity == "TrimSupplier").fieldValues.Find(j => j.FieldName == "SampPriceCurrencyId").Value;

                        if (varGLContentTypeId1value != null && varSampPricevalue == null && varGLContentTypeId1value == "0" && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Samp Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value != null && Convert.ToDouble(varSampPricevalue) <= 0 && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Samp Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varGLContentTypeId1value == null && Convert.ToDouble(varSampPricevalue) > 0 && varSampPricevalue != null && varGLContentTypeId1value == "0")
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Please Input Samp Price Currency " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(varSampPricevalue) <= 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Samp Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (varSampPricevalue == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Samp Price Value should be Positive Numeric Value) " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                    }
                }
                #endregion Minimum Order Quantity

                requestPayload.moduleCode = trimCode;
                requestPayload.moduleName = trimCode;
                requestPayload.moduleId = trimId;
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.idGenContextVal = "[\"\"]";
                requestPayload.schema = schema;
                requestPayload.locale = "en-US";

                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    /* Create API caller */
                    ExecuteAPI<TrimOverviewSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimOverviewSaveRequestRoot>(
                        APIList.TRIM_DATA_SAVE,
                        requestPayload,
                        AppConfigValues.headers
                    );

                    string response = request.GetResponseJson();
                    TrimOverviewSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimOverviewSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Trim cannot be imported.Error in overview section because Overview API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    lst.Add(response);
                    return "success";
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unexpected character encountered while parsing value"))
                {
                    if (count < 3)
                    {
                        count++;
                        Thread.Sleep(2000);
                        goto start;
                    }
                    else
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + " Error :" + ex.Message + "Time:-" + System.DateTime.Now + System.Environment.NewLine);
                    }
                }
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " Log  " + objectlog + "Error: Trim cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " Log  " + objectlog + "Error: Trim cannot be imported." + ex.Message + " in Trim Overview." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocessing";
                }
            }
        }
        /*Trim overview Update Update */
    }
}
