using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.styleColorways.Save.Request;
using ProductDevelopmentCL.styleColorways.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StyleInbound
{
    public class StyleColorwaysRequestPayload
    {
        List<string> lst = new List<string>();
        private int logflag = 0;


        string successErrorMsgOverview = "Error: Style cannot be imported.Error while saving color information";
        string warningErrorMsgOverview = "Warning:Error in color information";
        List<string> lstColorInfoerror = new List<string>();
        List<string> lstSuppliererror = new List<string>();
        string lastColorCode = "";
        private object styleTypeIb;

        public string StyleColorways(string filename, string filecontents, int msgcheck, int id)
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
            Helper helper = new Helper();


            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string StyleColorwaystatus = System.Configuration.ConfigurationManager.AppSettings["StyleColorwaystatus"];
            string StyleColorwayOntheFly = System.Configuration.ConfigurationManager.AppSettings["StyleColorwayOntheFly"];
            int DeserializeFlag = 1;
            double num;
            bool isNum;
            string[] dateFormats = new string[]
            {
                 "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "dd.MM.yyyy","yyyy-MM-dd", "yyyy/MM/dd","dd-MMM-yyyy", "dd MMM yyyy", 
                 "dd MMMM yyyy","dd/MM/yyyy HH:mm:ss", "dd-MM-yyyy HH:mm:ss", "yyyy-MM-dd HH:mm:ss","yyyy-MM-ddTHH:mm:ss", "MM/dd/yyyy"
            };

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

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);
                //int StyleId = (int)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                int StyleId = id;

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

                            //ViewCL.Layout.DataGet.Response.LibraryColor.AttaFileList imagereq=new ViewCL.Layout.DataGet.Response.LibraryColor.AttaFileList();
                            //imagereq.
                            FieldValueInbound styleDefaultAttachmentIb = color.FieldValues.Find(p => p.FieldName == "DefaultAttachment");
                            var Deafultatta = styleDefaultAttachmentIb == null || string.IsNullOrEmpty(Convert.ToString(styleDefaultAttachmentIb.Value)) ? null : styleDefaultAttachmentIb.Value;
                            if (styleColorwayValueObject.column.AttaFileList != null && styleColorwayValueObject.column.AttaFileList.Count > 0)
                            {
                                foreach (var attalist in styleColorwayValueObject.column.AttaFileList.Where(x => x.IsDefault == 1).ToList())
                                {
                                    string Defaultjson = JsonConvert.SerializeObject(attalist);
                                    Defaultjson = Defaultjson.Replace('"', '\"');
                                    Deafultatta = Defaultjson;
                                }
                                //string Defaultjson = JsonConvert.SerializeObject(styleColorwayValueObject.column.AttaFileList, Formatting.Indented, new JsonSerializerSettings()
                                //{
                                //    DefaultValueHandling = DefaultValueHandling.Include
                                //});

                            }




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
                            //changes done by Vinay 17082023
                            FieldValueInbound freefield3 = color.FieldValues.Find(p => p.FieldName == "FreeField3");
                            object styleFreeFieldThreeIb = styleColorwayValueObject.column.FreeFieldThree;
                            if (freefield3 != null && freefield3.Value != null && freefield3.Value != "")
                            {
                                styleFreeFieldThreeIb = freefield3.Value.ToString();
                            }
                            //end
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
                            //changes done by Vinay 17082023
                            FieldValueInbound freefield1 = color.FieldValues.Find(p => p.FieldName == "FreeField1");
                            object styleFreeFieldOneIb = styleColorwayValueObject.column.FreeFieldOne;
                            if (freefield1 != null && freefield1.Value != null && freefield1.Value != "")
                            {
                                styleFreeFieldOneIb = freefield1.Value.ToString();
                            }
                            //end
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
                            //changes done by Vinay 17082023
                            FieldValueInbound freefield2 = color.FieldValues.Find(p => p.FieldName == "FreeField2");
                            object styleFreeFieldTwoIb = styleColorwayValueObject.column.FreeFieldTwo;
                            if (freefield2 != null && freefield2.Value != null && freefield2.Value != "")
                            {
                                styleFreeFieldTwoIb = freefield2.Value.ToString();
                            }
                            //end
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
                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "DefaultAttachment", Value = Deafultatta });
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
                            var varUserDefinedOne = (styleUserDefinedOneRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedOneRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedOneRBIb.Value), 121).ID;//Color User Defined Field 1 Ref Id=121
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
                            var varColorwayFamilyId = (styleColorwayFamilyIb == null || String.IsNullOrEmpty(Convert.ToString(styleColorwayFamilyIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleColorwayFamilyIb.Value), 106).ID;//Color Family Ref Id=106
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
                            var varShade = (styleShade == null || string.IsNullOrEmpty(Convert.ToString(styleShade.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleShade.Value), 60).ID;//Color Shade Ref Id=60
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
                            var varUserDefinedTwo = (styleUserDefinedTwoRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedTwoRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedTwoRBIb.Value), 122).ID;//Color User Defined Field 2 Ref Id=122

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
                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Deliveries", Value = styleDeliveriesIb == null || string.IsNullOrEmpty(Convert.ToString(styleDeliveriesIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleDeliveriesIb.Value), 76, "Genericlookup")) });//Deliveries Ref Id=76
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
                            styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "MinimumQuantityUOMId", Value = styleMinimumQuantityUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMinimumQuantityUOMIdIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(styleMinimumQuantityUOMIdIb.Value), 17).ID) });//Unit Of Measurement Ref Id=17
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
                                var tst = styleOverviewInfo.GetAllStyleInfoBom(id).column.StyleSuppliers;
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
                            var varSubType = (styleSubType == null || string.IsNullOrEmpty(Convert.ToString(styleSubType.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleSubType.Value), 105).ID;//Color Sub Type Ref Id=105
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
                                if (varstyleDescriptionIb != null)//updated by Vinay 25/11/2022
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
                                else//updated by Vinay 25/11/2022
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
                            var varStyleColorStatus = (StyleColorStatusIb == null || string.IsNullOrEmpty(Convert.ToString(StyleColorStatusIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(StyleColorStatusIb.Value), 231).ID;//Style Colorway Status Ref Id=231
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
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayStatus", Value = glMapper.GetByName(Convert.ToString(StyleColorwaystatus), 231).ID });//Style Colorway Status Ref Id=231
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


                            //Changes done by Vinay 17082023
                            FieldValueInbound freefield4 = color.FieldValues.Find(p => p.FieldName == "FreeField4");
                            if (freefield4 != null && freefield4.Value != null && freefield4.Value != "")
                            {
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldFour", Value = freefield4.Value.ToString() });
                            }
                            FieldValueInbound freefield5 = color.FieldValues.Find(p => p.FieldName == "FreeField5");
                            if (freefield5 != null && freefield5.Value != null && freefield5.Value != "")
                            {
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldFive", Value = freefield5.Value.ToString() });
                            }
                            FieldValueInbound freefield6 = color.FieldValues.Find(p => p.FieldName == "FreeField6");
                            if (freefield6 != null && freefield6.Value != null && freefield6.Value != "")
                            {
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldSix", Value = freefield6.Value.ToString() });
                            }
                            FieldValueInbound freefield7 = color.FieldValues.Find(p => p.FieldName == "FreeField7");
                            if (freefield7 != null && freefield7.Value != null && freefield7.Value != "")
                            {
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldSeven", Value = freefield7.Value.ToString() });
                            }
                            FieldValueInbound Theme = color.FieldValues.Find(p => p.FieldName == "Theme");
                            if (Theme != null && Theme.Value != null && Theme.Value != "")
                            {
                                var themeid = glMapper.GetByName(Convert.ToString(Theme.Value), 64).ID;//Theme Ref Id=64
                                if (themeid != -99999999)
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ThemeId", Value = themeid });
                                }
                            }
                            FieldValueInbound Packing = color.FieldValues.Find(p => p.FieldName == "Packing");
                            if (Packing != null && Packing.Value != null && Packing.Value != "")
                            {
                                var Packingid = glMapper.GetByName(Convert.ToString(Packing.Value), 63).ID;//Packing Ref Id=63
                                if (Packingid != -99999999)
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PackingId", Value = Packingid });
                                }
                            }

                            DateTime dt;

                            var Date3 = color.FieldValues.Find(p => p.FieldName == "Date3");
                            if (Date3 != null && Date3.Value != null && Convert.ToString(Date3.Value).Trim() != "")
                            {
                                if (DateTime.TryParseExact(Convert.ToString(Date3.Value).Trim(), dateFormats, System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Date3", Value = dt.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) });
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Date 3 is not a valid date)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            var Date4 = color.FieldValues.Find(p => p.FieldName == "Date4");
                            if (Date4 != null && Date4.Value != null && Convert.ToString(Date4.Value).Trim() != "")
                            {
                                if (DateTime.TryParseExact(Convert.ToString(Date4.Value).Trim(), dateFormats, System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Date4", Value = dt.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) });
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Date 4 is not a valid date)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }


                            FieldValueInbound NumericF1 = color.FieldValues.Find(p => p.FieldName == "NumericF1");
                            if (NumericF1 == null || string.IsNullOrEmpty(Convert.ToString(NumericF1.Value)))
                            {
                                FieldValue numeric1 = new FieldValue()
                                {
                                    FieldName = "NumericFieldOne",
                                    Value = null
                                };
                                styleColorwayDtoFieldValues.Add(numeric1);
                            }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(NumericF1.Value), out num);
                                if (!isNum || (Convert.ToDouble(NumericF1.Value) < 0))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(NumericField1 should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue numeric1 = new FieldValue()
                                    {
                                        FieldName = "NumericFieldOne",
                                        Value = Convert.ToDouble(NumericF1.Value)
                                    };
                                    styleColorwayDtoFieldValues.Add(numeric1);
                                }
                            }
                            FieldValueInbound NumericF2 = color.FieldValues.Find(p => p.FieldName == "NumericF2");
                            if (NumericF2 == null || string.IsNullOrEmpty(Convert.ToString(NumericF2.Value)))
                            {
                                FieldValue numeric2 = new FieldValue()
                                {
                                    FieldName = "NumericFieldTwo",
                                    Value = null
                                };
                                styleColorwayDtoFieldValues.Add(numeric2);
                            }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(NumericF2.Value), out num);
                                if (!isNum || (Convert.ToDouble(NumericF2.Value) < 0))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(NumericField2 should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue numeric2 = new FieldValue()
                                    {
                                        FieldName = "NumericFieldTwo",
                                        Value = Convert.ToDouble(NumericF2.Value)
                                    };
                                    styleColorwayDtoFieldValues.Add(numeric2);
                                }
                            }
                            FieldValueInbound NumericF3 = color.FieldValues.Find(p => p.FieldName == "NumericF3");
                            if (NumericF3 == null || string.IsNullOrEmpty(Convert.ToString(NumericF3.Value)))
                            {
                                FieldValue numeric3 = new FieldValue()
                                {
                                    FieldName = "NumericFieldThree",
                                    Value = null
                                };
                                styleColorwayDtoFieldValues.Add(numeric3);
                            }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(NumericF3.Value), out num);
                                if (!isNum || (Convert.ToDouble(NumericF3.Value) < 0))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(NumericField3 should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue numeric3 = new FieldValue()
                                    {
                                        FieldName = "NumericFieldThree",
                                        Value = Convert.ToDouble(NumericF3.Value)
                                    };
                                    styleColorwayDtoFieldValues.Add(numeric3);
                                }
                            }
                            //helper.GetMultiValueName(Convert.ToString(styleDeliveriesIb.Value), "Deliveries", "Genericlookup")
                            FieldValueInbound UserDefined8 = color.FieldValues.Find(p => p.FieldName == "UserDefined8");
                            if (UserDefined8 != null && UserDefined8.Value != null && UserDefined8.Value != "")
                            {
                                var UserDef8 = glMapper.GetByName(Convert.ToString(UserDefined8.Value), 191).ID;//User Defined Field 8 Ref Id=191
                                if (UserDef8 != -99999999)
                                {
                                    FieldValue User8 = new FieldValue()
                                    {
                                        FieldName = "UserDefinedField8Id",
                                        Value = UserDef8
                                    };
                                    styleColorwayDtoFieldValues.Add(User8);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(User Defined Field 8 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            List<int> User12l = new List<int>();
                            FieldValueInbound UserDefined12 = color.FieldValues.Find(p => p.FieldName == "UserDefined12");
                            if (UserDefined12 != null && UserDefined12.Value != null && UserDefined12.Value != "")
                            {
                                var UserDef12 = helper.GetMultiValueName(Convert.ToString(UserDefined12.Value), 195, "Genericlookup");//User Defined Field 12 Ref Id=195
                                if (UserDef12 != "-99999999")
                                {
                                    var spu = UserDef12.Split(',');
                                    foreach (var U in spu)
                                    {
                                        User12l.Add(Convert.ToInt32(U));
                                    }
                                    FieldValue User12 = new FieldValue()
                                    {
                                        FieldName = "StyleColorwayUDF12Ids",
                                        Value = User12l
                                    };
                                    styleColorwayDtoFieldValues.Add(User12);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(User Defined Field 12 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            List<int> User13l = new List<int>();
                            FieldValueInbound UserDefined13 = color.FieldValues.Find(p => p.FieldName == "UserDefined13");
                            if (UserDefined13 != null && UserDefined13.Value != null && UserDefined13.Value != "")
                            {
                                var UserDef13 = helper.GetMultiValueName(Convert.ToString(UserDefined13.Value), 196, "Genericlookup");//User Defined Field 13 Ref Id=196
                                if (UserDef13 != "-99999999")
                                {
                                    var u13 = UserDef13.Split(',');
                                    foreach (var u in u13)
                                    {
                                        User13l.Add(Convert.ToInt32(u));
                                    }
                                    FieldValue User13 = new FieldValue()
                                    {
                                        FieldName = "StyleColorwayUDF13Ids",
                                        Value = User13l
                                    };
                                    styleColorwayDtoFieldValues.Add(User13);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(User Defined Field 13 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            List<int> Chanl = new List<int>();
                            FieldValueInbound Channel = color.FieldValues.Find(p => p.FieldName == "Channel");
                            if (Channel != null && Channel.Value != null && Channel.Value != "")
                            {
                                var chann = helper.GetMultiValueName(Convert.ToString(Channel.Value), 99, "Genericlookup");//Channel Ref Id=99
                                if (chann != "-99999999")
                                {
                                    var ch = chann.Split(',');
                                    foreach (var c in ch)
                                    {
                                        Chanl.Add(Convert.ToInt32(c));
                                    }
                                    FieldValue channels = new FieldValue()
                                    {
                                        FieldName = "StyleColorwayChannelIds",
                                        Value = Chanl
                                    };
                                    styleColorwayDtoFieldValues.Add(channels);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Channel is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            List<int> Mark1l = new List<int>();
                            FieldValueInbound Marketfield1 = color.FieldValues.Find(p => p.FieldName == "MarketField1");
                            if (Marketfield1 != null && Marketfield1.Value != null && Marketfield1.Value != "")
                            {
                                var Market1 = helper.GetMultiValueName(Convert.ToString(Marketfield1.Value), 100, "Genericlookup");//Market Field 1 Ref ID=100
                                if (Market1 != "-99999999")
                                {
                                    var m1 = Market1.Split(',');
                                    foreach (var m in m1)
                                    {
                                        Mark1l.Add(Convert.ToInt32(m));
                                    }
                                    FieldValue Mark1 = new FieldValue()
                                    {
                                        FieldName = "StyleColorwayMarketField1Ids",
                                        Value = Mark1l
                                    };
                                    styleColorwayDtoFieldValues.Add(Mark1);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Market Field 1 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF1 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF1");
                            if (ColorwaysUDF1 != null && ColorwaysUDF1.Value != null && ColorwaysUDF1.Value != "")
                            {
                                var ColorUDF1 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF1.Value), 224, "Genericlookup");//Colorway User-Defined Field 1 Ref Id=224
                                if (ColorUDF1 != "-99999999")
                                {
                                    FieldValue UDF1 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField1",
                                        Value = ColorUDF1
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF1);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF1 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF2 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF2");
                            if (ColorwaysUDF2 != null && ColorwaysUDF2.Value != null && ColorwaysUDF2.Value != "")
                            {
                                var ColorUDF2 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF2.Value), 225, "Genericlookup");//Colorway User-Defined Field 2 Ref Id=225
                                if (ColorUDF2 != "-99999999")
                                {
                                    FieldValue UDF2 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField2",
                                        Value = ColorUDF2
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF2);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF2 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF3 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF3");
                            if (ColorwaysUDF3 != null && ColorwaysUDF3.Value != null && ColorwaysUDF3.Value != "")
                            {
                                var ColorUDF3 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF3.Value), 226, "Genericlookup");//Colorway User-Defined Field 3 Ref Id=226
                                if (ColorUDF3 != "-99999999")
                                {
                                    FieldValue UDF3 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField3",
                                        Value = ColorUDF3
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF3);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF3 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF4 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF4");
                            if (ColorwaysUDF4 != null && ColorwaysUDF4.Value != null && ColorwaysUDF4.Value != "")
                            {
                                var ColorUDF4 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF4.Value), 227, "Genericlookup");//Colorway User-Defined Field 4 Ref Id=227
                                if (ColorUDF4 != "-99999999")
                                {
                                    FieldValue UDF4 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField4",
                                        Value = ColorUDF4
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF4);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF4 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF5 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF5");
                            if (ColorwaysUDF5 != null && ColorwaysUDF5.Value != null && ColorwaysUDF5.Value != "")
                            {
                                var ColorUDF5 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF5.Value), 228, "Genericlookup");//Colorway User-Defined Field 5 Ref Id=228
                                if (ColorUDF5 != "-99999999")
                                {
                                    FieldValue UDF5 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField5",
                                        Value = ColorUDF5
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF5);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF5 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF6 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF6");
                            if (ColorwaysUDF6 != null && ColorwaysUDF6.Value != null && ColorwaysUDF6.Value != "")
                            {
                                var ColorUDF6 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF6.Value), 229, "Genericlookup");//Colorway User-Defined Field 6 Ref Id=229
                                if (ColorUDF6 != "-99999999")
                                {
                                    FieldValue UDF6 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField6",
                                        Value = ColorUDF6
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF6);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF6 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            FieldValueInbound ColorwaysUDF7 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF7");
                            if (ColorwaysUDF7 != null && ColorwaysUDF7.Value != null && ColorwaysUDF7.Value != "")
                            {
                                var ColorUDF7 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF7.Value), 230, "Genericlookup");//Colorway User-Defined Field 7 Ref Id=230
                                if (ColorUDF7 != "-99999999")
                                {
                                    FieldValue UDF7 = new FieldValue()
                                    {
                                        FieldName = "ColorwayUserField7",
                                        Value = ColorUDF7
                                    };
                                    styleColorwayDtoFieldValues.Add(UDF7);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF7 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            //end
                            styleColorwayDto.FieldValues = styleColorwayDtoFieldValues;
                            styleColorwayDto.colorContent = lstColorContent;
                        }
                        else
                        {
                            if (StyleColorwayOntheFly.ToLower() == "no")
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Color Code not available in Color Library)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                            else
                            {
                                // Color not in Color Library: same mapping as the if part, library values replaced by white defaults
                                styleColorwayDto.Id = StyleColorwayDtoid;

                                // ---- library values replaced by defaults ----
                                object styleUserDefinedThreeIb = null;
                                object styleRedValueIb = 255;
                                object styleColorrngIdIb = null;
                                object styleSeasonIdIb = null;
                                object styleUserDefinedOneIb = null;
                                object styleMagentaValueIb = 0;
                                string styleNameIb = null;
                                object styleCodeIb = color.Code;
                                object styleGreenValueIb = 255;
                                object styleUserDefinedTwoIb = null;
                                object styleCyanValueIb = 0;
                                object styleBValueIb = 0;
                                object styleAValueIb = 0;
                                object styleStatusIb = 1;
                                object styleKeyValueIb = 0;
                                object styleHexValueIb = "#FFFFFF";
                                object styleBlueValueIb = 255;
                                object styleLightValueIb = 100;
                                object styleYellowValueIb = 0;
                                object styleFreeFieldOneIb = "";
                                object styleFreeFieldTwoIb = "";
                                object styleFreeFieldThreeIb = "";

                                FieldValueInbound styleDefaultAttachmentIb = color.FieldValues.Find(p => p.FieldName == "DefaultAttachment");
                                var Deafultatta = styleDefaultAttachmentIb == null || string.IsNullOrEmpty(Convert.ToString(styleDefaultAttachmentIb.Value)) ? null : styleDefaultAttachmentIb.Value;

                                FieldValueInbound styleValueChangedIb = color.FieldValues.Find(p => p.FieldName == "ValueChanged");
                                FieldValueInbound styleColorNumberIb = color.FieldValues.Find(p => p.FieldName == "StyleColorNumber");
                                FieldValueInbound styleStyleColorwayIdIb = color.FieldValues.Find(p => p.FieldName == "StyleColorwayId");
                                FieldValueInbound styleIsDeletedIb = color.FieldValues.Find(p => p.FieldName == "IsDeleted");
                                FieldValueInbound freefield3 = color.FieldValues.Find(p => p.FieldName == "FreeField3");
                                if (freefield3 != null && freefield3.Value != null && freefield3.Value != "")
                                {
                                    styleFreeFieldThreeIb = freefield3.Value.ToString();
                                }
                                FieldValueInbound styleColorsIb = color.FieldValues.Find(p => p.FieldName == "Colors");
                                FieldValueInbound styleDeliveriesIb = color.FieldValues.Find(p => p.FieldName == "Deliveries");
                                FieldValueInbound stylePurchasePriceCurrencyIdIb = color.FieldValues.Find(p => p.FieldName == "PurchasePriceCurrency");
                                FieldValueInbound styleCostPriceCurrencyIdIb = color.FieldValues.Find(p => p.FieldName == "CostPriceCurrency");
                                FieldValueInbound styleMinimumQuantityUOMIdIb = color.FieldValues.Find(p => p.FieldName == "MinimumQuantityUOM");
                                FieldValueInbound styleColorContentIb = color.FieldValues.Find(p => p.FieldName == "ColorContent");
                                FieldValueInbound styleColorPaletteIdIb = color.FieldValues.Find(p => p.FieldName == "ColorPalette");
                                FieldValueInbound freefield1 = color.FieldValues.Find(p => p.FieldName == "FreeField1");
                                if (freefield1 != null && freefield1.Value != null && freefield1.Value != "")
                                {
                                    styleFreeFieldOneIb = freefield1.Value.ToString();
                                }
                                FieldValueInbound styleMinimumQuantityIb = color.FieldValues.Find(p => p.FieldName == "MinimumQuantity");
                                FieldValueInbound styleImageIb = color.FieldValues.Find(p => p.FieldName == "Image");
                                FieldValueInbound styleImageThumbIb = color.FieldValues.Find(p => p.FieldName == "ImageThumb");
                                FieldValueInbound styleImageCustomIb = color.FieldValues.Find(p => p.FieldName == "ImageCustom");
                                FieldValueInbound freefield2 = color.FieldValues.Find(p => p.FieldName == "FreeField2");
                                if (freefield2 != null && freefield2.Value != null && freefield2.Value != "")
                                {
                                    styleFreeFieldTwoIb = freefield2.Value.ToString();
                                }
                                FieldValueInbound styleQuantityIb = color.FieldValues.Find(p => p.FieldName == "Quantity");

                                // Type: from file, default Single (1)
                                FieldValueInbound styleTypeFile = color.FieldValues.Find(p => p.FieldName == "Type");
                                EnumCollections.colorTypesEnum type;
                                Enum.TryParse<EnumCollections.colorTypesEnum>(styleTypeFile == null ? "" : Convert.ToString(styleTypeFile.Value), true, out type);
                                if (type == 0) type = (EnumCollections.colorTypesEnum)1;

                                List<FieldValue> styleColorwayDtoFieldValues = new List<FieldValue>();

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedThree", Value = styleUserDefinedThreeIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "RedValue", Value = styleRedValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleId", Value = requestPayload.styleID });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "DefaultAttachment", Value = Deafultatta });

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

                                FieldValueInbound styleColorwayFamilyIb = color.FieldValues.Find(p => p.FieldName == "ColorFamily");
                                var varColorwayFamilyId = (styleColorwayFamilyIb == null || String.IsNullOrEmpty(Convert.ToString(styleColorwayFamilyIb.Value))) ? null : (int?)glMapper.GetByName(Convert.ToString(styleColorwayFamilyIb.Value), 106).ID;
                                if (varColorwayFamilyId == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Color Family value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = varColorwayFamilyId });
                                }

                                // Name: library name is not available, so use the file value
                                FieldValueInbound styleColorName = color.FieldValues.Find(p => p.FieldName == "Name");
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Name", Value = styleColorName == null || string.IsNullOrEmpty(Convert.ToString(styleColorName.Value)) ? color.Code : styleColorName.Value });

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorNumber", Value = styleColorNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorNumberIb.Value)) ? null : styleColorNumberIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ValueChanged", Value = styleValueChangedIb == null || string.IsNullOrEmpty(Convert.ToString(styleValueChangedIb.Value)) ? null : styleValueChangedIb.Value });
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
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Shade", Value = varShade });
                                }

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "GreenValue", Value = styleGreenValueIb });

                                FieldValueInbound styleUserDefinedTwoRBIb = color.FieldValues.Find(p => p.FieldName == "Color User Defined 2");
                                var varUserDefinedTwo = (styleUserDefinedTwoRBIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedTwoRBIb.Value))) ? null : (int?)glMapper.GetByCode(Convert.ToString(styleUserDefinedTwoRBIb.Value), 122).ID;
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

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorrngId", Value = styleColorrngIdIb });

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayId", Value = styleStyleColorwayIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleStyleColorwayIdIb.Value)) ? null : styleStyleColorwayIdIb.Value });

                                FieldValueInbound styleNRF = color.FieldValues.Find(p => p.FieldName == "NRF");
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = styleNRF == null || string.IsNullOrEmpty(Convert.ToString(styleNRF.Value)) ? null : styleNRF.Value });

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "CyanValue", Value = styleCyanValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "BValue", Value = styleBValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDeleted", Value = styleIsDeletedIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsDeletedIb.Value)) ? null : styleIsDeletedIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldThree", Value = styleFreeFieldThreeIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AValue", Value = styleAValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Colors", Value = styleColorsIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorsIb.Value)) ? null : styleColorsIb.Value });

                                FieldValueInbound styleErpCode = color.FieldValues.Find(p => p.FieldName == "ERPColorCode");
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = styleErpCode == null || string.IsNullOrEmpty(Convert.ToString(styleErpCode.Value)) ? null : styleErpCode.Value });

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Status", Value = styleStatusIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "KeyValue", Value = styleKeyValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Deliveries", Value = styleDeliveriesIb == null || string.IsNullOrEmpty(Convert.ToString(styleDeliveriesIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleDeliveriesIb.Value), 76, "Genericlookup")) });

                                FieldValueInbound styleAltColorName = color.FieldValues.Find(p => p.FieldName == "AltColorName");
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = styleAltColorName == null || string.IsNullOrEmpty(Convert.ToString(styleAltColorName.Value)) ? null : styleAltColorName.Value });

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PurchasePriceCurrencyId", Value = stylePurchasePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(stylePurchasePriceCurrencyIdIb.Value)) ? null : (int?)(CurrencyMapper.GetByCode(Convert.ToString(stylePurchasePriceCurrencyIdIb.Value)).ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "CostPriceCurrencyId", Value = styleCostPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostPriceCurrencyIdIb.Value)) ? null : (int?)(CurrencyMapper.GetByCode(Convert.ToString(styleCostPriceCurrencyIdIb.Value)).ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "MinimumQuantityUOMId", Value = styleMinimumQuantityUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMinimumQuantityUOMIdIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(styleMinimumQuantityUOMIdIb.Value), 17).ID) });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "HexValue", Value = styleHexValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorContent", Value = styleColorContentIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorContentIb.Value)) ? null : styleColorContentIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "BlueValue", Value = styleBlueValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorPaletteId", Value = styleColorPaletteIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleColorPaletteIdIb.Value)) ? null : styleColorPaletteIdIb.Value });

                                FieldValueInbound styleIsDefaultIb = color.FieldValues.Find(p => p.FieldName == "Main");
                                if (styleIsDefaultIb != null && styleIsDefaultIb.Value != null && styleIsDefaultIb.Value.ToString().ToUpper() == "YES")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDefault", Value = 1 });
                                }
                                else if (styleIsDefaultIb != null && styleIsDefaultIb.Value != null && styleIsDefaultIb.Value.ToString().ToUpper() == "NO")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "IsDefault", Value = 0 });
                                }
                                else if (styleIsDefaultIb == null || styleIsDefaultIb.Value == "" || styleIsDefaultIb.Value == null)
                                {

                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Main value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldOne", Value = styleFreeFieldOneIb });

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
                                    var tst = styleOverviewInfo.GetAllStyleInfoBom(id).column.StyleSuppliers;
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
                                        }
                                    }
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
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = varSubType });
                                }

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Type", Value = type });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Image", Value = styleImageIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageIb.Value)) ? null : styleImageIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ImageThumb", Value = styleImageThumbIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageThumbIb.Value)) ? null : styleImageThumbIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ImageCustom", Value = styleImageCustomIb == null || string.IsNullOrEmpty(Convert.ToString(styleImageCustomIb.Value)) ? null : styleImageCustomIb.Value });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "LightValue", Value = styleLightValueIb });

                                FieldValueInbound stylePantoneCode = color.FieldValues.Find(p => p.FieldName == "Pantone");
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = stylePantoneCode == null || string.IsNullOrEmpty(Convert.ToString(stylePantoneCode.Value)) ? null : stylePantoneCode.Value });

                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "YellowValue", Value = styleYellowValueIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldTwo", Value = styleFreeFieldTwoIb });
                                styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Season", Value = styleSeasonIdIb });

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
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = string.IsNullOrEmpty(Convert.ToString(styleDescriptionsIb.Value)) ? null : styleDescriptionsIb.Value });
                                    }
                                }
                                else
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Description", Value = varstyleDescriptionIb });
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
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayStatus", Value = varStyleColorStatus });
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

                                // ---- from here on identical to the if part ----
                                FieldValueInbound freefield4 = color.FieldValues.Find(p => p.FieldName == "FreeField4");
                                if (freefield4 != null && freefield4.Value != null && freefield4.Value != "")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldFour", Value = freefield4.Value.ToString() });
                                }
                                FieldValueInbound freefield5 = color.FieldValues.Find(p => p.FieldName == "FreeField5");
                                if (freefield5 != null && freefield5.Value != null && freefield5.Value != "")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldFive", Value = freefield5.Value.ToString() });
                                }
                                FieldValueInbound freefield6 = color.FieldValues.Find(p => p.FieldName == "FreeField6");
                                if (freefield6 != null && freefield6.Value != null && freefield6.Value != "")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldSix", Value = freefield6.Value.ToString() });
                                }
                                FieldValueInbound freefield7 = color.FieldValues.Find(p => p.FieldName == "FreeField7");
                                if (freefield7 != null && freefield7.Value != null && freefield7.Value != "")
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "FreeFieldSeven", Value = freefield7.Value.ToString() });
                                }
                                FieldValueInbound Theme = color.FieldValues.Find(p => p.FieldName == "Theme");
                                if (Theme != null && Theme.Value != null && Theme.Value != "")
                                {
                                    var themeid = glMapper.GetByName(Convert.ToString(Theme.Value), 64).ID;
                                    if (themeid != -99999999)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ThemeId", Value = themeid });
                                    }
                                }
                                FieldValueInbound Packing = color.FieldValues.Find(p => p.FieldName == "Packing");
                                if (Packing != null && Packing.Value != null && Packing.Value != "")
                                {
                                    var Packingid = glMapper.GetByName(Convert.ToString(Packing.Value), 63).ID;
                                    if (Packingid != -99999999)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "PackingId", Value = Packingid });
                                    }
                                }

                                DateTime dt;

                                var Date3 = color.FieldValues.Find(p => p.FieldName == "Date3");
                                if (Date3 != null && Date3.Value != null && Convert.ToString(Date3.Value).Trim() != "")
                                {
                                    if (DateTime.TryParseExact(Convert.ToString(Date3.Value).Trim(), dateFormats, System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Date3", Value = dt.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Date 3 is not a valid date)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                var Date4 = color.FieldValues.Find(p => p.FieldName == "Date4");
                                if (Date4 != null && Date4.Value != null && Convert.ToString(Date4.Value).Trim() != "")
                                {
                                    if (DateTime.TryParseExact(Convert.ToString(Date4.Value).Trim(), dateFormats, System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "Date4", Value = dt.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Date 4 is not a valid date)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                FieldValueInbound NumericF1 = color.FieldValues.Find(p => p.FieldName == "NumericF1");
                                if (NumericF1 == null || string.IsNullOrEmpty(Convert.ToString(NumericF1.Value)))
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NumericFieldOne", Value = null });
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(NumericF1.Value), out num);
                                    if (!isNum || (Convert.ToDouble(NumericF1.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(NumericField1 should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NumericFieldOne", Value = Convert.ToDouble(NumericF1.Value) });
                                    }
                                }
                                FieldValueInbound NumericF2 = color.FieldValues.Find(p => p.FieldName == "NumericF2");
                                if (NumericF2 == null || string.IsNullOrEmpty(Convert.ToString(NumericF2.Value)))
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NumericFieldTwo", Value = null });
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(NumericF2.Value), out num);
                                    if (!isNum || (Convert.ToDouble(NumericF2.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(NumericField2 should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NumericFieldTwo", Value = Convert.ToDouble(NumericF2.Value) });
                                    }
                                }
                                FieldValueInbound NumericF3 = color.FieldValues.Find(p => p.FieldName == "NumericF3");
                                if (NumericF3 == null || string.IsNullOrEmpty(Convert.ToString(NumericF3.Value)))
                                {
                                    styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NumericFieldThree", Value = null });
                                }
                                else
                                {
                                    isNum = Double.TryParse(Convert.ToString(NumericF3.Value), out num);
                                    if (!isNum || (Convert.ToDouble(NumericF3.Value) < 0))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + successErrorMsgOverview + " " + "(NumericField3 should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "NumericFieldThree", Value = Convert.ToDouble(NumericF3.Value) });
                                    }
                                }

                                FieldValueInbound UserDefined8 = color.FieldValues.Find(p => p.FieldName == "UserDefined8");
                                if (UserDefined8 != null && UserDefined8.Value != null && UserDefined8.Value != "")
                                {
                                    var UserDef8 = glMapper.GetByName(Convert.ToString(UserDefined8.Value), 191).ID;
                                    if (UserDef8 != -99999999)
                                    {
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "UserDefinedField8Id", Value = UserDef8 });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(User Defined Field 8 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                List<int> User12l = new List<int>();
                                FieldValueInbound UserDefined12 = color.FieldValues.Find(p => p.FieldName == "UserDefined12");
                                if (UserDefined12 != null && UserDefined12.Value != null && UserDefined12.Value != "")
                                {
                                    var UserDef12 = helper.GetMultiValueName(Convert.ToString(UserDefined12.Value), 195, "Genericlookup");
                                    if (UserDef12 != "-99999999")
                                    {
                                        var spu = UserDef12.Split(',');
                                        foreach (var U in spu)
                                        {
                                            User12l.Add(Convert.ToInt32(U));
                                        }
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayUDF12Ids", Value = User12l });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(User Defined Field 12 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                List<int> User13l = new List<int>();
                                FieldValueInbound UserDefined13 = color.FieldValues.Find(p => p.FieldName == "UserDefined13");
                                if (UserDefined13 != null && UserDefined13.Value != null && UserDefined13.Value != "")
                                {
                                    var UserDef13 = helper.GetMultiValueName(Convert.ToString(UserDefined13.Value), 196, "Genericlookup");
                                    if (UserDef13 != "-99999999")
                                    {
                                        var u13 = UserDef13.Split(',');
                                        foreach (var u in u13)
                                        {
                                            User13l.Add(Convert.ToInt32(u));
                                        }
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayUDF13Ids", Value = User13l });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(User Defined Field 13 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                List<int> Chanl = new List<int>();
                                FieldValueInbound Channel = color.FieldValues.Find(p => p.FieldName == "Channel");
                                if (Channel != null && Channel.Value != null && Channel.Value != "")
                                {
                                    var chann = helper.GetMultiValueName(Convert.ToString(Channel.Value), 99, "Genericlookup");
                                    if (chann != "-99999999")
                                    {
                                        var ch = chann.Split(',');
                                        foreach (var c in ch)
                                        {
                                            Chanl.Add(Convert.ToInt32(c));
                                        }
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayChannelIds", Value = Chanl });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Channel is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                List<int> Mark1l = new List<int>();
                                FieldValueInbound Marketfield1 = color.FieldValues.Find(p => p.FieldName == "MarketField1");
                                if (Marketfield1 != null && Marketfield1.Value != null && Marketfield1.Value != "")
                                {
                                    var Market1 = helper.GetMultiValueName(Convert.ToString(Marketfield1.Value), 100, "Genericlookup");
                                    if (Market1 != "-99999999")
                                    {
                                        var m1 = Market1.Split(',');
                                        foreach (var m in m1)
                                        {
                                            Mark1l.Add(Convert.ToInt32(m));
                                        }
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "StyleColorwayMarketField1Ids", Value = Mark1l });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Market Field 1 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                FieldValueInbound ColorwaysUDF1 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF1");
                                if (ColorwaysUDF1 != null && ColorwaysUDF1.Value != null && ColorwaysUDF1.Value != "")
                                {
                                    var ColorUDF1 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF1.Value), 224, "Genericlookup");
                                    if (ColorUDF1 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField1", Value = ColorUDF1 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF1 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                FieldValueInbound ColorwaysUDF2 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF2");
                                if (ColorwaysUDF2 != null && ColorwaysUDF2.Value != null && ColorwaysUDF2.Value != "")
                                {
                                    var ColorUDF2 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF2.Value), 225, "Genericlookup");
                                    if (ColorUDF2 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField2", Value = ColorUDF2 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF2 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                FieldValueInbound ColorwaysUDF3 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF3");
                                if (ColorwaysUDF3 != null && ColorwaysUDF3.Value != null && ColorwaysUDF3.Value != "")
                                {
                                    var ColorUDF3 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF3.Value), 226, "Genericlookup");
                                    if (ColorUDF3 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField3", Value = ColorUDF3 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF3 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                FieldValueInbound ColorwaysUDF4 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF4");
                                if (ColorwaysUDF4 != null && ColorwaysUDF4.Value != null && ColorwaysUDF4.Value != "")
                                {
                                    var ColorUDF4 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF4.Value), 227, "Genericlookup");
                                    if (ColorUDF4 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField4", Value = ColorUDF4 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF4 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                FieldValueInbound ColorwaysUDF5 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF5");
                                if (ColorwaysUDF5 != null && ColorwaysUDF5.Value != null && ColorwaysUDF5.Value != "")
                                {
                                    var ColorUDF5 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF5.Value), 228, "Genericlookup");
                                    if (ColorUDF5 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField5", Value = ColorUDF5 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF5 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                FieldValueInbound ColorwaysUDF6 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF6");
                                if (ColorwaysUDF6 != null && ColorwaysUDF6.Value != null && ColorwaysUDF6.Value != "")
                                {
                                    var ColorUDF6 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF6.Value), 229, "Genericlookup");
                                    if (ColorUDF6 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField6", Value = ColorUDF6 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF6 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                FieldValueInbound ColorwaysUDF7 = color.FieldValues.Find(p => p.FieldName == "ColorwaysUDF7");
                                if (ColorwaysUDF7 != null && ColorwaysUDF7.Value != null && ColorwaysUDF7.Value != "")
                                {
                                    var ColorUDF7 = helper.GetMultiValueName(Convert.ToString(ColorwaysUDF7.Value), 230, "Genericlookup");
                                    if (ColorUDF7 != "-99999999")
                                        styleColorwayDtoFieldValues.Add(new FieldValue() { FieldName = "ColorwayUserField7", Value = ColorUDF7 });
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Colorways UDF7 is not Valid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                styleColorwayDto.FieldValues = styleColorwayDtoFieldValues;
                                styleColorwayDto.colorContent = new List<ProductDevelopmentCL.styleColorways.Save.Request.ColorContent>();
                            }
                        }
                        #endregion colorlibrary
                    }

                    if (styleColorwayDto.FieldValues != null)
                    {
                        lstStyleColorwayDto.Add(styleColorwayDto);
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