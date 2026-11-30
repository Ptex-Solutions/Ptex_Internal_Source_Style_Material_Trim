using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleOverview.Save.Request;
using ProductDevelopmentCL.StyleOverview.Save.Response;
using StyleInbound.ExtendedFieldInboundClasses;
using StyleInbound.StyleInboundClasses;
using ViewCL.OData.FetchReportData.StyleData;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using SecurityCL.UserInfo;
using ViewCL.Layout.DataGet.Request;
using ViewCL.Layout.DataGet.Response.StyleOverview;

namespace StyleInbound
{
    public class StyleInfoRequestPayload
    {
        List<string> lst = new List<string>();

        StyleOverviewSaveRequestRoot requestPayload = new StyleOverviewSaveRequestRoot();
        GenericLookupMapper glMapper = new GenericLookupMapper();
        StyleInfo styleOverviewInfo = new StyleInfo();
        Helper helper = new Helper();
        ItemTypeMapper itemtypeMapper = new ItemTypeMapper();
        CurrencyMapper currencyMapper = new CurrencyMapper();
        PartnerMapper supMapper = new PartnerMapper();
        UserMapper userMapper = new UserMapper();
        StyleSupplierDetailListMapper stylesupplierDetailListMapper = new StyleSupplierDetailListMapper();
        ExtendedFieldsMapper Extendedfield = new ExtendedFieldsMapper();
        string idGenContextVal = "";
        string idGenContextVal2 = "";

        public string StyleInfo(string filename, string filecontents)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string StyleStatus = System.Configuration.ConfigurationManager.AppSettings["StyleStatus"];
            string ExtendedFieldJson = System.Configuration.ConfigurationManager.AppSettings["ExtendedFieldJson"].ToString();
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int IDGeneraterCode = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["IDGeneraterCode"]);
            int key = 0;
            int logflag = 0;
            int DeserializeFlag = 1;
            double num1;
            bool isNum;
            string doubleQuotation = "\"";
            string backslash = "\\";
            string specialCharacters = @"!@#%^&/:*?<>|";

            string ErrormsgStyleFailed = "Error: Style cannot be imported.Error in overview section";
            //string ErrormsgExtendedFields = "Error: Style cannot be imported.Error while saving ExtendedFields information ";
            //string WarningmsgStyleFailed = "Warning: Error in overview section";
            //string ErrormsgExtendedFields1 = "Error: Style Imported successfully. Error while saving ExtendedFields information ";

            List<string> lstStyleError = new List<string>();
            try
            {
                StyleInboundClasses.FieldValueInbound fieldvalIb = new StyleInboundClasses.FieldValueInbound();
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);

                DeserializeFlag = 2;
                {
                    if (Inbound == null)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (File can not be blank or incorrect JSON format)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                }
                List<FieldValueInbound> styleInfofieldValuesjson = Inbound.StyleInboundInfo.fieldValues;
                List<FieldValue> styleInfofieldValues = new List<FieldValue>();


                #region styleOverview

