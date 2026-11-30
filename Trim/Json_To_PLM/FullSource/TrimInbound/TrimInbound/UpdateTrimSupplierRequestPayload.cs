using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimSupplier.Save.Request;
using ProductDevelopmentCL.TrimSupplier.Save.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TrimInbound.TrimInboundClasses;
using ViewCL.OData.TrimRespose;
namespace TrimInbound
{
    public class UpdateTrimSupplierRequestPayload
    {
        List<string> lst = new List<string>();
        GenericLookupMapper glMapper = new GenericLookupMapper();
        CurrencyMapper CurrencyMapper = new CurrencyMapper();
        TrimOverViewMapper trimOverViewMapper = new TrimOverViewMapper();
        TrimSupplierMapper TrimSupplier = new TrimSupplierMapper();
        //public string TrimSupplierSave(string filename, string filecontents)
        //{
        //    PartnerMapper supplierMapper = new PartnerMapper();
        //    TempIDGeneration tempIDGeneration = new TempIDGeneration();
        //    string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
        //    int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
        //    string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
        //    string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
        //    string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
        //    string fileName = string.Empty;
        //    string destSuccessfulFile = string.Empty;
        //    string destUnsuccessfulFile = string.Empty;
        //    string fileNameCheck = string.Empty;
        //    string successErrorMsgOverview = "Error: Trim cannot be imported.Error while saving supplier information ";
        //    string successWarningMsgOverview = "Warning: Trim imported.Error while saving supplier information ";
        //    string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
        //    int DeserializeFlag = 1;
        //    string destUnprocessedFolder = string.Empty;
        //    int count = 0;
        //start:;
        //    try
        //    {
        //        TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
        //        DeserializeFlag = 2;

        //        string trimCode = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);
        //        int logflag = 0;
        //        int? trimId = 0;
        //        OTrimDataGetResponseRoot trimResponseData;
        //        #region supplierFieldvaluesCheck

        //        int fieldvalueCountStatus = 0;
        //        foreach (var supliercount in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
        //        {
        //            if (supliercount.FieldValues.Count() > 0)
        //            {
        //                fieldvalueCountStatus = 1;
        //                break;
        //            }
        //            else
        //            {
        //                fieldvalueCountStatus = 0;
        //            }
        //        }

        //        if (fieldvalueCountStatus == 0)
        //        {
        //            return "NoSuppliers";
        //        }

        //        #endregion supplierFieldvaluesCheck

        //        ExecuteODataAPI apiCallerInsert1 = new ExecuteAPICL.ExecuteODataAPI(
        //                       APIList.ODATA_TRIM_GET,
        //                       AppConfigValues.headers,
        //                       "?$filter= code eq '" + trimCode + "'&$expand=TrimSupplier"
        //                   );
        //        trimResponseData = apiCallerInsert1.GetResponse<OTrimDataGetResponseRoot>();

        //        foreach (var deleted in trimResponseData.value)
        //        {
        //            if (deleted.IsDeleted == 0)
        //            {
        //                trimId = deleted.Id;
        //                break;
        //            }
        //        }
        //        var data = trimResponseData.value.Where(x => x.Id == trimId).FirstOrDefault();
        //        var supdata = data.TrimSupplier.Select(x => x.SupplierTrimName).ToList();

        //        if (trimId == 0 || string.IsNullOrEmpty(Convert.ToString(trimId)))
        //        {
        //            logflag = 1;
        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Herirachy not available for (Brand /Division or Trim Category/Category/category Group or Material type))," + "\n" + "due to which supplier not created." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            return "overviewunsuccess";
        //        }
        //        TrimSupplierUpdateRequestRoot requestPayload= new TrimSupplierUpdateRequestRoot();
        //        requestPayload.Key= Convert.ToInt32(trimId);
        //      List< FieldValue >trimfiled  = new List<FieldValue>();
        //        List<SubEntity> trimSupplierOp = new List<SubEntity>();
        //        #region Supplier fieldValues

