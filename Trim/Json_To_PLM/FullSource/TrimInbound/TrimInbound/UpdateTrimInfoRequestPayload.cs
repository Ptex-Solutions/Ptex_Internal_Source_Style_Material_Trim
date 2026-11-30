using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimOverview.Save.Request;
using ProductDevelopmentCL.TrimOverview.Save.Response;
using TrimInbound.TrimInboundClasses;
using TrimInbound.ExtendedFieldInboundClasses;
using System.Globalization;
using StyleInbound;
using ViewCL.OData.TrimRespose;
using System.Threading;
using ProductDevelopmentCL.TrimSupplier.Save.Request;

namespace TrimInbound
{
    public class UpdateTrimInfoRequestPayload
    {
        private bool NotNullFields(object value)
        {
            if (value == null) return false;
            string strValue = Convert.ToString(value).Trim();
            if (string.IsNullOrEmpty(strValue)) return false;
            if (strValue == "0") return false;
            return true;
        }

        List<string> lst = new List<string>();
        TrimOverviewSaveRequestRoot requestPayload = new TrimOverviewSaveRequestRoot();
        //TrimSupplierSaveRequestRoot requestPay = new TrimSupplierSaveRequestRoot();
        GenericLookupMapper glMapper = new GenericLookupMapper();
        PartnerMapper supMapper = new PartnerMapper();
        CurrencyMapper CurrencyMapper = new CurrencyMapper();
        ItemTypeMapper itemtypeMapper = new ItemTypeMapper();
        UserMapper userMapper = new UserMapper();
        TrimOverViewMapper trimOverViewMapper = new TrimOverViewMapper();
        TrimSupplierMapper TrimSupplier = new TrimSupplierMapper();

        Helper helper = new Helper();
        ExtendedFieldsMapper EXc = new ExtendedFieldsMapper();
        SupplierDetailListMapper supplierDetailListMapper = new SupplierDetailListMapper();
        public string TrimInfoupdate1(string filename, string filecontents)
        {
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            int? CreatedBy_UserId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CreatedBy_UserId"]);
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string trmStatus = System.Configuration.ConfigurationManager.AppSettings["TrimStatus"].ToString();
            string ExtendedFieldJson = System.Configuration.ConfigurationManager.AppSettings["ExtendedFieldJson"].ToString();
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destProcessingfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int key = 0;
            int logflag = 0;
            int DeserializeFlag = 1;
            bool isNum;
            var modulekey = "";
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
                TrimInboundClasses.FieldValueInbound fieldvalueip = new TrimInboundClasses.FieldValueInbound();
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                string trimCode = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);
                int? trimId = 0;
                DeserializeFlag = 2;
                {
                    if (inbound == null)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "Error : File can not be blank or incorrect JSON format." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "processing";
                    }
                }
                OTrimDataGetResponseRoot trimResponseData;
                ExecuteODataAPI apiCallerInsert1 = new ExecuteAPICL.ExecuteODataAPI(
                              APIList.ODATA2_TRIM_GET,
                              AppConfigValues.headers,
                              "?$filter= code eq '" + trimCode + "'&$expand=TrimSupplier,TrimConst($expand=TrimConstCont)"// for update 
                          );
                trimResponseData = apiCallerInsert1.GetResponse<OTrimDataGetResponseRoot>();

                foreach (var deleted in trimResponseData.value)
                {
                    if (deleted.IsDeleted == 0)
                    {
                        trimId = deleted.Id;
                        break;
                    }
                }

                var data = trimResponseData.value.Where(x => x.Id == trimId).FirstOrDefault();
                key = data.Id;
                requestPayload.Key = Convert.ToString(key);
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_TRIM_OVERVIEW";
                requestPayload.modifyId = userId;

                /* Trim Info - Overview */
                List<FieldValueInbound> TrimInfoFieldValuesJson = inbound.TrimOverview.FieldValues;
                List<FieldValue> TrimInfoFieldValues = new List<FieldValue>();

                #region fieldValues
                /* Trim Code */

                FieldValueInbound CodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Number");