                FieldValueInbound StyleCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "StyleNumber");
                FieldValueInbound styleSeasonIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Season");
                var varSeasonId = styleSeasonIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSeasonIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleSeasonIdIb.Value), 58).ID);//Season Ref ID=

                if (StyleCodeIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCodeIb.Value)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Style Number and Name cannot be blank in Overview)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsucess";
                }
                else
                {
                    var styleData = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(StyleCodeIb.Value));

                    if (styleData != null)
                    {
                        var checkseason = styleData.column.SeasonId;
                        if (varSeasonId == null || varSeasonId == -99999999 || checkseason == null || checkseason == 0)
                        {

                        }
                        else
                        {
                            if (checkseason == varSeasonId)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Style Number Already Exist)." + " " + "Time:-" + System.DateTime.Now);
                                return "unsuccess";
                            }
                        }
                    }
                    else
                    {
                        if (IDGeneraterCode == 1)
                        {
                            FieldValue styleStyleCode = new FieldValue()
                            {
                                FieldName = "StyleCode",
                                Value = null
                            };
                            styleInfofieldValues.Add(styleStyleCode);
                        }
                        else
                        {
                            FieldValue styleStyleCode = new FieldValue()
                            {
                                FieldName = "StyleCode",
                                Value = Convert.ToString(StyleCodeIb.Value)
                            };
                            styleInfofieldValues.Add(styleStyleCode);
                        }

                    }
                }
                int? SeasonId = 0;
                if (varSeasonId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Season Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleSeasonId = new FieldValue()
                    {
                        FieldName = "SeasonId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleSeasonId);
                }
                else
                {
                    SeasonId = varSeasonId;
                    FieldValue styleSeasonId = new FieldValue()
                    {
                        FieldName = "SeasonId",
                        Value = varSeasonId
                    };
                    styleInfofieldValues.Add(styleSeasonId);
                    //seasonCode = Convert.ToString(styleSeasonIdIb.Value);
                }

                FieldValueInbound styleBrandIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Brand");
                int? BrandId = 0;
                var varBrandId = styleBrandIb == null || string.IsNullOrEmpty(Convert.ToString(styleBrandIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleBrandIb.Value), 1).ID);//Brand Ref ID=1
                if (varBrandId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Brand Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Brand Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleBrand = new FieldValue()
                    {
                        FieldName = "BrandId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleBrand);
                }
                else
                {
                    BrandId = varBrandId;
                    FieldValue styleBrand = new FieldValue()
                    {
                        FieldName = "BrandId",
                        Value = varBrandId
                    };
                    styleInfofieldValues.Add(styleBrand);
                }

                FieldValueInbound styleDivisionIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Division");
                int? DivisionId = 0;
                var VarDivisionId = styleDivisionIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleDivisionIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleDivisionIdIb.Value), 90).ID);//Division Ref ID=90
                if (VarDivisionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Division Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Division Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleDivisionId = new FieldValue()
                    {
                        FieldName = "DivisionId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleDivisionId);
                }
                else
                {
                    DivisionId = VarDivisionId;
                    FieldValue styleDivisionId = new FieldValue()
                    {
                        FieldName = "DivisionId",
                        Value = VarDivisionId
                    };
                    styleInfofieldValues.Add(styleDivisionId);
                }

                FieldValueInbound styleCollectionIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Collection");
                int? CollectionId = 0;
                var varstyleCollectionId = styleCollectionIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCollectionIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCollectionIdIb.Value), 24).ID);//Collection Ref ID=24
                if (varstyleCollectionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Collection Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                }
                else
                {
                    CollectionId = varstyleCollectionId;
                    FieldValue styleCollectionId = new FieldValue()
                    {
                        FieldName = "CollectionId",
                        Value = varstyleCollectionId
                    };
                    styleInfofieldValues.Add(styleCollectionId);
                }

                FieldValueInbound styleNameIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Name");
                if (styleNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleNameIb.Value)))
                {
                    FieldValue styleName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = ""
                    };
                    styleInfofieldValues.Add(styleName);
                }
                else
                {
                    FieldValue styleName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = Convert.ToString(styleNameIb.Value)
                    };
                    styleInfofieldValues.Add(styleName);
                }

                FieldValueInbound styleStatusIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Status");
                var varStatus = styleStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleStatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                if (varStatus == -99999999 || varStatus == null)
                {
                    var varStatusId = (int?)(glMapper.GetByName(StyleStatus, 5).ID);//Workflow Status Ref Id=5
                    FieldValue fvStatus = new FieldValue()
                    {
                        FieldName = "Status",
                        Value = varStatusId
                    };
                    styleInfofieldValues.Add(fvStatus);
                }
                else
                {
                    FieldValue fvStatus = new FieldValue()
                    {
                        FieldName = "Status",
                        Value = varStatus
                    };
                    styleInfofieldValues.Add(fvStatus);
                }

                FieldValueInbound styleCategoryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Category");
                int? CategoryId = 0;
                var varstyleCategoryId = styleCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCategoryIdIb.Value), 51).ID);//Product Category Ref Id=51
                if (varstyleCategoryId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Category Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Category Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleCategoryId = new FieldValue()
                    {
                        FieldName = "CategoryId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCategoryId);
                }
                else
                {
                    CategoryId = varstyleCategoryId;
                    FieldValue styleCategoryId = new FieldValue()
                    {
                        FieldName = "CategoryId",
                        Value = varstyleCategoryId
                    };
                    styleInfofieldValues.Add(styleCategoryId);
                }

                FieldValueInbound styleSubCategoryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "SubCategory");
                int? SubCategoryId = 0;
                var varstyleSubCategoryIdIb = styleSubCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSubCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleSubCategoryIdIb.Value), 65).ID);//Product Subcategory Ref Id=65
                if (varstyleSubCategoryIdIb == -99999999)
                {
                    logflag = 1;
                    ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SubCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SubCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleSubCategoryId = new FieldValue()
                    {
                        FieldName = "SubCategoryId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleSubCategoryId);
                }
                else
                {
                    SubCategoryId = varstyleSubCategoryIdIb;
                    FieldValue styleSubCategoryId = new FieldValue()
                    {
                        FieldName = "SubCategoryId",
                        Value = varstyleSubCategoryIdIb
                    };
                    styleInfofieldValues.Add(styleSubCategoryId);
                }

                FieldValueInbound styleSubSubCategoryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "SubSubCategory");
                int? ProductSubSubCategoryId = 0;
                var varstyleSubSubCategoryIdIb = styleSubSubCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSubSubCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleSubSubCategoryIdIb.Value), 69).ID);//Product Subsubcategory Ref ID=69
                if (varstyleSubSubCategoryIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SubSubCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    ProductSubSubCategoryId= varstyleSubSubCategoryIdIb;
                    FieldValue styleSubSubCategoryId = new FieldValue()
                    {
                        FieldName = "ProductSubSubCategoryId",
                        Value = varstyleSubSubCategoryIdIb
                    };
                    styleInfofieldValues.Add(styleSubSubCategoryId);
                }

                FieldValueInbound styleGenderIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Gender");
                int? GenderId = 0;
                var varstyleGenderIdIb = styleGenderIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleGenderIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleGenderIdIb.Value), 4).ID);//Gender Ref ID=4
                if (varstyleGenderIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Gender Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Gender Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "GenderId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }
                else
                {
                    GenderId = varstyleGenderIdIb;
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "GenderId",
                        Value = varstyleGenderIdIb
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }

                FieldValueInbound styleThemeIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Theme");
                int? ThemeId = 0;
                var varstyleThemeIdIb = styleThemeIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleThemeIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleThemeIdIb.Value), 64).ID);//Theme Ref ID=64
                if (varstyleThemeIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Theme Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Gender Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "ThemeId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }
                else
                {
                    ThemeId = varstyleThemeIdIb;
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "ThemeId",
                        Value = varstyleThemeIdIb
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }

                FieldValueInbound styleDeliveryIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Deliveries");
                var varstyleDeliveryIb = styleDeliveryIb == null || string.IsNullOrEmpty(Convert.ToString(styleDeliveryIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleDeliveryIb.Value), 76, "Genericlookup"));//Deliveries Ref Id=76
                if (varstyleDeliveryIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Delivery Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //lstStyleError.Add("\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Delivery Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now);
                    FieldValue styleDelivery = new FieldValue()
                    {
                        FieldName = "DeliveryIdList",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleDelivery);
                }
                else
                {
                    FieldValue styleDelivery = new FieldValue()
                    {
                        FieldName = "DeliveryIdList",
                        Value = varstyleDeliveryIb
                    };
                    styleInfofieldValues.Add(styleDelivery);
                }

                FieldValueInbound stylePackingIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Packing");
                var varstylePackingIdIb = stylePackingIdIb == null || string.IsNullOrEmpty(Convert.ToString(stylePackingIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(stylePackingIdIb.Value), 63).ID);//Packing Ref Id=63
                if (varstylePackingIdIb == -99999999)
                {
                    ////logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Packing Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //lstStyleError.Add("\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Packing Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now);
                    FieldValue stylePackingId = new FieldValue()
                    {
                        FieldName = "PackingId",
                        Value = null
                    };
                    styleInfofieldValues.Add(stylePackingId);
                }
                else
                {
                    FieldValue stylePackingId = new FieldValue()
                    {
                        FieldName = "PackingId",
                        Value = varstylePackingIdIb
                    };
                    styleInfofieldValues.Add(stylePackingId);
                }

                FieldValueInbound styleUOMIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UOM");
                var varstyleUOMIdIb = styleUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                if (varstyleUOMIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUOMId = new FieldValue()
                    {
                        FieldName = "UOMId",
                        Value = varstyleUOMIdIb
                    };
                    styleInfofieldValues.Add(styleUOMId);
                }

                FieldValueInbound styleCountryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "CountryofOrigin");
                var varstyleCountryIdIb = styleCountryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCountryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCountryIdIb.Value), 3).ID);//Country Ref Id=3
                if (varstyleCountryIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }
                else
                {
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryId",
                        Value = varstyleCountryIdIb
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }


                FieldValueInbound styleHtsCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "HTSCode");
                var varstyleHtsCodeIb = styleHtsCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleHtsCodeIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(styleHtsCodeIb.Value), 98).ID);//HTS Ref Id=98
                if (varstyleHtsCodeIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (HtsCode Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (HtsCode Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleHtsCode = new FieldValue()
                    {
                        FieldName = "HtsCode",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleHtsCode);
                }
                else
                {
                    FieldValue styleHtsCode = new FieldValue()
                    {
                        FieldName = "HtsCode",
                        Value = varstyleHtsCodeIb
                    };
                    styleInfofieldValues.Add(styleHtsCode);
                }

                FieldValueInbound StyleAltProductCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "AltProductCode");
                FieldValue styleAltProductCode = new FieldValue()
                {
                    FieldName = "AltCode",
                    Value = StyleAltProductCodeIb == null || string.IsNullOrEmpty(Convert.ToString(StyleAltProductCodeIb.Value)) ? null : StyleAltProductCodeIb.Value
                };
                styleInfofieldValues.Add(styleAltProductCode);


                FieldValueInbound styleCountryListIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Country");
                var varstyleCountryListIdIb = styleCountryListIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCountryListIdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleCountryListIdIb.Value), 3, "Genericlookup"));//Country Ref Id=3
                if (varstyleCountryListIdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryIdList",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }
                else
                {
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryIdList",
                        Value = varstyleCountryListIdIb
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }

                FieldValueInbound styleRegionIdListIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Region");
                var varstyleRegionIdListIb = styleRegionIdListIb == null || string.IsNullOrEmpty(Convert.ToString(styleRegionIdListIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleRegionIdListIb.Value), 49, "Genericlookup"));//Region Ref Id=49
                if (varstyleRegionIdListIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Region Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleRegionIdList = new FieldValue()
                    {
                        FieldName = "RegionIdList",
                        Value = varstyleRegionIdListIb
                    };
                    styleInfofieldValues.Add(styleRegionIdList);
                }

                FieldValueInbound styleChannelIdListIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Channel");
                var varChannelIdListIb = styleChannelIdListIb == null || string.IsNullOrEmpty(Convert.ToString(styleChannelIdListIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleChannelIdListIb.Value), 99, "Genericlookup"));//Channel Ref Id=99
                if (varChannelIdListIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Channel Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleChannelIdLisId = new FieldValue()
                    {
                        FieldName = "ChannelIdList",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleChannelIdLisId);
                }
                else
                {
                    FieldValue styleChannelIdLisId = new FieldValue()
                    {
                        FieldName = "ChannelIdList",
                        Value = varChannelIdListIb
                    };
                    styleInfofieldValues.Add(styleChannelIdLisId);
                }

                FieldValueInbound styleOpItemTempIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ItemType");
                var varOpItemTemp = styleOpItemTempIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleOpItemTempIdIb.Value)) ? null : (int?)(itemtypeMapper.GetByName(Convert.ToString(styleOpItemTempIdIb.Value)).ID);
                if (varOpItemTemp == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (ItemType Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleOpItemTempId = new FieldValue()
                    {
                        FieldName = "OpItemTempId",
                        Value = varOpItemTemp
                    };
                    styleInfofieldValues.Add(styleOpItemTempId);
                }


                FieldValueInbound styleUserDefinedField1IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField1");
                int? UserDefinedField1Id = 0;
                var varstyleUserDefinedField1IdIb = styleUserDefinedField1IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField1IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField1IdIb.Value), 72).ID);//User Defined Field 1 Ref Id=72
                if (varstyleUserDefinedField1IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleUserDefinedField1Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField1Id",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleUserDefinedField1Id);
                }
                else
                {
                    UserDefinedField1Id = varstyleUserDefinedField1IdIb;
                    FieldValue styleUserDefinedField1Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField1Id",
                        Value = varstyleUserDefinedField1IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField1Id);
                }

                FieldValueInbound styleUserDefinedField2IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField2");
                int? UserDefinedField2Id = 0;
                var varstyleUserDefinedField2IdIb = styleUserDefinedField2IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField2IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField2IdIb.Value), 73).ID);//User-Defined Field 2 Ref Id=73
                if (varstyleUserDefinedField2IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    UserDefinedField2Id=varstyleUserDefinedField2IdIb;
                    FieldValue styleUserDefinedField2Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField2Id",
                        Value = varstyleUserDefinedField2IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField2Id);
                }

                FieldValueInbound styleUserDefinedField3IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField3");
                int? UserDefinedField3Id = 0;
                var varstyleUserDefinedField3IdIb = styleUserDefinedField3IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField3IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField3IdIb.Value), 74).ID);//User-Defined Field 3 Ref Id=74
                if (varstyleUserDefinedField3IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                 {
                    UserDefinedField3Id=varstyleUserDefinedField3IdIb;
                    FieldValue styleUserDefinedField3Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField3Id",
                        Value = varstyleUserDefinedField3IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField3Id);
                }

                FieldValueInbound styleUserDefinedField4IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField4");
                var varstyleUserDefinedField4IdIb = styleUserDefinedField4IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField4IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField4IdIb.Value), 97).ID);//User-Defined Field 4 Ref Id=97
                if (varstyleUserDefinedField4IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField4Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField4Id",
                        Value = varstyleUserDefinedField4IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField4Id);
                }

                //New Code Added by Vinay 17082023
                FieldValueInbound styleUserDefinedField5IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField5");
                var varstyleUserDefinedField5IdIb = styleUserDefinedField5IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField5IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField5IdIb.Value), 232).ID);//User-Defined Field 5 Ref Id=232
                if (varstyleUserDefinedField5IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField5 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField5Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField5Id",
                        Value = varstyleUserDefinedField5IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField5Id);
                }

                FieldValueInbound styleUserDefinedField6IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField6");
                var varstyleUserDefinedField6IdIb = styleUserDefinedField6IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField6IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField6IdIb.Value), 233).ID);//User-Defined Field 6 Ref Id=233
                if (varstyleUserDefinedField6IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField6 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField6Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField6Id",
                        Value = varstyleUserDefinedField6IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField6Id);
                }

                FieldValueInbound styleUserDefinedField7IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField7");
                var varstyleUserDefinedField7IdIb = styleUserDefinedField7IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField7IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField7IdIb.Value), 234).ID);//User-Defined Field 7 Ref Id=234
                if (varstyleUserDefinedField7IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField7 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField7Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField7Id",
                        Value = varstyleUserDefinedField7IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField7Id);
                }
                //End code by Vinay 17082023

                FieldValueInbound styleUserDefinedField8IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField8");
                var varstyleUserDefinedField8IdIb = styleUserDefinedField8IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField8IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField8IdIb.Value), 191).ID);//User-Defined Field 8 Ref Id=191
                if (varstyleUserDefinedField8IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField8 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField8Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField8Ids",
                        Value = varstyleUserDefinedField8IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField8Id);
                }

                FieldValueInbound styleUserDefinedField9IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField9");
                var varstyleUserDefinedField9IdIb = styleUserDefinedField9IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField9IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField9IdIb.Value), 192, "Genericlookup"));//User-Defined Field 9 Ref Id=192
                if (varstyleUserDefinedField9IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField9 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField9Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField9Ids",
                        Value = varstyleUserDefinedField9IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField9Id);
                }

                FieldValueInbound styleUserDefinedField10IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField10");
                var varstyleUserDefinedField10IdIb = styleUserDefinedField10IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField10IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField10IdIb.Value), 193, "Genericlookup"));//User-Defined Field 10 Ref Id=193
                if (varstyleUserDefinedField10IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField10 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField10Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField10Ids",
                        Value = varstyleUserDefinedField10IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField10Id);
                }

                FieldValueInbound styleUserDefinedField11IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField11");
                var varstyleUserDefinedField11IdIb = styleUserDefinedField11IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField11IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField11IdIb.Value), 194, "Genericlookup"));//User-Defined Field 11 Ref Id=194
                if (varstyleUserDefinedField11IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField11 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField11Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField11Ids",
                        Value = varstyleUserDefinedField11IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField11Id);
                }

                FieldValueInbound styleUserDefinedField12IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField12");
                var varstyleUserDefinedField12IdIb = styleUserDefinedField12IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField12IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField12IdIb.Value), 195, "Genericlookup"));//User-Defined Field 12 Ref Id=195
                if (varstyleUserDefinedField12IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField12 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField12Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField12Ids",
                        Value = varstyleUserDefinedField12IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField12Id);
                }

                FieldValueInbound styleUserDefinedField13IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField13");
                var varstyleUserDefinedField13IdIb = styleUserDefinedField13IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField13IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField13IdIb.Value), 196, "Genericlookup"));//User-Defined Field 13 Ref Id=196
                if (varstyleUserDefinedField13IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField13 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField13Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField13Ids",
                        Value = varstyleUserDefinedField13IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField13Id);
                }

                FieldValueInbound styleMarketField1IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField1");
                var varstyleMarketField1IdIb = styleMarketField1IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField1IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleMarketField1IdIb.Value), 100, "Genericlookup"));//Market Field 1 Ref Id=100
                if (varstyleMarketField1IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField1Id = new FieldValue()
                    {
                        FieldName = "MarketField1IdList",
                        Value = varstyleMarketField1IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField1Id);
                }


                FieldValueInbound styleMarketField2IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField2");
                var varstyleMarketField2IdIb = styleMarketField2IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField2IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleMarketField2IdIb.Value), 101, "Genericlookup"));//Market Field 2 Ref Id=101
                if (varstyleMarketField2IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField2Id = new FieldValue()
                    {
                        FieldName = "MarketField2IdList",
                        Value = varstyleMarketField2IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField2Id);
                }

                FieldValueInbound styleMarketField3IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField3");
                var varstyleMarketField3IdIb = styleMarketField3IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField3IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleMarketField3IdIb.Value), 102).ID);//Market Field 3 Ref Id=102
                if (varstyleMarketField3IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField3Id = new FieldValue()
                    {
                        FieldName = "MarketField3Id",
                        Value = varstyleMarketField3IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField3Id);
                }

                FieldValueInbound styleMarketField4IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField4");
                var varstyleMarketField4IdIb = styleMarketField4IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField4IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleMarketField4IdIb.Value), 103).ID);//Market Field 4 Ref Id=103
                if (varstyleMarketField4IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField4Id = new FieldValue()
                    {
                        FieldName = "MarketField4Id",
                        Value = varstyleMarketField4IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField4Id);
                }

                FieldValueInbound styleMarketField5IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField5");
                var varstyleMarketField5IdIb = styleMarketField5IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField5IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleMarketField5IdIb.Value), 104).ID);//Market Field 5 Ref Id=104
                if (varstyleMarketField5IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 5 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField5Id = new FieldValue()
                    {
                        FieldName = "MarketField5Id",
                        Value = varstyleMarketField5IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField5Id);  
                }

                FieldValueInbound styleFreeField1Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField1");
                FieldValue styleFreeField1 = new FieldValue()
                {
                    FieldName = "FreeField1",
                    Value = styleFreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField1Ib.Value)) ? null : styleFreeField1Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField1);

                FieldValueInbound styleFreeField2Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField2");
                FieldValue styleFreeField2 = new FieldValue()
                {
                    FieldName = "FreeField2",
                    Value = styleFreeField2Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField2Ib.Value)) ? null : styleFreeField2Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField2);

                FieldValueInbound styleFreeField3Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField3");
                FieldValue styleFreeField3 = new FieldValue()
                {
                    FieldName = "FreeField3",
                    Value = styleFreeField3Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField3Ib.Value)) ? null : styleFreeField3Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField3);

                FieldValueInbound styleFreeField4Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField4");
                FieldValue styleFreeField4 = new FieldValue()
                {
                    FieldName = "FreeField4",
                    Value = styleFreeField4Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField4Ib.Value)) ? null : styleFreeField4Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField4);

                FieldValueInbound styleFreeField5Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField5");
                FieldValue styleFreeField5 = new FieldValue()
                {
                    FieldName = "FreeField5",
                    Value = styleFreeField5Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField5Ib.Value)) ? null : styleFreeField5Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField5);


                FieldValueInbound styleDescriptionIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Description");
                if (styleDescriptionIb == null || string.IsNullOrEmpty(Convert.ToString(styleDescriptionIb.Value)))
                {
                    FieldValue styleDescription = new FieldValue()
                    {
                        FieldName = "Description",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleDescription);
                }
                else
                {
                    FieldValue styleDescription = new FieldValue()
                    {
                        FieldName = "Description",
                        Value = Convert.ToString(styleDescriptionIb.Value)

                    };
                    styleInfofieldValues.Add(styleDescription);
                }

                FieldValueInbound styleIsSeasonManagedIb = styleInfofieldValuesjson.Find(p => p.FieldName == "SeasonManaged");
                if (styleIsSeasonManagedIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsSeasonManagedIb.Value)))
                {
                    FieldValue styleIsSeasonManaged = new FieldValue()
                    {
                        FieldName = "IsSeasonManaged",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsSeasonManaged);
                }
                //else if (Convert.ToString(styleIsSeasonManagedIb.Value) == Convert.ToString(0))
                else if (Convert.ToString(styleIsSeasonManagedIb.Value).ToUpper() == "NO")
                {
                    FieldValue styleIsSeasonManaged = new FieldValue()
                    {
                        FieldName = "IsSeasonManaged",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsSeasonManaged);

                }
                //else if (Convert.ToString(styleIsSeasonManagedIb.Value) == Convert.ToString(1)).ToUpper() == "NO"
                else if (Convert.ToString(styleIsSeasonManagedIb.Value).ToUpper() == "YES")
                {
                    FieldValue styleIsSeasonManaged = new FieldValue()
                    {
                        FieldName = "IsSeasonManaged",
                        Value = true
                    };
                    styleInfofieldValues.Add(styleIsSeasonManaged);
                }
                else
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SeasonManaged in overview section should be YES or NO)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleIsSeasonManaged = new FieldValue()
                    {
                        FieldName = "IsSeasonManaged",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsSeasonManaged);
                }

                FieldValueInbound styleIsNormalIb = styleInfofieldValuesjson.Find(p => p.FieldName == "DiscreteItem");
                if (styleIsNormalIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsNormalIb.Value)))
                {
                    FieldValue styleIsNormal = new FieldValue()
                    {
                        FieldName = "IsNormal",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsNormal);
                }
                else if (Convert.ToString(styleIsNormalIb.Value).ToUpper() == "NO")
                {
                    FieldValue styleIsNormal = new FieldValue()
                    {
                        FieldName = "IsNormal",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsNormal);
                }
                else if (Convert.ToString(styleIsNormalIb.Value).ToUpper() == "YES")
                {
                    FieldValue styleIsNormal = new FieldValue()
                    {
                        FieldName = "IsNormal",
                        Value = true
                    };
                    styleInfofieldValues.Add(styleIsNormal);
                }
                else
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (IsNormal in overview section should be YES or NO)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleIsNormal = new FieldValue()
                    {
                        FieldName = "IsNormal",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsNormal);
                }

                //FieldValueInbound styleCarryOverIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Carryover");
                //var varstyleCarryOverIb = styleCarryOverIb == null || string.IsNullOrEmpty(Convert.ToString(styleCarryOverIb.Value)) || (Convert.ToBoolean(styleCarryOverIb.Value) != true || false) ? null : styleCarryOverIb.Value;
                //FieldValue styleCarryOver = new FieldValue()
                //{
                //    FieldName = "CarryOver",
                //    Value = varstyleCarryOverIb
                //};
                //styleInfofieldValues.Add(styleCarryOver);
                FieldValueInbound styleCarryOverIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Carryover");
                if (styleCarryOverIb.Value == null || string.IsNullOrEmpty(Convert.ToString(styleCarryOverIb.Value)))
                {
                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }
                else if (Convert.ToString(styleCarryOverIb.Value).ToUpper() == "NO")
                {
                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }
                else if (Convert.ToString(styleCarryOverIb.Value).ToUpper() == "YES")
                {
                    //string iscarryover = Convert.ToString(styleCarryOverIb.Value);

                    //StyleCarryOverRequestPayload stylecarryover = new StyleCarryOverRequestPayload();
                    //var carryover = stylecarryover.StylecarryOverData(filename, filecontents, iscarryover);

                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = true
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }
                else
                {
                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }



                FieldValueInbound styleIsCostingSyncedIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Mapvaluefromcosting");
                if (styleIsCostingSyncedIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsCostingSyncedIb.Value)))
                {
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }
                else if (Convert.ToString(styleIsCostingSyncedIb.Value).ToUpper() == "NO")
                {
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }
                else if (Convert.ToString(styleIsCostingSyncedIb.Value).ToUpper() == "YES")
                {
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = true
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }
                else
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (IsCostingSynced in overview section should be YES or NO)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }

                FieldValueInbound NumericValue1Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "NumericValue1");
                if (NumericValue1Ib == null || string.IsNullOrEmpty(Convert.ToString(NumericValue1Ib.Value)))
                {
                    FieldValue fvNumericValue1 = new FieldValue()
                    {
                        FieldName = "NumericValue1",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(fvNumericValue1);
                }
                else
                {
                    //  isNumInt = Int32.TryParse(Convert.ToString(NumericValue1Ib), out num);
                    isNum = Double.TryParse(Convert.ToString(NumericValue1Ib.Value), out num1);
                    if (!isNum || (Convert.ToDouble(NumericValue1Ib.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (NumericValue1 should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvNumericValue1 = new FieldValue()
                        {
                            FieldName = "NumericValue1",
                            Value = Convert.ToDouble(NumericValue1Ib.Value)
                        };
                        styleInfofieldValues.Add(fvNumericValue1);

                    }
                }

                FieldValueInbound NumericValue2Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "NumericValue2");
                if (NumericValue2Ib == null || string.IsNullOrEmpty(Convert.ToString(NumericValue2Ib.Value)))
                {
                    FieldValue fvNumericValue2 = new FieldValue()
                    {
                        FieldName = "NumericValue2",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(fvNumericValue2);
                }
                else
                {
                    //isNumInt = int.TryParse(Convert.ToString(NumericValue2Ib), out num);
                    isNum = Double.TryParse(Convert.ToString(NumericValue2Ib.Value), out num1);
                    if (!isNum || (Convert.ToDouble(NumericValue2Ib.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (NumericValue2 should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvNumericValue2 = new FieldValue()
                        {
                            FieldName = "NumericValue2",
                            Value = Convert.ToDouble(NumericValue2Ib.Value)
                        };
                        styleInfofieldValues.Add(fvNumericValue2);
                    }
                }

                //FieldValueInbound styleStylePatternNumberIb = styleInfofieldValuesjson.Find(p => p.FieldName == "StylePatternNumber");
                //if (styleStylePatternNumberIb == null || styleStylePatternNumberIb.Value)
                //{

                //}
                //if (styleStylePatternNumberIb.Value.ToString().Length > 50)
                //{

                //}
                //else
                //{
                //    FieldValue styleStylePatternNumber = new FieldValue()
                //    {
                //        FieldName = "StylePatternNumber",
                //        Value = 
                //    };
                //    styleInfofieldValues.Add(styleStylePatternNumber);
                //}
                

                //FieldValueInbound stylePatternSpecNumberIb = styleInfofieldValuesjson.Find(p => p.FieldName == "PatternSpec#");
                //FieldValue stylePatternSpecNumber = new FieldValue()
                //{
                //    FieldName = "PatternSpecNumber",
                //    Value = stylePatternSpecNumberIb == null || string.IsNullOrEmpty(Convert.ToString(stylePatternSpecNumberIb.Value)) ? null : stylePatternSpecNumberIb.Value
                //};
                //styleInfofieldValues.Add(stylePatternSpecNumber);

                //FieldValueInbound styleMarketSpecNumberIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarkerSpec#");
                //FieldValue styleMarketSpecNumber = new FieldValue()
                //{
                //    FieldName = "MarketSpecNumber",
                //    Value = styleMarketSpecNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketSpecNumberIb.Value)) ? null : styleMarketSpecNumberIb.Value
                //};
                //styleInfofieldValues.Add(styleMarketSpecNumber);

                FieldValueInbound styleDesignerIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Designer");
                var varDesigner = styleDesignerIb == null || string.IsNullOrEmpty(Convert.ToString(styleDesignerIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleDesignerIb.Value)).ID;
                if (varDesigner == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Designer Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue Designer = new FieldValue()
                    {
                        FieldName = "Designer",
                        Value = null
                    };
                    styleInfofieldValues.Add(Designer);
                }
                else
                {
                    FieldValue Designer = new FieldValue()
                    {
                        FieldName = "Designer",
                        Value = varDesigner
                    };
                    styleInfofieldValues.Add(Designer);
                }

                FieldValueInbound styleMaterialCoordinatorIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MaterialCoordinator");
                var varMaterialCoordinator = styleMaterialCoordinatorIb == null || string.IsNullOrEmpty(Convert.ToString(styleMaterialCoordinatorIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleMaterialCoordinatorIb.Value)).ID;
                if (varMaterialCoordinator == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (MaterialCoordinator Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue MaterialCoordinator = new FieldValue()
                    {
                        FieldName = "MaterialCoordinator",
                        Value = null
                    };
                    styleInfofieldValues.Add(MaterialCoordinator);
                }
                else
                {
                    FieldValue MaterialCoordinator = new FieldValue()
                    {
                        FieldName = "MaterialCoordinator",
                        Value = varMaterialCoordinator
                    };
                    styleInfofieldValues.Add(MaterialCoordinator);
                }

                FieldValueInbound styleTechDesignerIb = styleInfofieldValuesjson.Find(p => p.FieldName == "TechnicalDesigner");
                var varTechDesigner = styleTechDesignerIb == null || string.IsNullOrEmpty(Convert.ToString(styleTechDesignerIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleTechDesignerIb.Value)).ID;
                if (varTechDesigner == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (TechnicalDesigner Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue TechDesigner = new FieldValue()
                    {
                        FieldName = "TechDesigner",
                        Value = null
                    };
                    styleInfofieldValues.Add(TechDesigner);
                }
                else
                {
                    FieldValue TechDesigner = new FieldValue()
                    {
                        FieldName = "TechDesigner",
                        Value = varTechDesigner
                    };
                    styleInfofieldValues.Add(TechDesigner);
                }

                FieldValueInbound styleTrimSpecialistIb = styleInfofieldValuesjson.Find(p => p.FieldName == "TrimSpecialist");
                var varTrimSpecialist = styleTrimSpecialistIb == null || string.IsNullOrEmpty(Convert.ToString(styleTrimSpecialistIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleTrimSpecialistIb.Value)).ID;
                if (varTrimSpecialist == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (TrimSpecialist Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue TrimSpecialist = new FieldValue()
                    {
                        FieldName = "TrimSpecialist",
                        Value = varTrimSpecialist
                    };
                    styleInfofieldValues.Add(TrimSpecialist);
                }

                FieldValueInbound styleProdSpecialistIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ProductSpecialist");
                var varProdSpecialist = styleProdSpecialistIb == null || string.IsNullOrEmpty(Convert.ToString(styleProdSpecialistIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleProdSpecialistIb.Value)).ID;
                if (varProdSpecialist == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (ProductSpecialist Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue ProdSpecialist = new FieldValue()
                    {
                        FieldName = "ProdSpecialist",
                        Value = varProdSpecialist
                    };
                    styleInfofieldValues.Add(ProdSpecialist);
                }

                FieldValueInbound styleMerchandiserIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Merchandiser/Buyer");
                var varMerchandiser = styleMerchandiserIb == null || string.IsNullOrEmpty(Convert.ToString(styleMerchandiserIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleMerchandiserIb.Value)).ID;
                if (varMerchandiser == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Merchandiser/Buyer Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue Merchandiser = new FieldValue()
                    {
                        FieldName = "Merchandiser",
                        Value = varMerchandiser
                    };
                    styleInfofieldValues.Add(Merchandiser);
                }

                FieldValueInbound styleResponsibleIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Responsible");
                var varResponsible = styleResponsibleIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleResponsibleIdIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleResponsibleIdIb.Value)).ID;
                if (varResponsible == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Responsible Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue ResponsibleId = new FieldValue()
                    {
                        FieldName = "ResponsibleId",
                        Value = varResponsible
                    };
                    styleInfofieldValues.Add(ResponsibleId);
                }

                FieldValueInbound styleCreateByIb = styleInfofieldValuesjson.Find(p => p.FieldName == "CreatedBy");
                var varstyleCreateBy = styleCreateByIb == null || string.IsNullOrEmpty(Convert.ToString(styleCreateByIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleCreateByIb.Value)).ID;
                if (varstyleCreateBy == Convert.ToInt32(-99999999) || varstyleCreateBy == null)
                {
                    FieldValue styleCreateId = new FieldValue()
                    {
                        FieldName = "CreateId",
                        Value = userId
                    };
                    styleInfofieldValues.Add(styleCreateId);
                }
                else
                {
                    FieldValue styleCreateId = new FieldValue()
                    {
                        FieldName = "CreateId",
                        Value = varstyleCreateBy
                    };
                    styleInfofieldValues.Add(styleCreateId);
                }

                //FieldValueInbound styleModifiedByIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ModifiedBy");
                //var varstyleModifiedBy = styleModifiedByIb == null || string.IsNullOrEmpty(Convert.ToString(styleModifiedByIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleModifiedByIb.Value)).ID;
                //if (varstyleModifiedBy == Convert.ToInt32(-99999999) || varstyleModifiedBy == null)
                //{
                //    FieldValue styleCreateId = new FieldValue()
                //    {
                //        FieldName = "ModifyId",
                //        Value = userId
                //    };
                //    styleInfofieldValues.Add(styleCreateId);
                //}
                //else
                //{
                //    FieldValue styleCreateId = new FieldValue()
                //    {
                //        FieldName = "ModifyId",
                //        Value = varstyleModifiedBy
                //    };
                //    styleInfofieldValues.Add(styleCreateId);
                //}

                FieldValueInbound QuantityIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Quantity");
                if (QuantityIb == null || string.IsNullOrEmpty(Convert.ToString(QuantityIb.Value)))
                {
                    FieldValue Quantity = new FieldValue()
                    {
                        FieldName = "Quantity",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(Quantity);
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(QuantityIb.Value), out num1);
                    if (!isNum)
                    {
                        //logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Quantity should  be numeric). " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue Quantity = new FieldValue()
                        {
                            FieldName = "Quantity",
                            Value = QuantityIb.Value
                        };
                        styleInfofieldValues.Add(Quantity);
                    }
                }

                DateTimeFormatInfo dateFormat = new DateTimeFormatInfo();
                DateTime date1 = DateTime.MinValue;
                FieldValueInbound Date3Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "Date3");
                if (Date3Ib == null || string.IsNullOrEmpty(Convert.ToString(Date3Ib.Value)))
                {
                    FieldValue Date3 = new FieldValue()
                    {
                        FieldName = "Date3",
                        Value = null
                    };
                    styleInfofieldValues.Add(Date3);
                }
                else
                {
                    if (DateTime.TryParseExact(Convert.ToString(Date3Ib.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue Date3 = new FieldValue()
                        {
                            FieldName = "Date3",
                            Value = Date3Ib.Value
                        };
                        styleInfofieldValues.Add(Date3);
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Date3 is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }

                FieldValueInbound ExFactoryDateIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Ex-factoryDate");
                if (ExFactoryDateIb == null || string.IsNullOrEmpty(Convert.ToString(ExFactoryDateIb.Value)))
                {
                    FieldValue ExFactoryDate = new FieldValue()
                    {
                        FieldName = "ExFactoryDate",
                        Value = null
                    };
                    styleInfofieldValues.Add(ExFactoryDate);
                }
                else
                {
                    if (DateTime.TryParseExact(Convert.ToString(ExFactoryDateIb.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue ExFactoryDate = new FieldValue()
                        {
                            FieldName = "ExFactoryDate",
                            Value = ExFactoryDateIb.Value
                        };
                        styleInfofieldValues.Add(ExFactoryDate);
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Ex-factoryDate is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }

                FieldValueInbound Date4Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "Date4");
                if (Date4Ib == null || string.IsNullOrEmpty(Convert.ToString(Date4Ib.Value)))
                {
                    FieldValue Date4 = new FieldValue()
                    {
                        FieldName = "Date4",
                        Value = null
                    };
                    styleInfofieldValues.Add(Date4);
                }
                else
                {
                    if (DateTime.TryParseExact(Convert.ToString(Date4Ib.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                    {
                        FieldValue Date4 = new FieldValue()
                        {
                            FieldName = "Date4",
                            Value = Date4Ib.Value
                        };
                        styleInfofieldValues.Add(Date4);
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Date4 is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                }

                FieldValueInbound RetailInStoreDateIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailIn-Storedate");
                if (RetailInStoreDateIb == null || string.IsNullOrEmpty(Convert.ToString(RetailInStoreDateIb.Value)) || Convert.ToString(RetailInStoreDateIb.Value) == "0")
                {
                    FieldValue RetailInStoreDate = new FieldValue()
                    {
                        FieldName = "RetailInStoreDate",
                        Value = null
                    };
                    styleInfofieldValues.Add(RetailInStoreDate);
                }
                else
                {
                    ////if (DateTime.TryParseExact(Convert.ToString(RetailInStoreDateIb.Value), "MM/dd/yyyy", dateFormat1, DateTimeStyles.AllowWhiteSpaces, out date))
                    ////{
                    DateTime dtTime = Convert.ToDateTime(RetailInStoreDateIb.Value, System.Globalization.CultureInfo.InvariantCulture);
                    FieldValue RetailInStoreDate = new FieldValue()
                    {
                        FieldName = "RetailInStoreDate",
                        Value = dtTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                        //Value = Convert.ToDateTime(RetailInStoreDateIb.Value).ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                        //Value = RetailInStoreDateIb.Value
                    };
                    styleInfofieldValues.Add(RetailInStoreDate);
                    ////}
                    ////else
                    ////{
                    ////    logflag = 1;
                    ////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailIn-Storedate is incorrect). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    ////}
                }


                #region supplier section
                FieldValueInbound StyleWholeSalePriceMarginIb = styleInfofieldValuesjson.Find(p => p.FieldName == "WholeSalePriceMargin");
                if (StyleWholeSalePriceMarginIb == null || string.IsNullOrEmpty(Convert.ToString(StyleWholeSalePriceMarginIb.Value)))
                {
                    FieldValue WholeSalePriceMargin = new FieldValue()
                    {
                        FieldName = "WholeSalePriceMargin",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(WholeSalePriceMargin);
                }
                else
                {
                    // isNumInt = Int32.TryParse(Convert.ToString(StyleWholeSalePriceMarginIb.Value), out num);
                    isNum = Double.TryParse(Convert.ToString(StyleWholeSalePriceMarginIb.Value), out num1);
                    if (!isNum || (Convert.ToDouble(StyleWholeSalePriceMarginIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "  (WholeSalePriceMargin should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        if (Convert.ToDouble(StyleWholeSalePriceMarginIb.Value).ToString().Length > 5)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "  (WholeSalePriceMargin should be Numeric and should be less than 3 digit)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {

                            FieldValue WholeSalePriceMargin = new FieldValue()
                            {
                                FieldName = "WholeSalePriceMargin",
                                Value = Convert.ToDouble(StyleWholeSalePriceMarginIb.Value)
                            };
                            styleInfofieldValues.Add(WholeSalePriceMargin);
                        }
                    }
                }

                FieldValueInbound StyleWholeSalePriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "WholesalePrice");
                if (StyleWholeSalePriceIb == null || string.IsNullOrEmpty(Convert.ToString(StyleWholeSalePriceIb.Value)))
                {
                    FieldValue WholeSalePrice = new FieldValue()
                    {
                        FieldName = "WholeSalePrice",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(WholeSalePrice);
                }
                else
                {
                    //isNumInt = Int32.TryParse(Convert.ToString(StyleWholeSalePriceIb.Value), out num);
                    isNum = Double.TryParse(Convert.ToString(StyleWholeSalePriceIb.Value), out num1);
                    if (!isNum || (Convert.ToDouble(StyleWholeSalePriceIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (WholeSalePrice should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue WholeSalePrice = new FieldValue()
                        {
                            FieldName = "WholeSalePrice",
                            Value = Convert.ToDouble(StyleWholeSalePriceIb.Value)
                        };
                        styleInfofieldValues.Add(WholeSalePrice);

                    }
                }

                FieldValueInbound styleWholeSalePriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "WholesalePriceCurrency");
                var varstyleWholeSalePriceCurrencyId = styleWholeSalePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleWholeSalePriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(styleWholeSalePriceCurrencyIdIb.Value)).ID);
                if (varstyleWholeSalePriceCurrencyId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (WholeSalePriceCurrency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleWholeSalePriceCurrencyId = new FieldValue()
                    {
                        FieldName = "WholeSalePriceCurrencyId",
                        Value = varstyleWholeSalePriceCurrencyId
                    };
                    styleInfofieldValues.Add(styleWholeSalePriceCurrencyId);
                }

                FieldValueInbound styleRetailPriceMarginIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPriceMargin");
                if (styleRetailPriceMarginIb == null || string.IsNullOrEmpty(Convert.ToString(styleRetailPriceMarginIb.Value)))
                {
                    FieldValue RetailPriceMargin = new FieldValue()
                    {
                        FieldName = "RetailPriceMargin",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(RetailPriceMargin);
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(styleRetailPriceMarginIb.Value), out num1);
                    //isNumInt = Int32.TryParse(Convert.ToString(styleRetailPriceMarginIb.Value), out num);
                    if (!isNum || (Convert.ToDouble(styleRetailPriceMarginIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPriceMargin should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        if (Convert.ToDouble(styleRetailPriceMarginIb.Value).ToString().Length > 5)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPriceMargin should be Numeric and should be less than 3 digit)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue RetailPriceMargin = new FieldValue()
                            {
                                FieldName = "RetailPriceMargin",
                                Value = Convert.ToDouble(styleRetailPriceMarginIb.Value)
                            };
                            styleInfofieldValues.Add(RetailPriceMargin);
                        }
                    }
                }


                FieldValueInbound StyleRetailPriceMarginIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPriceMargin");
                FieldValue styleRetailPriceMargin = new FieldValue()
                {
                    FieldName = "RetailPriceMargin",
                    Value = string.IsNullOrEmpty(Convert.ToString(StyleRetailPriceMarginIb.Value)) ? null : StyleRetailPriceMarginIb.Value
                };
                styleInfofieldValues.Add(styleRetailPriceMargin);


                FieldValueInbound StyleRetailPriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPrice");
                if (StyleRetailPriceIb == null || string.IsNullOrEmpty(Convert.ToString(StyleRetailPriceIb.Value)))
                {
                    FieldValue RetailPrice = new FieldValue()
                    {
                        FieldName = "RetailPrice",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(RetailPrice);
                }
                else
                {
                    //isNumInt = Int32.TryParse(Convert.ToString(StyleRetailPriceIb.Value), out num);
                    isNum = Double.TryParse(Convert.ToString(StyleRetailPriceIb.Value), out num1);
                    if (!isNum || (Convert.ToDouble(StyleRetailPriceIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPrice should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue RetailPrice = new FieldValue()
                        {
                            FieldName = "RetailPrice",
                            Value = Convert.ToDouble(StyleRetailPriceIb.Value)
                        };
                        styleInfofieldValues.Add(RetailPrice);
                    }
                }


                FieldValueInbound styleRetailPriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPricecurrency");
                var varstyleRetailPriceCurrencyId = styleRetailPriceCurrencyIdIb.Value == null || string.IsNullOrEmpty(Convert.ToString(styleRetailPriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(styleRetailPriceCurrencyIdIb.Value)).ID);
                if (varstyleRetailPriceCurrencyId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPriceCurrency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleRetailPriceCurrencyId = new FieldValue()
                    {
                        FieldName = "RetailPriceCurrencyId",
                        Value = varstyleRetailPriceCurrencyId
                    };
                    styleInfofieldValues.Add(styleRetailPriceCurrencyId);
                }

                #region supplier update code
                ////////FieldValueInbound styleIsSetAsMainSupplierIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MainMaterial");
                ////////if (styleIsSetAsMainSupplierIb.Value == null || string.IsNullOrEmpty(Convert.ToString(styleIsSetAsMainSupplierIb.Value)))
                ////////{
                ////////    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "IsSetAsMainSupplier",
                ////////        Value = null
                ////////    };
                ////////    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                ////////}
                ////////else if (Convert.ToString(styleIsSetAsMainSupplierIb.Value).ToUpper() == "NO")
                ////////{
                ////////    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "IsSetAsMainSupplier",
                ////////        Value = false
                ////////    };
                ////////    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                ////////}
                ////////else if (Convert.ToString(styleIsSetAsMainSupplierIb.Value).ToUpper() == "YES")
                ////////{
                ////////    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "IsSetAsMainSupplier",
                ////////        Value = true

                ////////    };
                ////////    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                ////////}
                ////////else
                ////////{
                ////////    logflag = 1;
                ////////    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "(Main Material in overview section should be YES or NO)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                ////////    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "IsSetAsMainSupplier",
                ////////        Value = false
                ////////    };
                ////////    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                ////////}


                ////////FieldValueInbound styleSupplierId = styleInfofieldValuesjson.Find(p => p.FieldName == "MainMaterialSupplier");
                /////////* Change by Rajesh  Date:01/04/2020 */
                ////////if (styleSupplierId == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierId.Value)))
                ////////{
                ////////    FieldValue styleSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "SupplierId",
                ////////        Value = null
                ////////    };
                ////////    styleInfofieldValues.Add(styleSupplier);
                ////////}
                ////////else
                ////////{
                ////////    //var stylesupplierID1 = (suppliername.GetByName(Convert.ToString(styleSupplierId.Value)).Code);
                ////////    var stylesupplierID1 = (suppliername.GetByName(Convert.ToString(styleSupplierId.Value)).Code);
                ////////    if (stylesupplierID1 == Convert.ToString(-99999999))
                ////////    {
                ////////        logflag = 1;
                ////////        // System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style import successfully, Error while saving supplier information in overview (Supplier Code is invalid). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                ////////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "Error while saving supplier information in overview (Supplier Code is invalid). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                ////////        lstStyleError.Add("\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "Error while saving supplier information in overview (Supplier Code is invalid). " + "Time:-" + System.DateTime.Now);
                ////////        FieldValue styleSupplier = new FieldValue()
                ////////        {
                ////////            FieldName = "SupplierId",
                ////////            Value = null
                ////////        };
                ////////        styleInfofieldValues.Add(styleSupplier);
                ////////    }
                ////////}


                ////////object IsMainValue = styleInfofieldValues.Find(p => p.FieldName == "IsSetAsMainSupplier").Value;
                ////////if (Convert.ToBoolean(IsMainValue) == true)
                ////////{

                ////////    FieldValue styleSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "SupplierId",
                ////////        //Value = Convert.ToString(supMapper.GetSupplierIdbyCode(Convert.ToString(styleSupplierId.Value)).ID)
                ////////        Value = Convert.ToString(supMapper.GetSupplierIdbyName(Convert.ToString(styleSupplierId.Value)).ID)
                ////////    };
                ////////    styleInfofieldValues.Add(styleSupplier);
                ////////}
                ////////else
                ////////{
                ////////    FieldValue styleSupplier = new FieldValue()
                ////////    {
                ////////        FieldName = "SupplierId",
                ////////        Value = null
                ////////    };
                ////////    styleInfofieldValues.Add(styleSupplier);

                ////////}
                #endregion Supplier

                #endregion

                #region Main Material Infor
                //FieldValueInbound styleProductMaterialStatusIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ProductMaterialStatus");
                //var varstyleProductMaterialStatusIb = styleProductMaterialStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleProductMaterialStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleProductMaterialStatusIb.Value), "Workflow Status").ID);
                //if (varstyleProductMaterialStatusIb == -99999999)
                //{
                //    logflag = 1;
                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (ProductMaterialStatus Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //}
                //else
                //{
                //    FieldValue styleProductMaterialStatusId = new FieldValue()
                //    {
                //        FieldName = "ProductMaterialStatus",
                //        Value = varstyleProductMaterialStatusIb
                //    };
                //    styleInfofieldValues.Add(styleProductMaterialStatusId);
                //}






                #endregion

                #endregion Over

                SubEntityInbound StyleExtendedFields = Inbound.StyleInboundInfo.subEntities.Find(p => p.SubEntity == "StyleExtendedFields");
                if (StyleExtendedFields != null || !string.IsNullOrEmpty(Convert.ToString(StyleExtendedFields)))
                {
                    //DateTimeFormatInfo dateFormat = new DateTimeFormatInfo();
                    //DateTime date1 = DateTime.MinValue;

                    string ExtendedFieldData = File.ReadAllText(ExtendedFieldJson);
                    ExendedFieldsRequestRoot extendedFieldsJSON = JsonConvert.DeserializeObject<ExendedFieldsRequestRoot>(ExtendedFieldData);
                    List<FieldList> styleInfofieldSubEntity_Code = new List<FieldList>();
                    styleInfofieldSubEntity_Code = extendedFieldsJSON.ExtendedFieldList;
                    List<string> styleInfoSubentitiesFieldvalues = new List<string>();
                    foreach (var Exist_Name in styleInfofieldSubEntity_Code)
                    {
                        styleInfoSubentitiesFieldvalues.Add(Exist_Name.XMLELEMENTNAME);
                    }
                    foreach (var ext in styleInfoSubentitiesFieldvalues)
                    {
                        var apifieldname = styleInfofieldSubEntity_Code.Where(x => x.XMLELEMENTNAME == ext).Select(x => x.APIFIELDNAME).FirstOrDefault();
                        var fieldsstyle = StyleExtendedFields.FieldValues.Select(x => x.FieldName).ToList();
                        if (fieldsstyle.Contains(ext))
                        {
                            FieldValueInbound fvMainextendedIb = StyleExtendedFields.FieldValues.Find(p => p.FieldName == ext);
                            var FieldType = styleInfofieldSubEntity_Code.Where(x => x.APIFIELDNAME == apifieldname).Select(x => x.FIELDTYPE).FirstOrDefault();
                            if (FieldType.ToUpper() == "Text".ToUpper())
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = apifieldname,
                                    Value = fvMainextendedIb.Value
                                };
                                styleInfofieldValues.Add(fvMainExtended);
                            }
                            else if (FieldType.ToUpper() == "Number".ToUpper())
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = apifieldname,
                                    Value = fvMainextendedIb.Value
                                };
                                styleInfofieldValues.Add(fvMainExtended);
                            }
                            else if (FieldType.ToUpper() == "Date".ToUpper())
                            {
                                if (fvMainextendedIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainextendedIb)))
                                {
                                    FieldValue fvMainExtended = new FieldValue()
                                    {
                                        FieldName = apifieldname,
                                        Value = null
                                    };
                                    styleInfofieldValues.Add(fvMainExtended);
                                }
                                else
                                {
                                    if (DateTime.TryParseExact(Convert.ToString(fvMainextendedIb.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                                    {
                                        FieldValue fvExtended = new FieldValue()
                                        {
                                            FieldName = apifieldname,
                                            Value = fvMainextendedIb.Value
                                        };
                                        styleInfofieldValues.Add(fvExtended);
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "( Time extended field format is incorrect )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        var check_val = Extendedfield.GetByName((Convert.ToString(m)), apifieldname);
                                        if (check_val != 0)
                                        {
                                            extdrd.Add(check_val);
                                        }
                                    }
                                    string extval = string.Join(",", extdrd);
                                    //var check_val = EXc.GetByCode((Convert.ToString(fvMainextendedIb.Value)), ext);
                                    if (Convert.ToString(extval) != null && extval != "")
                                    {
                                        FieldValue fvExtended = new FieldValue()
                                        {
                                            FieldName = apifieldname,
                                            Value = extval
                                        };
                                        styleInfofieldValues.Add(fvExtended);
                                    }
                                }
                            }
                            else if (FieldType.ToUpper() == "CheckBox".ToUpper())
                            {
                                string checkboxextended = fvMainextendedIb == null || string.IsNullOrEmpty(fvMainextendedIb.Value.ToString()) ? null : fvMainextendedIb.Value.ToString();
                                var Ischeckboxextended = checkboxextended;

                                if (Ischeckboxextended == null)
                                {
                                    Ischeckboxextended = null;
                                }
                                if (Ischeckboxextended.ToUpper() == "YES")
                                {
                                    Ischeckboxextended = "true";
                                }
                                else if (Ischeckboxextended.ToUpper() == "NO")
                                {
                                    Ischeckboxextended = "false";
                                }
                                FieldValue fvExtended = new FieldValue()
                                {
                                    FieldName = apifieldname,
                                    Value = Ischeckboxextended
                                };
                                styleInfofieldValues.Add(fvExtended);
                            }
                        }
                    }
                }

                /*===================================subentities=================================================*/

                List<FieldValue> styleInforFieldVlues = new List<FieldValue>();

                #region Colorway
                SubEntity styleColorwayEntity = new SubEntity();
                styleColorwayEntity.subEntity = "StyleColorways";
                styleColorwayEntity.key = 0;

                // FieldValueInbound ColorsIb = styleinfoColorsubentity.FieldValues.Find(p=>p.FieldName== "Colors");
                FieldValue colors = new FieldValue()
                {

                    FieldName = "Colors",
                    Value = null
                };
                styleInforFieldVlues.Add(colors);
                styleColorwayEntity.fieldValues = styleInforFieldVlues;
                #endregion

                #region StyleSizeRanges
                ////StyleSizeRanges
                // SubEntityInbound styleinfostyleSizesubentity = Inbound.StyleInboundInfo.subEntities.Find(p => p.SubEntity == "StyleSizeRanges");
                List<FieldValue> styleInforstyleSizeFieldVlues = new List<FieldValue>();

                SubEntity styleSizeRangeEntity = new SubEntity();
                styleSizeRangeEntity.subEntity = "StyleSizeRanges";

                // FieldValueInbound StyleSizeRangesIb = styleinfostyleSizesubentity.FieldValues.Find(p=>p.FieldName== "StyleSizeRanges");
                FieldValue sizeRangeGrid = new FieldValue()
                {
                    FieldName = "SizeRangeGrid",
                    Value = null
                };
                styleInforstyleSizeFieldVlues.Add(sizeRangeGrid);
                styleSizeRangeEntity.fieldValues = styleInforstyleSizeFieldVlues;
                #endregion


                #region  Style Bom

                //SubEntityInbound styleinforBOMsubentity = Inbound.StyleInboundInfo.subEntities.Find(p => p.SubEntity == "StyleBOM");
                List<FieldValue> styleInfoBOMsubFieldValues = new List<FieldValue>();

                SubEntity styleBOMEntity = new SubEntity();
                styleBOMEntity.subEntity = "StyleBOM";

                //FieldValueInbound StyleMainMaterialNameIb = styleinforBOMsubentity.FieldValues.Find(p => p.FieldName == "MainMaterialName");
                FieldValue MainMaterialName = new FieldValue()
                {
                    FieldName = "MainMaterialName",
                    Value = null
                };
                styleInfoBOMsubFieldValues.Add(MainMaterialName);
                styleBOMEntity.fieldValues = styleInfoBOMsubFieldValues;

                //FieldValueInbound StyleMainMaterialSupplierIb = styleinforBOMsubentity.FieldValues.Find(p => p.FieldName == "MainMaterialSupplier");
                FieldValue MainMaterialSupplier = new FieldValue()
                {
                    FieldName = "MainMaterialSupplier",
                    Value = null
                };
                styleInfoBOMsubFieldValues.Add(MainMaterialSupplier);
                styleBOMEntity.fieldValues = styleInfoBOMsubFieldValues;

                //FieldValueInbound StyleMainMaterialDescriptionrIb = styleinforBOMsubentity.FieldValues.Find(p => p.FieldName == "MainMaterialDescription");
                FieldValue MainMaterialDescription = new FieldValue()
                {
                    FieldName = "MainMaterialDescription",
                    Value = null
                };
                styleInfoBOMsubFieldValues.Add(MainMaterialDescription);
                styleBOMEntity.fieldValues = styleInfoBOMsubFieldValues;

                //FieldValueInbound StyleMainMaterialCompositionIb = styleinforBOMsubentity.FieldValues.Find(p => p.FieldName == "MainMaterialComposition");
                FieldValue MainMaterialComposition = new FieldValue()
                {
                    FieldName = "MainMaterialComposition",
                    Value = null
                };
                styleInfoBOMsubFieldValues.Add(MainMaterialComposition);
                styleBOMEntity.fieldValues = styleInfoBOMsubFieldValues;
                #endregion


                requestPayload.fieldValues = styleInfofieldValues;
                requestPayload.subEntities = new List<CommonCL.SubEntity>();
                requestPayload.notificationMessageKey = "CREATED_STYLE_OVERVIEW";
                requestPayload.userId = userId;
                requestPayload.createId = userId;
                requestPayload.key = Convert.ToString(key);
                requestPayload.idGenContextVal = "[\"\"]";
                requestPayload.modifyId = userId;
                requestPayload.schema = schema;
                if (IDGeneraterCode == 1)
                {
                    int ModuleId = 1;
                    string ObjectId = "0";
                    AutoGenerateIDGetInfoMapper infogetidgen = new AutoGenerateIDGetInfoMapper();

                    var dat = infogetidgen.StyleAutoIdInfo(ModuleId, ObjectId);
                    var idgenlookup1 = dat.lookupField1;
                    var idgenlookup2 = dat.lookupField2;//.Replace(" ", "");
                    var datnumber = dat.autoNumberVal.ToList();

                    Dictionary<int?, string> dict2 = new Dictionary<int?, string>();
                    Dictionary<int?, string> Finaldict = new Dictionary<int?, string>();
                    Dictionary<int?, string> lstnumberval = new Dictionary<int?, string>();
                    Dictionary<string, string> lookup2 = new Dictionary<string, string>();
                    foreach (var numberval in datnumber.Where(a => a.formatTypeName == "Contextual Value").OrderBy(x => x.seq))
                    {
                        var type = glMapper.GetbyRefId(numberval.fieldId.Value).LookupRefId;
                        var idcodename = "Code";
                        if (numberval.codeNameId == 1)
                        {
                            idcodename = "Name";
                        }
                        if (type != null)
                        {
                            lstnumberval.Add(type, idcodename);
                        }
                    }
                    #region brand
                    var brand = BrandId == null || BrandId == 0 ? null : glMapper.GetByID(Convert.ToInt32(BrandId), 1);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 1)
                        {
                            if (brand != null)
                            {
                                if (Idgenseas.Key.Equals(brand.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(brand.LookupRefId, brand.Code);
                                        lookup2.Add("BrandId", brand.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(brand.LookupRefId, brand.Name);
                                        lookup2.Add("BrandId", brand.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(1, "");
                                lookup2.Add("BrandId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region division
                    var division = DivisionId == null || DivisionId == 0 ? null : glMapper.GetByID(Convert.ToInt32(DivisionId), 90);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 90)
                        {
                            if (division != null)
                            {
                                if (Idgenseas.Key.Equals(division.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(division.LookupRefId, division.Code);
                                        lookup2.Add("divisionId", division.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(division.LookupRefId, division.Name);
                                        lookup2.Add("divisionId", division.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(90, "");
                                lookup2.Add("DivisionId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region season
                    var Seas = SeasonId == null || SeasonId == 0 ? null : glMapper.GetByID(Convert.ToInt32(SeasonId), 58);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 58)
                        {
                            if (Seas != null)
                            {
                                if (Idgenseas.Key.Equals(Seas.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(Seas.LookupRefId, Seas.Code);
                                        lookup2.Add("SeasonId", Seas.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(Seas.LookupRefId, Seas.Name);
                                        lookup2.Add("SeasonId", Seas.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(58, "");
                                lookup2.Add("SeasonId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region collection
                    var collection = CollectionId == null || CollectionId == 0 ? null : glMapper.GetByID(Convert.ToInt32(CollectionId), 24);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 24)
                        {
                            if (collection != null)
                            {
                                if (Idgenseas.Key.Equals(collection.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(collection.LookupRefId, collection.Code);
                                        lookup2.Add("CollectionId", collection.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(collection.LookupRefId, collection.Name);
                                        lookup2.Add("CollectionId", collection.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(24, "");
                                lookup2.Add("CollectionId", "".ToString());
                            }
                            break;
                        }
                    }

                    #endregion

                    #region category
                    var category = CategoryId == null || CategoryId == 0 ? null : glMapper.GetByID(Convert.ToInt32(CategoryId), 51);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 51)
                        {
                            if (category != null)
                            {
                                if (Idgenseas.Key.Equals(category.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(category.LookupRefId, category.Code);
                                        lookup2.Add("CategoryId", category.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(category.LookupRefId, category.Name);
                                        lookup2.Add("CategoryId", category.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(51, "");
                                lookup2.Add("CategoryId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region subcategory
                    var subcategory = SubCategoryId == null || SubCategoryId == 0 ? null : glMapper.GetByID(Convert.ToInt32(SubCategoryId), 65);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 65)
                        {
                            if (subcategory != null)
                            {
                                if (Idgenseas.Key.Equals(subcategory.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(subcategory.LookupRefId, subcategory.Code);
                                        lookup2.Add("SubCategoryId", subcategory.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(subcategory.LookupRefId, subcategory.Name);
                                        lookup2.Add("SubCategoryId", subcategory.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(65, "");
                                lookup2.Add("SubCategoryId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region subsubcategory
                    var subsubcategory = ProductSubSubCategoryId == null || ProductSubSubCategoryId == 0 ? null : glMapper.GetByID(Convert.ToInt32(ProductSubSubCategoryId), 69);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 69)
                        {
                            if (subsubcategory != null)
                            {
                                if (Idgenseas.Key.Equals(subsubcategory.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(subsubcategory.LookupRefId, subsubcategory.Code);
                                        lookup2.Add("ProductSubSubCategoryId", subsubcategory.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(subsubcategory.LookupRefId, subsubcategory.Name);
                                        lookup2.Add("ProductSubSubCategoryId", subsubcategory.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(69, "");
                                lookup2.Add("ProductSubSubCategoryId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region theme
                    var theme =ThemeId == null || ThemeId == 0 ? null : glMapper.GetByID(Convert.ToInt32(ThemeId), 64);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 64)
                        {
                            if (theme != null)
                            {
                                if (Idgenseas.Key.Equals(theme.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(theme.LookupRefId, theme.Code);
                                        lookup2.Add("ThemeId", theme.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(theme.LookupRefId, theme.Name);
                                        lookup2.Add("ThemeId", theme.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(64, "");
                                lookup2.Add("ThemeId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region gender
                    var gender = GenderId == null || GenderId == 0 ? null : glMapper.GetByID(Convert.ToInt32(GenderId), 4);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 4)
                        {
                            if (gender != null)
                            {
                                if (Idgenseas.Key.Equals(gender.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(gender.LookupRefId, gender.Code);
                                        lookup2.Add("GenderId", Seas.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(gender.LookupRefId, gender.Name);
                                        lookup2.Add("GenderId", Seas.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(4, "");
                                lookup2.Add("GenderId", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region mainmaterial
                    //var mainmaterial = data.StyleBOM.Where(p => p.IsMain == 1).Select(x => x.BOMLine.Where(q => q.IsMainLine == "true").Select(z => z.Name).FirstOrDefault()).FirstOrDefault();
                    #endregion

                    #region udf1
                    var udf1 = UserDefinedField1Id == null || UserDefinedField1Id == 0 ? null : glMapper.GetByID(Convert.ToInt32(UserDefinedField1Id), 72);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 72)
                        {
                            if (udf1 != null)
                            {
                                if (Idgenseas.Key.Equals(udf1.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(udf1.LookupRefId, udf1.Code);
                                        lookup2.Add("UserDefinedField1Id", udf1.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(udf1.LookupRefId, udf1.Name);
                                        lookup2.Add("UserDefinedField1Id", udf1.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(72, "");
                                lookup2.Add("UserDefinedField1Id", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region udf2
                    var udf2 = UserDefinedField2Id == null || UserDefinedField2Id == 0 ? null : glMapper.GetByID(Convert.ToInt32(UserDefinedField2Id), 73);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 73)
                        {
                            if (udf2 != null)
                            {
                                if (Idgenseas.Key.Equals(udf2.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(udf2.LookupRefId, udf2.Code);
                                        lookup2.Add("UserDefinedField2Id", udf2.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(udf2.LookupRefId, udf2.Name);
                                        lookup2.Add("UserDefinedField2Id", udf2.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(73, "");
                                lookup2.Add("UserDefinedField2Id", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region udf3
                    var udf3 = UserDefinedField3Id == null || UserDefinedField3Id == 0 ? null : glMapper.GetByID(Convert.ToInt32(UserDefinedField3Id), 74);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 74)
                        {
                            if (udf3 != null)
                            {
                                if (Idgenseas.Key.Equals(udf3.LookupRefId))
                                {
                                    if (Idgenseas.Value.Contains("Code"))
                                    {
                                        dict2.Add(udf3.LookupRefId, udf3.Code);
                                        lookup2.Add("UserDefinedField3Id", udf3.ID.ToString());
                                    }
                                    else
                                    {
                                        dict2.Add(udf3.LookupRefId, udf3.Name);
                                        lookup2.Add("UserDefinedField3Id", udf3.ID.ToString());
                                    }
                                }
                            }
                            else
                            {
                                dict2.Add(74, "");
                                lookup2.Add("UserDefinedField3Id", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region ff1
                    var freefield1 = styleFreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField1Ib.Value)) ? null : styleFreeField1Ib.Value.ToString();//glMapper.GetByID(Convert.ToInt32(data.FreeField1), 74);
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 1009)
                        {
                            if (freefield1 != null)
                            {
                                if (Idgenseas.Key.Equals(1009))
                                {
                                    dict2.Add(1009, freefield1);
                                    lookup2.Add("FreeField1", "1009".ToString());
                                }
                            }
                            else
                            {
                                dict2.Add(1009, "");
                                lookup2.Add("FreeField1", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region ff2
                    var freefield2 = styleFreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField1Ib.Value)) ? null : styleFreeField1Ib.Value.ToString();
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 1010)
                        {
                            if (freefield2 != null)
                            {
                                if (Idgenseas.Key.Equals(1010))
                                {
                                    dict2.Add(1010, freefield2);
                                    lookup2.Add("freefield2", "1010".ToString());
                                }
                            }
                            else
                            {
                                dict2.Add(1010, "");
                                lookup2.Add("freefield2", "".ToString());
                            }
                            break;
                        }
                    }
                    #endregion

                    #region stylename
                    var name = styleNameIb.Value == null || styleNameIb.Value == "" ? null : styleNameIb.Value.ToString();
                    foreach (var Idgenseas in lstnumberval)
                    {
                        if (Idgenseas.Key == 6)
                        {
                            if (name != null)
                            {
                                if (Idgenseas.Key.Equals(6))
                                {
                                    dict2.Add(6, name);
                                    lookup2.Add("name", "6".ToString());
                                }
                            }
                            else
                            {
                                dict2.Add(6, "");
                                lookup2.Add("name", "".ToString());
                            }
                            break;
                        }
                    }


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
                    idGenContextVal= "[\"" + extxzval + "\"]";
                    List<string> Lookupidvalue = new List<string>();

                    foreach (var d in lookup2.Values)
                    {
                        Lookupidvalue.Add(d);
                    }

                    var idgenlookup1value = "";
                    var idgenlookup2value = "";
                    string Lookupidvalues = string.Join(",", Lookupidvalue);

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

                    if
                        ((string.IsNullOrEmpty(idgenlookup1)) && (idgenlookup2 == null || idgenlookup2 == ""))
                    {
                        requestPayload.idGenContextVal2 = "[]";
                    }
                    else if ((string.IsNullOrEmpty(idgenlookup1)))
                    {
                        requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup2 + "\",\"Value\":" + idgenlookup2value + "}]";
                    }
                    else if (idgenlookup2 == null || idgenlookup2 == "")
                    {
                        requestPayload.idGenContextVal2 = "[{\"FieldName\":\"" + idgenlookup1 + "\",\"Value\":" + idgenlookup1value + "}]";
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
                    idGenContextVal2 = requestPayload.idGenContextVal2;
                    #endregion
                }

                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<StyleOverviewSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleOverviewSaveRequestRoot>(
                              APIList.STYLE_DATA_SAVE,
                              requestPayload,
                              AppConfigValues.headers
                              );

                    string response = request.GetResponseJson();

                    StyleOverviewSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleOverviewSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Style cannot be imported.Error in overview section because Overview API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    else if (responseJSON.brokenRules != null)
                    {
                        if (responseJSON.brokenRules[0].ruleDescription.Contains("STYLE_OVERVIEW.ALREADY_EXISTS.STYLECODE"))
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Style Code Already Exist)." + " " + "Time:-" + System.DateTime.Now);
                            return "unsuccess";
                        }
                        else
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + responseJSON.brokenRules[0] + " " + "Time:-" + System.DateTime.Now);
                        }
                    }
                    return "success"+"-"+responseJSON.key;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("failed.");
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in Style Overview." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
        }


        public string UpdateStyleInfo(string filename, string filecontent, int msgcheck,int id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string ExtendedFieldJson = System.Configuration.ConfigurationManager.AppSettings["ExtendedFieldJson"].ToString();
            string StyleStatus = System.Configuration.ConfigurationManager.AppSettings["StyleStatus"];

            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int key = 0;
            int logflag = 0;
            double num;
            bool isNum;
            string ErrormsgStyleFailed = "Error: Style cannot be imported.Error in overview section";
            string ErrormsgUpdate = "Error:Style cannot be imported.";
            // string WarningmsgStyleFailed = "Warning: Error in overview section";
            try
            {
                StyleInboundClasses.FieldValueInbound fieldvalIb = new StyleInboundClasses.FieldValueInbound();
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontent);

                {
                    if (Inbound == null)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style cannot be imported, Error in overview section File can not be blank or incorrect JSON format." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                }

                StyleSupplierDetailListMapper suppliername = new StyleSupplierDetailListMapper();
                List<FieldValueInbound> styleInfofieldValuesjson = Inbound.StyleInboundInfo.fieldValues;
                List<FieldValue> styleInfofieldValues = new List<FieldValue>();

                FieldValueInbound styleSupplierIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Preferred/MainSupplier");
                var varSupplierId = styleSupplierIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierIdIb.Value)) ? null : styleSupplierIdIb.Value;
                if (varSupplierId == null || Convert.ToString(varSupplierId) == null)
                {
                    //logflag = 1;
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported.Error in supplier section (Supplier cannot be blank in supplier section)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //return "unsuccess";
                    return "success";
                }

                requestPayload.key = Convert.ToString(key);
                int fieldvalueCountStatus = 0;
                foreach (var supliercount in Inbound.StyleInboundInfo.subEntities.Where(p => p.SubEntity == "StyleSuppliers"))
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

                FieldValueInbound styleSeasonIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Season");
                var varSeasonId = styleSeasonIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSeasonIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleSeasonIdIb.Value), 58).ID);//Season Ref Id=58
                if (varSeasonId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Season Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleSeasonId = new FieldValue()
                    {
                        FieldName = "SeasonId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleSeasonId);
                }
                else
                {
                    FieldValue styleSeasonId = new FieldValue()
                    {
                        FieldName = "SeasonId",
                        Value = varSeasonId
                    };
                    styleInfofieldValues.Add(styleSeasonId);
                    //seasonCode = Convert.ToString(styleSeasonIdIb.Value);
                }

                FieldValueInbound StyleCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "StyleNumber");

                //int? styleId = 0;

                //if (StyleCodeIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCodeIb.Value)))
                //{
                //    logflag = 1;
                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Style Number is mandatory in UpdateOverview)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //}
                //else
                //{

                //    ODataStyleGetResponseRoot ODataStyleGetResponseRoot;
                //    ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                //               APIList.ODATA_STYLE_GET,
                //               null,
                //               AppConfigValues.headers,
                //               "?$filter= IsDeleted eq 0 and Stylecode eq '" + StyleCodeIb.Value + "'"
                //           );
                //    ODataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();

                //    foreach (var deleted in ODataStyleGetResponseRoot.value)
                //    {
                //        if (deleted.IsDeleted == 0)
                //        {
                //            styleId = deleted.StyleId;
                //            break;
                //        }
                //    }

                //    if (styleId != 0)
                //    {
                //        requestPayload.key = Convert.ToString(styleId);
                //    }
                //    else
                //    {
                //        logflag = 1;
                //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style Code not found in UpdateOverview. " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //        return "unsuccess";

                //    }
                //}

                Thread.Sleep(10000);

                //string apiUrl = APIList.VIEW_LAYOUT_DATA_GET;
                // var StyleOverviewJson = GetInfo<StyleOverviewGetAllLayoutResponseRoot>(apiUrl, "Style", "details", Convert.ToInt32(styleId));
                //var rowtext = StyleOverviewJson.entities.Find(p => p.name == "Style" && p.column.StyleCode != null && p.column.StyleCode.ToUpper() == StyleCodeIb.Value.ToString().ToUpper());
                int sc = 0;
                start:;
                //var styleInfo = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(StyleCodeIb.Value));
                var styleInfo = styleOverviewInfo.GetAllStyleInfoBom(id);
                if (styleInfo != null)
                {
                    //if (rowtext !=null)
                    //{
                    requestPayload.rowVersionText = styleInfo.column.RowVersionText;
                    requestPayload.key = Convert.ToString(styleInfo.column.StyleId);
                    //}
                }
                //else if (rowtext !=null)
                //{
                //    requestPayload.rowVersionText = rowtext.column.RowVersionText;
                //}
                else
                {
                    if (sc < 3)
                    {
                        sc++;
                        goto start;
                    }
                    else
                    {
                        ODataStyleGetResponseRoot ODataStyleGetResponseRoot;
                        ExecuteODataAPI apiCallerInsert = new ExecuteAPICL.ExecuteODataAPI(
                                   APIList.ODATA2_STYLE_GET,
                                   AppConfigValues.headers,
                                   //"?$filter= IsDeleted eq 0 and Stylecode eq '" + Convert.ToString(StyleCodeIb.Value) + "'"
                                   "?$filter= IsDeleted eq 0 and StyleId eq "+id
                               );
                        ODataStyleGetResponseRoot = apiCallerInsert.GetResponse<ODataStyleGetResponseRoot>();
                        if (ODataStyleGetResponseRoot != null && ODataStyleGetResponseRoot.value != null && ODataStyleGetResponseRoot.value.Count > 0)
                        {
                            var styleInfos = styleOverviewInfo.GetAllStyleInfoBom(Convert.ToInt32(ODataStyleGetResponseRoot.value.Select(x => x.StyleId).FirstOrDefault()));
                            if (styleInfos != null)
                            {
                                //if (rowtext !=null)
                                //{
                                requestPayload.rowVersionText = styleInfo.column.RowVersionText;
                                requestPayload.key = Convert.ToString(styleInfo.column.StyleId);
                                //}
                            }
                            else
                            {

                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style Code not found in UpdateOverview. " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                        }
                        else
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style Code not found in UpdateOverview. " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                    }
                    
                    
                }


                #region styleOverviewUpdate

                //FieldValueInbound styleCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "StyleNumber");
                //var varStyleCode = styleCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleCodeIb.Value)) ? null : styleCodeIb.Value;
                //if (varStyleCode == null)
                //{
                //    logflag = 1;
                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "(Style Number is mandatory in UpdateOverview)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                //}
                //else
                //{
                //    FieldValue styleStyleCode = new FieldValue()
                //    {
                //        FieldName = "StyleCode",
                //        Value = styleInfofieldValuesjson.Find(p => p.FieldName == "StyleNumber").Value
                //    };
                //    styleInfofieldValues.Add(styleStyleCode);
                //}

                var styleStyleId = Convert.ToString(styleInfo.column.StyleId);
                suppliername.GetSupplierDetailListUpdateforSuppCode(Convert.ToString(styleStyleId));




                FieldValueInbound styleStyleNameIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Name");
                if (styleStyleNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleStyleNameIb.Value)))
                {
                    FieldValue StyleName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = null
                    };
                    styleInfofieldValues.Add(StyleName);

                }
                else
                {
                    FieldValue StyleName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = Convert.ToString(styleStyleNameIb.Value)
                    };
                    styleInfofieldValues.Add(StyleName);
                }


                FieldValueInbound styleBrandIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Brand");
                var varBrandId = styleBrandIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleBrandIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleBrandIdIb.Value), 1).ID);//Brand Ref Id=1

                if (varBrandId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "(Brand Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleBrandId = new FieldValue()
                    {
                        FieldName = "BrandId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleBrandId);

                }
                else
                {
                    FieldValue styleBrandId = new FieldValue()
                    {
                        FieldName = "BrandId",
                        Value = varBrandId
                    };
                    styleInfofieldValues.Add(styleBrandId);
                }

                FieldValueInbound styleDivisionIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Division");
                var VarDivisionId = styleDivisionIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleDivisionIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleDivisionIdIb.Value), 90).ID);//Division Ref Id=90
                if (VarDivisionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Division Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Division Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleDivisionId = new FieldValue()
                    {
                        FieldName = "DivisionId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleDivisionId);
                }
                else
                {
                    FieldValue styleDivisionId = new FieldValue()
                    {
                        FieldName = "DivisionId",
                        Value = VarDivisionId
                    };
                    styleInfofieldValues.Add(styleDivisionId);
                }

                FieldValueInbound styleCollectionIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Collection");
                var varstyleCollectionId = styleCollectionIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCollectionIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCollectionIdIb.Value), 24).ID);//Collection Ref Id=24
                if (varstyleCollectionId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Collection Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                }
                else
                {
                    FieldValue styleCollectionId = new FieldValue()
                    {
                        FieldName = "CollectionId",
                        Value = varstyleCollectionId
                    };
                    styleInfofieldValues.Add(styleCollectionId);
                }

                FieldValueInbound styleNameIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Name");
                if (styleNameIb == null || string.IsNullOrEmpty(Convert.ToString(styleNameIb.Value)))
                {
                    FieldValue styleName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = ""
                    };
                    styleInfofieldValues.Add(styleName);
                }
                else
                {
                    FieldValue styleName = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = Convert.ToString(styleNameIb.Value)
                    };
                    styleInfofieldValues.Add(styleName);
                }

                FieldValueInbound styleStatusIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Status");
                var varStatus = styleStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleStatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                if (varStatus == -99999999 || varStatus == null)
                {
                    var varStatusId = (int?)(glMapper.GetByName(StyleStatus, 5).ID);//Workflow Status Ref Id=5
                    FieldValue fvStatus = new FieldValue()
                    {
                        FieldName = "Status",
                        Value = varStatusId
                    };
                    styleInfofieldValues.Add(fvStatus);
                }
                else
                {
                    FieldValue fvStatus = new FieldValue()
                    {
                        FieldName = "Status",
                        Value = varStatus
                    };
                    styleInfofieldValues.Add(fvStatus);
                }

                FieldValueInbound styleCategoryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Category");
                var varstyleCategoryId = styleCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCategoryIdIb.Value), 51).ID);//Product Category Ref Id=51
                if (varstyleCategoryId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Category Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Category Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleCategoryId = new FieldValue()
                    {
                        FieldName = "CategoryId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCategoryId);
                }
                else
                {
                    FieldValue styleCategoryId = new FieldValue()
                    {
                        FieldName = "CategoryId",
                        Value = varstyleCategoryId
                    };
                    styleInfofieldValues.Add(styleCategoryId);
                }

                FieldValueInbound styleSubCategoryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "SubCategory");
                var varstyleSubCategoryIdIb = styleSubCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSubCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleSubCategoryIdIb.Value), 65).ID);//Product Subcategory Ref Id=65
                if (varstyleSubCategoryIdIb == -99999999)
                {
                    logflag = 1;
                    ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SubCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SubCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleSubCategoryId = new FieldValue()
                    {
                        FieldName = "SubCategoryId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleSubCategoryId);
                }
                else
                {
                    FieldValue styleSubCategoryId = new FieldValue()
                    {
                        FieldName = "SubCategoryId",
                        Value = varstyleSubCategoryIdIb
                    };
                    styleInfofieldValues.Add(styleSubCategoryId);
                }

                FieldValueInbound styleSubSubCategoryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "SubSubCategory");
                var varstyleSubSubCategoryIdIb = styleSubSubCategoryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSubSubCategoryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleSubSubCategoryIdIb.Value), 69).ID);//Product Subsubcategory Ref ID=69
                if (varstyleSubSubCategoryIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (SubSubCategory Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleSubSubCategoryId = new FieldValue()
                    {
                        FieldName = "ProductSubSubCategoryId",
                        Value = varstyleSubSubCategoryIdIb
                    };
                    styleInfofieldValues.Add(styleSubSubCategoryId);
                }

                FieldValueInbound styleGenderIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Gender");
                var varstyleGenderIdIb = styleGenderIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleGenderIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleGenderIdIb.Value), 4).ID);//Gender Ref Id=4
                if (varstyleGenderIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Gender Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Gender Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "GenderId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }
                else
                {
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "GenderId",
                        Value = varstyleGenderIdIb
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }

                FieldValueInbound styleThemeIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Theme");
                var varstyleThemeIdIb = styleThemeIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleThemeIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleThemeIdIb.Value), 64).ID);//Theme Ref Id=64
                if (varstyleThemeIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Theme Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Gender Dropdown value is incorrect or Hierarchy is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "ThemeId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }
                else
                {
                    FieldValue styleGenderId = new FieldValue()
                    {
                        FieldName = "ThemeId",
                        Value = varstyleThemeIdIb
                    };
                    styleInfofieldValues.Add(styleGenderId);
                }

                FieldValueInbound styleDeliveryIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Deliveries");
                var varstyleDeliveryIb = styleDeliveryIb == null || string.IsNullOrEmpty(Convert.ToString(styleDeliveryIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleDeliveryIb.Value), 76, "Genericlookup"));//Deliveries Ref Id=76
                if (varstyleDeliveryIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Delivery Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //lstStyleError.Add("\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Delivery Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now);
                    FieldValue styleDelivery = new FieldValue()
                    {
                        FieldName = "DeliveryIdList",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleDelivery);
                }
                else
                {
                    FieldValue styleDelivery = new FieldValue()
                    {
                        FieldName = "DeliveryIdList",
                        Value = varstyleDeliveryIb
                    };
                    styleInfofieldValues.Add(styleDelivery);
                }

                FieldValueInbound stylePackingIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Packing");
                var varstylePackingIdIb = stylePackingIdIb == null || string.IsNullOrEmpty(Convert.ToString(stylePackingIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(stylePackingIdIb.Value), 63).ID);//Packing Ref Id=63
                if (varstylePackingIdIb == -99999999)
                {
                    ////logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Packing Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //lstStyleError.Add("\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Packing Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now);
                    FieldValue stylePackingId = new FieldValue()
                    {
                        FieldName = "PackingId",
                        Value = null
                    };
                    styleInfofieldValues.Add(stylePackingId);
                }
                else
                {
                    FieldValue stylePackingId = new FieldValue()
                    {
                        FieldName = "PackingId",
                        Value = varstylePackingIdIb
                    };
                    styleInfofieldValues.Add(stylePackingId);
                }

                FieldValueInbound styleUOMIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UOM");
                var varstyleUOMIdIb = styleUOMIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUOMIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUOMIdIb.Value), 17).ID);//Unit Of Measurement Ref Id=17
                if (varstyleUOMIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UOM Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUOMId = new FieldValue()
                    {
                        FieldName = "UOMId",
                        Value = varstyleUOMIdIb
                    };
                    styleInfofieldValues.Add(styleUOMId);
                }

                FieldValueInbound styleCountryIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "CountryofOrigin");
                var varstyleCountryIdIb = styleCountryIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCountryIdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCountryIdIb.Value), 3).ID);//Country Ref Id=3
                if (varstyleCountryIdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }
                else
                {
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryId",
                        Value = varstyleCountryIdIb
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }

                FieldValueInbound styleHtsCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "HTSCode");
                var varstyleHtsCodeIb = styleHtsCodeIb == null || string.IsNullOrEmpty(Convert.ToString(styleHtsCodeIb.Value)) ? null : (int?)(glMapper.GetByCode(Convert.ToString(styleHtsCodeIb.Value), 98).ID);//HTS Ref Id=98
                if (varstyleHtsCodeIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (HtsCode Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (HtsCode Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleHtsCode = new FieldValue()
                    {
                        FieldName = "HtsCode",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleHtsCode);
                }
                else
                {
                    FieldValue styleHtsCode = new FieldValue()
                    {
                        FieldName = "HtsCode",
                        Value = varstyleHtsCodeIb
                    };
                    styleInfofieldValues.Add(styleHtsCode);
                }

                FieldValueInbound StyleAltProductCodeIb = styleInfofieldValuesjson.Find(p => p.FieldName == "AltProductCode");
                FieldValue styleAltProductCode = new FieldValue()
                {
                    FieldName = "AltCode",
                    Value = StyleAltProductCodeIb == null || string.IsNullOrEmpty(Convert.ToString(StyleAltProductCodeIb.Value)) ? null : StyleAltProductCodeIb.Value
                };
                styleInfofieldValues.Add(styleAltProductCode);


                FieldValueInbound styleCountryListIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Country");
                var varstyleCountryListIdIb = styleCountryListIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleCountryListIdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleCountryListIdIb.Value), 3, "Genericlookup"));//Country Ref Id=3
                if (varstyleCountryListIdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + WarningmsgStyleFailed + " (Country Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryIdList",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }
                else
                {
                    FieldValue styleCountryId = new FieldValue()
                    {
                        FieldName = "CountryIdList",
                        Value = varstyleCountryListIdIb
                    };
                    styleInfofieldValues.Add(styleCountryId);
                }

                FieldValueInbound styleRegionIdListIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Region");
                var varstyleRegionIdListIb = styleRegionIdListIb == null || string.IsNullOrEmpty(Convert.ToString(styleRegionIdListIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleRegionIdListIb.Value), 49, "Genericlookup"));//Region Ref Id=49
                if (varstyleRegionIdListIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Region Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleRegionIdList = new FieldValue()
                    {
                        FieldName = "RegionIdList",
                        Value = varstyleRegionIdListIb
                    };
                    styleInfofieldValues.Add(styleRegionIdList);
                }

                FieldValueInbound styleChannelIdListIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Channel");
                var varChannelIdListIb = styleChannelIdListIb == null || string.IsNullOrEmpty(Convert.ToString(styleChannelIdListIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleChannelIdListIb.Value), 99, "Genericlookup"));//Channel Ref Id=99
                if (varChannelIdListIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Channel Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleChannelIdLisId = new FieldValue()
                    {
                        FieldName = "ChannelIdList",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleChannelIdLisId);
                }
                else
                {
                    FieldValue styleChannelIdLisId = new FieldValue()
                    {
                        FieldName = "ChannelIdList",
                        Value = varChannelIdListIb
                    };
                    styleInfofieldValues.Add(styleChannelIdLisId);
                }

                FieldValueInbound styleOpItemTempIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ItemType");
                var varOpItemTemp = styleOpItemTempIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleOpItemTempIdIb.Value)) ? null : (int?)(itemtypeMapper.GetByName(Convert.ToString(styleOpItemTempIdIb.Value)).ID);
                if (varOpItemTemp == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (ItemType Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleOpItemTempId = new FieldValue()
                    {
                        FieldName = "OpItemTempId",
                        Value = varOpItemTemp
                    };
                    styleInfofieldValues.Add(styleOpItemTempId);
                }


                FieldValueInbound styleUserDefinedField1IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField1");
                var varstyleUserDefinedField1IdIb = styleUserDefinedField1IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField1IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField1IdIb.Value), 72).ID);//User Defined Field 1 Ref Id=72
                if (varstyleUserDefinedField1IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleUserDefinedField1Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField1Id",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleUserDefinedField1Id);
                }
                else
                {
                    FieldValue styleUserDefinedField1Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField1Id",
                        Value = varstyleUserDefinedField1IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField1Id);
                }

                FieldValueInbound styleUserDefinedField2IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField2");
                var varstyleUserDefinedField2IdIb = styleUserDefinedField2IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField2IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField2IdIb.Value), 73).ID);//User-Defined Field 2 Ref Id=73
                if (varstyleUserDefinedField2IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField2Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField2Id",
                        Value = varstyleUserDefinedField2IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField2Id);
                }

                FieldValueInbound styleUserDefinedField3IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField3");
                var varstyleUserDefinedField3IdIb = styleUserDefinedField3IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField3IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField3IdIb.Value), 74).ID);//User-Defined Field 3 Ref Id=74
                if (varstyleUserDefinedField3IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField3Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField3Id",
                        Value = varstyleUserDefinedField3IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField3Id);
                }

                FieldValueInbound styleUserDefinedField4IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField4");
                var varstyleUserDefinedField4IdIb = styleUserDefinedField4IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField4IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField4IdIb.Value), 97).ID);//User-Defined Field 4 Ref Id=97
                if (varstyleUserDefinedField4IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField4Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField4Id",
                        Value = varstyleUserDefinedField4IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField4Id);
                }

                //New Code Added by Vinay 17082023
                FieldValueInbound styleUserDefinedField5IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField5");
                var varstyleUserDefinedField5IdIb = styleUserDefinedField5IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField5IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField5IdIb.Value), 232).ID);//User-Defined Field 5 Ref Id=232
                if (varstyleUserDefinedField5IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField5 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField5Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField5Id",
                        Value = varstyleUserDefinedField5IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField5Id);
                }

                FieldValueInbound styleUserDefinedField6IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField6");
                var varstyleUserDefinedField6IdIb = styleUserDefinedField6IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField6IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField6IdIb.Value), 233).ID);//User-Defined Field 6 Ref Id=233
                if (varstyleUserDefinedField6IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField6 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField6Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField6Id",
                        Value = varstyleUserDefinedField6IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField6Id);
                }

                FieldValueInbound styleUserDefinedField7IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField7");
                var varstyleUserDefinedField7IdIb = styleUserDefinedField7IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField7IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField7IdIb.Value), 234).ID);//User-Defined Field 7 Ref Id=234
                if (varstyleUserDefinedField7IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField7 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField7Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField7Id",
                        Value = varstyleUserDefinedField7IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField7Id);
                }
                //End code by Vinay 17082023

                FieldValueInbound styleUserDefinedField8IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField8");
                var varstyleUserDefinedField8IdIb = styleUserDefinedField8IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField8IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleUserDefinedField8IdIb.Value), 191).ID);//User-Defined Field 8 Ref Id=191
                if (varstyleUserDefinedField8IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField8 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField8Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField8Ids",
                        Value = varstyleUserDefinedField8IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField8Id);
                }

                FieldValueInbound styleUserDefinedField9IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField9");
                var varstyleUserDefinedField9IdIb = styleUserDefinedField9IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField9IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField9IdIb.Value), 192, "Genericlookup"));//User-Defined Field 9 Ref Id=192
                if (varstyleUserDefinedField9IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField9 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField9Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField9Ids",
                        Value = varstyleUserDefinedField9IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField9Id);
                }

                FieldValueInbound styleUserDefinedField10IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField10");
                var varstyleUserDefinedField10IdIb = styleUserDefinedField10IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField10IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField10IdIb.Value), 193, "Genericlookup"));//User-Defined Field 10 Ref Id=193
                if (varstyleUserDefinedField10IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField10 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField10Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField10Ids",
                        Value = varstyleUserDefinedField10IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField10Id);
                }

                FieldValueInbound styleUserDefinedField11IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField11");
                var varstyleUserDefinedField11IdIb = styleUserDefinedField11IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField11IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField11IdIb.Value), 194, "Genericlookup"));//User-Defined Field 11 Ref Id=194
                if (varstyleUserDefinedField11IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField11 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField11Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField11Ids",
                        Value = varstyleUserDefinedField11IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField11Id);
                }

                FieldValueInbound styleUserDefinedField12IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField12");
                var varstyleUserDefinedField12IdIb = styleUserDefinedField12IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField12IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField12IdIb.Value), 195, "Genericlookup"));//User-Defined Field 12 Ref Id=195
                if (varstyleUserDefinedField12IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField12 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField12Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField12Ids",
                        Value = varstyleUserDefinedField12IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField12Id);
                }

                FieldValueInbound styleUserDefinedField13IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "UserDefinedField13");
                var varstyleUserDefinedField13IdIb = styleUserDefinedField13IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleUserDefinedField13IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleUserDefinedField13IdIb.Value), 196, "Genericlookup"));//User-Defined Field 13 Ref Id=196
                if (varstyleUserDefinedField13IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (UserDefinedField13 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleUserDefinedField13Id = new FieldValue()
                    {
                        FieldName = "UserDefinedField13Ids",
                        Value = varstyleUserDefinedField13IdIb
                    };
                    styleInfofieldValues.Add(styleUserDefinedField13Id);
                }

                FieldValueInbound styleMarketField1IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField1");
                var varstyleMarketField1IdIb = styleMarketField1IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField1IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleMarketField1IdIb.Value), 100, "Genericlookup"));//Market Field 1 Ref Id=100
                if (varstyleMarketField1IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 1 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField1Id = new FieldValue()
                    {
                        FieldName = "MarketField1IdList",
                        Value = varstyleMarketField1IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField1Id);
                }


                FieldValueInbound styleMarketField2IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField2");
                var varstyleMarketField2IdIb = styleMarketField2IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField2IdIb.Value)) ? null : (helper.GetMultiValueName(Convert.ToString(styleMarketField2IdIb.Value), 101, "Genericlookup"));//Market Field 2 Ref Id=101
                if (varstyleMarketField2IdIb == Convert.ToString(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 2 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField2Id = new FieldValue()
                    {
                        FieldName = "MarketField2IdList",
                        Value = varstyleMarketField2IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField2Id);
                }

                FieldValueInbound styleMarketField3IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField3");
                var varstyleMarketField3IdIb = styleMarketField3IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField3IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleMarketField3IdIb.Value), 102).ID);//Market Field 3 Ref Id=102
                if (varstyleMarketField3IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 3 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField3Id = new FieldValue()
                    {
                        FieldName = "MarketField3Id",
                        Value = varstyleMarketField3IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField3Id);
                }

                FieldValueInbound styleMarketField4IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField4");
                var varstyleMarketField4IdIb = styleMarketField4IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField4IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleMarketField4IdIb.Value), 103).ID);//Market Field 4 Ref Id=103
                if (varstyleMarketField4IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 4 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField4Id = new FieldValue()
                    {
                        FieldName = "MarketField4Id",
                        Value = varstyleMarketField4IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField4Id);
                }

                FieldValueInbound styleMarketField5IdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarketField5");
                var varstyleMarketField5IdIb = styleMarketField5IdIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketField5IdIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleMarketField5IdIb.Value), 104).ID);//Market Field 5 Ref Id=104
                if (varstyleMarketField5IdIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Market Field 5 Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleMarketField5Id = new FieldValue()
                    {
                        FieldName = "MarketField5Id",
                        Value = varstyleMarketField5IdIb
                    };
                    styleInfofieldValues.Add(styleMarketField5Id);
                }

                FieldValueInbound styleIsCostingSyncedIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Mapvaluefromcosting");
                if (styleIsCostingSyncedIb == null || string.IsNullOrEmpty(Convert.ToString(styleIsCostingSyncedIb.Value)))
                {
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }
                else if (Convert.ToString(styleIsCostingSyncedIb.Value).ToUpper() == "NO")
                {
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }
                else if (Convert.ToString(styleIsCostingSyncedIb.Value).ToUpper() == "YES")
                {
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = true
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }
                else
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (IsCostingSynced in overview section should be YES or NO)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue styleIsCostingSynced = new FieldValue()
                    {
                        FieldName = "IsCostingSynced",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleIsCostingSynced);
                }

                FieldValueInbound styleCarryOverIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Carryover");
                if (styleCarryOverIb.Value == null || string.IsNullOrEmpty(Convert.ToString(styleCarryOverIb.Value)))
                {
                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }
                else if (Convert.ToString(styleCarryOverIb.Value).ToUpper() == "NO")
                {
                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }
                else if (Convert.ToString(styleCarryOverIb.Value).ToUpper() == "YES")
                {


                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = true
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }
                else
                {
                    FieldValue styleCarryOver = new FieldValue()
                    {
                        FieldName = "CarryOver",
                        Value = false
                    };
                    styleInfofieldValues.Add(styleCarryOver);
                }


                FieldValueInbound styleSupplierId = styleInfofieldValuesjson.Find(p => p.FieldName == "Preferred/MainSupplier");
                if (styleSupplierId == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierId.Value)))
                {
                    FieldValue styleSupplier = new FieldValue()
                    {
                        FieldName = "SupplierId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleSupplier);
                }
                else
                {
                    //var stylesupplierID1 = (suppliername.GetByCode(Convert.ToString(styleSupplierId.Value)).Code);
                    var stylesupplierID1 = (suppliername.GetByName(Convert.ToString(styleSupplierId.Value)).Code);
                    if (stylesupplierID1 == Convert.ToString(-99999999))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style import successfully, Error while saving supplier information in overview (Supplier Code is invalid). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        FieldValue styleSupplier = new FieldValue()
                        {
                            FieldName = "SupplierId",
                            Value = null
                        };
                        styleInfofieldValues.Add(styleSupplier);
                    }
                }

                //FieldValueInbound styleIsSetAsMainSupplierIb = styleInfofieldValuesjson.Find(p => p.FieldName == "IsSetAsMainSupplier");
                //if (styleIsSetAsMainSupplierIb.Value == null || string.IsNullOrEmpty(Convert.ToString(styleIsSetAsMainSupplierIb.Value)))
                //{
                //    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                //    {
                //        FieldName = "IsSetAsMainSupplier",
                //        Value = null
                //    };
                //    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                //}
                //else if (Convert.ToString(styleIsSetAsMainSupplierIb.Value) == Convert.ToString(0))
                //{
                //    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                //    {
                //        FieldName = "IsSetAsMainSupplier",
                //        Value = false
                //    };
                //    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                //}
                //else if (Convert.ToString(styleIsSetAsMainSupplierIb.Value) == Convert.ToString(1))
                //{
                FieldValue styleIsSetAsMainSupplier = new FieldValue()
                {
                    FieldName = "IsSetAsMainSupplier",
                    Value = true

                };
                styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                //}
                //else
                //{
                //    logflag = 1;
                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style imported sucessfully.Error in overview section (IsSetAsMainSupplier in overview section should be 0 or 1)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //    FieldValue styleIsSetAsMainSupplier = new FieldValue()
                //    {
                //        FieldName = "IsSetAsMainSupplier",
                //        Value = false
                //    };
                //    styleInfofieldValues.Add(styleIsSetAsMainSupplier);
                //}

                object IsMainValue = styleInfofieldValues.Find(p => p.FieldName == "IsSetAsMainSupplier").Value;
                if (Convert.ToBoolean(IsMainValue) == true)
                {
                    FieldValue styleSupplier = new FieldValue()
                    {
                        FieldName = "SupplierId",
                        //Value = Convert.ToString(supMapper.GetSupplierIdbyCode(Convert.ToString(styleSupplierId.Value)).ID)
                        Value = Convert.ToString(supMapper.GetSupplierIdbyName(Convert.ToString(styleSupplierId.Value)).ID)
                    };
                    styleInfofieldValues.Add(styleSupplier);
                }
                else
                {
                    FieldValue styleSupplier = new FieldValue()
                    {
                        FieldName = "SupplierId",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleSupplier);

                }

                FieldValueInbound styleSupplierAgentId = styleInfofieldValuesjson.Find(p => p.FieldName == "Agent");
                var varSupplierAgentId = styleSupplierAgentId == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierAgentId.Value)) ? null : (int?)(supMapper.GetByName(Convert.ToString(styleSupplierAgentId.Value)).ID);
                if (varSupplierAgentId == -99999999)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Supplier Agent Dropdown value is incorrect)." + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue SupplierAgentId = new FieldValue()
                    {
                        FieldName = "SupplierAgentId",
                        Value = varSupplierAgentId
                    };
                    styleInfofieldValues.Add(SupplierAgentId);
                }

                FieldValueInbound StyleWholeSalePriceMarginIb = styleInfofieldValuesjson.Find(p => p.FieldName == "WholeSalePriceMargin");
                if (StyleWholeSalePriceMarginIb == null || string.IsNullOrEmpty(Convert.ToString(StyleWholeSalePriceMarginIb.Value)))
                {
                    FieldValue WholeSalePriceMargin = new FieldValue()
                    {
                        FieldName = "WholeSalePriceMargin",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(WholeSalePriceMargin);
                }
                else
                {
                    // isNumInt = Int32.TryParse(Convert.ToString(StyleWholeSalePriceMarginIb.Value), out num);
                    isNum = Double.TryParse(Convert.ToString(StyleWholeSalePriceMarginIb.Value), out num);
                    if (!isNum || (Convert.ToDouble(StyleWholeSalePriceMarginIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "  (WholeSalePriceMargin should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        if (Convert.ToDouble(StyleWholeSalePriceMarginIb.Value).ToString().Length > 5)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "  (WholeSalePriceMargin should be Numeric and should be less than 3 digit)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {

                            FieldValue WholeSalePriceMargin = new FieldValue()
                            {
                                FieldName = "WholeSalePriceMargin",
                                Value = Convert.ToDouble(StyleWholeSalePriceMarginIb.Value)
                            };
                            styleInfofieldValues.Add(WholeSalePriceMargin);
                        }
                    }
                }


                FieldValueInbound StyleWholeSalePriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "WholesalePrice");
                if (StyleWholeSalePriceIb == null || string.IsNullOrEmpty(Convert.ToString(StyleWholeSalePriceIb.Value)))
                {
                    FieldValue WholeSalePrice = new FieldValue()
                    {
                        FieldName = "WholeSalePrice",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(WholeSalePrice);
                }
                else
                {
                    //isNumInt = Int32.TryParse(Convert.ToString(StyleWholeSalePriceIb.Value), out num);
                    isNum = Double.TryParse(Convert.ToString(StyleWholeSalePriceIb.Value), out num);
                    if (!isNum || (Convert.ToDouble(StyleWholeSalePriceIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (WholeSalePrice should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue WholeSalePrice = new FieldValue()
                        {
                            FieldName = "WholeSalePrice",
                            Value = Convert.ToDouble(StyleWholeSalePriceIb.Value)
                        };
                        styleInfofieldValues.Add(WholeSalePrice);

                    }
                }


                FieldValueInbound styleWholeSalePriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "WholesalePriceCurrency");
                var varstyleWholeSalePriceCurrencyId = styleWholeSalePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleWholeSalePriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(styleWholeSalePriceCurrencyIdIb.Value)).ID);
                if (varstyleWholeSalePriceCurrencyId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (WholeSalePriceCurrency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleWholeSalePriceCurrencyId = new FieldValue()
                    {
                        FieldName = "WholeSalePriceCurrencyId",
                        Value = varstyleWholeSalePriceCurrencyId
                    };
                    styleInfofieldValues.Add(styleWholeSalePriceCurrencyId);
                }

                FieldValueInbound styleRetailPriceMarginIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPriceMargin");
                if (styleRetailPriceMarginIb == null || string.IsNullOrEmpty(Convert.ToString(styleRetailPriceMarginIb.Value)))
                {
                    FieldValue RetailPriceMargin = new FieldValue()
                    {
                        FieldName = "RetailPriceMargin",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(RetailPriceMargin);
                }
                else
                {
                    isNum = Double.TryParse(Convert.ToString(styleRetailPriceMarginIb.Value), out num);
                    //isNumInt = Int32.TryParse(Convert.ToString(styleRetailPriceMarginIb.Value), out num);
                    if (!isNum || (Convert.ToDouble(styleRetailPriceMarginIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPriceMargin should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        if (Convert.ToDouble(styleRetailPriceMarginIb.Value).ToString().Length > 5)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPriceMargin should be Numeric and should be less than 3 digit)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue RetailPriceMargin = new FieldValue()
                            {
                                FieldName = "RetailPriceMargin",
                                Value = Convert.ToDouble(styleRetailPriceMarginIb.Value)
                            };
                            styleInfofieldValues.Add(RetailPriceMargin);
                        }
                    }
                }


                //FieldValueInbound StyleRetailPriceMarginIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPriceMargin");
                //FieldValue styleRetailPriceMargin = new FieldValue()
                //{
                //    FieldName = "RetailPriceMargin",
                //    Value = string.IsNullOrEmpty(Convert.ToString(StyleRetailPriceMarginIb.Value)) ? null : StyleRetailPriceMarginIb.Value
                //};
                //styleInfofieldValues.Add(styleRetailPriceMargin);


                FieldValueInbound StyleRetailPriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPrice");
                if (StyleRetailPriceIb == null || string.IsNullOrEmpty(Convert.ToString(StyleRetailPriceIb.Value)))
                {
                    FieldValue RetailPrice = new FieldValue()
                    {
                        FieldName = "RetailPrice",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(RetailPrice);
                }
                else
                {
                    //isNumInt = Int32.TryParse(Convert.ToString(StyleRetailPriceIb.Value), out num);
                    isNum = Double.TryParse(Convert.ToString(StyleRetailPriceIb.Value), out num);
                    if (!isNum || (Convert.ToDouble(StyleRetailPriceIb.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPrice should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue RetailPrice = new FieldValue()
                        {
                            FieldName = "RetailPrice",
                            Value = Convert.ToDouble(StyleRetailPriceIb.Value)
                        };
                        styleInfofieldValues.Add(RetailPrice);
                    }
                }


                FieldValueInbound styleRetailPriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "RetailPricecurrency");
                var varstyleRetailPriceCurrencyId = styleRetailPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleRetailPriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(styleRetailPriceCurrencyIdIb.Value)).ID);
                if (varstyleRetailPriceCurrencyId == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (RetailPriceCurrency Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleRetailPriceCurrencyId = new FieldValue()
                    {
                        FieldName = "RetailPriceCurrencyId",
                        Value = varstyleRetailPriceCurrencyId
                    };
                    styleInfofieldValues.Add(styleRetailPriceCurrencyId);
                }


                FieldValueInbound StyleRemarkIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Notes");
                FieldValue styleRemark = new FieldValue()
                {
                    FieldName = "Remark",
                    Value = StyleRemarkIb == null || string.IsNullOrEmpty(Convert.ToString(StyleRemarkIb.Value)) ? null : StyleRemarkIb.Value
                };
                styleInfofieldValues.Add(styleRemark);


                FieldValueInbound styleFreeField1Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField1");
                FieldValue styleFreeField1 = new FieldValue()
                {
                    FieldName = "FreeField1",
                    Value = styleFreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField1Ib.Value)) ? null : styleFreeField1Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField1);

                FieldValueInbound styleFreeField2Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField2");
                FieldValue styleFreeField2 = new FieldValue()
                {
                    FieldName = "FreeField2",
                    Value = styleFreeField2Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField2Ib.Value)) ? null : styleFreeField2Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField2);

                FieldValueInbound styleFreeField3Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField3");
                FieldValue styleFreeField3 = new FieldValue()
                {
                    FieldName = "FreeField3",
                    Value = styleFreeField3Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField3Ib.Value)) ? null : styleFreeField3Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField3);

                FieldValueInbound styleFreeField4Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField4");
                FieldValue styleFreeField4 = new FieldValue()
                {
                    FieldName = "FreeField4",
                    Value = styleFreeField4Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField4Ib.Value)) ? null : styleFreeField4Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField4);

                FieldValueInbound styleFreeField5Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "FreeField5");
                FieldValue styleFreeField5 = new FieldValue()
                {
                    FieldName = "FreeField5",
                    Value = styleFreeField5Ib == null || string.IsNullOrEmpty(Convert.ToString(styleFreeField5Ib.Value)) ? null : styleFreeField5Ib.Value
                };
                styleInfofieldValues.Add(styleFreeField5);

                FieldValueInbound NumericValue1Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "NumericValue1");
                if (NumericValue1Ib == null || string.IsNullOrEmpty(Convert.ToString(NumericValue1Ib.Value)))
                {
                    FieldValue fvNumericValue1 = new FieldValue()
                    {
                        FieldName = "NumericValue1",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(fvNumericValue1);
                }
                else
                {
                    //  isNumInt = Int32.TryParse(Convert.ToString(NumericValue1Ib), out num);
                    isNum = Double.TryParse(Convert.ToString(NumericValue1Ib.Value), out num);
                    if (!isNum || (Convert.ToDouble(NumericValue1Ib.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (NumericValue1 should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvNumericValue1 = new FieldValue()
                        {
                            FieldName = "NumericValue1",
                            Value = Convert.ToDouble(NumericValue1Ib.Value)
                        };
                        styleInfofieldValues.Add(fvNumericValue1);

                    }
                }

                FieldValueInbound NumericValue2Ib = styleInfofieldValuesjson.Find(p => p.FieldName == "NumericValue2");
                if (NumericValue2Ib == null || string.IsNullOrEmpty(Convert.ToString(NumericValue2Ib.Value)))
                {
                    FieldValue fvNumericValue2 = new FieldValue()
                    {
                        FieldName = "NumericValue2",
                        Value = 0.00
                    };
                    styleInfofieldValues.Add(fvNumericValue2);
                }
                else
                {
                    //isNumInt = int.TryParse(Convert.ToString(NumericValue2Ib), out num);
                    isNum = Double.TryParse(Convert.ToString(NumericValue2Ib.Value), out num);
                    if (!isNum || (Convert.ToDouble(NumericValue2Ib.Value) < 0))
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (NumericValue2 should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue fvNumericValue2 = new FieldValue()
                        {
                            FieldName = "NumericValue2",
                            Value = Convert.ToDouble(NumericValue2Ib.Value)
                        };
                        styleInfofieldValues.Add(fvNumericValue2);
                    }
                }

                FieldValueInbound styleProductMaterialStatusIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ProductMaterialStatus");
                var varstyleProductMaterialStatusIb = styleProductMaterialStatusIb == null || string.IsNullOrEmpty(Convert.ToString(styleProductMaterialStatusIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleProductMaterialStatusIb.Value), 5).ID);//Workflow Status Ref Id=5
                if (varstyleProductMaterialStatusIb == -99999999)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (ProductMaterialStatus Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue styleProductMaterialStatusId = new FieldValue()
                    {
                        FieldName = "ProductMaterialStatus",
                        Value = varstyleProductMaterialStatusIb
                    };
                    styleInfofieldValues.Add(styleProductMaterialStatusId);
                }


                FieldValueInbound styleStylePatternNumberIb = styleInfofieldValuesjson.Find(p => p.FieldName == "StylePatternNumber");
                if(styleStylePatternNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleStylePatternNumberIb.Value)))
                {
                    FieldValue styleStylePatternNumber = new FieldValue()
                    {
                        FieldName = "StylePatternNumber",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleStylePatternNumber);
                }
                else 
                {
                    var styleStylePatternNumberIbval = styleStylePatternNumberIb.Value.ToString();
                    if (styleStylePatternNumberIbval.Length > 50)
                    {
                        styleStylePatternNumberIbval = styleStylePatternNumberIbval.Substring(0, 50);
                    }
                    FieldValue styleStylePatternNumber = new FieldValue()
                    {
                        FieldName = "StylePatternNumber",
                        Value = styleStylePatternNumberIbval
                    };
                    styleInfofieldValues.Add(styleStylePatternNumber);
                }
                
                FieldValueInbound stylePatternSpecNumberIb = styleInfofieldValuesjson.Find(p => p.FieldName == "PatternSpec#");
                if(stylePatternSpecNumberIb == null || string.IsNullOrEmpty(Convert.ToString(stylePatternSpecNumberIb.Value)))
                {
                    FieldValue stylePatternSpecNumber = new FieldValue()
                    {
                        FieldName = "PatternSpecNumber",
                        Value = null
                    };
                    styleInfofieldValues.Add(stylePatternSpecNumber);
                }
                else
                {
                    var stylePatternSpecNumberIbval = stylePatternSpecNumberIb.Value.ToString();
                    if (stylePatternSpecNumberIbval.Length > 50)
                    {
                        stylePatternSpecNumberIbval = stylePatternSpecNumberIbval.Substring(0, 50);
                    }
                    FieldValue stylePatternSpecNumber = new FieldValue()
                    {
                        FieldName = "PatternSpecNumber",
                        Value = stylePatternSpecNumberIbval
                    };
                    styleInfofieldValues.Add(stylePatternSpecNumber);
                }
                
                FieldValueInbound styleMarketSpecNumberIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MarkerSpec#");
                if(styleMarketSpecNumberIb == null || string.IsNullOrEmpty(Convert.ToString(styleMarketSpecNumberIb.Value)))
                {

                    FieldValue styleMarketSpecNumber = new FieldValue()
                    {
                        FieldName = "MarketSpecNumber",
                        Value = null
                    };
                    styleInfofieldValues.Add(styleMarketSpecNumber);
                }
                else
                {
                    var styleMarketSpecNumberIbval = styleMarketSpecNumberIb.Value.ToString();
                    if (styleMarketSpecNumberIbval.Length > 50)
                    {
                        styleMarketSpecNumberIbval = styleMarketSpecNumberIbval.Substring(0, 50);
                    }
                    FieldValue styleMarketSpecNumber = new FieldValue()
                    {
                        FieldName = "MarketSpecNumber",
                        Value = styleMarketSpecNumberIbval
                    };
                    styleInfofieldValues.Add(styleMarketSpecNumber);
                }

                FieldValueInbound styleDesignerIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Designer");
                var varDesigner = styleDesignerIb == null || string.IsNullOrEmpty(Convert.ToString(styleDesignerIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleDesignerIb.Value)).ID;
                if (varDesigner == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Designer Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue Designer = new FieldValue()
                    {
                        FieldName = "Designer",
                        Value = null
                    };
                    styleInfofieldValues.Add(Designer);
                }
                else
                {
                    FieldValue Designer = new FieldValue()
                    {
                        FieldName = "Designer",
                        Value = varDesigner
                    };
                    styleInfofieldValues.Add(Designer);
                }

                FieldValueInbound styleMaterialCoordinatorIb = styleInfofieldValuesjson.Find(p => p.FieldName == "MaterialCoordinator");
                var varMaterialCoordinator = styleMaterialCoordinatorIb == null || string.IsNullOrEmpty(Convert.ToString(styleMaterialCoordinatorIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleMaterialCoordinatorIb.Value)).ID;
                if (varMaterialCoordinator == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (MaterialCoordinator Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue MaterialCoordinator = new FieldValue()
                    {
                        FieldName = "MaterialCoordinator",
                        Value = null
                    };
                    styleInfofieldValues.Add(MaterialCoordinator);
                }
                else
                {
                    FieldValue MaterialCoordinator = new FieldValue()
                    {
                        FieldName = "MaterialCoordinator",
                        Value = varMaterialCoordinator
                    };
                    styleInfofieldValues.Add(MaterialCoordinator);
                }

                FieldValueInbound styleTechDesignerIb = styleInfofieldValuesjson.Find(p => p.FieldName == "TechnicalDesigner");
                var varTechDesigner = styleTechDesignerIb == null || string.IsNullOrEmpty(Convert.ToString(styleTechDesignerIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleTechDesignerIb.Value)).ID;
                if (varTechDesigner == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (TechnicalDesigner Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    FieldValue TechDesigner = new FieldValue()
                    {
                        FieldName = "TechDesigner",
                        Value = null
                    };
                    styleInfofieldValues.Add(TechDesigner);
                }
                else
                {
                    FieldValue TechDesigner = new FieldValue()
                    {
                        FieldName = "TechDesigner",
                        Value = varTechDesigner
                    };
                    styleInfofieldValues.Add(TechDesigner);
                }

                FieldValueInbound styleTrimSpecialistIb = styleInfofieldValuesjson.Find(p => p.FieldName == "TrimSpecialist");
                var varTrimSpecialist = styleTrimSpecialistIb == null || string.IsNullOrEmpty(Convert.ToString(styleTrimSpecialistIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleTrimSpecialistIb.Value)).ID;
                if (varTrimSpecialist == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (TrimSpecialist Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue TrimSpecialist = new FieldValue()
                    {
                        FieldName = "TrimSpecialist",
                        Value = varTrimSpecialist
                    };
                    styleInfofieldValues.Add(TrimSpecialist);
                }

                FieldValueInbound styleProdSpecialistIb = styleInfofieldValuesjson.Find(p => p.FieldName == "ProductSpecialist");
                var varProdSpecialist = styleProdSpecialistIb == null || string.IsNullOrEmpty(Convert.ToString(styleProdSpecialistIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleProdSpecialistIb.Value)).ID;
                if (varProdSpecialist == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (ProductSpecialist Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue ProdSpecialist = new FieldValue()
                    {
                        FieldName = "ProdSpecialist",
                        Value = varProdSpecialist
                    };
                    styleInfofieldValues.Add(ProdSpecialist);
                }

                FieldValueInbound styleMerchandiserIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Merchandiser/Buyer");
                var varMerchandiser = styleMerchandiserIb == null || string.IsNullOrEmpty(Convert.ToString(styleMerchandiserIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleMerchandiserIb.Value)).ID;
                if (varMerchandiser == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Merchandiser/Buyer Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue Merchandiser = new FieldValue()
                    {
                        FieldName = "Merchandiser",
                        Value = varMerchandiser
                    };
                    styleInfofieldValues.Add(Merchandiser);
                }

                FieldValueInbound styleResponsibleIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Responsible");
                var varResponsible = styleResponsibleIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleResponsibleIdIb.Value)) ? null : (int?)userMapper.GetByName(Convert.ToString(styleResponsibleIdIb.Value)).ID;
                if (varResponsible == Convert.ToInt32(-99999999))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + " (Responsible Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                }
                else
                {
                    FieldValue ResponsibleId = new FieldValue()
                    {
                        FieldName = "ResponsibleId",
                        Value = varResponsible
                    };
                    styleInfofieldValues.Add(ResponsibleId);
                }



                FieldValue ModifyDate = new FieldValue()
                {
                    /*start - 05062020 changed by Rakshanda for performance issue*/
                    //FieldName = "ModifyDate",
                    //Value = Convert.ToString(styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(StyleCodeIb.Value)).column.ModifyDate)

                    FieldName = "ModifyDate",
                    Value = styleInfo.column.ModifyDate
                    /*end - 05062020 changed by Rakshanda for performance issue*/
                };

                styleInfofieldValues.Add(ModifyDate);

                FieldValue ModifyId = new FieldValue()
                {
                    /*start - 05062020 changed by Rakshanda for performance issue*/
                    //FieldName = "ModifyId",
                    //Value = Convert.ToString(styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(StyleCodeIb.Value)).column.ModifyId)

                    FieldName = "ModifyId",
                    Value = styleInfo.column.ModifyId
                    /*start - 05062020 changed by Rakshanda for performance issue*/
                };
                styleInfofieldValues.Add(ModifyId);

                FieldValueInbound styleCreateDateIb = styleInfofieldValuesjson.Find(p => p.FieldName == "CreateDate");
                if (styleCreateDateIb == null || string.IsNullOrEmpty(Convert.ToString(styleCreateDateIb.Value)) || (Convert.ToString(styleCreateDateIb.Value) == "0"))
                {
                    FieldValue styleCreateDate = new FieldValue()
                    {
                        FieldName = "CreateDate",
                        Value = ""
                    };
                    styleInfofieldValues.Add(styleCreateDate);
                }

                else
                {
                    DateTime dtTime = Convert.ToDateTime(styleCreateDateIb.Value, System.Globalization.CultureInfo.InvariantCulture);
                    FieldValue styleCreateDate = new FieldValue()
                    {
                        FieldName = "CreateDate",
                        //Value = Convert.ToDateTime(styleCreateDateIb.Value).ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                        Value = dtTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                    };
                    styleInfofieldValues.Add(styleCreateDate);
                }
                #endregion

                #region extended field 
                SubEntityInbound StyleExtendedFields = Inbound.StyleInboundInfo.subEntities.Find(p => p.SubEntity == "StyleExtendedFields");
                if (StyleExtendedFields != null || !string.IsNullOrEmpty(Convert.ToString(StyleExtendedFields)))
                {
                    DateTimeFormatInfo dateFormat = new DateTimeFormatInfo();
                    DateTime date1 = DateTime.MinValue;

                    string ExtendedFieldData = File.ReadAllText(ExtendedFieldJson);
                    ExendedFieldsRequestRoot extendedFieldsJSON = JsonConvert.DeserializeObject<ExendedFieldsRequestRoot>(ExtendedFieldData);
                    List<FieldList> styleInfofieldSubEntity_Code = new List<FieldList>();
                    styleInfofieldSubEntity_Code = extendedFieldsJSON.ExtendedFieldList;
                    List<string> styleInfoSubentitiesFieldvalues = new List<string>();
                    foreach (var Exist_Name in styleInfofieldSubEntity_Code)
                    {
                        styleInfoSubentitiesFieldvalues.Add(Exist_Name.XMLELEMENTNAME);
                    }
                    foreach (var ext in styleInfoSubentitiesFieldvalues)
                    {
                        var apifieldname = styleInfofieldSubEntity_Code.Where(x => x.XMLELEMENTNAME == ext).Select(x => x.APIFIELDNAME).FirstOrDefault();
                        var fieldsstyle = StyleExtendedFields.FieldValues.Select(x => x.FieldName).ToList();
                        if (fieldsstyle.Contains(ext))
                        {
                            FieldValueInbound fvMainextendedIb = StyleExtendedFields.FieldValues.Find(p => p.FieldName == ext);
                            var FieldType = styleInfofieldSubEntity_Code.Where(x => x.APIFIELDNAME == apifieldname).Select(x => x.FIELDTYPE).FirstOrDefault();
                            if (FieldType.ToUpper() == "Text".ToUpper())
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = apifieldname,
                                    Value = fvMainextendedIb.Value
                                };
                                styleInfofieldValues.Add(fvMainExtended);
                            }
                            else if (FieldType.ToUpper() == "Number".ToUpper())
                            {
                                FieldValue fvMainExtended = new FieldValue()
                                {
                                    FieldName = apifieldname,
                                    Value = fvMainextendedIb.Value
                                };
                                styleInfofieldValues.Add(fvMainExtended);
                            }
                            else if (FieldType.ToUpper() == "Date".ToUpper())
                            {
                                if (fvMainextendedIb == null || string.IsNullOrEmpty(Convert.ToString(fvMainextendedIb)))
                                {
                                    FieldValue fvMainExtended = new FieldValue()
                                    {
                                        FieldName = apifieldname,
                                        Value = null
                                    };
                                    styleInfofieldValues.Add(fvMainExtended);
                                }
                                else
                                {
                                    if (DateTime.TryParseExact(Convert.ToString(fvMainextendedIb.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                                    {
                                        FieldValue fvExtended = new FieldValue()
                                        {
                                            FieldName = apifieldname,
                                            Value = fvMainextendedIb.Value
                                        };
                                        styleInfofieldValues.Add(fvExtended);
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgStyleFailed + "( Time extended field format is incorrect )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                        var check_val = Extendedfield.GetByName((Convert.ToString(m)), apifieldname);
                                        if (check_val != 0)
                                        {
                                            extdrd.Add(check_val);
                                        }
                                    }
                                    string extval = string.Join(",", extdrd);
                                    //var check_val = EXc.GetByCode((Convert.ToString(fvMainextendedIb.Value)), ext);
                                    if (Convert.ToString(extval) != null && extval != "")
                                    {
                                        FieldValue fvExtended = new FieldValue()
                                        {
                                            FieldName = apifieldname,
                                            Value = extval
                                        };
                                        styleInfofieldValues.Add(fvExtended);
                                    }
                                }
                            }
                            else if (FieldType.ToUpper() == "CheckBox".ToUpper())
                            {
                                string checkboxextended = fvMainextendedIb == null || string.IsNullOrEmpty(fvMainextendedIb.Value.ToString()) ? null : fvMainextendedIb.Value.ToString();
                                var Ischeckboxextended = checkboxextended;

                                if (Ischeckboxextended == null)
                                {
                                    Ischeckboxextended = null;
                                }
                                if (Ischeckboxextended.ToUpper() == "YES")
                                {
                                    Ischeckboxextended = "true";
                                }
                                else if (Ischeckboxextended.ToUpper() == "NO")
                                {
                                    Ischeckboxextended = "false";
                                }
                                FieldValue fvExtended = new FieldValue()
                                {
                                    FieldName = apifieldname,
                                    Value = Ischeckboxextended
                                };
                                styleInfofieldValues.Add(fvExtended);
                            }
                        }
                    }
                }
                #endregion


                /*===================================subentities=================================================*/
                #region To display on Style Overview page.
                SubEntity supplierSubEntityObj = new SubEntity();
                {
                    SubEntityInbound styleSupplier = Inbound.StyleInboundInfo.subEntities.Find(p => p.SubEntity == "StyleSuppliers");
                    List<FieldValue> styleSupplierIb = new List<FieldValue>();

                    SubEntity supplierIb = new SubEntity();
                    supplierIb.subEntity = "StyleSuppliers";


                    List<FieldValueInbound> styleFieldValuesJson = Inbound.StyleInboundInfo.fieldValues;
                    FieldValueInbound CodeIb = styleFieldValuesJson.Find(p => p.FieldName == "Preferred/MainSupplier");
                    FieldValue Name = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (supMapper.GetByCode(Convert.ToString(CodeIb.Value)).Name)
                    };
                    styleSupplierIb.Add(Name);
                    supplierIb.fieldValues = styleSupplierIb;

                    FieldValue StyleId = new FieldValue()
                    {
                        FieldName = "StyleId",
                        Value = Convert.ToInt32(requestPayload.key)
                    };
                    styleSupplierIb.Add(StyleId);
                    supplierIb.fieldValues = styleSupplierIb;

                    //FieldValue SupplierId = new FieldValue()
                    //{
                    //    FieldName = "SupplierId",
                    //    Value = StyleId == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (CodeIb.Value)
                    //};
                    //styleSupplierIb.Add(SupplierId);
                    supplierIb.fieldValues = styleSupplierIb;

                    FieldValue code = new FieldValue()
                    {
                        FieldName = "Code",
                        Value = StyleId == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (CodeIb.Value)
                    };
                    styleSupplierIb.Add(code);
                    supplierIb.fieldValues = styleSupplierIb;

                    FieldValue CountryId = new FieldValue()
                    {
                        FieldName = "Country",
                        Value = (supMapper.GetByCode(Convert.ToString(CodeIb.Value)).ID)
                    };
                    styleSupplierIb.Add(CountryId);
                    supplierIb.fieldValues = styleSupplierIb;

                    FieldValue PurchasePrice = new FieldValue()
                    {
                        FieldName = "PurchasePriceCurrency",
                        Value = (supMapper.GetByCode(Convert.ToString(CodeIb.Value)).PurcCurrId)

                    };
                    styleSupplierIb.Add(PurchasePrice);
                    supplierIb.fieldValues = styleSupplierIb;

                }
                #endregion

                #region update supplier

                requestPayload.subEntities = new List<CommonCL.SubEntity>();

                foreach (var varsup in Inbound.StyleInboundInfo.subEntities.Where(p => p.SubEntity == "StyleSuppliers"))
                {
                    List<FieldValue> styleInfosubFieldValues = new List<FieldValue>();
                    SubEntity supplierInformationSubEntity = new SubEntity();

                    supplierInformationSubEntity.subEntity = "StyleSuppliers";

                    FieldValue StyleId = new FieldValue()
                    {
                        FieldName = "StyleId",
                        Value = Convert.ToInt32(requestPayload.key)
                    };
                    styleInfosubFieldValues.Add(StyleId);
                    supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;

                    FieldValueInbound CodeIb = varsup.FieldValues.Find(p => p.FieldName == "SupplierCode");

                    FieldValue Name = new FieldValue()
                    {
                        FieldName = "Name",
                        //Value = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : stylesupplierDetailListMapper.GetSupplierDetailListUpdate(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Name
                        Value = CodeIb == null || string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Name
                    };
                    styleInfosubFieldValues.Add(Name);
                    supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;

                    supplierInformationSubEntity.key = (stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.SupplierId);
                    var suppIDIb = (suppliername.GetByName(Convert.ToString(CodeIb.Value)).ID);
                    if (suppIDIb == -99999999)
                    {

                    }
                    else
                    {
                        FieldValue Id = new FieldValue()
                        {
                            FieldName = "Id",
                            //Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (int?)(stylesupplierDetailListMapper.GetSupplierDetailListUpdate(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Id)
                            Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (int?)(stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Id)
                        };

                        styleInfosubFieldValues.Add(Id);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;


                        FieldValue SupplierId = new FieldValue()
                        {
                            FieldName = "SupplierId",
                            //Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (int?)(stylesupplierDetailListMapper.GetSupplierDetailListUpdate(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.SupplierId)
                            Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (int?)(stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.SupplierId)
                        };
                        styleInfosubFieldValues.Add(SupplierId);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;

                        FieldValue Code = new FieldValue()
                        {
                            FieldName = "Code",
                            //Value = StyleId == null || string.IsNullOrEmpty(Convert.ToString(StyleId.Value)) ? null : (stylesupplierDetailListMapper.GetSupplierDetailListUpdate(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Code)
                            Value = StyleId == null || string.IsNullOrEmpty(Convert.ToString(StyleId.Value)) ? null : (stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Code)
                        };
                        styleInfosubFieldValues.Add(Code);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;


                        FieldValue SupplierName = new FieldValue()
                        {
                            FieldName = "SupplierName",
                            //Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (stylesupplierDetailListMapper.GetSupplierDetailListUpdate(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Supplier.Name)
                            Value = string.IsNullOrEmpty(Convert.ToString(CodeIb.Value)) ? null : (stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Supplier.Name)
                        };
                        styleInfosubFieldValues.Add(SupplierName);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;


                        FieldValueInbound StylePurchasePriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Purchase Price");
                        if (StylePurchasePriceIb == null || string.IsNullOrEmpty(Convert.ToString(StylePurchasePriceIb.Value)))
                        {
                            FieldValue PurchasePrice = new FieldValue()
                            {
                                FieldName = "PurchasePrice",
                                Value = 0.00
                            };
                            styleInfosubFieldValues.Add(PurchasePrice);
                            supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(StylePurchasePriceIb.Value), out num);
                            if (!isNum || (Convert.ToDouble(StylePurchasePriceIb.Value) < 0) && (Convert.ToDouble(StylePurchasePriceIb.Value) > 100))
                            {
                                logflag = 1;
                                // System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style import successfully, Error while saving supplier information in overview ( PurchasePrice should be Numeric )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgUpdate + "Error while saving supplier information in overview ( PurchasePrice should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue PurchasePrice = new FieldValue()
                                {
                                    FieldName = "PurchasePrice",
                                    Value = Convert.ToDouble(StylePurchasePriceIb.Value)
                                };
                                styleInfosubFieldValues.Add(PurchasePrice);
                                supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;
                            }
                        }


                        var PurchasePriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Purchase Price Currency");
                        FieldValue PurchasePriceCurrencyId = new FieldValue()
                        {
                            FieldName = "PurchasePriceCurrencyId",
                            Value = PurchasePriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(PurchasePriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(PurchasePriceCurrencyIdIb.Value)).ID)
                        };
                        styleInfosubFieldValues.Add(PurchasePriceCurrencyId);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;


                        FieldValueInbound StyleCostPriceIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Cost Price");
                        if (StyleCostPriceIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostPriceIb.Value)))
                        {
                            FieldValue StyleCostPrice = new FieldValue()
                            {
                                FieldName = "CostPrice",
                                Value = 0.00
                            };
                            styleInfosubFieldValues.Add(StyleCostPrice);
                            supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;
                        }
                        else
                        {
                            isNum = Double.TryParse(Convert.ToString(StyleCostPriceIb.Value), out num);
                            if (!isNum || (Convert.ToDouble(StyleCostPriceIb.Value) < 0))
                            {
                                logflag = 1;
                                //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Style import successfully, Error while saving supplier information in overview (CostPrice should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgUpdate + "Error while saving supplier information in overview (CostPrice should be Numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue StyleCostPrice = new FieldValue()
                                {
                                    FieldName = "CostPrice",
                                    Value = Convert.ToDouble(StyleCostPriceIb.Value)
                                };
                                styleInfosubFieldValues.Add(StyleCostPrice);
                                supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;
                            }
                        }


                        var CostPriceCurrencyIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Cost Price Currency");
                        FieldValue CostPriceCurrencyId = new FieldValue()
                        {
                            FieldName = "CostPriceCurrencyId",
                            Value = CostPriceCurrencyIdIb == null || string.IsNullOrEmpty(Convert.ToString(CostPriceCurrencyIdIb.Value)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(CostPriceCurrencyIdIb.Value)).ID)
                        };
                        styleInfosubFieldValues.Add(CostPriceCurrencyId);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;

                        int? countryId = (stylesupplierDetailListMapper.GetSupplierDetailListUpdateByName(Convert.ToString(StyleId.Value), Convert.ToString(CodeIb.Value)).column.Supplier.CountryId);
                        if (countryId == null)
                        {
                            FieldValue CountryId = new FieldValue()
                            {
                                FieldName = "CountryId",
                                Value = null
                            };
                            styleInfosubFieldValues.Add(CountryId);
                        }
                        else
                        {
                            FieldValue CountryId = new FieldValue()
                            {
                                FieldName = "CountryId",
                                Value = countryId
                            };
                            styleInfosubFieldValues.Add(CountryId);
                        }


                        FieldValue IsModified = new FieldValue()
                        {
                            FieldName = "IsModified",
                            Value = 0
                        };
                        styleInfosubFieldValues.Add(IsModified);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;


                        FieldValue IntgStatus = new FieldValue()
                        {
                            FieldName = "IntgStatus",
                            Value = 0
                        };
                        styleInfosubFieldValues.Add(IntgStatus);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;


                        FieldValue Status = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = 0
                        };
                        styleInfosubFieldValues.Add(Status);
                        supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;

                        FieldValueInbound styleSupplierAgentIdIb = styleInfofieldValuesjson.Find(p => p.FieldName == "Agent");
                        var varstyleSupplierAgentIdId = styleSupplierAgentIdIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierAgentIdIb.Value)) ? null : (int?)(supMapper.GetSupplierIdbyName(Convert.ToString(styleSupplierAgentIdIb.Value)).ID);
                        if (varstyleSupplierAgentIdId == -99999999)
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgUpdate + "Error in supplier section (Agent Dropdown value is incorrect)." + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            FieldValue styleSupplierAgentIdId = new FieldValue()
                            {
                                FieldName = "AgentId",
                                Value = varstyleSupplierAgentIdId
                            };
                            styleInfosubFieldValues.Add(styleSupplierAgentIdId);
                            supplierInformationSubEntity.fieldValues = styleInfosubFieldValues;
                        }
                    }
                    requestPayload.subEntities.Add(supplierInformationSubEntity);
                }
                #endregion
                requestPayload.fieldValues = styleInfofieldValues;

                requestPayload.notificationMessageKey = "UPDATED_STYLE_OVERVIEW";
                requestPayload.subEntities.Add(supplierSubEntityObj);
                //requestPayload.subEntities.Add(supplierInformationSubEntity);

                requestPayload.modifyId = userId;
                requestPayload.createId = userId;
                requestPayload.userId = userId;
                requestPayload.idGenContextVal = "[\"\"]";
                requestPayload.schema = schema;

                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<StyleOverviewSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleOverviewSaveRequestRoot>(
                           APIList.STYLE_DATA_SAVE,
                           requestPayload,
                           AppConfigValues.headers
                       );

                    string response = request.GetResponseJson();

                    StyleOverviewSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleOverviewSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgUpdate + "Error in overview section while updatng supplier because Overview API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    return "success";
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains(" Error converting value") || ex.Message.Contains("After parsing a value an unexpected character was encountered"))
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format" + " in Style Overview" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess"; //1106
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in Style Overview." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess"; //1106
                }
            }
        }



        public T GetInfo<T>(string apiUrl, string entityName, string pageType, int styleId)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            UserInfo userInfoObj = new UserInfo();
            UserInfoResponseRoot userInfo = userInfoObj.GetUserInfo();
            LayoutDataGetRequestRoot requestPayloadObj = new LayoutDataGetRequestRoot()
            {
                roleId = userInfo.roleIds,
                userId = userInfo.userId,
                personalizationId = 0,
                entity = entityName,
                pageType = pageType,
                dataFilter = new DataFilter()
                {
                    Conditions = new List<Condition>()
                    {
                        new Condition()
                        {
                        fieldName = "StyleId",
                        @operator = "=",
                        value = Convert.ToString(styleId)
                        },
                        new Condition()
                        {
                            fieldName="1",
                            @operator = "=",
                            value = "1"
                        }

                    }
                },
                pageInfo = null,
                schema = schema
            };

            ExecuteAPI<LayoutDataGetRequestRoot> apiCaller = new ExecuteAPICL.ExecuteAPI<LayoutDataGetRequestRoot>(
                           APIList.VIEW_LAYOUT_DATA_GET,
                           requestPayloadObj,
                           AppConfigValues.headers
                       );


            return apiCaller.GetResponse<T>();


        }



    }
}