        //        var Overviewrowvertext = "";
        //        foreach (var trmsup in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
        //        {
        //            List<FieldValue> trmSupplierFieldValues = new List<FieldValue>();
        //            SubEntity SubEntity = new SubEntity();
        //            var stylecolorwaydata = trimOverViewMapper.GetTrimOverviewByCode(trimCode);
        //          Overviewrowvertext=   stylecolorwaydata.column.RowVersionText;
        //            FieldValueInbound CodeIb = trmsup.FieldValues.Find(p => p.FieldName == "SupplierCode");
        //            if (CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
        //            {
        //                goto ENDforNullCode;
        //            }
        //            var stylecolorwaydataq = TrimSupplier.GetTrimSupplierById(Convert.ToInt32(trimId));
        //            int keys = stylecolorwaydata.column.TrimSupplier.Where(a => a.SupplierTrimName == CodeIb.Value.ToString()).Select(d => d.TrimSupplierId).FirstOrDefault();
        //            var varRowVersion = "";
        //            var varrowtext = "";
        //            foreach (var datasup in stylecolorwaydataq)
        //            {
        //                if (datasup.column.SupplierTrimName == CodeIb.Value.ToString())
        //                {
        //                    SubEntity.key = datasup.column.TrimSupplierId;
        //                    varRowVersion = datasup.column.RowVersion;
        //                    varrowtext = datasup.column.RowVersionText;
        //                    FieldValue fvvarRowVersion = new FieldValue()
        //                    {

        //                        FieldName = "RowVersion",
        //                        Value = varRowVersion
        //                    };
        //                    trmSupplierFieldValues.Add(fvvarRowVersion);
        //                    FieldValue fvvarRowVersiontext = new FieldValue()
        //                    {

        //                        FieldName = "RowVersionText",
        //                        Value = varrowtext
        //                    };
        //                    trmSupplierFieldValues.Add(fvvarRowVersiontext);
        //                }
        //            }
        //            var varSupplierIdIb = ((int?)(supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).ID));
        //            {
        //                if (varSupplierIdIb == -99999999)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(Supplier is invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //                    goto ENDforNullCode;
        //                }
        //            }

        //            #region Added new Flied
        //            FieldValueInbound PriceUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "PriceUOM");
        //            var varPriceUOMIb = PriceUOMIb == null || string.IsNullOrEmpty(Convert.ToString(PriceUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PriceUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
        //            if (varPriceUOMIb == null) { }
        //            else if (varPriceUOMIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (PriceUOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvPriceUOMIb = new FieldValue()
        //                {
        //                    FieldName = "PriceUOMId",
        //                    Value = varPriceUOMIb
        //                };
        //                trmSupplierFieldValues.Add(fvPriceUOMIb);

        //            }
        //            FieldValueInbound LeadTimeUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "LeadTimeUOM");
        //            var varLeadTimeUOMIb = LeadTimeUOMIb == null || string.IsNullOrEmpty(Convert.ToString(LeadTimeUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(LeadTimeUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
        //            if (varLeadTimeUOMIb == null) { }
        //            else if (varLeadTimeUOMIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (LeadTime UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }

        //            else
        //            {
        //                FieldValue fvLeadTimeUOMIb = new FieldValue()
        //                {
        //                    FieldName = "LeadTimeUOMId",
        //                    Value = varLeadTimeUOMIb
        //                };
        //                trmSupplierFieldValues.Add(fvLeadTimeUOMIb);

