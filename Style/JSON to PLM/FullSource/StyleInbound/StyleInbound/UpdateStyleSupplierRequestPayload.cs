using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StylePartners.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using ViewCL.OData.FetchReportData.StyleData;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductDevelopmentCL.StylePartners.Save.Request;

namespace StyleInbound
{
    public class UpdateStyleSupplierRequestPayload
    {
        List<string> lst = new List<string>();
        public static int? StyleID { get; set; }

        public string StyleSupplier(string filename, string filecontents, int msgcheck)
        {
            GenericLookupMapper glMapper = new GenericLookupMapper();
            CurrencyMapper currencyMapper = new CurrencyMapper();
            StyleInfo styleOverviewInfo = new StyleInfo();
            PartnerMapper supplierMapper = new PartnerMapper();
            TempIDGeneration tempIDGeneration = new TempIDGeneration();
            StyleSupplierDetailListMapper stylesupplierDetailListMapper = new StyleSupplierDetailListMapper();

            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleUpdateLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            //string successErrorMsgOverview = "Style imported sucessfully.Error while saving supplier information ";
            string successErrorMsgOverview = "Error: Style cannot be imported.Error while saving supplier information ";
            //string successWarningMsgOverview = "Warning: Error in supplier information ";

            int DeserializeFlag = 1;
            string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
            string destUnprocessedFolder = string.Empty;

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                DeserializeFlag = 2;

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                List<FieldValueInbound> styleInfofieldValuesjson = Inbound.StyleInboundInfo.fieldValues;
                int logflag = 0;
                int? styleId = 0;


                double num;
                bool isNum;

                int fieldvalueCountStatus = 0;
                if (Inbound.StyleInboundInfo.subEntities.Exists(p => p.SubEntity == "StyleSuppliers"))
                {
                    foreach (var suppliercount in Inbound.StyleInboundInfo.subEntities.FindAll(p => p.SubEntity == "StyleSuppliers"))
                    {
                        if (suppliercount.FieldValues.Count > 0)
                        {
                            fieldvalueCountStatus = 1;
                            break;
                        }
                        else
                        {
                            fieldvalueCountStatus = 0;
                        }
                    }
                    if (fieldvalueCountStatus == 0)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Supplier Code is invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "nosupplier";
                    }

                    ODataStyleGetResponseRoot ODataStyleGetResponseRoot;
                    ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                               APIList.ODATA2_STYLE_GET,
                               AppConfigValues.headers,
                               "?$filter= IsDeleted eq 0 and Stylecode eq '" + styleCode + "'&$expand=StyleSuppliers"
                           );
                    ODataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();

                    foreach (var deleted in ODataStyleGetResponseRoot.value)
                    {
                        if (deleted.IsDeleted == 0)
                        {
                            styleId = deleted.StyleId;
                            break;
                        }
                    }
                    var supdata = ODataStyleGetResponseRoot.value.Select(X=>X.StyleSuppliers.Select(y=>y.SupplierName.ToUpper()).ToList()).FirstOrDefault();
                   