                char[] specialCharactersArray = specialCharacters.ToCharArray();
                int index = (Convert.ToString(CodeIb.Value)).IndexOfAny(specialCharactersArray);
                if (index != -1)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + @"(Trim number contain one of the following special character[! @ # % ^ & / : * ? < > |" + " " + doubleQuotation + " " + backslash + " ])." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }

                char[] doubleQuotationArray = doubleQuotation.ToCharArray();
                int doubleQuotationindex = (Convert.ToString(CodeIb.Value)).IndexOfAny(doubleQuotationArray);
                if (doubleQuotationindex != -1)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + @"(Trim number contain one of the following special character[! @ # % ^ & / : * ? < > |" + " " + doubleQuotation + " " + backslash + " ])." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }

                char[] backslashArray = backslash.ToCharArray();
                int backslashindex = (Convert.ToString(CodeIb.Value)).IndexOfAny(backslashArray);
                if (backslashindex != -1)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + @"(Trim number contain one of the following special character[! @ # % ^ & / : * ? < > |" + " " + doubleQuotation + " " + backslash + " ])." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }

                if (CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Trim code is mandatory." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    var triminfo = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(CodeIb.Value));
                    if (triminfo == null)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Trim data doesnot exists." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "Processing";
                    }

                    else
                    {
                        var trimoverviewdata = triminfo.column.Id;
                        modulekey= trimoverviewdata.ToString();
                        requestPayload.Key = modulekey;
                        requestPayload.userId = userId;
                        requestPayload.notificationMessageKey = "UPDATED_TRIM_OVERVIEW";
                        requestPayload.modifyId = userId;
                        requestPayload.RowVersionText = triminfo.column.RowVersionText;
                        FieldValueInbound fvcodeIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Number");
                        FieldValue fvMaterialCode = new FieldValue()
                        {
                            FieldName = "Code",
                            Value = Convert.ToString(fvcodeIdIb.Value).Length > 50 ? Convert.ToString(fvcodeIdIb.Value).Substring(0, 50) : Convert.ToString(fvcodeIdIb.Value)
                        };
                        TrimInfoFieldValues.Add(fvMaterialCode);
                    }
                }

                /*Trim MaterialType */
                //FieldValueInbound MaterialTypeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MaterialType");
                //var varMaterialType = MaterialTypeIb == null || string.IsNullOrEmpty(Convert.ToString(MaterialTypeIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MaterialTypeIb.Value), 31).ID); // "Material Type" Ref ID=31
                //if (varMaterialType == -99999999)
                //{
                //    logflag = 1;
                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Material Type  Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //}
                ////else if (varMaterialType != null)
                ////{
                ////    FieldValue fvMaterialType = new FieldValue()
                ////    {
                ////        FieldName = "MaterialType",
                ////        Value = varMaterialType
                ////    };
                ////    TrimInfoFieldValues.Add(fvMaterialType);
                ////}
                ////FieldValueInbound MaterialTypeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MaterialType");
                ////var varMaterialType = NotNullFields(MaterialTypeIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(MaterialTypeIb.Value), 31).ID) : null;
                ////if (varMaterialType == -99999999)
                ////{
                ////    logflag = 1;
                ////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Material Type  Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                ////}
                //else if (NotNullFields(varMaterialType))
                //{
                //    FieldValue fvMaterialType = new FieldValue() { FieldName = "MaterialType", Value = varMaterialType };
                //    TrimInfoFieldValues.Add(fvMaterialType);
                //}
                FieldValueInbound MaterialTypeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MaterialType");
                var varMaterialType = NotNullFields(MaterialTypeIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(MaterialTypeIb.Value), 31).ID) : null;
                if (varMaterialType == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Material Type  Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varMaterialType))
                {
                    FieldValue fvMaterialType = new FieldValue() { FieldName = "MaterialType", Value = varMaterialType };
                    TrimInfoFieldValues.Add(fvMaterialType);
                }

                /* Trim Name */
                FieldValueInbound NameIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Name");

                //if (NameIb != null && !string.IsNullOrEmpty(Convert.ToString(NameIb.Value)))
                if (NotNullFields(NameIb?.Value))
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
                var varSeasonId = fvSeasonIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvSeasonIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvSeasonIdIb.Value), 58).ID);// "Season" Ref ID=58
                if (varSeasonId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Season Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varSeasonId))//
                {
                    FieldValue fvSeason = new FieldValue()
                    {
                        FieldName = "SeasonId",
                        Value = varSeasonId
                    };
                    TrimInfoFieldValues.Add(fvSeason);
                }

                /* Trim Description */
                FieldValueInbound DescriptionIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Description");

                //if (DescriptionIb != null && !string.IsNullOrEmpty(Convert.ToString(DescriptionIb.Value)))
                if (NotNullFields(DescriptionIb?.Value))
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

                if (varBrandId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Brand Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varBrandId))
                {
                    FieldValue fvBrandId = new FieldValue()
                    {
                        FieldName = "BrandId",
                        Value = varBrandId
                    };
                    TrimInfoFieldValues.Add(fvBrandId);
                }

                FieldValueInbound trimStatusIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Status");
                var varStatus = trimStatusIb == null || string.IsNullOrEmpty(Convert.ToString(trimStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(trimStatusIb.Value), 5).ID);// "Workflow Status" Ref ID=5
                //if (varStatus == null || string.IsNullOrEmpty(Convert.ToString(varStatus)))
                if (!NotNullFields(varStatus))
                {
                    if (!NotNullFields(trmStatus))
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
                if (varDivisionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Division Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varDivisionId))
                {
                    FieldValue fvDivisionId = new FieldValue()
                    {
                        FieldName = "DivisionId",
                        Value = varDivisionId
                    };
                    TrimInfoFieldValues.Add(fvDivisionId);
                }



                /*Trim MainCategoryId */
                FieldValueInbound fvMainCategoryIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "MainCategory");
                var varMainCategoryId = fvMainCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvMainCategoryIdIb.Value), 82).ID);//"Trim Main Category" Ref ID =82
                if (varMainCategoryId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (MainCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varMainCategoryId))
                {
                    FieldValue fvMainCategoryId = new FieldValue()
                    {
                        FieldName = "MainCategoryId",
                        Value = varMainCategoryId
                    };
                    TrimInfoFieldValues.Add(fvMainCategoryId);
                }

                FieldValueInbound TrimCategoryIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Category");
                var varTrimCategory = TrimCategoryIb == null || string.IsNullOrEmpty(Convert.ToString(TrimCategoryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(TrimCategoryIb.Value), 8).ID);//"Trim Category" Ref ID =8
                if (varTrimCategory == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Category Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varTrimCategory))
                {
                    FieldValue fvTrimCategory = new FieldValue()
                    {
                        FieldName = "TrimCategory",
                        Value = varTrimCategory
                    };
                    TrimInfoFieldValues.Add(fvTrimCategory);
                }
                /*Trim CategoryGroup */
                FieldValueInbound fvCategoryGroupIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "CategoryGroup");
                var varCategoryGroup = fvCategoryGroupIb == null || string.IsNullOrEmpty(Convert.ToString(fvCategoryGroupIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(fvCategoryGroupIb.Value), 83).ID);//"Trim Category Group" Ref ID =83
                if (varCategoryGroup == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Category Group Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varCategoryGroup))
                {
                    FieldValue fvCategoryGroup = new FieldValue()
                    {
                        FieldName = "CategoryGroup",
                        Value = varCategoryGroup
                    };
                    TrimInfoFieldValues.Add(fvCategoryGroup);
                }
                /*Trim QuantityUOMId */
                FieldValueInbound fvQuantityUOMIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "QuantityUOM");
                var varQuantityUOMId = NotNullFields(fvQuantityUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvQuantityUOMIdIb.Value), 17).ID) : null;
                if (varQuantityUOMId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Quantity UOM  Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varQuantityUOMId))
                {
                    FieldValue fvQuantityUOM = new FieldValue() { FieldName = "QuantityUOMId", Value = varQuantityUOMId };
                    TrimInfoFieldValues.Add(fvQuantityUOM);
                }

                /*Material deliveriesId */
                FieldValueInbound fvdeliveriesIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Deliveries");
                var vadeliveryId = NotNullFields(fvdeliveriesIdIb?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvdeliveriesIdIb.Value), 76, "Genericlookup")) : null;
                if (vadeliveryId == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Delivery Drop Down lookup value is not matching." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(vadeliveryId))
                {
                    FieldValue materialDelivery = new FieldValue()
                    {
                        FieldName = "DeliveriesIdList",
                        Value = Array.ConvertAll(vadeliveryId.Split(','), s => int.Parse(s))
                    };
                    TrimInfoFieldValues.Add(materialDelivery);
                }
                /*Trim UserDefinedField1 */
                FieldValueInbound fvUserDefinedField1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField1");
                var varfvUserDefinedField1 = NotNullFields(fvUserDefinedField1Ib?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField1Ib.Value), 119).ID) : null;
                if (varfvUserDefinedField1 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField1))
                {
                    FieldValue fvfvUserDefinedField1 = new FieldValue() { FieldName = "UserDefinedField1", Value = varfvUserDefinedField1 };
                    TrimInfoFieldValues.Add(fvfvUserDefinedField1);
                }

                /*Trim UserDefinedField2 */
                FieldValueInbound fvUserDefinedField2Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField2");
                var varfvUserDefinedField2 = NotNullFields(fvUserDefinedField2Ib?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField2Ib.Value), 120).ID) : null;//"Trim User Defined Field 2" Ref Id=120
                if (varfvUserDefinedField2 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField2))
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
                var varfvUserDefinedField3 = NotNullFields(fvUserDefinedField3Ib.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField3Ib.Value), 160).ID) : null;//"Trim User Defined Field 3" Ref Id=160
                if (varfvUserDefinedField3 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField3))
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
                var varfvUserDefinedField4 = NotNullFields(fvUserDefinedField4Ib.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField4Ib.Value), 161).ID) : null;//"Trim User Defined Field 4" Ref Id=161
                if (varfvUserDefinedField4 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField4))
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
                var varfvUserDefinedField8 = NotNullFields(fvUserDefinedField8Ib.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField8Ib.Value), 180).ID) : null;//"Trim User Defined Field 8" Ref ID=180
                if (varfvUserDefinedField8 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 8 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField8))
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
                var varfvUserDefinedField9 = NotNullFields(fvUserDefinedField9Ib.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField9Ib.Value), 181).ID) : null;//"Trim User Defined Field 9" Ref ID=181
                if (varfvUserDefinedField9 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 9 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField9))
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
                var varfvUserDefinedField10 = NotNullFields(fvUserDefinedField10Ib.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField10Ib.Value), 182).ID) : null;//"Trim User Defined Field 10" Ref ID=182
                if (varfvUserDefinedField10 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 10 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField10))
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
                var varfvUserDefinedField11 = NotNullFields(fvUserDefinedField11Ib.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvUserDefinedField11Ib.Value), 183).ID) : null;//"Trim User Defined Field 11" Ref ID=183
                if (varfvUserDefinedField11 == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (User Defined Field 11 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varfvUserDefinedField11))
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
                var varUserDefinedField12 = NotNullFields(fvUserDefinedField12Ib?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField12Ib.Value), 199, "Genericlookup")) : null;//"Trim User Defined Field 12" Ref ID=199
                if (varUserDefinedField12 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField12 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (!NotNullFields(varUserDefinedField12))
                {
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
                var varUserDefinedField13 = NotNullFields(fvUserDefinedField13Ib?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField13Ib.Value), 200, "Genericlookup")) : null;//"Trim User Defined Field 13" Ref ID=200
                if (varUserDefinedField13 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField13 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varUserDefinedField13))
                {
                    FieldValue fvUserDefinedField13 = new FieldValue()
                    {
                        FieldName = "UserDefinedField13Ids",
                        Value = varUserDefinedField13

                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField13);
                }

                /*Material UserDefinedField14 */
                FieldValueInbound fvUserDefinedField14Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField14");
                var varUserDefinedField14 = NotNullFields(fvUserDefinedField14Ib?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField14Ib.Value), 205, "Genericlookup")) : null;//"Trim User Defined Field 14" Ref ID=205
                if (varUserDefinedField14 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField14 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varUserDefinedField14))
                {
                    FieldValue fvUserDefinedField14 = new FieldValue()
                    {
                        FieldName = "UserDefinedField14Ids",
                        Value = varUserDefinedField14

                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField14);
                }
                /*Material UserDefinedField15 */
                FieldValueInbound fvUserDefinedField15Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField15");
                var varUserDefinedField15 = NotNullFields(fvUserDefinedField15Ib?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField15Ib.Value), 206, "Genericlookup")) : null;//"Trim User Defined Field 15" Ref ID=206
                if (varUserDefinedField15 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField15 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varUserDefinedField15))
                {
                    FieldValue fvUserDefinedField15 = new FieldValue()
                    {
                        FieldName = "UserDefinedField15Ids",
                        Value = varUserDefinedField15

                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField15);
                }
                /*Material UserDefinedField16 */
                FieldValueInbound fvUserDefinedField16Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField16");
                var varUserDefinedField16 = NotNullFields(fvUserDefinedField16Ib?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField16Ib.Value), 207, "Genericlookup")) : null;//"Trim User Defined Field 16" Ref ID=207
                if (varUserDefinedField16 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField16 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varUserDefinedField16))
                {
                    FieldValue fvUserDefinedField16 = new FieldValue()
                    {
                        FieldName = "UserDefinedField16Ids",
                        Value = varUserDefinedField16
                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField16);
                }

                /*Material UserDefinedField17 */
                FieldValueInbound fvUserDefinedField17Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "UserDefinedField17");
                var varUserDefinedField17 = NotNullFields(fvUserDefinedField17Ib?.Value) ? (helper.GetMultiValueName(Convert.ToString(fvUserDefinedField17Ib.Value), 208, "Genericlookup")) : null;//"Trim User Defined Field 17" Ref ID=208
                if (varUserDefinedField17 == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : UserDefinedField17 Drop Down lookup value is not matching or incorrect." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varUserDefinedField17))
                {
                    FieldValue fvUserDefinedField17 = new FieldValue()
                    {
                        FieldName = "UserDefinedField17Ids",
                        Value = varUserDefinedField17

                    };
                    TrimInfoFieldValues.Add(fvUserDefinedField17);
                }

                /* Material FreeField1 */
                FieldValueInbound fvFreeField1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField1");
                if (NotNullFields(fvFreeField1Ib?.Value))
                {
                    FieldValue fvFreeField1 = new FieldValue()
                    {
                        FieldName = "FreeField1",
                        Value = Convert.ToString(fvFreeField1Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField1Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField1Ib.Value)
                    };
                    TrimInfoFieldValues.Add(fvFreeField1);
                }
                /* Material FreeField2 */
                FieldValueInbound fvFreeField2Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField2");

                if (NotNullFields(fvFreeField2Ib.Value))
                {
                    FieldValue fvFreeField2 = new FieldValue()
                    {
                        FieldName = "FreeField2",
                        Value = Convert.ToString(fvFreeField2Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField2Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField2Ib.Value)
                    };
                    TrimInfoFieldValues.Add(fvFreeField2);

                }

                /* Material FreeField3 */
                FieldValueInbound fvFreeField3Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField3");

                if (NotNullFields(fvFreeField3Ib.Value))
                {
                    FieldValue fvFreeField3 = new FieldValue()
                    {
                        FieldName = "FreeField3",
                        //Value = fvFreeField3Ib == null || string.IsNullOrEmpty(Convert.ToString(fvFreeField3Ib.Value)) ? null : (Convert.ToString(fvFreeField3Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField3Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField3Ib.Value))
                        Value = Convert.ToString(fvFreeField3Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField3Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField3Ib.Value)
                    };
                    TrimInfoFieldValues.Add(fvFreeField3);

                }

                /* Material FreeField4 */
                FieldValueInbound fvFreeField4Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "FreeField4");

                if (NotNullFields(fvFreeField4Ib.Value))
                {
                    FieldValue fvFreeField4 = new FieldValue()
                    {
                        FieldName = "FreeField4",
                        Value = Convert.ToString(fvFreeField4Ib.Value).Length > 1024 ? Convert.ToString(fvFreeField4Ib.Value).Substring(0, 1024) : Convert.ToString(fvFreeField4Ib.Value)
                    };
                    TrimInfoFieldValues.Add(fvFreeField4);

                }

                /*Operational*/
                FieldValueInbound fvOperationalIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Operational");
                if (NotNullFields(fvOperationalIb.Value))
                {
                    FieldValue fvOperational = new FieldValue()
                    {
                        FieldName = "Operational",
                        Value = fvOperationalIb.Value
                    };

                    TrimInfoFieldValues.Add(fvOperational);
                }
                /*Trim Mill */
                FieldValueInbound MillIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Mill");
                var VarMill = NotNullFields(MillIb?.Value) ? (int?)(supMapper.GetSupplierMillIdbyName(Convert.ToString(MillIb.Value)).ID) : null;
                if (VarMill == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Mill Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(VarMill))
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
                string chemicalwarming = NotNullFields(ChemicalWarningIb?.Value) ? ChemicalWarningIb.Value.ToString() : null;

                var IsIsChemicalWarningField = chemicalwarming;
                if (IsIsChemicalWarningField == null)
                {

                }
                else if (IsIsChemicalWarningField.ToUpper() == "YES")
                {
                    IsIsChemicalWarningField = "1";
                    FieldValue ChemicalWarningId = new FieldValue()
                    {
                        FieldName = "IsChemicalWarning",
                        Value = IsIsChemicalWarningField
                    };
                    TrimInfoFieldValues.Add(ChemicalWarningId);

                }
                else if (IsIsChemicalWarningField.ToUpper() == "NO")
                {
                    IsIsChemicalWarningField = "0";
                    FieldValue ChemicalWarningId = new FieldValue()
                    {
                        FieldName = "IsChemicalWarning",
                        Value = IsIsChemicalWarningField
                    };
                    TrimInfoFieldValues.Add(ChemicalWarningId);
                }
                /*CriticalMaterial */
                FieldValueInbound CriticalMaterialIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "CriticalMaterial");
                string criticalMaterial = NotNullFields(CriticalMaterialIb?.Value) ? CriticalMaterialIb.Value.ToString() : null;

                var IsCriticalMaterial = criticalMaterial;
                if (IsCriticalMaterial == null)
                {

                }
                else if (IsCriticalMaterial.ToUpper() == "YES")
                {
                    IsCriticalMaterial = "1";
                    FieldValue CriticalMaterialId = new FieldValue()
                    {
                        FieldName = "IsCriticalMaterial",
                        Value = IsCriticalMaterial
                    };
                    TrimInfoFieldValues.Add(CriticalMaterialId);
                }
                else if (IsCriticalMaterial.ToUpper() == "NO")
                {
                    IsCriticalMaterial = "0";
                    FieldValue CriticalMaterialId = new FieldValue()
                    {
                        FieldName = "IsCriticalMaterial",
                        Value = IsCriticalMaterial
                    };
                    TrimInfoFieldValues.Add(CriticalMaterialId);
                }
                /* Trim Subentities Waste */
                FieldValueInbound WastePercent1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Waste%");
                if (NotNullFields(WastePercent1Ib?.Value))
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
                if (NotNullFields(CertificateIb?.Value))
                {
                    string certificateVal = Convert.ToString(CertificateIb.Value);
                    FieldValue fvCertificate = new FieldValue()
                    {
                        FieldName = "FreeFieldCert",
                        Value = certificateVal.Length > 1024 ? certificateVal.Substring(0, 1024) : certificateVal
                    };
                    TrimInfoFieldValues.Add(fvCertificate);
                }
                /*item type */
                FieldValueInbound materialOpItemTempIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "ItemType");
                var varOpItemTemp = NotNullFields(materialOpItemTempIdIb?.Value) ? (int?)(itemtypeMapper.GetByName(Convert.ToString(materialOpItemTempIdIb.Value)).ID) : null;
                if (varOpItemTemp == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (ItemType Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
                else if (varOpItemTemp != null)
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

                FieldValueInbound DateField1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Date Field1");

                if (NotNullFields(DateField1Ib?.Value))
                {
                    if (DateTime.TryParseExact(Convert.ToString(DateField1Ib.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue DateField1 = new FieldValue()
                        {
                            FieldName = "Date Field1",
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

                if (NotNullFields(DateField2Ib?.Value))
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
                var varmaterialHtsCodeIb = NotNullFields(materialHtsCodeIb?.Value) ? (int?)(glMapper.GetByCode(Convert.ToString(materialHtsCodeIb.Value), 98).ID) : null; // HTS Ref Id=98

                if (varmaterialHtsCodeIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (HtsCode Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varmaterialHtsCodeIb != null)
                {
                    FieldValue materialHtsCode = new FieldValue()
                    {
                        FieldName = "HtsCode",
                        Value = varmaterialHtsCodeIb
                    };
                    TrimInfoFieldValues.Add(materialHtsCode);
                }
                /*Trim Notes */
                FieldValueInbound NotesIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Notes");

                if (NotNullFields(NotesIb?.Value))
                {
                    string notesVal = Convert.ToString(NotesIb.Value);
                    FieldValue fvNotes = new FieldValue()
                    {
                        FieldName = "Notes",
                        Value = notesVal.Length > 1024 ? notesVal.Substring(0, 1024) : notesVal
                    };
                    TrimInfoFieldValues.Add(fvNotes);
                }
                /* Material numeric value 1 */
                FieldValueInbound NumericValue1Ib = TrimInfoFieldValuesJson.Find(p => p.FieldName == "NumericValue1");

                if (NotNullFields(NumericValue1Ib?.Value))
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
                var VarAgent = NotNullFields(AgentIb?.Value) ? (int?)(supMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID) : null;

                if (VarAgent == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Agent Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (VarAgent != null)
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
                var VarDesigner = NotNullFields(DesignerIb?.Value) ? (int?)(userMapper.GetUserIdByName(Convert.ToString(DesignerIb.Value)).ID) : null;

                if (VarDesigner == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Designer Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (VarDesigner != null)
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
                var VarColorist = NotNullFields(ColoristIb?.Value) ? (int?)(userMapper.GetUserIdByName(Convert.ToString(ColoristIb.Value)).ID) : null;

                if (VarColorist == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Colorist Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (VarColorist != null)
                {
                    FieldValue fvColorist = new FieldValue()
                    {
                        FieldName = "Colorist",
                        Value = VarColorist
                    };
                    TrimInfoFieldValues.Add(fvColorist);
                }

                /* Trim TrimSpecialist */
                FieldValueInbound fvTrimSpecialistIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "TrimMaster");
                var varfvTrimSpecialist = NotNullFields(fvTrimSpecialistIb?.Value) ? (int?)(userMapper.GetUserIdByName(Convert.ToString(fvTrimSpecialistIb.Value)).ID) : null;
                if (varfvTrimSpecialist == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (TrimMaster Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varfvTrimSpecialist != null)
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
                var varfvMainResponsible = NotNullFields(fvMainResponsibleIb?.Value) ? (int?)(userMapper.GetUserIdByName(Convert.ToString(fvMainResponsibleIb.Value)).ID) : null;
                if (varfvMainResponsible == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (MainResponsible Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varfvMainResponsible != null)
                {
                    FieldValue fvTrimMaster = new FieldValue()
                    {
                        FieldName = "ResponsibleId",
                        Value = varfvMainResponsible
                    };
                    TrimInfoFieldValues.Add(fvTrimMaster);
                }
                FieldValueInbound CreateDateIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "CreateDate");
                if (NotNullFields(CreateDateIb?.Value))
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
                else
                {
                    FieldValue CreateDate = new FieldValue()
                    {
                        FieldName = "CreateDate",
                        Value = DateTime.UtcNow
                    };
                    TrimInfoFieldValues.Add(CreateDate);
                }

                FieldValueInbound fvCreateIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Createdby");
                var varfvCreateId = NotNullFields(fvCreateIdIb?.Value) ? (int?)(userMapper.GetUserIdByName(Convert.ToString(fvCreateIdIb.Value)).ID) : null;
                if (varfvCreateId == -99999999)
                {

                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Created by Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (varfvCreateId != null)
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
                if (NotNullFields(fvIsSetAsMainSupplierIb?.Value))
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
                var varsupplier = NotNullFields(fvMainSupplierIb?.Value) ? (int?)supMapper.GetSupplierIdbyName(Convert.ToString(fvMainSupplierIb.Value)).ID : null;

                if (varsupplier != null)
                {
                    FieldValue fvMainSupplier = new FieldValue()
                    {
                        FieldName = "SupplierId",
                        Value = varsupplier
                    };
                    TrimInfoFieldValues.Add(fvMainSupplier);
                }


                string ExtendedFieldData = File.ReadAllText(ExtendedFieldJson);
                ExendedFieldsRequestRoot extendedFieldsJSON = JsonConvert.DeserializeObject<ExendedFieldsRequestRoot>(ExtendedFieldData);
                List<FieldList> matInfofieldSubEntity_Code = new List<FieldList>();
                matInfofieldSubEntity_Code = extendedFieldsJSON.ExtendedFieldList;
                List<string> matInfoSubentitiesFieldvalues = new List<string>();
                foreach (var Exist_Name in matInfofieldSubEntity_Code)
                {
                    matInfoSubentitiesFieldvalues.Add(Exist_Name.FieldName);
                }
                // Optimize: Create a set/lookup outside the loop to avoid recreating lists inside each iteration
                var fieldsmaterial = new HashSet<string>(TrimInfoFieldValuesJson.Select(x => x.FieldName), StringComparer.OrdinalIgnoreCase);

                foreach (var ext in matInfoSubentitiesFieldvalues)
                {
                    if (fieldsmaterial.Contains(ext))
                    {
                        FieldValueInbound fvMainextendedIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == ext);
                        var subEntityInfo = matInfofieldSubEntity_Code.FirstOrDefault(x => x.FieldName == ext);

                        if (subEntityInfo == null) continue;

                        string FieldType = subEntityInfo.FieldType ?? string.Empty;
                        string Extfiledid = subEntityInfo.APIFIELDNAME;

                        if (FieldType.Equals("Text", StringComparison.OrdinalIgnoreCase))
                        {
                            if (NotNullFields(fvMainextendedIb?.Value))
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = Extfiledid,
                                    Value = fvMainextendedIb.Value
                                };
                                TrimInfoFieldValues.Add(fvMainExtended);
                            }
                        }
                        else if (FieldType.Equals("Number", StringComparison.OrdinalIgnoreCase))
                        {
                            if (NotNullFields(fvMainextendedIb?.Value))
                            {
                                isNum = Double.TryParse(Convert.ToString(fvMainextendedIb.Value), out num1);
                                if (!isNum || num1 < 0)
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
                        }
                        else if (FieldType.Equals("Date", StringComparison.OrdinalIgnoreCase))
                        {
                            if (!NotNullFields(fvMainextendedIb?.Value))
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = Extfiledid
                                };
                                TrimInfoFieldValues.Add(fvMainExtended);
                            }
                            else
                            {
                                if (DateTime.TryParse(Convert.ToString(fvMainextendedIb.Value), out DateTime Date3))
                                {
                                    string dt = Date3.ToString("MM/dd/yyyy");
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
                                }
                            }
                        }
                        else if (FieldType.Equals("DropDown", StringComparison.OrdinalIgnoreCase))
                        {
                            if (NotNullFields(fvMainextendedIb?.Value))
                            {
                                var mult = Convert.ToString(fvMainextendedIb.Value).Split(',').ToList();
                                List<int> extdrd = new List<int>();

                                foreach (var m in mult)
                                {
                                    var check_val = EXc.GetByName(Convert.ToString(m), Extfiledid);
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

                                if (extdrd.Count > 0)
                                {
                                    string extval = string.Join(",", extdrd);
                                    FieldValue fvExtended = new FieldValue()
                                    {
                                        FieldName = Extfiledid,
                                        Value = extval
                                    };
                                    TrimInfoFieldValues.Add(fvExtended);
                                }
                            }
                        }
                        else if (FieldType.Equals("CheckBox", StringComparison.OrdinalIgnoreCase))
                        {
                            string Ischeckboxextended;

                            if (!NotNullFields(fvMainextendedIb?.Value))
                            {
                                Ischeckboxextended = "false";
                            }
                            else
                            {
                                string rawVal = Convert.ToString(fvMainextendedIb.Value).Trim();
                                if (rawVal.Equals("YES", StringComparison.OrdinalIgnoreCase) || rawVal.Equals("TRUE", StringComparison.OrdinalIgnoreCase))
                                {
                                    Ischeckboxextended = "true";
                                }
                                else if (rawVal.Equals("NO", StringComparison.OrdinalIgnoreCase) || rawVal.Equals("FALSE", StringComparison.OrdinalIgnoreCase))
                                {
                                    Ischeckboxextended = "false";
                                }
                                else
                                {
                                    Ischeckboxextended = "false";
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(CheckBox Extended Field Value is not matched)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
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
                var trimconstkey = data.TrimConst.Id;
                trimConstSubEntity.key = trimconstkey;
                trimConstSubEntity.subEntity = "TrimConst";
                double num;

                /* Trim Subentities Construction */
                /*Trim ConstructionId */
                FieldValueInbound ConstructionIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Construction");
                var varConstructionId = NotNullFields(ConstructionIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(ConstructionIdIb.Value), 75).ID) : null;//Construction Ref Id=75
                if (varConstructionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Construction Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varConstructionId))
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
                if (NotNullFields(PlacementIb?.Value))
                {
                    FieldValue fvPlacementIb = new FieldValue()
                    {
                        FieldName = "Placement",
                        Value = Convert.ToString(PlacementIb.Value).Length > 1024 ? Convert.ToString(PlacementIb.Value).Substring(0, 1024) : Convert.ToString(PlacementIb.Value)
                    };
                    TrimInfoFieldValues.Add(fvPlacementIb);

                }
                /*Trim FinishId */
                FieldValueInbound FinishIdIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Finish");
                var varFinishId = NotNullFields(FinishIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(FinishIdIb.Value), 30).ID) : null;//Finish Ref Id=30
                if (varFinishId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Finish Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varFinishId))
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
                if (!NotNullFields(WidthIb?.Value))
                {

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
                var varWidthUOMId = NotNullFields(WidthUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(WidthUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                if (varWidthUOMId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Width UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varWidthUOMId))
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
                if (!NotNullFields(HeightIb?.Value))
                {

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
                var varHeightUOMId = NotNullFields(HeightUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(HeightUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17

                if (varHeightUOMId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Height UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varHeightUOMId))
                {
                    FieldValue fvHeightUOMId = new FieldValue()
                    {
                        FieldName = "HeightUOMId",
                        Value = varHeightUOMId
                    };
                    trimConstsubFieldValues.Add(fvHeightUOMId);
                    trimConstSubEntity.fieldValues = trimConstsubFieldValues;
                }
                /*Length*/
                FieldValueInbound LengthIb = trimConstsubentity.FieldValues.Find(p => p.FieldName == "Length");
                if (!NotNullFields(LengthIb?.Value))
                {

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
                var varLengthUOMId = NotNullFields(LengthUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(LengthUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17

                if (varLengthUOMId == -99999999)
                {

                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Length UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varLengthUOMId))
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
                if (!NotNullFields(WeightIb?.Value))
                {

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
                var varWeightUOMId = NotNullFields(WeightUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(WeightUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                if (varWeightUOMId == -99999999)
                {

                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Weight UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else if (NotNullFields(varWeightUOMId))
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
                FieldValueInbound ContPercent1Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent1");
                FieldValueInbound ContPercent2Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent2");
                FieldValueInbound ContPercent3Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent3");
                FieldValueInbound ContPercent4Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent4");
                FieldValueInbound ContPercent5Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent5");
                FieldValueInbound ContPercent6Ib = trimConstsubentitiesInnerSub.FieldValues.Find(p => p.FieldName == "ComponentPercent6");

                List<SubEntity> trimConstSubEntityinner = new List<SubEntity>();

                if (ContPercent1Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent1Ib.Value)) && ContPercent2Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent2Ib.Value)) && ContPercent3Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent3Ib.Value)) && ContPercent4Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent4Ib.Value)) && ContPercent5Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent5Ib.Value)) && ContPercent6Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent6Ib.Value)))
                {
                    compositionSubEntity.subEntity = "TrimConstCont";
                    var compositionSubEntitykey = data.TrimConst.TrimConstCont.Id;
                    compositionSubEntity.key = compositionSubEntitykey;
                    compositionSubEntity.subEntity = "TrimConstCont";

                    if (ContPercent1Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent1Ib.Value)))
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

                    if (ContPercent2Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent2Ib.Value)))////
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
                    if (ContPercent3Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent3Ib.Value)))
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

                    /*trim Subentities ContPercent4*/

                    if (ContPercent4Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent4Ib.Value)))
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

                    /*trim Subentities ContPercent5*/

                    if (ContPercent5Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent5Ib.Value)))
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

                    if (ContPercent6Ib != null && !string.IsNullOrEmpty(Convert.ToString(ContPercent6Ib.Value)))
                    {
                        isNum = Double.TryParse(Convert.ToString(ContPercent6Ib.Value), out num);
                        if (!isNum || Convert.ToDouble(ContPercent6Ib.Value) < 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " Component 6 % should be greater than zero" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else if (ContPercent6Ib != null)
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
                    else if (varGLContentTypeId1 != null)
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
                    else if (varGLContentTypeId2 != null)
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
                    else if (varGLContentTypeId3 != null)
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
                    else if (varGLContentTypeId4 != null)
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
                    else if (varGLContentTypeId5 != null)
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
                    else if (varGLContentTypeId6 != null)
                    {
                        FieldValue GLContentTypeId6 = new FieldValue()
                        {
                            FieldName = "ContentType6",
                            Value = varGLContentTypeId6
                        };
                        ConstContentsubFieldValues.Add(GLContentTypeId6);
                        compositionSubEntity.fieldValues = ConstContentsubFieldValues;
                    }

                }
                else { }
                #endregion(Composition) 
                #endregion (Additional Information)

                //requestPayload.SubEntities = new List<CommonCL.SubEntity>();
                //trimConstSubEntityinner.Add(compositionSubEntity);
                //trimConstSubEntity.subEntities = (trimConstSubEntityinner);
                //requestPayload.FieldValues = TrimInfoFieldValues;

                //requestPayload.SubEntities.Add(trimConstSubEntity);
                requestPayload.SubEntities = new List<CommonCL.SubEntity>();

                // Add Composition sub-entity only when it has actual data
                if (compositionSubEntity != null && (!string.IsNullOrWhiteSpace(compositionSubEntity.subEntity) || compositionSubEntity.fieldValues?.Any() == true || compositionSubEntity.subEntities?.Any() == true))
                {
                    trimConstSubEntityinner.Add(compositionSubEntity);
                }

                trimConstSubEntity.subEntities = trimConstSubEntityinner;
                requestPayload.FieldValues = TrimInfoFieldValues;
                object varWidthValue = 0;
                object varLength = 0;
                object varHeightValue = 0;
                object varWeightValue = 0;


                #region Width
                if (requestPayload.SubEntities.Count > 0)
                {
                    if (requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst")?.fieldValues?.Exists(j => j.FieldName == "Width" && NotNullFields(j.Value)) == true)
                    {
                        //}
                        //varWidthValue = requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues.Find(j => j.FieldName == "Width").Value;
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
                    }
                #endregion Width

                    #region Length
                    if (requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst")?.fieldValues?.Exists(j => j.FieldName == "Length" && NotNullFields(j.Value)) == true)
                    {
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
                    }
                    #endregion Length

                    #region Height
                    if (requestPayload.SubEntities.Find(a => a.subEntity == "TrimConst").fieldValues?.Exists(b => b.FieldName == "Height" && NotNullFields(b.Value)) == true)
                    {
                        if ((requestPayload.SubEntities.Find(p => p.subEntity == "TrimConst").fieldValues?.Exists(j => j.FieldName == "Height")) == true)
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
                    }
                    #endregion Height

                    #region Weight
                    if (requestPayload.SubEntities.Find(a => a.subEntity == "TrimConst").fieldValues?.Exists(b => b.FieldName == "Weight" && NotNullFields(b.Value)) == true)
                    {
                        //}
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
                    }

                }
                #endregion Height
                requestPayload.moduleCode = Convert.ToString(CodeIb.Value);
                requestPayload.moduleName = Convert.ToString(CodeIb.Value);
                if ((trimConstSubEntity.fieldValues != null && trimConstSubEntity.fieldValues.Any()) || (trimConstSubEntity.subEntities != null && trimConstSubEntity.subEntities.Any()))
                {
                    requestPayload.SubEntities.Add(trimConstSubEntity);
                }
                requestPayload.moduleId = Convert.ToInt32(key);
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.idGenContextVal = "[\"\"]";
                requestPayload.schema = schema;
                requestPayload.locale = "en-US";
                requestPayload.ModifyId = Convert.ToString(userId);
                requestPayload.ModuleCode= Convert.ToString(CodeIb.Value);
                requestPayload.moduleName= Convert.ToString(CodeIb.Value);
                requestPayload.ModuleId= data.Id;

                if (logflag == 1)
                {
                    return "Processing over-view";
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
                        return "Processing";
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
                Console.WriteLine(" Trim Overview failed.");
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Overview." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
            }
        }

        public string TrimInfoUpdate(string filename, string filecontents)
        {
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            int? CreatedBy_UserId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CreatedBy_UserId"]);
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destProcessingfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int logflag = 0;
            int DeserializeFlag = 1;
            bool isNum;
            string ErrormsgTrimFailed = "Error: Trim cannot be imported.Error in overview section";
            string successWarningMsgOverview = "Warning: Trim imported.Error while saving ";
            OTrimDataGetResponseRoot trimResponseData;
            int? trimId = 0;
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
                        return "Processing over-view";
                    }
                }

                string trimCode = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);

                ExecuteODataAPI apiCallerInsert1 = new ExecuteAPICL.ExecuteODataAPI(
                                APIList.ODATA2_TRIM_GET,
                                AppConfigValues.headers,
                                "?$filter= code eq '" + trimCode + "'&$expand=TrimSupplier"
                            );
                trimResponseData = apiCallerInsert1.GetResponse<OTrimDataGetResponseRoot>();

                foreach (var deleted in trimResponseData.value)
                {
                    if (deleted.IsDeleted == 0)
                    {
                        trimId = deleted.Id;
                        break;
                    }
                }
                var data = trimResponseData.value.Where(a => a.Id == trimId).FirstOrDefault();
                if (trimId == 0 || string.IsNullOrEmpty(Convert.ToString(trimId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " while saving heirarchy data (Herirachy not available for (Brand /Division or Trim Category/Category/category Group or Material type))," + "\n" + "due to which supplier not created." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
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
                FieldValueInbound fvSupplierIdIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");
                string trimsuppid;
                var varAllSupplierInformation = inbound.TrimOverview.SubEntities.FindAll(p => p.subEntity == "TrimSupplier");
                //List<TrimSupplier> trimSupplierOp = new List<TrimSupplier>();
                var trimdata = trimOverViewMapper.GetTrimOverviewByCode(trimCode);
                var trimsupplierdata = TrimSupplier.GetTrimSupplierById(Convert.ToInt32(trimId));
                List<object> Supplierjson = new List<object>();
                foreach (var datasup in trimsupplierdata)
                {
                    var SupplierCode = datasup.column.SupplierTrimName;
                    Supplierjson.Add(SupplierCode.ToString());

                }
                foreach (var varsup in varAllSupplierInformation)
                {
                    var CodeSupplier = varsup.FieldValues.Find(i => i.FieldName == "SupplierCode");
                    var varRowVersion = "";
                    var varrowtext = "";
                    //if (Supplierjson.Contains(CodeSupplier.Value.ToString()))
                    {
                        int keys = trimdata.column.TrimSupplier.Where(a => a.SupplierTrimName == CodeSupplier.Value.ToString()).Select(d => d.TrimSupplierId).FirstOrDefault();
                        foreach (var datasup in trimsupplierdata)
                        {
                            if (datasup.column.SupplierTrimName == CodeSupplier.Value.ToString())
                            {
                                varRowVersion = datasup.column.RowVersion;
                                varrowtext = datasup.column.RowVersionText;
                                break;
                            }

                        }
                        trimsuppid = supMapper.GetSupplierIdbyName(Convert.ToString(CodeSupplier.Value)).Code;
                        var supptrimid = supplierDetailListMapper.GetTrimSupplierDetailListUpdate(trimId.Value, Convert.ToString(trimsuppid)).column.TrimSupplierId;
                        SubEntityInbound ObjTrimSuppliersubentity = inbound.TrimOverview.SubEntities.Find(p => p.subEntity == "TrimSupplier");
                        List<FieldValue> TrimSuppliersubFieldValues = new List<FieldValue>();
                        SubEntity trimSupSubEntity = new SubEntity();
                        trimSupSubEntity.key = Convert.ToInt32(supptrimid);
                        trimSupSubEntity.subEntity = "TrimSupplier";
                        double num;
                        var codeSup = CodeSupplier.Value;
                        FieldValueInbound CodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");
                        var codeInboud = CodeIb.Value;

                        List<object> lstDuplicateSupplierCode = new List<object>();
                        foreach (var supplierCodeCheck in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
                        {
                            var SupplierCode = supplierCodeCheck.FieldValues.Find(p => p.FieldName == "Supplier" || p.FieldName == "SupplierCode");
                            if (NotNullFields(SupplierCode?.Value))
                            {
                                if (lstDuplicateSupplierCode.Contains(Convert.ToString(SupplierCode.Value)))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(Supplier code should be unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    return "unsuccess";
                                }
                                else
                                {
                                    lstDuplicateSupplierCode.Add(Convert.ToString(SupplierCode.Value));
                                }
                            }
                        }

                        if (codeSup.Equals(codeInboud))
                        {
                            //    /* Trim Subentities Construction */
                            /*Trim ConstructionId */
                            FieldValueInbound SupplierTrimCodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");
                            var varSupplierTrimCode = NotNullFields(SupplierTrimCodeIb?.Value) ? Convert.ToString(SupplierTrimCodeIb.Value) : null;
                            if (varSupplierTrimCode == null) { }
                            else if (varSupplierTrimCode == Convert.ToString(-99999999))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Construction Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvSupplierTrimCode = new FieldValue()
                                {
                                    FieldName = "SupplierTrimCode",
                                    Value = varSupplierTrimCode
                                };
                                TrimSuppliersubFieldValues.Add(fvSupplierTrimCode);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                            FieldValue fvrowversiontxt = new FieldValue()
                            {
                                FieldName = "RowVersionText",
                                Value = varrowtext
                            };
                            TrimSuppliersubFieldValues.Add(fvrowversiontxt);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                            FieldValue fvrowversion = new FieldValue()
                            {
                                FieldName = "RowVersion",
                                Value = varRowVersion
                            };
                            TrimSuppliersubFieldValues.Add(fvrowversion);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                            /*SupplierId*/
                            var varSupplierId = NotNullFields(SupplierTrimCodeIb?.Value) ? supMapper.GetSupplierIdbyName(Convert.ToString(SupplierTrimCodeIb.Value)).ID : 0;
                            var suppcode = NotNullFields(SupplierTrimCodeIb?.Value) ? supMapper.GetSupplierIdbyName(Convert.ToString(SupplierTrimCodeIb.Value)).Code : "";
                            if (varSupplierId == null) { }
                            else if (varSupplierTrimCode == Convert.ToString(-99999999))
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
                            if (NotNullFields(IsSetAsMainSupplierIb1?.Value))
                            {
                                FieldValue fvIsSetAsMainSupplier = new FieldValue()
                                {
                                    FieldName = "IsSetAsMainSupplier",
                                    Value = IsSetAsMainSupplierIb1.Value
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
                            var varCountry = NotNullFields(CountryIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(CountryIb.Value), 3).ID) : null;//Country Ref Id=3
                            if (varCountry == null)
                            {
                                var consup = supMapper.SupplierGetByCode(suppcode);
                                var partnercountry = consup.column.CountryId == 0 ? null : consup.column.CountryId;
                                if (NotNullFields(partnercountry))
                                {
                                    FieldValue fvCountry = new FieldValue()
                                    {
                                        FieldName = "CountryId",
                                        Value = partnercountry
                                    };
                                    TrimSuppliersubFieldValues.Add(fvCountry);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                            }
                            else if (varCountry == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvCountry = new FieldValue()
                                {
                                    FieldName = "CountryId",
                                    Value = varCountry
                                };
                                TrimSuppliersubFieldValues.Add(fvCountry);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*Trim Agent */
                            FieldValueInbound AgentIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Agent");
                            var VarAgent = NotNullFields(AgentIb?.Value) ? (int?)(supMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID) : null;
                            if (VarAgent == null) { }
                            else if (VarAgent == -99999999)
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
                            FieldValueInbound PurchasePriceIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "PurchasePrice");
                            if (!NotNullFields(PurchasePriceIb?.Value))
                            { }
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
                            }
                            /*Sampleprice Price*/
                            FieldValueInbound SamplepriceIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampPrice");
                            if (!NotNullFields(SamplepriceIb?.Value))
                            { }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(SamplepriceIb.Value), out num);
                                if (!isNum)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Sample Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue fvSamplepriceIb = new FieldValue()
                                    {
                                        FieldName = "SampPrice",
                                        Value = Convert.ToDouble(SamplepriceIb.Value)
                                    };
                                    TrimSuppliersubFieldValues.Add(fvSamplepriceIb);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                            }
                            /*SamplepriceMin Price*/
                            FieldValueInbound SamplepriceminIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampMinQty");
                            if (!NotNullFields(SamplepriceminIb?.Value))
                            { }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(SamplepriceminIb.Value), out num);
                                if (!isNum)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Sample Price Minimum value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue fvSampMinQtyIb = new FieldValue()
                                    {
                                        FieldName = "SampMinQty",
                                        Value = Convert.ToDouble(SamplepriceminIb.Value)
                                    };
                                    TrimSuppliersubFieldValues.Add(fvSampMinQtyIb);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                            }

                            /*Trim varSamplePriceCurrencyId */
                            FieldValueInbound samplePriceCurrencyIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampPriceCurrencyId");
                            var varSampPriceCurrencyId = NotNullFields(samplePriceCurrencyIdIb?.Value) ? (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(samplePriceCurrencyIdIb.Value)).ID) : null;
                            if (varSampPriceCurrencyId == null) { }
                            else if (varSampPriceCurrencyId == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarSampPriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "SampPriceCurrencyId",
                                    Value = varSampPriceCurrencyId
                                };
                                TrimSuppliersubFieldValues.Add(fvvarSampPriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*Trim varPurchasePriceCurrencyId */
                            FieldValueInbound PurchasePriceCurrencyIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                            var varPurchasePriceCurrencyId = NotNullFields(PurchasePriceCurrencyIdIb?.Value) ? (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(PurchasePriceCurrencyIdIb.Value)).ID) : null;
                            if (varPurchasePriceCurrencyId == null) { }
                            else if (varPurchasePriceCurrencyId == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvPurchasePriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "PurchasePriceCurrencyId",
                                    Value = varPurchasePriceCurrencyId
                                };
                                TrimSuppliersubFieldValues.Add(fvPurchasePriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*MinOrderQty*/
                            FieldValueInbound MinOrderQtyIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "MinOrderQty"); // MinOrderQty
                            if (!NotNullFields(MinOrderQtyIb?.Value))
                            { }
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
                            FieldValueInbound MinOrderQtyUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Min.OrderQtyUOM"); //Min.OrderQtyUOM
                            var varMinOrderQtyUOMIdIb = NotNullFields(MinOrderQtyUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varMinOrderQtyUOMIdIb == null) { }
                            else if (varMinOrderQtyUOMIdIb == -99999999)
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
                            /*SampleMinQtyUOMId*/
                            FieldValueInbound SampMinQtyUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "SampMinQtyUOMId");
                            var varSampMinQtyUOMIdIb = NotNullFields(SampMinQtyUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(SampMinQtyUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varSampMinQtyUOMIdIb == null) { }
                            else if (varSampMinQtyUOMIdIb == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarSampMinQtyUOMIdIb = new FieldValue()
                                {
                                    FieldName = "SampMinQtyUOMId",
                                    Value = varSampMinQtyUOMIdIb
                                };
                                TrimSuppliersubFieldValues.Add(fvvarSampMinQtyUOMIdIb);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*UOMId*/
                            FieldValueInbound UOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "UOMId");
                            var varUOMIdIbb = NotNullFields(UOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(UOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varUOMIdIbb == null) { }
                            else if (varUOMIdIbb == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarUOMIdIbb = new FieldValue()
                                {
                                    FieldName = "UOMId",
                                    Value = varUOMIdIbb
                                };
                                TrimSuppliersubFieldValues.Add(fvvarUOMIdIbb);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*MinOrderQtyPerColor*/
                            FieldValueInbound MinOrderQtyPerColorIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "MinimumOrderQuantityPerColor");//""MinimumOrderQuantityPerColor");
                            if (!NotNullFields(MinOrderQtyPerColorIb?.Value))
                            { }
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
                            FieldValueInbound MinOrderQtyTypePerColorUOMIdIb = ObjTrimSuppliersubentity.FieldValues.Find(p => p.FieldName == "Min. Order Qty/Color UOM"); //Min. Order Qty/Color UOM
                            var varMinOrderQtyTypePerColorUOMId = NotNullFields(MinOrderQtyTypePerColorUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyTypePerColorUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varMinOrderQtyTypePerColorUOMId == null) { }
                            else if (varMinOrderQtyTypePerColorUOMId == -99999999)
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
                            if (!NotNullFields(LeadTimeIb?.Value))
                            { }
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
                            var varLeadTimeUOMId = NotNullFields(LeadTimeUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(LeadTimeUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varLeadTimeUOMId == null) { }
                            else if (varLeadTimeUOMId == -99999999)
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
                            var varPriceUOMId = NotNullFields(fvPriceUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvPriceUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varPriceUOMId == null) { }
                            else if (varPriceUOMId == -99999999)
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

                            requestPayload.SubEntities = new List<CommonCL.SubEntity>();
                            requestPayload.FieldValues = TrimInfoFieldValues;
                        }
                        else// Other Supplier
                        #region OTHER SUPPLIER
                        {

                            //    /* Trim Subentities Construction */
                            /*Trim ConstructionId */
                            //   FieldValueInbound SupplierTrimCodeIb = TrimInfoFieldValuesJson.Find(p => p.FieldName == "Supplier");
                            FieldValueInbound SupplierTrimCodeIb = varsup.FieldValues.Find(i => i.FieldName == "SupplierCode");
                            var varSupplierTrimCode = NotNullFields(SupplierTrimCodeIb?.Value) ? Convert.ToString(SupplierTrimCodeIb.Value) : null;
                            if (varSupplierTrimCode == null) { }
                            else if (varSupplierTrimCode == Convert.ToString(-99999999))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (SupplierCode value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvSupplierTrimCode = new FieldValue()
                                {
                                    FieldName = "SupplierTrimCode",
                                    Value = varSupplierTrimCode
                                };
                                TrimSuppliersubFieldValues.Add(fvSupplierTrimCode);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }
                            FieldValue fvrowversiontxt = new FieldValue()
                            {
                                FieldName = "RowVersionText",
                                Value = varrowtext
                            };
                            TrimSuppliersubFieldValues.Add(fvrowversiontxt);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            FieldValue fvrowversion = new FieldValue()
                            {
                                FieldName = "RowVersion",
                                Value = varRowVersion
                            };
                            TrimSuppliersubFieldValues.Add(fvrowversion);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;


                            /*SampleMinQtyUOMId*/
                            FieldValueInbound SampMinQtyUOMIdIb = varsup.FieldValues.Find(p => p.FieldName == "SampMinQtyUOMId");
                            var varSampMinQtyUOMIdIb = NotNullFields(SampMinQtyUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(SampMinQtyUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varSampMinQtyUOMIdIb == null) { }
                            else if (varSampMinQtyUOMIdIb == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarSampMinQtyUOMIdIb = new FieldValue()
                                {
                                    FieldName = "SampMinQtyUOMId",
                                    Value = varSampMinQtyUOMIdIb
                                };
                                TrimSuppliersubFieldValues.Add(fvvarSampMinQtyUOMIdIb);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }


                            /*UOMId*/
                            FieldValueInbound UOMIdIb = varsup.FieldValues.Find(p => p.FieldName == "UOMId");
                            var varUOMIdIbb = NotNullFields(UOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(UOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varUOMIdIbb == null) { }
                            else if (varUOMIdIbb == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarUOMIdIbb = new FieldValue()
                                {
                                    FieldName = "UOMId",
                                    Value = varUOMIdIbb
                                };
                                TrimSuppliersubFieldValues.Add(fvvarUOMIdIbb);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*Sampleprice Price*/
                            FieldValueInbound SamplepriceIb = varsup.FieldValues.Find(p => p.FieldName == "SampPrice");
                            if (!NotNullFields(SamplepriceIb?.Value))
                            { }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(SamplepriceIb.Value), out num);
                                if (!isNum)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Sample Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue fvSamplepriceIb = new FieldValue()
                                    {
                                        FieldName = "SampPrice",
                                        Value = Convert.ToDouble(SamplepriceIb.Value)
                                    };
                                    TrimSuppliersubFieldValues.Add(fvSamplepriceIb);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                            }
                            /*SamplepriceMin Price*/
                            FieldValueInbound SamplepriceminIb = varsup.FieldValues.Find(p => p.FieldName == "SampMinQty");
                            if (!NotNullFields(SamplepriceminIb?.Value))
                            { }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(SamplepriceminIb.Value), out num);
                                if (!isNum)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Sample Price Minimum value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue fvSampMinQtyIb = new FieldValue()
                                    {
                                        FieldName = "SampMinQty",
                                        Value = Convert.ToDouble(SamplepriceminIb.Value)
                                    };
                                    TrimSuppliersubFieldValues.Add(fvSampMinQtyIb);
                                    trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                                }
                            }

                            /*Trim varSamplePriceCurrencyId */
                            FieldValueInbound samplePriceCurrencyIdIb = varsup.FieldValues.Find(p => p.FieldName == "SampPriceCurrencyId");
                            var varSampPriceCurrencyId = NotNullFields(samplePriceCurrencyIdIb?.Value) ? (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(samplePriceCurrencyIdIb.Value)).ID) : null;
                            if (varSampPriceCurrencyId == null) { }
                            else if (varSampPriceCurrencyId == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarSampPriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "SampPriceCurrencyId",
                                    Value = varSampPriceCurrencyId
                                };
                                TrimSuppliersubFieldValues.Add(fvvarSampPriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*SupplierId*/
                            var varSupplierId = NotNullFields(SupplierTrimCodeIb?.Value) ? supMapper.GetSupplierIdbyName(Convert.ToString(SupplierTrimCodeIb.Value)).ID : 0;
                            var suppcode = NotNullFields(SupplierTrimCodeIb?.Value) ? supMapper.GetSupplierIdbyName(Convert.ToString(SupplierTrimCodeIb.Value)).Code : "";
                            if (varSupplierTrimCode == null) { }
                            else if (varSupplierTrimCode == Convert.ToString(-99999999))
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


                            FieldValue fvTrimId = new FieldValue()
                            {
                                FieldName = "TrimId",
                                Value = trimId
                            };
                            TrimSuppliersubFieldValues.Add(fvTrimId);
                            trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;

                            /*Trim FinishId */
                            FieldValueInbound CountryIb = varsup.FieldValues.Find(p => p.FieldName == "Country");
                            var varCountry = NotNullFields(CountryIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(CountryIb.Value), 3).ID) : null;//Country Ref Id=3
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
                                    if (NotNullFields(partnercountry))
                                    {
                                        FieldValue fvCountry = new FieldValue()
                                        {
                                            FieldName = "CountryId",
                                            Value = partnercountry
                                        };
                                        TrimSuppliersubFieldValues.Add(fvCountry);
                                    }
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
                            FieldValueInbound AgentIb = varsup.FieldValues.Find(p => p.FieldName == "Agent");
                            var VarAgent = NotNullFields(AgentIb?.Value) ? (int?)(supMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID) : null;
                            if (VarAgent == null) { }
                            else if (VarAgent == -99999999)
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
                            FieldValueInbound PurchasePriceIb = varsup.FieldValues.Find(p => p.FieldName == "PurchasePrice");
                            if (!NotNullFields(PurchasePriceIb?.Value))
                            { }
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
                            }

                            /*Trim varPurchasePriceCurrencyId */
                            FieldValueInbound PurchasePriceCurrencyIdIb = varsup.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                            var varPurchasePriceCurrencyId = NotNullFields(PurchasePriceCurrencyIdIb?.Value) ? (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(PurchasePriceCurrencyIdIb.Value)).ID) : null;
                            if (varPurchasePriceCurrencyId == null) { }
                            else if (varPurchasePriceCurrencyId == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvPurchasePriceCurrencyId = new FieldValue()
                                {
                                    FieldName = "PurchasePriceCurrencyId",
                                    Value = varPurchasePriceCurrencyId
                                };
                                TrimSuppliersubFieldValues.Add(fvPurchasePriceCurrencyId);
                                trimSupSubEntity.fieldValues = TrimSuppliersubFieldValues;
                            }

                            /*MinOrderQty*/
                            FieldValueInbound MinOrderQtyIb = varsup.FieldValues.Find(p => p.FieldName == "MinOrderQty"); // MinOrderQty
                            if (!NotNullFields(MinOrderQtyIb?.Value))
                            { }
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
                            FieldValueInbound MinOrderQtyUOMIdIb = varsup.FieldValues.Find(p => p.FieldName == "Min.OrderQtyUOM"); //Min.OrderQtyUOM
                            var varMinOrderQtyUOMIdIb = NotNullFields(MinOrderQtyUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varMinOrderQtyUOMIdIb == null) { }
                            else if (varMinOrderQtyUOMIdIb == -99999999)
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
                            FieldValueInbound MinOrderQtyPerColorIb = varsup.FieldValues.Find(p => p.FieldName == "MinimumOrderQuantityPerColor");//""MinimumOrderQuantityPerColor");
                            if (!NotNullFields(MinOrderQtyPerColorIb?.Value))
                            { }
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
                            FieldValueInbound MinOrderQtyTypePerColorUOMIdIb = varsup.FieldValues.Find(p => p.FieldName == "Min. Order Qty/Color UOM"); //Min. Order Qty/Color UOM
                            var varMinOrderQtyTypePerColorUOMId = NotNullFields(MinOrderQtyTypePerColorUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyTypePerColorUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17

                            if (varMinOrderQtyTypePerColorUOMId == null) { }
                            else if (varMinOrderQtyTypePerColorUOMId == -99999999)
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
                            FieldValueInbound LeadTimeIb = varsup.FieldValues.Find(p => p.FieldName == "LeadTime");
                            if (!NotNullFields(LeadTimeIb?.Value))
                            { }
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
                            FieldValueInbound LeadTimeUOMIdIb = varsup.FieldValues.Find(p => p.FieldName == "LeadTimeUOM");
                            var varLeadTimeUOMId = NotNullFields(LeadTimeUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(LeadTimeUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varLeadTimeUOMId == null) { }
                            else if (varLeadTimeUOMId == -99999999)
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
                            FieldValueInbound fvPriceUOMIdIb = varsup.FieldValues.Find(p => p.FieldName == "PriceUOM");
                            var varPriceUOMId = NotNullFields(fvPriceUOMIdIb?.Value) ? (int?)(glMapper.GetByName(Convert.ToString(fvPriceUOMIdIb.Value), 17).ID) : null;//Unit Of Measurement Ref Id=17
                            if (varPriceUOMId == null) { }
                            else if (varPriceUOMId == -99999999)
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
                            requestPayload.FieldValues = TrimInfoFieldValues;
                        }
                        #endregion
                        requestPayload.SubEntities.Add(trimSupSubEntity);
                    }

                }

                requestPayload.moduleCode = trimCode;
                requestPayload.moduleName = trimCode;
                requestPayload.moduleId = Convert.ToInt32(trimId);
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.idGenContextVal = "[\"\"]";
                requestPayload.schema = schema;
                requestPayload.locale = "en-US";

                if (logflag == 1)
                {
                    return "Processing";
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
                        return "Processing";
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
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Overview." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
            }
        }

    }

}