        //            }
        //            FieldValueInbound UOMIb = trmsup.FieldValues.Find(p => p.FieldName == "UOMId");
        //            var varUOMIb = UOMIb == null || string.IsNullOrEmpty(Convert.ToString(UOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(UOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
        //            if (varUOMIb == null) { }
        //            else if (varUOMIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvPvarUOMIb = new FieldValue()
        //                {
        //                    FieldName = "UOMId",
        //                    Value = varUOMIb
        //                };
        //                trmSupplierFieldValues.Add(fvPvarUOMIb);
        //            }
        //            FieldValueInbound PurchasePriceCurrencyIb = trmsup.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
        //            var varPurchasePriceCurrencyIb = PurchasePriceCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceCurrencyIb.Value)) ? null : (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(PurchasePriceCurrencyIb.Value)).ID);
        //            if (varPurchasePriceCurrencyIb == null) { }
        //            else if (varPurchasePriceCurrencyIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvPurchasePriceCurrencyIb = new FieldValue()
        //                {
        //                    FieldName = "PurchasePriceCurrencyId",
        //                    Value = varPurchasePriceCurrencyIb
        //                };
        //                trmSupplierFieldValues.Add(fvPurchasePriceCurrencyIb);
        //            }
        //            FieldValueInbound SamplePriceCurrencyIb = trmsup.FieldValues.Find(p => p.FieldName == "SampPriceCurrencyId");
        //            var varSamplePriceCurrencyIb = SamplePriceCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(SamplePriceCurrencyIb.Value)) ? null : (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(SamplePriceCurrencyIb.Value)).ID);
        //            if (varSamplePriceCurrencyIb == null) { }
        //            else if (varSamplePriceCurrencyIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvSamplePriceCurrencyIb = new FieldValue()
        //                {
        //                    FieldName = "SamplePriceCurrency",
        //                    Value = varSamplePriceCurrencyIb
        //                };
        //                trmSupplierFieldValues.Add(fvSamplePriceCurrencyIb);
        //            }
        //            //Sample Minimum Qty UOM"
        //            FieldValueInbound SampleMinimumQtyUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "SampMinQtyUOMId");
        //            var varSampleMinimumQtyUOMIb = SampleMinimumQtyUOMIb == null || string.IsNullOrEmpty(Convert.ToString(SampleMinimumQtyUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(SampleMinimumQtyUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
        //            if (varSampleMinimumQtyUOMIb == null) { }
        //            else if (varSampleMinimumQtyUOMIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvSampleMinimumQtyUOMIb = new FieldValue()
        //                {
        //                    FieldName = "MinOrderQtyUOMId",
        //                    Value = varSampleMinimumQtyUOMIb
        //                };
        //                trmSupplierFieldValues.Add(fvSampleMinimumQtyUOMIb);
        //            }
        //            // Country
        //            FieldValueInbound CountryIb = trmsup.FieldValues.Find(p => p.FieldName == "Country");
        //            var varCountryIb = CountryIb == null || string.IsNullOrEmpty(Convert.ToString(CountryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CountryIb.Value), 3).ID);//Country Ref Id=3
        //            if (varCountryIb == null) { }
        //            else if (varCountryIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                varCountryIb = (supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).CountryID);
        //                FieldValue fvvarCountryIb = new FieldValue()
        //                {
        //                    FieldName = "CountryId",
        //                    Value = varCountryIb
        //                };
        //                trmSupplierFieldValues.Add(fvvarCountryIb);
        //            }
        //            FieldValueInbound MinOrderQtyUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "Min.OrderQtyUOM");
        //            var varMinOrderQtyUOMIb = MinOrderQtyUOMIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
        //            if (varMinOrderQtyUOMIb == null) { }
        //            else if (varMinOrderQtyUOMIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvMinOrderQtyUOMId = new FieldValue()
        //                {
        //                    FieldName = "Min.OrderQtyUOM",
        //                    Value = varMinOrderQtyUOMIb
        //                };
        //                trmSupplierFieldValues.Add(fvMinOrderQtyUOMId);
        //            }
        //            FieldValueInbound MinOrdercolorQtyUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "Min. Order Qty/Color UOM");
        //            var varMinOrdercolorQtyUOMIb = MinOrdercolorQtyUOMIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrdercolorQtyUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MinOrdercolorQtyUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
        //            if (varMinOrdercolorQtyUOMIb == null) { }
        //            else if (varMinOrdercolorQtyUOMIb == -99999999)
        //            {
        //                logflag = 1;
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty/Color UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //            }
        //            else
        //            {
        //                FieldValue fvMinOrdercolorQtyUOMIb = new FieldValue()
        //                {
        //                    FieldName = "Min. Order Qty/Color UOM",
        //                    Value = varMinOrdercolorQtyUOMIb
        //                };
        //                trmSupplierFieldValues.Add(fvMinOrdercolorQtyUOMIb);
        //            }
        //            bool isNum;
        //            double num;


        //            var PurchasePriceIb = trmsup.FieldValues.Find(p => p.FieldName == "PurchasePrice").Value;
        //            if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb)))
        //            {
        //            }
        //            else
        //            {
        //                isNum = Double.TryParse(Convert.ToString(PurchasePriceIb), out num);
        //                if (!isNum)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

        //                }
        //                else
        //                {
        //                    FieldValue fvPurchasePrice = new FieldValue()
        //                    {
        //                        FieldName = "PurchasePrice",
        //                        Value = Convert.ToDouble(PurchasePriceIb)
        //                    };
        //                    trmSupplierFieldValues.Add(fvPurchasePrice);
        //                }
        //            }

        //            var SampleMinimumQtyIb = trmsup.FieldValues.Find(p => p.FieldName == "SampMinQty").Value;
        //            if (SampleMinimumQtyIb == null || string.IsNullOrEmpty(Convert.ToString(SampleMinimumQtyIb)))
        //            {
        //            }
        //            else
        //            {
        //                isNum = Double.TryParse(Convert.ToString(SampleMinimumQtyIb), out num);
        //                if (!isNum)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample MIninum Qty Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

        //                }
        //                else
        //                {
        //                    FieldValue fvSampMinQty = new FieldValue()
        //                    {
        //                        FieldName = "SampMinQty",
        //                        Value = Convert.ToDouble(SampleMinimumQtyIb)
        //                    };
        //                    trmSupplierFieldValues.Add(fvSampMinQty);
        //                }
        //            }