                    //styleId = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                    // styleId = ODataStyleGetResponseRoot.value.FindAll(p=>p.StyleId);
                    StyleID = Convert.ToInt32(styleId);
                    if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) supplier." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "overviewunsuccess";
                    }

                    StylePartnersSaveRequestRoot requestPayload = new StylePartnersSaveRequestRoot();

                    requestPayload.StyleId = (int)styleId;
                    requestPayload.Key = 0;

                    List<StyleSupplierDto> stylesupplierIb = new List<StyleSupplierDto>();
                    List<FieldValue> stylesupplierfieldvalueIb = new List<FieldValue>();

                    int key = 0;

                    foreach (var stylesupp in Inbound.StyleInboundInfo.subEntities.FindAll(p => p.SubEntity == "StyleSuppliers"))
                    {
                        StyleSupplierDto stylesupplier = new StyleSupplierDto();
                        stylesupplier.id = key;

                        FieldValueInbound CodeIb = stylesupp.FieldValues.Find(p => p.FieldName == "SupplierCode");
                        if (CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Supplier Code is invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "nosupplier";
                        }
                        if (supdata.Contains(CodeIb.Value.ToString().ToUpper()))
                        {
                            goto ENDForNullCode;
                        }
                        var varSupplierIdIb = ((int?)(supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).ID));
                        {
                            if (varSupplierIdIb == -99999999)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Supplier Code is invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                        }


                        List<object> lstDuplicateSupplierCode = new List<object>();
                        
                        foreach (var supplierCodeCheck in Inbound.StyleInboundInfo.subEntities.FindAll(p => p.SubEntity == "StyleSuppliers"))
                        {
                            var SupplierCode = supplierCodeCheck.FieldValues.Find(p => p.FieldName == "SupplierCode");
                            if (lstDuplicateSupplierCode.Contains(Convert.ToString(SupplierCode.Value).ToUpper()))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Supplier code should be unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                            else
                            {
                                lstDuplicateSupplierCode.Add(Convert.ToString(SupplierCode.Value).ToUpper());
                            }
                        }


                        List<FieldValue> stylesupplierFieldValues = new List<FieldValue>();
                        FieldValue Code = new FieldValue()
                        {
                            FieldName = "Code",
                            //Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (Convert.ToString(CodeIb.Value))
                            Value = Convert.ToString((supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).Code))
                        };
                        stylesupplierFieldValues.Add(Code);

                        //FieldValueInbound PurchasePriceIb = stylesupp.FieldValues.Find(p => p.FieldName == "PurchasePrice");
                        FieldValueInbound PurchasePriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Purchase Price");
                        if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb.Value)))
                        {
                            FieldValue PurchasePrice = new FieldValue()
                            {
                                FieldName = "PurchasePrice",
                                Value = 0.00
                            };
                            stylesupplierFieldValues.Add(PurchasePrice);
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(PurchasePriceIb.Value), out num);
                            if (!isNum || (Convert.ToDouble(PurchasePriceIb.Value) < 0))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (PurchasePrice should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue PurchasePrice = new FieldValue()
                                {
                                    FieldName = "CostPrice",
                                    Value = Convert.ToDouble(PurchasePriceIb.Value)
                                };
                                stylesupplierFieldValues.Add(PurchasePrice);
                            }
                        }

                        var PurchasePriceCurrencyIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Purchase Price Currency");
                        var varPurchasePriceCurrencyIb = PurchasePriceCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceCurrencyIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(PurchasePriceCurrencyIb.Value)).ID);
                        if (varPurchasePriceCurrencyIb == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(PurchasePriceCurrency Drop Down lookup value is not matching in supplier)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue PurchasePriceCurrency = new FieldValue()
                            {
                                FieldName = "PurchasePriceCurrencyId",
                                Value = varPurchasePriceCurrencyIb
                            };
                            stylesupplierFieldValues.Add(PurchasePriceCurrency);
                        }


                        FieldValueInbound CostPriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Cost Price");
                        if (CostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceIb.Value)))
                        {
                            FieldValue CostPrice = new FieldValue()
                            {
                                FieldName = "CostPrice",
                                Value = 0.00
                            };
                            stylesupplierFieldValues.Add(CostPrice);
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(CostPriceIb.Value), out num);
                            if (!isNum || (Convert.ToDouble(CostPriceIb.Value) < 0))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (CostPrice should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue CostPrice = new FieldValue()
                                {
                                    FieldName = "CostPrice",
                                    Value = Convert.ToDouble(CostPriceIb.Value)
                                };
                                stylesupplierFieldValues.Add(CostPrice);
                            }
                        }

                        var CostPriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Cost Price Currency");
                        var varCostPriceCurrencyId = CostPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(CostPriceCurrencyIdIb.Value)).ID);
                        if (varCostPriceCurrencyId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (CostPriceCurrency Drop Down lookup value is not matching in supplier)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue CostPriceCurrency = new FieldValue()
                            {
                                FieldName = "CostPriceCurrencyId",
                                Value = varCostPriceCurrencyId
                            };
                            stylesupplierFieldValues.Add(CostPriceCurrency);
                        }

                        //var CountryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Country");
                        //var varCountryIdIb = CountryIdIb == null || string.IsNullOrEmpty(Convert.ToString(CountryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CountryIdIb.Value), "Country").ID);
                        //if (varCountryIdIb == -99999999)
                        //{
                        //    logflag = 1;
                        //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Country Drop Down lookup value is not matching in supplier)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //}
                        //else
                        //{
                        //    FieldValue CountryId = new FieldValue()
                        //    {
                        //        FieldName = "CountryId",
                        //        Value = varCountryIdIb
                        //    };
                        //    stylesupplierFieldValues.Add(CountryId);
                        //}

                        var IsMainIb = stylesupp.FieldValues.Find(p => p.FieldName == "IsMain");
                        FieldValue IsMain = new FieldValue()
                        {
                            FieldName = "IsMain",
                            Value = null
                        };
                        stylesupplierFieldValues.Add(IsMain);

                        var NameIb = stylesupp.FieldValues.Find(p => p.FieldName == "Name");
                        FieldValue Name = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = (supplierMapper.GetByCode(Convert.ToString(CodeIb.Value)).Name)
                        };
                        stylesupplierFieldValues.Add(Name);

                        var StyleIdIb = stylesupp.FieldValues.Find(p => p.FieldName == "StyleId");
                        FieldValue StyleId = new FieldValue()
                        {
                            FieldName = "StyleId",
                            Value = requestPayload.StyleId
                        };
                        stylesupplierFieldValues.Add(StyleId);

                        var SupplierIdIb = stylesupp.FieldValues.Find(p => p.FieldName == "Supplier");
                        FieldValue SupplierId = new FieldValue()
                        {
                            FieldName = "SupplierId",
                            Value = varSupplierIdIb
                        };
                        stylesupplierFieldValues.Add(SupplierId);

                        stylesupplier.fieldValues = stylesupplierFieldValues;
                        stylesupplierIb.Add(stylesupplier);
                        ENDForNullCode:;
                    }

                    requestPayload.styleSupplierDto = stylesupplierIb;
                    requestPayload.userId = userId;
                    requestPayload.createId = userId;
                    requestPayload.modifyId = userId;
                    requestPayload.notificationMessageKey = "UPDATED_STYLE_PARTNERS";
                    requestPayload.moduleId = (int)styleId;
                    requestPayload.moduleCode = styleCode;
                    requestPayload.moduleName = styleCode;
                    requestPayload.schema = schema;

                    if (logflag == 1)
                    {
                        return "unsuccess";
                    }
                    else
                    {
                        ExecuteAPI<StylePartnersSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StylePartnersSaveRequestRoot>(
                                APIList.STYLE_SUPPLIER_DATA_SAVE,
                                requestPayload,
                                AppConfigValues.headers
                            );
                        string response = request.GetResponseJson();

                        StylePartnersSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StylePartnersSaveResponseRoot>(response);
                        if (responseJSON.exception != null)
                        {
                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Style imported sucessfully, Error in Supplier section because Supplier API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Error: Style cannot be imported.Error in Supplier section because Supplier API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";

                        }
                        return "success";
                    }
                }
                else
                {
                    return "Blank_or_Empty";
                }
            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";     //1106
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in Style Supplier." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";     //1106
                }
            }
        }
    }
}
