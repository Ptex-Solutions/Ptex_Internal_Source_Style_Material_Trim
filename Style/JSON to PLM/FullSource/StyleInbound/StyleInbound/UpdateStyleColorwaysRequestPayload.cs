using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.styleColorways.Save.Request;
using ProductDevelopmentCL.styleColorways.Save.Response;
using ViewCL.OData.FetchReportData.StyleData;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class UpdateStyleColorwaysRequestPayload
    {
        List<string> lst = new List<string>();
        private int logflag = 0;


        string successErrorMsgOverview = "Error: Style cannot be imported.Error while saving color information";
        string warningErrorMsgOverview = "Warning:Error in color information";
        List<string> lstColorInfoerror = new List<string>();
        List<string> lstSuppliererror = new List<string>();
        string lastColorCode = "";
        private object styleTypeIb;

        public string StyleColorways(string filename, string filecontents, int msgcheck, int style_id)
        {

            StyleInfo styleOverviewInfo = new StyleInfo();
            ColorInfo colorInfo = new ColorInfo();
            PartnerMapper supMapper = new PartnerMapper();
            ColorMapper colorMapperobj = new ColorMapper();
            GenericLookupMapper glMapper = new GenericLookupMapper();
            CurrencyMapper CurrencyMapper = new CurrencyMapper();
            StyleSupplierDetailListMapper suppliername = new StyleSupplierDetailListMapper();
            //DataDictionaryClass datadic = new DataDictionaryClass();
            //StyleInfoRequestPayload Overview = new StyleInfoRequestPayload();
            StyleColorwayMapper stylecolormapper = new StyleColorwayMapper();
            stylecolormapper.StyleColorwayMappers();
            Helper helper = new Helper();


            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleUpdateLog_" + LMonth, ".txt");
            string StyleColorwaystatus = System.Configuration.ConfigurationManager.AppSettings["StyleColorwaystatus"];
            int DeserializeFlag = 1;
            double num;
            bool isNum;

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                DeserializeFlag = 2;

                if (msgcheck == 1)
                {
                    return "unsuccess";
                }

                if (Inbound.StyleColorway == null || Inbound.StyleColorway.Count == 0)
                {
                    //return "success";
                    return "Blank_or_Empty";
                }
                int StyleColorwayDtoid = 0;
                //Update query

                //
                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);
                //int StyleId = (int)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                int StyleId = style_id;
                List<String> StcolcodeList = new List<string>();
                ODataStyleGetResponseRoot ODataStyleGetResponseRoot;
                ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                           APIList.ODATA2_STYLE_GET,
                           AppConfigValues.headers,
                           "?$filter= StyleId eq " + StyleId + "&$expand=StyleColorways"
                       );
                ODataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();
                if (ODataStyleGetResponseRoot != null && ODataStyleGetResponseRoot.value.Count > 0)
                {
                    var StyleColor = ODataStyleGetResponseRoot.value.Select(x => x.StyleColorways).FirstOrDefault().ToList();
                    if (StyleColor != null)
                    {
                        foreach (var stcolor in StyleColor)
                        {
                            StcolcodeList.Add(stcolor.Code);
                        }
                    }

                }
                StyleColorwaysSaveRequestRoot requestPayload = new StyleColorwaysSaveRequestRoot();
                requestPayload.styleID = StyleId;
                requestPayload.moduleCode = styleCode;
                requestPayload.moduleName = styleName;

                List<StyleInboundClasses.StyleColorway> styleColorIb = Inbound.StyleColorway;
                List<StyleColorwayDto> lstStyleColorwayDto = new List<StyleColorwayDto>();
                //List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent> lstColorContent = new List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent>();
                ProductDevelopmentCL.styleColorways.Save.Request.ColorContent colorContentobject = new ProductDevelopmentCL.styleColorways.Save.Request.ColorContent();
                suppliername.GetSupplierDetailListUpdateforSuppCode(Convert.ToString(StyleId));
                bool returnValue = false;

                List<string> existCode = new List<string>();
                foreach (var check in styleColorIb)
                {
                    var v = check.Code;
                    existCode.Add(v);
                }

                if (existCode.Distinct().Count() != existCode.Count())
                {
                    var duplicateKeys = existCode.GroupBy(x => x)
                        .Where(group => group.Count() > 1)
                        .Select(group => group.Key).ToList();
                    foreach (string code in duplicateKeys)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + " " + filename + " " + successErrorMsgOverview + "(Color Code should be Unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    return "unsuccess";
                }

                foreach (var color in styleColorIb)
                {
                    if (StcolcodeList.Contains(color.Code))
                    {
                        var StyleColor = ODataStyleGetResponseRoot.value.Select(x => x.StyleColorways).FirstOrDefault().ToList();
                        var colid = StyleColor.Where(x => x.Code == color.Code).Select(x => x.StyleColorwayId).FirstOrDefault();
                        List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent> lstColorContent = new List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent>();
                        StyleColorwayDto styleColorwayDto = new StyleColorwayDto();
                        if (color.Code == string.Empty || String.IsNullOrEmpty(Convert.ToString(color.Code)))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + " " + filename + " " + successErrorMsgOverview + "(Color Code is missing)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            // if (colorInfo.GetAllColorInformation().Contains(color.Code))/* 1. Check color exist in PLM or not. If exist then insert value from PLM else*/
                            var colorID = colorMapperobj.GetColorIDByCode(Convert.ToString(color.Code)).ID;
                            if (colorID != -99999999)
                            #region colorlibrary
                            {
                                var styleColorwayValueObject = colorInfo.GetColorInfoByCode(color.Code);
                                styleColorwayDto.Id = colid;
                                FieldValueInbound styleDefaultAttachmentIb = color.FieldValues.Find(p => p.FieldName == "DefaultAttachment");

                                FieldValueInbound styleValueChangedIb = color.FieldValues.Find(p => p.FieldName == "ValueChanged");
                                var styleNameIb = styleColorwayValueObject.column.Name;
                                FieldValueInbound styleColorNumberIb = color.FieldValues.Find(p => p.FieldName == "StyleColorNumber");
                                object styleCodeIb = styleColorwayValueObject.column.Code;
                                FieldValueInbound styleStyleColorwayIdIb = color.FieldValues.Find(p => p.FieldName == "StyleColorwayId");
                                FieldValueInbound styleIsMainSupplierIb = color.FieldValues.Find(p => p.FieldName == "IsMainSupplier");
                                FieldValueInbound styleIsDeletedIb = color.FieldValues.Find(p => p.FieldName == "IsDeleted");
                                FieldValueInbound styleColorsIb = color.FieldValues.Find(p => p.FieldName == "Colors");
                                FieldValueInbound styleDeliveriesIb = color.FieldValues.Find(p => p.FieldName == "Deliveries");
                                FieldValueInbound stylePurchasePriceCurrencyIdIb = color.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                                FieldValueInbound styleCostPriceCurrencyIdIb = color.FieldValues.Find(p => p.FieldName == "CostPriceCurrency");
                                FieldValueInbound styleMinimumQuantityUOMIdIb = color.FieldValues.Find(p => p.FieldName == "MinimumQuantityUOM");
                                FieldValueInbound styleColorContentIb = color.FieldValues.Find(p => p.FieldName == "ColorContent");
                                FieldValueInbound styleColorPaletteIdIb = color.FieldValues.Find(p => p.FieldName == "ColorPalette");
                                FieldValueInbound styleSupplierCodeIb = color.FieldValues.Find(p => p.FieldName == "SupplierCode");
                                FieldValueInbound styleMinimumQuantityIb = color.FieldValues.Find(p => p.FieldName == "MinimumQuantity");

                                FieldValueInbound styleImageIb = color.FieldValues.Find(p => p.FieldName == "Image");
                                FieldValueInbound styleImageThumbIb = color.FieldValues.Find(p => p.FieldName == "ImageThumb");
                                FieldValueInbound styleImageCustomIb = color.FieldValues.Find(p => p.FieldName == "ImageCustom");
                                FieldValueInbound styleQuantityIb = color.FieldValues.Find(p => p.FieldName == "Quantity");

                                List<FieldValue> styleColorwayDtoFieldValues = new List<FieldValue>();
                                
                                var stylecolorwaydata = stylecolormapper.GetStyleColordatabyID(colid);
                                var rowversiontext = stylecolorwaydata.RowversionText;
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleId", Value = requestPayload.styleID });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "RowVersionText", Value = rowversiontext});
                                if (styleDefaultAttachmentIb == null || string.IsNullOrEmpty(Convert.ToString(styleDefaultAttachmentIb.Value)))
                                {
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "DefaultAttachment", Value = styleDefaultAttachmentIb.Value });
                                }
                                FieldValueInbound stylePurchasePriceIb = color.FieldValues.Find(p => p.FieldName == "PurchasePrice");
                                if (stylePurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(stylePurchasePriceIb.Value)))
                                {
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(stylePurchasePriceIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(stylePurchasePriceIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(PurchasePrice should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue PurchasePrice = new FieldValue()
                                        {
                                            FieldName = "PurchasePrice",
                                            Value = Convert.ToDouble(stylePurchasePriceIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(PurchasePrice);
                                    }
                                }

                                FieldValueInbound styleCostPriceIb = color.FieldValues.Find(p => p.FieldName == "CostPrice");
                                if (styleCostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostPriceIb.Value)))
                                {
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(styleCostPriceIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(styleCostPriceIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(CostPrice should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue CostPrice = new FieldValue()
                                        {
                                            FieldName = "CostPrice",
                                            Value = Convert.ToDouble(styleCostPriceIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(CostPrice);
                                    }
                                }

                                FieldValueInbound styleUserDefinedOneRBIb = color.FieldValues.Find(p => p.FieldName == "Color User Defined 1");
                                var varUserDefinedOne = (styleUserDefinedOneRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedOneRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedOneRBIb.Value), 121).ID;
                                if (varUserDefinedOne != null)
                                {
                                    if (varUserDefinedOne == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Color User Defined 1 value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedOne", Value = varUserDefinedOne });
                                    }
                                }
                                var styleColorwayFamilyIdIb = styleColorwayValueObject.column.ColorwayFamilyId;
                                FieldValueInbound styleColorwayFamilyIb = color.FieldValues.Find(p => p.FieldName == "ColorFamily");
                                var varColorwayFamilyId = (styleColorwayFamilyIb == null || String.IsNullOrEmpty(Convert.ToString(styleColorwayFamilyIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleColorwayFamilyIb.Value), 106).ID;
                                if (varColorwayFamilyId == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Color Family value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (styleColorwayFamilyIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorwayFamilyIb)))
                                    {
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = varColorwayFamilyId });
                                    }
                                }

                                FieldValueInbound styleColorName = color.FieldValues.Find(p => p.FieldName == "Name");
                                if (styleColorName == null || !string.IsNullOrEmpty(styleColorName.Value.ToString()))
                                {
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Name", Value = styleColorName.Value });
                                }

                                if (styleColorNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorNumberIb.Value)))
                                {
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorNumber", Value = styleColorNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorNumberIb.Value)) ? null : styleColorNumberIb.Value });
                                }
                                if (styleValueChangedIb == null || string.IsNullOrEmpty(Convert.ToString(styleValueChangedIb.Value)))
                                {
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ValueChanged", Value = styleValueChangedIb.Value });
                                }

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Code", Value = styleCodeIb });
                                FieldValueInbound styleShade = color.FieldValues.Find(p => p.FieldName == "Shade");
                                var varShade = (styleShade == null || string.IsNullOrEmpty(Convert.ToString(styleShade.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleShade.Value), 60).ID;
                                if (varShade == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Shade value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (varShade == null)
                                    {
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = varShade });
                                    }
                                }
                                FieldValueInbound styleUserDefinedTwoRBIb = color.FieldValues.Find(p => p.FieldName == "Color User Defined 2");
                                var varUserDefinedTwo = (styleUserDefinedTwoRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedTwoRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedTwoRBIb.Value), 225).ID;

                                if (varUserDefinedTwo != null)
                                {
                                    if (varUserDefinedTwo == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Color User Defined 2 value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedTwo", Value = varUserDefinedTwo });
                                    }
                                }

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayId", Value = colid });

                                FieldValueInbound styleNRF = color.FieldValues.Find(p => p.FieldName == "NRF");

                                if (styleNRF == null || string.IsNullOrEmpty(Convert.ToString(styleNRF)))
                                {
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRF.Value });
                                }
                                if (styleIsDeletedIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsDeletedIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDeleted", Value = styleIsDeletedIb.Value });
                                }
                                if (styleColorsIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorsIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Colors", Value = styleColorsIb.Value });
                                }

                                FieldValueInbound styleErpCode = color.FieldValues.Find(p => p.FieldName == "ERPColorCode");

                                if (styleErpCode == null || string.IsNullOrEmpty(Convert.ToString(styleErpCode.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCode.Value });
                                }

                                if (styleDeliveriesIb == null || string.IsNullOrEmpty(Convert.ToString(styleDeliveriesIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Deliveries", Value = (helper.GetMultiValueName(Convert.ToString(styleDeliveriesIb.Value),76, "Genericlookup")) });
                                }

                                FieldValueInbound styleAltColorName = color.FieldValues.Find(p => p.FieldName == "AltColorName");

                                if (styleAltColorName == null || string.IsNullOrEmpty(Convert.ToString(styleAltColorName.Value)))
                                { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltColorName.Value });
                                }

                                if (stylePurchasePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(stylePurchasePriceCurrencyIdIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PurchasePriceCurrencyId", Value = (int?)(CurrencyMapper.GetByCode(Convert.ToString(stylePurchasePriceCurrencyIdIb.Value)).ID) });
                                }

                                if (styleCostPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostPriceCurrencyIdIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "CostPriceCurrencyId", Value = (int?)(CurrencyMapper.GetByCode(Convert.ToString(styleCostPriceCurrencyIdIb.Value)).ID) });
                                }

                                if (styleMinimumQuantityUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMinimumQuantityUOMIdIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "MinimumQuantityUOMId", Value = (int?)(glMapper.GetByCode(Convert.ToString(styleMinimumQuantityUOMIdIb.Value), 17).ID) });
                                }

                                if (styleColorContentIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorContentIb.Value))) { }
                                else
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorContent", Value = styleColorContentIb.Value });
                                {

                                }

                                if (styleColorPaletteIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorPaletteIdIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorPaletteId", Value = styleColorPaletteIdIb.Value });
                                }


                                FieldValueInbound styleIsDefaultIb = color.FieldValues.Find(p => p.FieldName == "Main");
                                if (styleIsDefaultIb.Value.ToString().ToUpper() == "YES")
                                {
                                    styleColorwayDtoFieldValues.Add
                                        (new FieldValue()
                                        {
                                            FieldName = "IsDefault",
                                            Value = 1
                                        }
                                        );

                                }
                                else if (styleIsDefaultIb.Value.ToString().ToUpper() == "NO")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDefault", Value = 0 });

                                }
                                else if (styleIsDefaultIb.Value == "" || styleIsDefaultIb.Value == null)
                                {

                                }
                                else
                                {
                                    logflag = 1;
                                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " "+successErrorMsgOverview+"(SupplierName value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Main value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                if (styleMinimumQuantityIb == null || string.IsNullOrEmpty(Convert.ToString(styleMinimumQuantityIb.Value)))
                                {
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(styleMinimumQuantityIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(styleMinimumQuantityIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(MinimumQuantity should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue MinimumQuantity = new FieldValue()
                                        {
                                            FieldName = "MinimumQuantity",
                                            Value = Convert.ToDouble(styleMinimumQuantityIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(MinimumQuantity);
                                    }
                                }

                                FieldValueInbound styleSupplierNameIb = color.FieldValues.Find(p => p.FieldName == "Supplier");

                                var varSupplierName = (styleSupplierNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierNameIb.Value))) ? null : (int?)suppliername.GetByName(Convert.ToString(styleSupplierNameIb.Value)).ID;
                                if (varSupplierName == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(SupplierName value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else if (varSupplierName != null)
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SupplierName", Value = varSupplierName });
                                }

                                if (varSupplierName != null)
                                {
                                    //var tst = styleOverviewInfo.StyleOverviewGetByCode(styleCode).column.StyleSuppliers;
                                    var tst = styleOverviewInfo.GetAllStyleInfoBom(style_id).column.StyleSuppliers;
                                    if (tst != null)
                                    {
                                        foreach (var supplierismaincheck in tst)
                                        {
                                            var ismaincheck = supplierismaincheck.IsMain;
                                            if (ismaincheck != null)
                                            {
                                                var checksuppliercode = supplierismaincheck.Code;
                                                if (Convert.ToString(checksuppliercode) == Convert.ToString(styleSupplierNameIb.Value))
                                                {
                                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = true });
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = styleIsMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsMainSupplierIb.Value)) ? null : styleIsMainSupplierIb.Value });
                                            }
                                        }
                                    }
                                    else
                                    {

                                    }
                                }
                                else
                                {

                                }
                                FieldValueInbound styleSubType = color.FieldValues.Find(p => p.FieldName == "SubType");
                                var varSubType = (styleSubType == null || string.IsNullOrEmpty(Convert.ToString(styleSubType.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleSubType.Value), 105).ID;
                                if (varSubType == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(SubType value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (varSubType == null)
                                    {
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = varSubType });
                                    }
                                }
                                if (styleImageIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Image", Value = styleImageIb.Value });
                                }

                                if (styleImageThumbIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageThumbIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ImageThumb", Value = styleImageThumbIb.Value });
                                }

                                if (styleImageCustomIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageCustomIb.Value))) { }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ImageCustom", Value = styleImageCustomIb.Value });
                                }


                                FieldValueInbound stylePantoneCode = color.FieldValues.Find(p => p.FieldName == "Pantone");

                                if (stylePantoneCode == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCode.Value)))
                                {
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCode.Value });
                                }
                                FieldValueInbound styleDescriptionsIb = color.FieldValues.Find(p => p.FieldName == "Description");
                                var varstyleDescriptionIb = (styleDescriptionsIb == null || string.IsNullOrEmpty(Convert.ToString(styleDescriptionsIb.Value))) ? null : styleDescriptionsIb.Value;

                                if (varstyleDescriptionIb != null)
                                {
                                    if (varstyleDescriptionIb.ToString().Length > 1024)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionsIb.Value.ToString().Substring(0, 1024) });
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionsIb.Value });
                                    }
                                }

                                FieldValueInbound StyleColorStatusIb = color.FieldValues.Find(p => p.FieldName == "StyleColorStatus");
                                var varStyleColorStatus = (StyleColorStatusIb == null || string.IsNullOrEmpty(Convert.ToString(StyleColorStatusIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(StyleColorStatusIb.Value), 231).ID;
                                if (varStyleColorStatus != null)
                                {
                                    if (varStyleColorStatus == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Style Color Status value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue()
                                        {
                                            FieldName = "ColorwayStatus",
                                            Value = varStyleColorStatus
                                        });
                                    }
                                }
                                if (styleQuantityIb == null || string.IsNullOrEmpty(Convert.ToString(styleQuantityIb.Value)))
                                {
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(styleQuantityIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(styleQuantityIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Quantity should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue Quantity = new FieldValue()
                                        {
                                            FieldName = "Quantity",
                                            Value = Convert.ToDouble(styleQuantityIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(Quantity);
                                    }
                                }
                                styleColorwayDto.FieldValues = styleColorwayDtoFieldValues;
                                styleColorwayDto.colorContent = lstColorContent;
                            }
                            else
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Color Code not available in Color Library)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                            #endregion colorlibrary
                        }

                        if (styleColorwayDto.FieldValues != null)
                        {
                            lstStyleColorwayDto.Add(styleColorwayDto);
                        }
                    }
                    else
                    {
                        List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent> lstColorContent = new List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent>();
                        StyleColorwayDto styleColorwayDto = new StyleColorwayDto();
                        if (color.Code == string.Empty || String.IsNullOrEmpty(Convert.ToString(color.Code)))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + " " + filename + " " + successErrorMsgOverview + "(Color Code is missing)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            // if (colorInfo.GetAllColorInformation().Contains(color.Code))/* 1. Check color exist in PLM or not. If exist then insert value from PLM else*/
                            var colorID = colorMapperobj.GetColorIDByCode(Convert.ToString(color.Code)).ID;
                            if (colorID != -99999999)
                            #region colorlibrary
                            {
                                var styleColorwayValueObject = colorInfo.GetColorInfoByCode(color.Code);
                                styleColorwayDto.Id = StyleId;
                                styleColorwayDto.Id = StyleColorwayDtoid;

                                object styleUserDefinedThreeIb = styleColorwayValueObject.column.UserDefinedThree;
                                object styleRedValueIb = styleColorwayValueObject.column.RedValue;
                                // FieldValueInbound styleStyleIdIb = color.FieldValues.Find(p => p.FieldName == "StyleId");
                                object styleColorrngIdIb = styleColorwayValueObject.column.Id;
                                object styleSeasonIdIb = styleColorwayValueObject.column.SeasonId;
                                FieldValueInbound styleDefaultAttachmentIb = color.FieldValues.Find(p => p.FieldName == "DefaultAttachment");

                                FieldValueInbound styleValueChangedIb = color.FieldValues.Find(p => p.FieldName == "ValueChanged");
                                object styleUserDefinedOneIb = styleColorwayValueObject.column.UserDefinedOne;
                                object styleMagentaValueIb = styleColorwayValueObject.column.MagentaValue;
                                //object styleColorwayFamilyIdIb = styleColorwayValueObject.column.ColorwayFamilyId;
                                //object styleNameIb = styleColorwayValueObject.column.Name;
                                var styleNameIb = styleColorwayValueObject.column.Name;
                                FieldValueInbound styleColorNumberIb = color.FieldValues.Find(p => p.FieldName == "StyleColorNumber");
                                object styleCodeIb = styleColorwayValueObject.column.Code;
                                //object styleShadeIb = styleColorwayValueObject.column.Shade;
                                object styleGreenValueIb = styleColorwayValueObject.column.GreenValue;
                                object styleUserDefinedTwoIb = styleColorwayValueObject.column.UserDefinedTwo;
                                FieldValueInbound styleStyleColorwayIdIb = color.FieldValues.Find(p => p.FieldName == "StyleColorwayId");
                                //object styleNRFCodeIb = styleColorwayValueObject.column.NRFCode;
                                object styleCyanValueIb = styleColorwayValueObject.column.CyanValue;
                                FieldValueInbound styleIsMainSupplierIb = color.FieldValues.Find(p => p.FieldName == "IsMainSupplier");
                                object styleBValueIb = styleColorwayValueObject.column.BValue;
                                FieldValueInbound styleIsDeletedIb = color.FieldValues.Find(p => p.FieldName == "IsDeleted");
                                object styleFreeFieldThreeIb = styleColorwayValueObject.column.FreeFieldThree;
                                object styleAValueIb = styleColorwayValueObject.column.AValue;
                                FieldValueInbound styleColorsIb = color.FieldValues.Find(p => p.FieldName == "Colors");
                                //object styleErpCodeIb = styleColorwayValueObject.column.ErpCode;
                                object styleStatusIb = styleColorwayValueObject.column.Status;
                                object styleKeyValueIb = styleColorwayValueObject.column.KeyValue;
                                FieldValueInbound styleDeliveriesIb = color.FieldValues.Find(p => p.FieldName == "Deliveries");
                                //object styleAltNameIb = styleColorwayValueObject.column.AltName;
                                FieldValueInbound stylePurchasePriceCurrencyIdIb = color.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                                FieldValueInbound styleCostPriceCurrencyIdIb = color.FieldValues.Find(p => p.FieldName == "CostPriceCurrency");
                                FieldValueInbound styleMinimumQuantityUOMIdIb = color.FieldValues.Find(p => p.FieldName == "MinimumQuantityUOM");
                                object styleHexValueIb = styleColorwayValueObject.column.HexValue;
                                FieldValueInbound styleColorContentIb = color.FieldValues.Find(p => p.FieldName == "ColorContent");
                                object styleBlueValueIb = styleColorwayValueObject.column.BlueValue;
                                FieldValueInbound styleColorPaletteIdIb = color.FieldValues.Find(p => p.FieldName == "ColorPalette");
                                //FieldValueInbound styleIsDefaultIb = color.FieldValues.Find(p => p.FieldName == "IsDefault");
                                //FieldValueInbound styleSupplierNameIb = color.FieldValues.Find(p => p.FieldName == "SupplierName");

                                //var varSupplierName = (styleSupplierNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierNameIb.Value))) ? null : (int?)suppliername.GetByCode(Convert.ToString(styleSupplierNameIb.Value)).ID;

                                object styleFreeFieldOneIb = styleColorwayValueObject.column.FreeFieldOne;
                                FieldValueInbound styleSupplierCodeIb = color.FieldValues.Find(p => p.FieldName == "SupplierCode");
                                FieldValueInbound styleMinimumQuantityIb = color.FieldValues.Find(p => p.FieldName == "MinimumQuantity");

                                //object styleSubTypeIb = styleColorwayValueObject.column.SubType;
                                object styleTypeIb = styleColorwayValueObject.column.Type;
                                FieldValueInbound styleImageIb = color.FieldValues.Find(p => p.FieldName == "Image");
                                FieldValueInbound styleImageThumbIb = color.FieldValues.Find(p => p.FieldName == "ImageThumb");
                                FieldValueInbound styleImageCustomIb = color.FieldValues.Find(p => p.FieldName == "ImageCustom");
                                object styleLightValueIb = styleColorwayValueObject.column.LightValue;
                                //object stylePantoneCodeIb = styleColorwayValueObject.column.PantoneCode;
                                //object styleDescriptionIb = styleColorwayValueObject.column.Description;
                                object styleYellowValueIb = styleColorwayValueObject.column.YellowValue;
                                object styleFreeFieldTwoIb = styleColorwayValueObject.column.FreeFieldTwo;
                                FieldValueInbound styleQuantityIb = color.FieldValues.Find(p => p.FieldName == "Quantity");

                                EnumCollections.colorTypesEnum type;
                                Enum.TryParse<EnumCollections.colorTypesEnum>(Convert.ToString(styleTypeIb), out type);

                                if (styleCodeIb.ToString() == string.Empty || styleNameIb.ToString() == string.Empty || type == 0)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + " " + successErrorMsgOverview + "(Color Code is missing)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }

                                List<FieldValue> styleColorwayDtoFieldValues = new List<FieldValue>();

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedThree", Value = styleUserDefinedThreeIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "RedValue", Value = styleRedValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleId", Value = requestPayload.styleID });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorrngId", Value = styleColorrngIdIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "DefaultAttachment", Value = styleDefaultAttachmentIb == null || string.IsNullOrEmpty(Convert.ToString(styleDefaultAttachmentIb.Value)) ? null : styleDefaultAttachmentIb.Value });
                                FieldValueInbound stylePurchasePriceIb = color.FieldValues.Find(p => p.FieldName == "PurchasePrice");
                                if (stylePurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(stylePurchasePriceIb.Value)))
                                {
                                    FieldValue PurchasePrice = new FieldValue()
                                    {
                                        FieldName = "PurchasePrice",
                                        Value = null
                                    };
                                    styleColorwayDtoFieldValues.Add(PurchasePrice);
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(stylePurchasePriceIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(stylePurchasePriceIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(PurchasePrice should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue PurchasePrice = new FieldValue()
                                        {
                                            FieldName = "PurchasePrice",
                                            Value = Convert.ToDouble(stylePurchasePriceIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(PurchasePrice);
                                    }
                                }

                                FieldValueInbound styleCostPriceIb = color.FieldValues.Find(p => p.FieldName == "CostPrice");
                                if (styleCostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostPriceIb.Value)))
                                {
                                    FieldValue CostPrice = new FieldValue()
                                    {
                                        FieldName = "CostPrice",
                                        Value = null
                                    };
                                    styleColorwayDtoFieldValues.Add(CostPrice);
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(styleCostPriceIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(styleCostPriceIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(CostPrice should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue CostPrice = new FieldValue()
                                        {
                                            FieldName = "CostPrice",
                                            Value = Convert.ToDouble(styleCostPriceIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(CostPrice);
                                    }
                                }

                                FieldValueInbound styleUserDefinedOneRBIb = color.FieldValues.Find(p => p.FieldName == "Color User Defined 1");
                                var varUserDefinedOne = (styleUserDefinedOneRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedOneRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedOneRBIb.Value), 121).ID;
                                if (varUserDefinedOne != null)
                                {
                                    if (varUserDefinedOne == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Color User Defined 1 value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedOne", Value = varUserDefinedOne });
                                    }
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedOne", Value = styleUserDefinedOneIb });
                                }


                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "MagentaValue", Value = styleMagentaValueIb });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = styleColorwayFamilyIdIb });

                                var styleColorwayFamilyIdIb = styleColorwayValueObject.column.ColorwayFamilyId;
                                FieldValueInbound styleColorwayFamilyIb = color.FieldValues.Find(p => p.FieldName == "ColorFamily");
                                var varColorwayFamilyId = (styleColorwayFamilyIb == null || String.IsNullOrEmpty(Convert.ToString(styleColorwayFamilyIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleColorwayFamilyIb.Value), 106).ID;
                                if (varColorwayFamilyId == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Color Family value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (styleColorwayFamilyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorwayFamilyIdIb)))
                                    {
                                        if (styleColorwayFamilyIb == null)
                                        {
                                            //object styleColorwayFamilyIdIb1 = styleColorwayValueObject.column.ColorwayFamilyId;
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = varColorwayFamilyId });
                                        }
                                        else
                                        {
                                            if (varColorwayFamilyId == styleColorwayFamilyIdIb)
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = varColorwayFamilyId });
                                            }
                                            else
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = varColorwayFamilyId });
                                            }
                                        }
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = varColorwayFamilyId });
                                    }
                                }


                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Name", Value = styleNameIb });

                                FieldValueInbound styleColorName = color.FieldValues.Find(p => p.FieldName == "Name");
                                if (styleNameIb != null || string.IsNullOrEmpty(styleNameIb))
                                {
                                    if (styleNameIb.ToUpper() == styleColorName.Value.ToString().ToUpper())
                                    {
                                        //object styleNameIb = color.FieldValues.Find(p => p.FieldName == "Name");
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Name", Value = styleColorName.Value });
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Name", Value = styleColorName == null || string.IsNullOrEmpty(Convert.ToString(styleColorName.Value)) ? null : styleColorName.Value });
                                    }
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Name", Value = styleColorName == null || string.IsNullOrEmpty(Convert.ToString(styleColorName.Value)) ? null : styleColorName.Value });
                                }


                                if (styleCodeIb.ToString() == string.Empty || styleNameIb.ToString() == string.Empty || type == 0)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + " " + successErrorMsgOverview + "(Color Code is missing)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }


                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorNumber", Value = styleColorNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorNumberIb.Value)) ? null : styleColorNumberIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ValueChanged", Value = styleValueChangedIb == null || string.IsNullOrEmpty(Convert.ToString(styleValueChangedIb.Value)) ? null : styleValueChangedIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Code", Value = styleCodeIb });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = styleShadeIb });

                                var styleShadeIb = styleColorwayValueObject.column.Shade;
                                FieldValueInbound styleShade = color.FieldValues.Find(p => p.FieldName == "Shade");
                                var varShade = (styleShade == null || string.IsNullOrEmpty(Convert.ToString(styleShade.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleShade.Value), 60).ID;
                                if (varShade == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Shade value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (styleShadeIb == null || string.IsNullOrEmpty(Convert.ToString(styleShadeIb)))
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = varShade });
                                    }
                                    else
                                    {
                                        if (styleShade == null)
                                        {
                                            //object styleShadeIb1 = styleColorwayValueObject.column.Shade;
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = varShade.Value });
                                        }
                                        else
                                        {
                                            if (varShade == styleShadeIb)
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = varShade });
                                            }
                                            else
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = varShade });
                                            }
                                        }
                                    }
                                }





                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "GreenValue", Value = styleGreenValueIb });

                                FieldValueInbound styleUserDefinedTwoRBIb = color.FieldValues.Find(p => p.FieldName == "Color User Defined 2");
                                var varUserDefinedTwo = (styleUserDefinedTwoRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedTwoRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedTwoRBIb.Value), 225).ID;

                                if (varUserDefinedTwo != null)
                                {
                                    if (varUserDefinedTwo == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Color User Defined 2 value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedTwo", Value = varUserDefinedTwo });
                                    }
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedTwo", Value = styleUserDefinedTwoIb });
                                }


                                if (varUserDefinedOne != null && varUserDefinedTwo != null && styleUserDefinedOneIb != null && styleUserDefinedTwoIb != null)
                                {
                                    if (styleUserDefinedOneIb.Equals(varUserDefinedOne) && styleUserDefinedTwoIb.Equals(varUserDefinedTwo))
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorrngId", Value = styleColorrngIdIb });
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorrngId", Value = null });
                                    }
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorrngId", Value = styleColorrngIdIb });
                                }




                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayId", Value = styleStyleColorwayIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleStyleColorwayIdIb.Value)) ? null : styleStyleColorwayIdIb.Value });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRFCodeIb });


                                var styleNRFCodeIb = styleColorwayValueObject.column.NRFCode;
                                FieldValueInbound styleNRF = color.FieldValues.Find(p => p.FieldName == "NRF");
                                if (styleNRFCodeIb == null || string.IsNullOrEmpty(styleNRFCodeIb))
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRF == null || string.IsNullOrEmpty(Convert.ToString(styleNRF.Value)) ? null : styleNRF.Value });
                                }
                                else
                                {
                                    if (styleNRF == null || string.IsNullOrEmpty(Convert.ToString(styleNRF)))
                                    {
                                        styleNRFCodeIb = styleColorwayValueObject.column.NRFCode;
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRFCodeIb });
                                    }
                                    else
                                    {
                                        if (styleNRFCodeIb.ToUpper() == styleNRF.Value.ToString().ToUpper())
                                        {
                                            //object styleNRFIb = color.FieldValues.Find(p => p.FieldName == "NRF");
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRF.Value });
                                        }
                                        else
                                        {
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRF == null || string.IsNullOrEmpty(Convert.ToString(styleNRF.Value)) ? null : styleNRF.Value });
                                        }
                                    }
                                }


                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "CyanValue", Value = styleCyanValueIb });

                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = styleIsMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsMainSupplierIb.Value)) ? null : styleIsMainSupplierIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "BValue", Value = styleBValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDeleted", Value = styleIsDeletedIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsDeletedIb.Value)) ? null : styleIsDeletedIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldThree", Value = styleFreeFieldThreeIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AValue", Value = styleAValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Colors", Value = styleColorsIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorsIb.Value)) ? null : styleColorsIb.Value });

                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCodeIb });

                                var styleErpCodeIb = styleColorwayValueObject.column.ErpCode;
                                FieldValueInbound styleErpCode = color.FieldValues.Find(p => p.FieldName == "ERPColorCode");
                                if (styleErpCodeIb == null)
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCode == null || string.IsNullOrEmpty(Convert.ToString(styleErpCode.Value)) ? null : styleErpCode.Value });
                                }
                                else
                                {
                                    if (styleErpCode == null)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleErpCodeIb)) ? null : styleErpCodeIb });
                                    }
                                    else
                                    {
                                        if (styleErpCodeIb.ToUpper() == styleErpCode.Value.ToString().ToUpper())
                                        {
                                            //object styleerpcolorCodeIb = color.FieldValues.Find(p => p.FieldName == "ERPColorCode");
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCode.Value });
                                        }
                                        else
                                        {
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCode == null || string.IsNullOrEmpty(Convert.ToString(styleErpCode.Value)) ? null : styleErpCode.Value });
                                        }
                                    }


                                }

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Status", Value = styleStatusIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "KeyValue", Value = styleKeyValueIb });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Deliveries", Value = string.IsNullOrEmpty(Convert.ToString(styleDeliveriesIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(styleDeliveriesIb.Value), "Deliveries").ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Deliveries", Value = styleDeliveriesIb == null || string.IsNullOrEmpty(Convert.ToString(styleDeliveriesIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleDeliveriesIb.Value),76, "Genericlookup")) });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltNameIb });

                                object styleAltNameIb = styleColorwayValueObject.column.AltName;
                                FieldValueInbound styleAltColorName = color.FieldValues.Find(p => p.FieldName == "AltColorName");
                                if (styleAltNameIb == null)
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltColorName == null || string.IsNullOrEmpty(Convert.ToString(styleAltColorName.Value)) ? null : styleAltColorName.Value });
                                }
                                else
                                {
                                    if (styleAltColorName == null)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltNameIb });
                                    }
                                    else
                                    {
                                        if (styleAltColorName.Value.ToString().ToUpper() == styleAltNameIb.ToString().ToUpper())
                                        {
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltColorName.Value });
                                        }
                                        else
                                        {
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltColorName == null || string.IsNullOrEmpty(Convert.ToString(styleAltColorName.Value)) ? null : styleAltColorName.Value });
                                        }
                                    }
                                }


                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PurchasePriceCurrencyId", Value = stylePurchasePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(stylePurchasePriceCurrencyIdIb.Value)) ? null : (int?)(CurrencyMapper.GetByCode(Convert.ToString(stylePurchasePriceCurrencyIdIb.Value)).ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "CostPriceCurrencyId", Value = styleCostPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostPriceCurrencyIdIb.Value)) ? null : (int?)(CurrencyMapper.GetByCode(Convert.ToString(styleCostPriceCurrencyIdIb.Value)).ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "MinimumQuantityUOMId", Value = styleMinimumQuantityUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMinimumQuantityUOMIdIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(styleMinimumQuantityUOMIdIb.Value), 17).ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "HexValue", Value = styleHexValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorContent", Value = styleColorContentIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorContentIb.Value)) ? null : styleColorContentIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "BlueValue", Value = styleBlueValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorPaletteId", Value = styleColorPaletteIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorPaletteIdIb.Value)) ? null : styleColorPaletteIdIb.Value });

                                FieldValueInbound styleIsDefaultIb = color.FieldValues.Find(p => p.FieldName == "Main");
                                if (styleIsDefaultIb.Value.ToString().ToUpper() == "YES")
                                {
                                    styleColorwayDtoFieldValues.Add
                                        (new FieldValue()
                                        {
                                            FieldName = "IsDefault",
                                            Value = 1
                                        }
                                        );

                                }
                                else if (styleIsDefaultIb.Value.ToString().ToUpper() == "NO")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDefault", Value = 0 });

                                }
                                else if (styleIsDefaultIb.Value == "" || styleIsDefaultIb.Value == null)
                                {

                                }
                                else
                                {
                                    logflag = 1;
                                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " "+successErrorMsgOverview+"(SupplierName value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Main value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }


                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SupplierName", Value = styleSupplierNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierNameIb.Value)) ? null : (int?)suppliername.GetSupplierDetailListUpdate( Convert.ToString(styleSupplierNameIb.Value)).column.Id });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldOne", Value = styleFreeFieldOneIb });
                                // styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SupplierCode", Value =styleSupplierCodeIb==null|| string.IsNullOrEmpty(Convert.ToString(styleSupplierCodeIb.Value)) ? null : (int?)(supMapper.GetByCode(Convert.ToString(styleSupplierCodeIb.Value)).ID) });

                                //if (varSupplierName == -99999999)
                                //{
                                //    logflag = 1;
                                //    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " "+successErrorMsgOverview+"(SupplierName value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(SupplierName value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //}
                                //else
                                //{
                                //    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SupplierName", Value = varSupplierName });
                                //}

                                if (styleMinimumQuantityIb == null || string.IsNullOrEmpty(Convert.ToString(styleMinimumQuantityIb.Value)))
                                {
                                    FieldValue MinimumQuantity = new FieldValue()
                                    {
                                        FieldName = "MinimumQuantity",
                                        Value = null
                                    };
                                    styleColorwayDtoFieldValues.Add(MinimumQuantity);
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(styleMinimumQuantityIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(styleMinimumQuantityIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(MinimumQuantity should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue MinimumQuantity = new FieldValue()
                                        {
                                            FieldName = "MinimumQuantity",
                                            Value = Convert.ToDouble(styleMinimumQuantityIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(MinimumQuantity);
                                    }
                                }

                                FieldValueInbound styleSupplierNameIb = color.FieldValues.Find(p => p.FieldName == "Supplier");

                                var varSupplierName = (styleSupplierNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierNameIb.Value))) ? null : (int?)suppliername.GetByName(Convert.ToString(styleSupplierNameIb.Value)).ID;
                                if (varSupplierName == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(SupplierName value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SupplierName", Value = varSupplierName });
                                }

                                if (varSupplierName != null)
                                {
                                    //var tst = styleOverviewInfo.StyleOverviewGetByCode(styleCode).column.StyleSuppliers;
                                    var tst = styleOverviewInfo.GetAllStyleInfoBom(style_id).column.StyleSuppliers;
                                    if (tst != null)
                                    {
                                        foreach (var supplierismaincheck in tst)
                                        {
                                            var ismaincheck = supplierismaincheck.IsMain;
                                            if (ismaincheck != null)
                                            {
                                                var checksuppliercode = supplierismaincheck.Code;
                                                if (Convert.ToString(checksuppliercode) == Convert.ToString(styleSupplierNameIb.Value))
                                                {
                                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = true });
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = styleIsMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsMainSupplierIb.Value)) ? null : styleIsMainSupplierIb.Value });
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = styleIsMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsMainSupplierIb.Value)) ? null : styleIsMainSupplierIb.Value });
                                    }
                                }
                                else
                                {
                                    //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsMainSupplier", Value = styleIsMainSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsMainSupplierIb.Value)) ? null : styleIsMainSupplierIb.Value });
                                }



                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = styleSubTypeIb });
                                var styleSubTypeIb = styleColorwayValueObject.column.SubType;
                                FieldValueInbound styleSubType = color.FieldValues.Find(p => p.FieldName == "SubType");
                                var varSubType = (styleSubType == null || string.IsNullOrEmpty(Convert.ToString(styleSubType.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleSubType.Value), 105).ID;
                                if (varSubType == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(SubType value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (styleSubTypeIb == null || string.IsNullOrEmpty(Convert.ToString(styleSubTypeIb)))
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = varSubType });
                                    }
                                    else
                                    {
                                        if (varSubType == null)
                                        {
                                            //object styleSubTypeIb1 = styleColorwayValueObject.column.SubType;
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = varSubType });
                                        }
                                        else
                                        {
                                            if (varSubType == styleSubTypeIb)
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = varSubType });
                                            }
                                            else
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = varSubType });
                                            }
                                        }

                                    }
                                }
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Type", Value = type });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Image", Value = styleImageIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageIb.Value)) ? null : styleImageIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ImageThumb", Value = styleImageThumbIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageThumbIb.Value)) ? null : styleImageThumbIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ImageCustom", Value = styleImageCustomIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageCustomIb.Value)) ? null : styleImageCustomIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "LightValue", Value = styleLightValueIb });
                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCodeIb });

                                var stylePantoneCodeIb = styleColorwayValueObject.column.PantoneCode;
                                var Value = stylePantoneCodeIb == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCodeIb)) ? null : stylePantoneCodeIb;
                                FieldValueInbound stylePantoneCode = color.FieldValues.Find(p => p.FieldName == "Pantone");
                                if (Value == null)
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCode == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCode.Value)) ? null : stylePantoneCode.Value });
                                }
                                else
                                {
                                    if (stylePantoneCode == null)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = null });
                                    }
                                    else if (stylePantoneCodeIb.ToUpper() == stylePantoneCode.Value.ToString().ToUpper())
                                    {
                                        //object stylepantoneCodeIb = color.FieldValues.Find(p => p.FieldName == "Pantone");
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCode.Value });
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCode == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCode.Value)) ? null : stylePantoneCode.Value });
                                    }
                                }



                                //styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "YellowValue", Value = styleYellowValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldTwo", Value = styleFreeFieldTwoIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Season", Value = styleSeasonIdIb });

                                var styleDescriptionIb = styleColorwayValueObject.column.Description;
                                FieldValueInbound styleDescriptionsIb = color.FieldValues.Find(p => p.FieldName == "Description");
                                var varstyleDescriptionIb = (styleDescriptionsIb == null || string.IsNullOrEmpty(Convert.ToString(styleDescriptionsIb.Value))) ? null : styleDescriptionsIb.Value;
                                if (styleDescriptionIb == null)
                                {
                                    if (varstyleDescriptionIb != null)
                                    {
                                        if (varstyleDescriptionIb.ToString().Length > 1024)
                                        {
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionsIb.Value.ToString().Substring(0, 1024) });
                                        }
                                        else
                                        {
                                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = string.IsNullOrEmpty(Convert.ToString(styleDescriptionsIb.Value)) ? null : styleDescriptionsIb.Value });
                                        }
                                    }
                                    else
                                    {
                                        //object styleDescriptionIb1 = styleColorwayValueObject.column.Description;
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = varstyleDescriptionIb });
                                    }
                                }
                                else
                                {
                                    if (varstyleDescriptionIb != null && styleDescriptionIb != null)
                                    {
                                        if (styleDescriptionIb.ToUpper() == varstyleDescriptionIb.ToString().ToUpper())
                                        {
                                            if (varstyleDescriptionIb.ToString().Length > 1024)
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionsIb.Value.ToString().Substring(0, 1024) });
                                            }
                                            else
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = string.IsNullOrEmpty(Convert.ToString(styleDescriptionsIb.Value)) ? null : styleDescriptionsIb.Value });
                                            }
                                        }
                                        else
                                        {
                                            if (varstyleDescriptionIb.ToString().Length > 1024)
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionsIb.Value.ToString().Substring(0, 1024) });
                                            }
                                            else
                                            {
                                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = string.IsNullOrEmpty(Convert.ToString(styleDescriptionsIb.Value)) ? null : styleDescriptionsIb.Value });
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //object styleDescriptionIb1 = styleColorwayValueObject.column.Description;
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = varstyleDescriptionIb });
                                    }
                                }

                                FieldValueInbound StyleColorStatusIb = color.FieldValues.Find(p => p.FieldName == "StyleColorStatus");
                                var varStyleColorStatus = (StyleColorStatusIb == null || string.IsNullOrEmpty(Convert.ToString(StyleColorStatusIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(StyleColorStatusIb.Value), 231).ID;
                                if (varStyleColorStatus != null)
                                {
                                    if (varStyleColorStatus == -99999999)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Style Color Status value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue()
                                        {
                                            FieldName = "ColorwayStatus",
                                            Value = varStyleColorStatus
                                        });
                                    }
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayStatus", Value = glMapper.GetByName(Convert.ToString(StyleColorwaystatus), 231).ID });
                                }



                                if (styleQuantityIb == null || string.IsNullOrEmpty(Convert.ToString(styleQuantityIb.Value)))
                                {
                                    FieldValue Quantity = new FieldValue()
                                    {
                                        FieldName = "Quantity",
                                        Value = null
                                    };
                                    styleColorwayDtoFieldValues.Add(Quantity);
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(styleQuantityIb.Value), out num);
                                    if (!isNum || (Convert.ToDouble(styleQuantityIb.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Quantity should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue Quantity = new FieldValue()
                                        {
                                            FieldName = "Quantity",
                                            Value = Convert.ToDouble(styleQuantityIb.Value)
                                        };
                                        styleColorwayDtoFieldValues.Add(Quantity);
                                    }
                                }

                                EnumCollections.colorTypesEnum colorType = type;

                                #region hardcore condition for CombinationColorType for Rocky Brand only
                                if (colorType == EnumCollections.colorTypesEnum.Combination)
                                {
                                    ProductDevelopmentCL.styleColorways.Save.Request.ColorContent colorContentInsertObject = new ProductDevelopmentCL.styleColorways.Save.Request.ColorContent();
                                    colorContentobject.Id = StyleColorwayDtoid;
                                    colorContentobject.FieldValues = new List<FieldValue>();

                                    List<FieldValue> stylecolorwayDtoColorInsert = new List<FieldValue>();
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "RedValue", Value = styleRedValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleRedValueIb)) ? null : styleRedValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "MagentaValue", Value = styleMagentaValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleMagentaValueIb)) ? null : styleMagentaValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "Name", Value = styleNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleNameIb)) ? null : styleNameIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "Code", Value = styleCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleCodeIb)) ? null : styleCodeIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "GreenValue", Value = styleGreenValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleGreenValueIb)) ? null : styleGreenValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "StyleColorwayId", Value = styleStyleColorwayIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleStyleColorwayIdIb.Value)) ? null : styleStyleColorwayIdIb.Value });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "CyanValue", Value = styleCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleCodeIb)) ? null : styleCodeIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRFCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleNRFCodeIb)) ? null : styleNRFCodeIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "BValue", Value = styleBValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleBValueIb)) ? null : styleBValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "AValue", Value = styleAValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleAValueIb)) ? null : styleAValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "Status", Value = styleStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleStatusIb)) ? null : styleStatusIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "KeyValue", Value = styleKeyValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleKeyValueIb)) ? null : styleKeyValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "AltName", Value = styleAltNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleAltNameIb)) ? null : styleAltNameIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "HexValue", Value = styleHexValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleHexValueIb)) ? null : styleHexValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "BlueValue", Value = styleBlueValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleBlueValueIb)) ? null : styleBlueValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "StyleColorwayValueId", Value = 0 });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "Type", Value = styleTypeIb == null || string.IsNullOrEmpty(Convert.ToString(styleTypeIb)) ? null : styleTypeIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "LightValue", Value = styleLightValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleLightValueIb)) ? null : styleLightValueIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCodeIb == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCodeIb)) ? null : stylePantoneCodeIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "Description", Value = styleDescriptionIb == null || string.IsNullOrEmpty(Convert.ToString(styleDescriptionIb)) ? null : styleDescriptionIb });
                                    stylecolorwayDtoColorInsert.Add(new FieldValue() { FieldName = "YellowValue", Value = styleYellowValueIb == null || string.IsNullOrEmpty(Convert.ToString(styleYellowValueIb)) ? null : styleYellowValueIb });

                                    colorContentInsertObject.FieldValues = stylecolorwayDtoColorInsert;
                                    lstColorContent.Add(colorContentInsertObject);

                                }
                                #endregion hardcore condition for CombinationColorType for Rocky Brand only
                                styleColorwayDto.FieldValues = styleColorwayDtoFieldValues;
                                styleColorwayDto.colorContent = lstColorContent;
                            }
                            else
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Color Code not available in Color Library)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                            #endregion colorlibrary
                        }

                        if (styleColorwayDto.FieldValues != null)
                        {
                            lstStyleColorwayDto.Add(styleColorwayDto);
                        }
                    }


                }
                requestPayload.StyleColorwayDto = lstStyleColorwayDto;
                requestPayload.modifyId = userId;
                requestPayload.createId = userId;
                requestPayload.userId = userId;
                requestPayload.moduleId = StyleId;
                requestPayload.moduleCode = styleCode;
                requestPayload.moduleName = styleCode;
                requestPayload.schema = schema;
                requestPayload.notificationMessageKey = "UPDATED_STYLE_COLORWAYS";

                if (logflag == 1)
                {

                    goto End;
                }
                else
                {
                    ExecuteAPI<StyleColorwaysSaveRequestRoot> request = new ExecuteAPI<StyleColorwaysSaveRequestRoot>(
                         APIList.STYLE_COLOR_DATA_SAVE,
                         requestPayload,
                         AppConfigValues.headers
                     );

                    StyleColorwaysSaveResponseRoot response = request.GetResponse<StyleColorwaysSaveResponseRoot>();

                    if (response.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Error: Style cannot be imported.Error in Colorways section because Colorways API has given error message :" + response.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }

                    return "success";
                }
                End:;
                if (logflag == 1)
                {
                    return "unsuccess";
                }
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
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in Style Colorways." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
            return "";
        }
    }
}