        //            var MinOrderQtyIb = trmsup.FieldValues.Find(p => p.FieldName == "MinOrderQty").Value;
        //            if (MinOrderQtyIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyIb)))
        //            {
        //            }
        //            else
        //            {
        //                isNum = Double.TryParse(Convert.ToString(MinOrderQtyIb), out num);
        //                if (!isNum)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (MIninum Order Qty Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

        //                }
        //                else
        //                {
        //                    FieldValue fvMinOrderQtyIb = new FieldValue()
        //                    {
        //                        FieldName = "MinOrderQty",
        //                        Value = Convert.ToDouble(MinOrderQtyIb)
        //                    };
        //                    trmSupplierFieldValues.Add(fvMinOrderQtyIb);
        //                }
        //            }

        //            var MinimumOrderQuantityPerColorIb = trmsup.FieldValues.Find(p => p.FieldName == "MinimumOrderQuantityPerColor").Value;
        //            if (MinimumOrderQuantityPerColorIb == null || string.IsNullOrEmpty(Convert.ToString(MinimumOrderQuantityPerColorIb)))
        //            {
        //            }
        //            else
        //            {
        //                isNum = Double.TryParse(Convert.ToString(MinimumOrderQuantityPerColorIb), out num);
        //                if (!isNum)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Quantity Per Color Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

        //                }
        //                else
        //                {
        //                    FieldValue fvMinimumOrderQuantityPerColorIb = new FieldValue()
        //                    {
        //                        FieldName = "Min. Order Qty/Color UOM",
        //                        Value = Convert.ToDouble(MinimumOrderQuantityPerColorIb)
        //                    };
        //                    trmSupplierFieldValues.Add(fvMinimumOrderQuantityPerColorIb);
        //                }
        //            }

        //            var SamplePriceIb = trmsup.FieldValues.Find(p => p.FieldName == "SampPrice").Value;
        //            if (SamplePriceIb == null || string.IsNullOrEmpty(Convert.ToString(SamplePriceIb)))
        //            {
        //            }
        //            else
        //            {
        //                isNum = Double.TryParse(Convert.ToString(SamplePriceIb), out num);
        //                if (!isNum)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

        //                }
        //                else
        //                {
        //                    FieldValue fvSampPrice = new FieldValue()
        //                    {
        //                        FieldName = "SampPrice",
        //                        Value = Convert.ToDouble(SamplePriceIb)
        //                    };
        //                    trmSupplierFieldValues.Add(fvSampPrice);
        //                }
        //            }

        //            var LeadTimeIb = trmsup.FieldValues.Find(p => p.FieldName == "LeadTime").Value;
        //            if (LeadTimeIb == null || string.IsNullOrEmpty(Convert.ToString(LeadTimeIb)))
        //            {
        //            }
        //            else
        //            {
        //                isNum = Double.TryParse(Convert.ToString(LeadTimeIb), out num);
        //                if (!isNum)
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Lead Time Price value should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

        //                }
        //                else
        //                {
        //                    FieldValue fvLeadTimeIb = new FieldValue()
        //                    {
        //                        FieldName = "SampPrice",
        //                        Value = Convert.ToDouble(LeadTimeIb)
        //                    };
        //                    trmSupplierFieldValues.Add(fvLeadTimeIb);
        //                }
        //            }


        //            #endregion
        //            List<object> lstDuplicateSupplierCode = new List<object>();
        //            foreach (var supplierCodeCheck in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
        //            {
        //                var SupplierCode = supplierCodeCheck.FieldValues.Find(p => p.FieldName == "Supplier" || p.FieldName == "SupplierCode");
        //                if (lstDuplicateSupplierCode.Contains(Convert.ToString(SupplierCode.Value).ToUpper()))
        //                {
        //                    logflag = 1;
        //                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(Supplier code should be unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //                    return "unsuccess";
        //                }
        //                else
        //                {
        //                    lstDuplicateSupplierCode.Add(Convert.ToString(SupplierCode.Value).ToUpper());
        //                }
        //            }
        //            #endregion FieldValues

        //            SubEntity.fieldValues = trmSupplierFieldValues;
        //            SubEntity.subEntity= "TrimSupplier";
        //            trimSupplierOp.Add(SubEntity);
        //        ENDforNullCode:;
        //        }
        //        requestPayload.SubEntities = trimSupplierOp;
        //          requestPayload.userId = userId;
        //        requestPayload.FieldValues = trimfiled;
        //        requestPayload.RowVersionText = Overviewrowvertext;
        //        requestPayload.notificationMessageKey = "UPDATED_TRIM_PARTNER";
        //        requestPayload.moduleId = Convert.ToInt32(trimId);
        //        requestPayload.schema = schema;

        //    END:;
        //        if (logflag == 1)
        //        {
        //            return "Processing";
        //        }
        //        else
        //        {
        //            ExecuteAPI<TrimSupplierUpdateRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimSupplierUpdateRequestRoot>(
        //                APIList.TRIM_DATA_SAVE,
        //                requestPayload,
        //                AppConfigValues.headers
        //            );
        //            string response;
        //            response = request.GetResponseJson();
        //            TrimSupplierSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimSupplierSaveResponseRoot>(response);
        //            if (responseJSON.exception != null)
        //            {
        //                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Error: Trim cannot be imported.Error in Supplier section because Supplier API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
        //                return "Processing";
        //            }
        //            lst.Add(response);
        //            return "success";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.Message.Contains("Unexpected character encountered while parsing value"))
        //        {
        //            if (count < 3)
        //            {
        //                count++;
        //                Thread.Sleep(2000);
        //                goto start;
        //            }
        //            else
        //            {
        //                System.IO.File.AppendAllText(LogFile, "\n" + " Error :" + ex.Message + "Time:-" + System.DateTime.Now + System.Environment.NewLine);
        //            }
        //        }
        //       // Console.WriteLine("Trim Supplier failed.");
        //        if (DeserializeFlag == 1)
        //        {
        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + "Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
        //            return "Processing";
        //        }
        //        else
        //        {
        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Supplier." + " Time:-" + System.DateTime.Now + Environment.NewLine);
        //            return "Processing";
        //        }
        //    }
        //}
        public string TrimSupplierSave(string filename, string filecontents)

        {
            PartnerMapper supplierMapper = new PartnerMapper();
            TempIDGeneration tempIDGeneration = new TempIDGeneration();

            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            string successErrorMsgOverview = "Error: Trim cannot be imported.Error while saving supplier information ";
            string successWarningMsgOverview = "Warning: Trim imported.Error while saving supplier information ";
            string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
            int DeserializeFlag = 1;
            string destUnprocessedFolder = string.Empty;
            int count = 0;
        start:;
            try
            {
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                DeserializeFlag = 2;

                string trimCode = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);

                int logflag = 0;
                int? trimId = 0;
                OTrimDataGetResponseRoot trimResponseData;

                #region supplierFieldvaluesCheck

                int fieldvalueCountStatus = 0;
                foreach (var supliercount in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
                {
                    if (supliercount.FieldValues.Count() > 0)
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
                    return "NoSuppliers";
                }

                #endregion supplierFieldvaluesCheck

                ExecuteODataAPI apiCallerInsert1 = new ExecuteAPICL.ExecuteODataAPI(
                               APIList.ODATA2_TRIM_GET,
                               AppConfigValues.headers,
                              "?$filter=IsDeleted eq 0 and code eq '" + trimCode + "'&$expand=TrimSupplier"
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

                var trimsup = trimResponseData.value.Where(a => a.Id == trimId).FirstOrDefault();
                var data = trimsup.TrimSupplier.Select(a => a.SupplierTrimName);
                //trimId = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)) == null ? null : (int?)trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.Id;

                if (trimId == 0 || string.IsNullOrEmpty(Convert.ToString(trimId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Herirachy not available for (Brand /Division or Trim Category/Category/category Group or Material type))," + "\n" + "due to which supplier not created." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "overviewunsuccess";
                }
                TrimSupplierSaveRequestRoot requestPayload = new TrimSupplierSaveRequestRoot();
                requestPayload.TrimId = Convert.ToInt32(trimId);
                requestPayload.action = "New";
                List<TrimSupplier> trimSupplierOp = new List<TrimSupplier>();
                int key = 0;

                #region Supplier fieldValues

                foreach (var trmsup in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
                {
                    TrimSupplier trimSupplier = new TrimSupplier();
                    trimSupplier.Key = key;
                    //FieldValueInbound CodeIb = trmsup.FieldValues.Find(p => p.FieldName == "Supplier" || p.FieldName == "Supplier Code");

                    FieldValueInbound CodeIb = trmsup.FieldValues.Find(p => p.FieldName == "SupplierCode");
                    if (CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)))
                    {
                        goto ENDforNullCode;
                    }

                    if (data.Contains(CodeIb.Value))
                    {
                        goto ENDforNullCode;
                    }

                    // var varSupplierIdIb = ((int?)(supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).ID));
                    var varSupplierIdIb = ((int?)(supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).ID));
                    {
                        if (varSupplierIdIb == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(Supplier is invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            goto ENDforNullCode;
                        }
                    }

                    FieldValueInbound PriceUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "PriceUOM");
                    var varPriceUOMIb = PriceUOMIb == null || string.IsNullOrEmpty(Convert.ToString(PriceUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(PriceUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varPriceUOMIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (PriceUOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvPriceUOMIb = new FieldValue()
                        {
                            FieldName = "PriceUOMId",
                            Value = varPriceUOMIb
                        };
                    }
                    FieldValueInbound LeadTimeUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "LeadTimeUOM");
                    var varLeadTimeUOMIb = LeadTimeUOMIb == null || string.IsNullOrEmpty(Convert.ToString(LeadTimeUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(LeadTimeUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varLeadTimeUOMIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (LeadTime UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvLeadTimeUOMIb = new FieldValue()
                        {
                            FieldName = "LeadTimeUOMId",
                            Value = varLeadTimeUOMIb
                        };
                    }


                    FieldValueInbound UOMIb = trmsup.FieldValues.Find(p => p.FieldName == "UOM");
                    var varUOMIb = UOMIb == null || string.IsNullOrEmpty(Convert.ToString(UOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(UOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varUOMIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvPurchasePriceCurrencyIb = new FieldValue()
                        {
                            FieldName = "UOMId",
                            Value = varUOMIb
                        };
                    }

                    /*Trim Agent */
                    FieldValueInbound AgentIb = trmsup.FieldValues.Find(p => p.FieldName == "Agent");
                    var VarAgent = AgentIb == null || string.IsNullOrEmpty(Convert.ToString(AgentIb.Value)) ? null : (int?)(supplierMapper.GetSupplierAgentIdbyName(Convert.ToString(AgentIb.Value)).ID);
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

                    }
                    var purchaseprice = "0";
                    var PurchasePriceIb = trmsup.FieldValues.Find(p => p.FieldName == "PurchasePrice").Value;
                    if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb)))
                    {
                        FieldValue PurchasePrice = new FieldValue()
                        {
                            FieldName = "PurcPrice",
                            Value = 0.00
                        };
                        purchaseprice = "0";
                    }
                    else
                    {
                        purchaseprice = PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb)) ? "0" : PurchasePriceIb.ToString();

                    }



                    FieldValueInbound PurchasePriceCurrencyIb = trmsup.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                    var varPurchasePriceCurrencyIb = PurchasePriceCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceCurrencyIb.Value)) ? null : (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(PurchasePriceCurrencyIb.Value)).ID);
                    if (varPurchasePriceCurrencyIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Purchase Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        if (varPurchasePriceCurrencyIb == null)
                        {
                            var supcurrencyid = (supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).PurcCurrId);
                            if (supcurrencyid == null)
                            {
                                if (purchaseprice == "0")
                                {
                                    FieldValue fvPurchasePriceCurrencyIb = new FieldValue()
                                    {
                                        FieldName = "PurchasePriceCurrency",
                                        Value = null
                                    };
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(PurchasePriceCurrency Drop Down lookup value should not be blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            else
                            {
                                FieldValue PurchasePriceCurrency = new FieldValue()
                                {
                                    FieldName = "PurcCurrId",
                                    Value = supcurrencyid
                                };
                            }
                        }
                        else if(purchaseprice != "0")
                        {
                            FieldValue fvPurchasePriceCurrencyIb = new FieldValue()
                            {
                                FieldName = "PurchasePriceCurrency",
                                Value = varPurchasePriceCurrencyIb
                            };
                        }
                    }
                    FieldValueInbound SamplePriceCurrencyIb = trmsup.FieldValues.Find(p => p.FieldName == "SampPriceCurrencyId");
                    var varSamplePriceCurrencyIb = SamplePriceCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(SamplePriceCurrencyIb.Value)) ? null : (int?)(CurrencyMapper.GetCurrencyIdbyName(Convert.ToString(SamplePriceCurrencyIb.Value)).ID);
                    if (varSamplePriceCurrencyIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Price Currency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvSamplePriceCurrencyIb = new FieldValue()
                        {
                            FieldName = "SamplePriceCurrency",
                            Value = varSamplePriceCurrencyIb
                        };
                    }
                    //var PurchasePriceIb = trmsup.FieldValues.Find(p => p.FieldName == "PurchasePrice").Value;
                    //if (PurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceIb)))
                    //{
                    //  //  goto ENDforNullCode;
                    //}
                    //Sample Minimum Qty UOM"
                    FieldValueInbound SampleMinimumQtyUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "SampMinQtyUOMId");
                    var varSampleMinimumQtyUOMIb = SampleMinimumQtyUOMIb == null || string.IsNullOrEmpty(Convert.ToString(SampleMinimumQtyUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(SampleMinimumQtyUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varSampleMinimumQtyUOMIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Sample Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvSampleMinimumQtyUOMIb = new FieldValue()
                        {
                            FieldName = "MinOrderQtyUOMId",
                            Value = varSampleMinimumQtyUOMIb
                        };
                    }
                    FieldValueInbound CountryIb = trmsup.FieldValues.Find(p => p.FieldName == "Country");
                    var varCountryIb = CountryIb == null || string.IsNullOrEmpty(Convert.ToString(CountryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(CountryIb.Value), 3).ID);//Country Ref Id=3
                    if (varCountryIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else if (varCountryIb == null)
                    {
                        varCountryIb = (supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).CountryID);
                        FieldValue fvMinOrderQtyUOMId = new FieldValue()
                        {
                            FieldName = "CountryId",
                            Value = varCountryIb
                        };
                    }
                    else
                    {
                        FieldValue fvMinOrderQtyUOMId = new FieldValue()
                        {
                            FieldName = "CountryId",
                            Value = varCountryIb
                        };
                    }
                    FieldValueInbound MinOrderQtyUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "Min.OrderQtyUOM");
                    var varMinOrderQtyUOMIb = MinOrderQtyUOMIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MinOrderQtyUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varMinOrderQtyUOMIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvMinOrderQtyUOMId = new FieldValue()
                        {
                            FieldName = "MinOrderQtyUOMId",
                            Value = varMinOrderQtyUOMIb
                        };
                    }

                    FieldValueInbound MinOrdercolorQtyUOMIb = trmsup.FieldValues.Find(p => p.FieldName == "Min. Order Qty/Color UOM");
                    var varMinOrdercolorQtyUOMIb = MinOrdercolorQtyUOMIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrdercolorQtyUOMIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(MinOrdercolorQtyUOMIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                    if (varMinOrdercolorQtyUOMIb == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + " (Minimum Order Qty/Color UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvMinOrdercolorQtyUOMIb = new FieldValue()
                        {
                            FieldName = "MinOrderQtyTypePerColorUOMId",
                            Value = varMinOrdercolorQtyUOMIb
                        };
                    }

                    var SampleMinimumQtyIb = trmsup.FieldValues.Find(p => p.FieldName == "SampMinQty").Value;
                    if (SampleMinimumQtyIb == null || string.IsNullOrEmpty(Convert.ToString(SampleMinimumQtyIb)))
                    {
                        //   goto ENDforNullCode;
                    }

                    var MinOrderQtyIb = trmsup.FieldValues.Find(p => p.FieldName == "MinOrderQty").Value;
                    if (MinOrderQtyIb == null || string.IsNullOrEmpty(Convert.ToString(MinOrderQtyIb)))
                    {
                        //  goto ENDforNullCode;
                    }

                    var MinimumOrderQuantityPerColorIb = trmsup.FieldValues.Find(p => p.FieldName == "MinimumOrderQuantityPerColor").Value;
                    if (MinimumOrderQuantityPerColorIb == null || string.IsNullOrEmpty(Convert.ToString(MinimumOrderQuantityPerColorIb)))
                    {
                        //   goto ENDforNullCode;
                    }

                    var SamplePriceIb = trmsup.FieldValues.Find(p => p.FieldName == "SampPrice").Value;
                    if (SamplePriceIb == null || string.IsNullOrEmpty(Convert.ToString(SamplePriceIb)))
                    {
                        // goto ENDforNullCode;
                    }

                    var LeadTimeIb = trmsup.FieldValues.Find(p => p.FieldName == "LeadTime").Value;
                    if (LeadTimeIb == null || string.IsNullOrEmpty(Convert.ToString(LeadTimeIb)))
                    {
                        // goto ENDforNullCode;
                    }

                    List<object> lstDuplicateSupplierCode = new List<object>();
                    foreach (var supplierCodeCheck in inbound.TrimOverview.SubEntities.Where(p => p.subEntity == "TrimSupplier"))
                    {
                        var SupplierCode = supplierCodeCheck.FieldValues.Find(p => p.FieldName == "Supplier" || p.FieldName == "SupplierCode");
                        if (lstDuplicateSupplierCode.Contains(Convert.ToString(SupplierCode.Value).ToUpper()))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successWarningMsgOverview + "(Supplier code should be unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "Processing";
                        }
                        else
                        {
                            lstDuplicateSupplierCode.Add(Convert.ToString(SupplierCode.Value).ToUpper());
                        }
                    }

                    List<FieldValue> trmSupplierFieldValues = new List<FieldValue>()
                    {
                        new FieldValue()
                        {
                            FieldName = "SupplierTrimCode",
                            Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (Convert.ToString(CodeIb.Value))
                        },

                        new FieldValue()
                        {
                            FieldName = "SupplierId",
                            Value = varSupplierIdIb
                        },

                            new FieldValue()
                            {
                                FieldName = "TempId",
                                Value = (tempIDGeneration.GetTempID())
                            },

                               new FieldValue()
                               {
                                   FieldName = "TrimId",
                                   Value = requestPayload.TrimId
                               },
                          new FieldValue()
                          {
                              FieldName = "SupplierTrimName",
                              Value = (supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).Name)
                          },

                            new FieldValue()
                            {
                                FieldName = "CountryId",
                               // Value = (supplierMapper.GetSupplierIdbyName(Convert.ToString(CodeIb.Value)).CountryID)
                          Value = varCountryIb
                            },

                              new FieldValue()
                              {
                                  FieldName = "PriceUOMId",
                                  Value = varPriceUOMIb
                              },
                                new FieldValue()
                              {
                                  FieldName = "PurchasePrice",
                                  Value =PurchasePriceIb
                              },
                              new FieldValue()
                              {
                                  FieldName = "PurchasePriceCurrencyId",
                                  Value = varPurchasePriceCurrencyIb
                              },
                               new FieldValue()
                              {
                                  FieldName = "SampMinQty",
                                  Value =  SampleMinimumQtyIb
                              },

                                 new FieldValue()
                              {
                                  FieldName = "SampMinQtyUOMId",
                                  Value =  varSampleMinimumQtyUOMIb
                              },
                                    new FieldValue()
                              {
                                  FieldName = "LeadTimeUOMId",
                                  Value =  varLeadTimeUOMIb
                              },
                                      new FieldValue()
                              {
                                //  FieldName = "Min.OrderQtyUOM",
                                   FieldName = "MinOrderQtyUOMId",
                                  Value =  varMinOrderQtyUOMIb
                              },

                                  new FieldValue()
                              {
                                  FieldName = "MinOrderQtyTypePerColorUOMId",
                                  Value =  varMinOrdercolorQtyUOMIb
                              },
                                    new FieldValue()
                              {
                                  FieldName = "SampPriceCurrencyId",
                                  Value = varSamplePriceCurrencyIb
                              },
                                     new FieldValue()
                              {
                                  FieldName = "UOMId",
                                  Value = varUOMIb
                              },
                                      new FieldValue()
                              {
                                  FieldName = "SampPrice",
                                  Value = SamplePriceIb
                              },
                                       new FieldValue()
                              {
                                  FieldName = "LeadTime",
                                  Value = LeadTimeIb
                              },
                                        new FieldValue()
                              {
                                  FieldName = "MinOrderQty",
                                  Value = MinOrderQtyIb
                              },
                                new FieldValue()
                              {
                                  FieldName = "MinOrderQtyPerColor",
                                  Value = MinimumOrderQuantityPerColorIb
                              },
                               new FieldValue()
                              {
                                  FieldName = "Agent",
                                  Value = VarAgent
                              },
                    };
                    #endregion FieldValues

                    trimSupplier.FieldValues = trmSupplierFieldValues;
                    trimSupplierOp.Add(trimSupplier);
                ENDforNullCode:;
                }
                requestPayload.TrimSuppliers = trimSupplierOp;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "CREATED_TRIM_PARTNER";
                requestPayload.moduleId = Convert.ToInt32(trimId);
                requestPayload.schema = schema;

            END:;
                if (logflag == 1)
                {
                    return "Processing";
                }
                else
                {
                    ExecuteAPI<TrimSupplierSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimSupplierSaveRequestRoot>(
                         APIList.TRIM_SUPPLIER_DATA_SAVE,
                         requestPayload,
                         AppConfigValues.headers
                     );
                    string response;
                    if (requestPayload.TrimSuppliers.Count > 0)
                    {
                        response = request.GetResponseJson();
                    }
                    else
                    {
                        return "success";//"NoSuppliers";
                    }
                    TrimSupplierSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimSupplierSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Error: Trim cannot be imported.Error in Supplier section because Supplier API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + "Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Supplier." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "Processing";
                }
            }
        }
    }
}
