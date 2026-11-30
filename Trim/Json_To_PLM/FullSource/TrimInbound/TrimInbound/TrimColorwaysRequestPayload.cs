using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimColorways.Save.Request;
using ProductDevelopmentCL.TrimColorways.Save.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrimInbound.TrimInboundClasses;
using ViewCL.OData.TrimRespose;
using static TrimInbound.EnumCollections;

namespace TrimInbound
{
    public class TrimColorwaysRequestPayload
    {
        List<string> lst = new List<string>();
        private int logflag = 0;
        public string TrimColorways(string filename, string filecontents, int trimId)
        {
            GenericLookupMapper glMapper = new GenericLookupMapper();
            TempIDGeneration tempIDGeneration = new TempIDGeneration();
            ColorInfo colorInfo = new ColorInfo();
            //TrimOverViewMapper trimOverViewMapper = new TrimOverViewMapper();
            //DataDictionaryClass datadic = new DataDictionaryClass();
            int DeserializeFlag = 1;
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            string ColorStatus = System.Configuration.ConfigurationManager.AppSettings["ColorStatus"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string ErrormsgTrimFailed = "Error: Trim cannot be imported.Error in TrimColorway section ";
            try
            {
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                DeserializeFlag = 2;
                int key = 0;
                //int trimId = 0;
                OTrimDataGetResponseRoot trimResponseData;

                string trimCode = "";
                string trimName = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Name").Value);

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

                // int trimId = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.Id;

                TrimColorwaysSaveRequestRoot requestPayload = new TrimColorwaysSaveRequestRoot();
                requestPayload.trimId = trimId;
                List<TrimInboundClasses.TrimColorway> trimColorsIp = inbound.TrimColorway;
                List<ProductDevelopmentCL.TrimColorways.Save.Request.TrimColorway> lstTrimColorways = new List<ProductDevelopmentCL.TrimColorways.Save.Request.TrimColorway>();
                List<object> lstDuplicateColors = new List<object>();
                foreach (var color in trimColorsIp)
                {
                    ProductDevelopmentCL.TrimColorways.Save.Request.TrimColorway trimColorway = new ProductDevelopmentCL.TrimColorways.Save.Request.TrimColorway();
                    object colorCode = color.FieldValues.Find(p => p.FieldName == "Code").Value;
                    if (lstDuplicateColors.Contains(colorCode) && Convert.ToString(colorCode) != string.Empty)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + " " + ErrormsgTrimFailed + "(Duplicate Color not allowed)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        goto End;
                    }
                    else
                    {
                        lstDuplicateColors.Add(colorCode);
                        if (Convert.ToString(colorCode) == string.Empty)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + " " + ErrormsgTrimFailed + "(Color Code is missing or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            goto End;
                        }
                        else
                        {
                            #region IF

                            var colorCodeExist = colorInfo.GetColorInfoByCode(Convert.ToString(colorCode));
                            if (colorCodeExist != null)
                            {
                                var trimColorwayValueObject = colorCodeExist;
                                //if (trimColorwayValueObject.column.Type == Convert.ToInt32(colorTypesEnum.Single) || trimColorwayValueObject.column.Type == Convert.ToInt32(colorTypesEnum.Print))
                                //{
                                object fvUserDefinedThreeIb = trimColorwayValueObject.column.UserDefinedThree == 0 ? "" : trimColorwayValueObject.column.UserDefinedThree.ToString();
                                object fvRedValueIb = trimColorwayValueObject.column.RedValue;
                                object fvDefaultAttachmentIb = color.FieldValues.Find(p => p.FieldName == "DefaultAttachment");
                                object fvUserDefinedOneIb = trimColorwayValueObject.column.UserDefinedOne == 0 ? "" : trimColorwayValueObject.column.UserDefinedOne.ToString();
                                object fvColorwayFamilyIdIb = trimColorwayValueObject.column.ColorwayFamilyId == 0 ? "" : trimColorwayValueObject.column.ColorwayFamilyId.ToString();
                                object fvNameIb = string.IsNullOrEmpty(trimColorwayValueObject.column.Name) ? "" : trimColorwayValueObject.column.Name;
                                object fvImageCustomIb = string.IsNullOrEmpty(trimColorwayValueObject.column.ImageCustom) ? "" : trimColorwayValueObject.column.ImageCustom;
                                object fvCodeIb = string.IsNullOrEmpty(trimColorwayValueObject.column.Code) ? "" : trimColorwayValueObject.column.Code;
                                object fvGreenValueIb = trimColorwayValueObject.column.GreenValue;
                                object fvUserDefinedTwoIb = trimColorwayValueObject.column.UserDefinedTwo == 0 ? "" : trimColorwayValueObject.column.UserDefinedTwo.ToString();
                                object fvCyanValueIb = trimColorwayValueObject.column.CyanValue;
                                object fvMagentaValueIb = trimColorwayValueObject.column.MagentaValue;
                                object fvNRFCodeIb = string.IsNullOrEmpty(trimColorwayValueObject.column.NRFCode) ? "" : trimColorwayValueObject.column.NRFCode;
                                object fvBValueIb = trimColorwayValueObject.column.BValue;
                                object fvFreeFieldThreeIb = string.IsNullOrEmpty(trimColorwayValueObject.column.FreeFieldThree) ? "" : trimColorwayValueObject.column.FreeFieldThree;
                                object fvAValueIb = trimColorwayValueObject.column.AValue;
                                object fvErpCodeIb = string.IsNullOrEmpty(trimColorwayValueObject.column.ErpCode) ? "" : trimColorwayValueObject.column.ErpCode;
                                object fvStatusIb = trimColorwayValueObject.column.Status == 0 ? "" : trimColorwayValueObject.column.Status.ToString(); ;
                                object fvKeyValueIb = trimColorwayValueObject.column.KeyValue;
                                object fvColorPaletteIdIb = null;
                                object fvAltNameIb = string.IsNullOrEmpty(trimColorwayValueObject.column.AltName) ? "" : trimColorwayValueObject.column.AltName;
                                object fvColorrngIdIb = trimColorwayValueObject.column.Id;
                                object fvHexValueIb = string.IsNullOrEmpty(trimColorwayValueObject.column.HexValue) ? "" : trimColorwayValueObject.column.HexValue;
                                object fvBlueValueIb = trimColorwayValueObject.column.BlueValue;
                                object fvIsDefaultIb = "";
                                object fvFreeFieldOneIb = string.IsNullOrEmpty(trimColorwayValueObject.column.FreeFieldOne) ? "" : trimColorwayValueObject.column.FreeFieldOne;
                                object fvSubTypeIb = trimColorwayValueObject.column.SubType == 0 ? "" : trimColorwayValueObject.column.SubType.ToString();
                                object fvTypeIb = trimColorwayValueObject.column.Type;
                                object fvImageIb = string.IsNullOrEmpty(trimColorwayValueObject.column.Image) ? "" : trimColorwayValueObject.column.Image;
                                object fvImageThumbIb = string.IsNullOrEmpty(trimColorwayValueObject.column.ImageThumb) ? "" : trimColorwayValueObject.column.ImageThumb;
                                object fvLightValueIb = trimColorwayValueObject.column.LightValue;
                                object fvColorwayShadeIdIb = trimColorwayValueObject.column.Shade == 0 ? "" : trimColorwayValueObject.column.Shade.ToString();
                                object fvPantoneCodeIb = string.IsNullOrEmpty(trimColorwayValueObject.column.PantoneCode) ? "" : trimColorwayValueObject.column.PantoneCode;
                                object fvDescriptionIb = string.IsNullOrEmpty(trimColorwayValueObject.column.Description) ? "" : trimColorwayValueObject.column.Description;
                                object fvYellowValueIb = trimColorwayValueObject.column.YellowValue;
                                object fvFreeFieldTwoIb = string.IsNullOrEmpty(trimColorwayValueObject.column.FreeFieldTwo) ? "" : trimColorwayValueObject.column.FreeFieldTwo;
                                object fvSeasonIdIb = trimColorwayValueObject.column.SeasonId == 0 ? "" : trimColorwayValueObject.column.SeasonId.ToString();
                                object fvTempIdIb = tempIDGeneration.GetTempID();
                                object fvColorImageIb = null;

                                colorTypesEnum type;
                                Enum.TryParse<colorTypesEnum>(Convert.ToString(fvTypeIb), out type);

                                List<FieldValue> trimColorwayFieldValues = new List<FieldValue>();

                                trimColorwayFieldValues.Add(new FieldValue()
                                {
                                    FieldName = "TrimId",
                                    Value = trimId
                                });
                                var Ismain = color.FieldValues.Where(p => p.FieldName == "Main").Select(x => x.Value).FirstOrDefault().ToString();
                                string ismainib = Ismain == null || string.IsNullOrEmpty(Ismain) ? "" : Ismain;
                                var IsIsMain = ismainib;
                                if (IsIsMain.ToUpper() == "Yes".ToUpper())
                                {
                                    IsIsMain = "1";
                                }
                                else if (IsIsMain.ToUpper() == "No".ToUpper())
                                {
                                    IsIsMain = "0";
                                }
                                else if (string.IsNullOrEmpty(IsIsMain))
                                {
                                    IsIsMain = "0";
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : IsMain value is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                FieldValue Ismainval = new FieldValue()
                                {
                                    FieldName = "IsDefault",
                                    Value = IsIsMain
                                };
                                trimColorwayFieldValues.Add(Ismainval);
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Code", Value = fvCodeIb });
                                var Nameval = color.FieldValues.Where(x => x.FieldName == "Name").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(Nameval))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Name", Value = fvNameIb });
                                }
                                else
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Name", Value = Nameval.Length > 255 ? Nameval.Substring(0, 255) : Nameval });
                                }
                                var matdescription = color.FieldValues.Where(x => x.FieldName == "Description").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(matdescription))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Description", Value = fvDescriptionIb });
                                }
                                else
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Description", Value = matdescription.Length > 1024 ? matdescription.Substring(0, 1024) : matdescription });
                                }
                                var Type = color.FieldValues.Where(p => p.FieldName == "Type").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(Type))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Type", Value = type });
                                }
                                else
                                {
                                    if (Type.ToUpper() == "Single".ToUpper())
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Type", Value = (int)EnumCollections.colorTypesEnum.Single });
                                    }
                                    else if (Type.ToUpper() == "Combination".ToUpper())
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Type", Value = (int)EnumCollections.colorTypesEnum.Combination });
                                    }
                                    else if (Type.ToUpper() == "Print".ToUpper())
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Type", Value = (int)EnumCollections.colorTypesEnum.Print });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : Type is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                var fvstatus = color.FieldValues.Where(p => p.FieldName == "Status").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvstatus))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Status", Value = fvStatusIb });
                                }
                                else
                                {
                                    var colstatus = glMapper.GetByName(fvstatus, 5).ID;//"Workflow Status" Ref ID=5
                                    if (colstatus != -99999999)
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Status", Value = colstatus });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : Status is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }

                                }
                                var fvpantone = color.FieldValues.Where(p => p.FieldName == "Pantone").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvpantone))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = fvPantoneCodeIb });
                                }
                                else
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = fvpantone.Length > 50 ? fvpantone.Substring(0, 50) : fvpantone });
                                }
                                var fvNRF = color.FieldValues.Where(p => p.FieldName == "NRF").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvNRF))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = fvNRFCodeIb });
                                }
                                else
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = fvNRF.Length > 50 ? fvNRF.Substring(0, 50) : fvNRF });
                                }
                                var fvSHade = color.FieldValues.Where(p => p.FieldName == "Shade").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvSHade))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorwayShadeId", Value = fvColorwayShadeIdIb });
                                }
                                else
                                {
                                    var colshade = glMapper.GetByName(fvSHade, 60).ID;// "Color Shade" Ref ID=60
                                    if (colshade != -99999999)
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorwayShadeId", Value = colshade });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : Shade is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }

                                }
                                var fvSubType = color.FieldValues.Where(p => p.FieldName == "SubType").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvSubType))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = fvSubTypeIb });
                                }
                                else
                                {
                                    var colsubtype = glMapper.GetByName(fvSubType, 105).ID;// "Color Sub Type" Ref ID=105
                                    if (colsubtype != -99999999)
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "SubType", Value = colsubtype });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : Sub Type is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                var fvColorFamily = color.FieldValues.Where(p => p.FieldName == "ColorFamily").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvColorFamily))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = fvColorwayFamilyIdIb });
                                }
                                else
                                {
                                    var colFamily = glMapper.GetByName(fvColorFamily, 106).ID;// "Color Family" Ref ID=106
                                    if (colFamily != -99999999)
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorwayFamilyId", Value = colFamily });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : Color Family is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                var fvSeason = color.FieldValues.Where(p => p.FieldName == "Season").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvSeason))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "SeasonId", Value = fvSeasonIdIb });
                                }
                                else
                                {
                                    var colSeason = glMapper.GetByName(fvSeason, 58).ID;// "Season" Ref ID=58
                                    if (colSeason != -99999999)
                                    {
                                        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "SeasonId", Value = colSeason });
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : Season is invalid" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }
                                var fvErpCode = color.FieldValues.Where(p => p.FieldName == "ERPColorCode").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvErpCode))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = fvErpCodeIb });
                                }
                                else
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ErpCode", Value = fvErpCode.Length > 50 ? fvErpCode.Substring(0, 50) : fvErpCode });
                                }
                                var fvAltName = color.FieldValues.Where(p => p.FieldName == "Alt.ColorName").Select(x => x.Value).FirstOrDefault().ToString();
                                if (string.IsNullOrEmpty(fvAltName))
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = fvAltNameIb });
                                }
                                else
                                {
                                    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = fvAltName.Length > 255 ? fvAltName.Substring(0, 255) : fvAltName });
                                }
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "UserDefinedThree", Value = fvUserDefinedThreeIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "RedValue", Value = fvRedValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "DefaultAttachment", Value = fvDefaultAttachmentIb == null || string.IsNullOrEmpty(Convert.ToString(fvDefaultAttachmentIb)) ? null : fvDefaultAttachmentIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "UserDefinedOne", Value = fvUserDefinedOneIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "MagentaValue", Value = fvMagentaValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ImageCustom", Value = fvImageCustomIb == null || string.IsNullOrEmpty(Convert.ToString(fvImageCustomIb)) ? null : fvImageCustomIb });

                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "GreenValue", Value = fvGreenValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "UserDefinedTwo", Value = fvUserDefinedTwoIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "CyanValue", Value = fvCyanValueIb });

                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "BValue", Value = fvBValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "FreeFieldThree", Value = fvFreeFieldThreeIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "AValue", Value = fvAValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "KeyValue", Value = fvKeyValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorPaletteId", Value = fvColorPaletteIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvColorPaletteIdIb)) ? "" : fvColorPaletteIdIb });

                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorRangeId", Value = fvColorrngIdIb == null || string.IsNullOrEmpty(Convert.ToString(fvColorrngIdIb)) ? "" : fvColorrngIdIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "HexValue", Value = fvHexValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "BlueValue", Value = fvBlueValueIb });

                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "FreeFieldOne", Value = fvFreeFieldOneIb });

                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Image", Value = fvImageIb == null || string.IsNullOrEmpty(Convert.ToString(fvImageIb)) ? "" : fvImageIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ImageThumb", Value = fvImageThumbIb == null || string.IsNullOrEmpty(Convert.ToString(fvImageThumbIb)) ? "" : fvImageThumbIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "LightValue", Value = fvLightValueIb });

                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "YellowValue", Value = fvYellowValueIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "FreeFieldTwo", Value = fvFreeFieldTwoIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "TempId", Value = fvTempIdIb });
                                trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorImage", Value = fvColorImageIb == null || string.IsNullOrEmpty(Convert.ToString(fvColorImageIb)) ? null : fvColorImageIb });

                                #region colorcontent

                                List<SubEntity> lstColorContentObj = new List<SubEntity>();
                                SubEntity colorContentInsertObject = new SubEntity();
                                colorContentInsertObject.key = key;
                                colorContentInsertObject.subEntity = "TrimColorwayValues";

                                List<FieldValue> trimColorwayColorContentInsert = new List<FieldValue>();

                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "Name", Value = trimColorwayFieldValues.Where(x => x.FieldName == "Name").Select(x => x.Value).FirstOrDefault().ToString() });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "Code", Value = trimColorwayFieldValues.Where(x => x.FieldName == "Code").Select(x => x.Value).FirstOrDefault().ToString() });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "NRFCode", Value = trimColorwayFieldValues.Where(x => x.FieldName == "NRFCode").Select(x => x.Value).FirstOrDefault().ToString() });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "Type", Value = trimColorwayFieldValues.Where(x => x.FieldName == "Type").Select(x => x.Value).FirstOrDefault().ToString() });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "PantoneCode", Value = trimColorwayFieldValues.Where(x => x.FieldName == "PantoneCode").Select(x => x.Value).FirstOrDefault().ToString() });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "RedValue", Value = fvRedValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvRedValueIb)) ? null : fvRedValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "MagentaValue", Value = fvMagentaValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvMagentaValueIb)) ? null : fvMagentaValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "TrimColorwayId", Value = key });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "GreenValue", Value = fvGreenValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvGreenValueIb)) ? null : fvGreenValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "CyanValue", Value = fvGreenValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvGreenValueIb)) ? null : fvGreenValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "BValue", Value = fvBValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvBValueIb)) ? null : fvBValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "AValue", Value = fvAValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvAValueIb)) ? null : fvAValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "KeyValue", Value = fvKeyValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvKeyValueIb)) ? null : fvKeyValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "HexValue", Value = fvHexValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvHexValueIb)) ? null : fvHexValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "BlueValue", Value = fvBlueValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvBlueValueIb)) ? null : fvBlueValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "Image", Value = fvImageIb == null || string.IsNullOrEmpty(Convert.ToString(fvImageIb)) ? null : fvImageIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "ImageThumb", Value = fvImageThumbIb == null || string.IsNullOrEmpty(Convert.ToString(fvImageThumbIb)) ? null : fvImageThumbIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "LightValue", Value = fvLightValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvLightValueIb)) ? null : fvLightValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "YellowValue", Value = fvYellowValueIb == null || string.IsNullOrEmpty(Convert.ToString(fvYellowValueIb)) ? null : fvYellowValueIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "ImageCustom", Value = fvImageCustomIb == null || string.IsNullOrEmpty(Convert.ToString(fvImageCustomIb)) ? null : fvImageCustomIb });
                                trimColorwayColorContentInsert.Add(new FieldValue() { FieldName = "TempId", Value = tempIDGeneration.GetTempID() });
                                colorContentInsertObject.fieldValues = trimColorwayColorContentInsert;
                                lstColorContentObj.Add(colorContentInsertObject);

                                #endregion colorcontent

                                trimColorway.fieldValues = trimColorwayFieldValues;
                                trimColorway.subEntities = lstColorContentObj;
                                //}

                                #endregion IF
                                /*Color Onfly*/
                                #region else

                                //else
                                //{
                                //    FieldValueInbound fvNameIb = color.FieldValues.Find(p => p.FieldName == "Name");
                                //    FieldValueInbound materialDescriptionIb = color.FieldValues.Find(p => p.FieldName == "Description");


                                //    object fvCodeIb = color.Code;
                                //    if (fvCodeIb.ToString() == string.Empty || fvNameIb.ToString() == string.Empty)
                                //    {
                                //        logflag = 1;
                                //        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + " " +ErrormsgTrimFailed+ "(Code or Name is missing or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //    }


                                //    List<FieldValue> trimColorwayFieldValues = new List<FieldValue>();

                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Name", Value = fvNameIb == null || string.IsNullOrEmpty(Convert.ToString(fvNameIb.Value)) ? null : fvNameIb.Value });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Code", Value = fvCodeIb == null || string.IsNullOrEmpty(Convert.ToString(fvCodeIb)) ? null : fvCodeIb });

                                //    /*Colorways Status */
                                //    var varStatus = ColorStatus == null || string.IsNullOrEmpty(Convert.ToString(ColorStatus)) ? null : (int?)(glMapper.GetByName(Convert.ToString(ColorStatus), "Workflow Status").ID);

                                //    if (varStatus == -99999999 || varStatus == null || string.IsNullOrEmpty(Convert.ToString(varStatus)))
                                //    {
                                //        logflag = 1;
                                //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + "(Color Status code invalid in config file.)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //    }
                                //    else
                                //    {
                                //        trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Status", Value = varStatus });
                                //    }

                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "NRFCode", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "AltName", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "PantoneCode", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Description", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "TrimId", Value = trimId });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Type", Value = colorTypesEnum.Single });


                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "RedValue", Value = 0 });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "MagentaValue", Value = 68 });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ImageCustom", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "GreenValue", Value = 0 });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "CyanValue", Value = 75 });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "BValue", Value = null });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "AValue", Value = null });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorRangeId", Value = null });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "HexValue", Value = "#000000" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "BlueValue", Value = 0 });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "Image", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ImageThumb", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "LightValue", Value = null });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "YellowValue", Value = 67 });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "TempId", Value = tempIDGeneration.GetTempID() });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "ColorImage", Value = "" });
                                //    trimColorwayFieldValues.Add(new FieldValue() { FieldName = "KeyValue", Value = 90 });
                                //    trimColorway.fieldValues = trimColorwayFieldValues;
                                //    trimColorway.subEntities = new List<SubEntity>();
                                //}

                                #endregion else
                            }
                            else
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + filename + "- Trim Colorways - " + "Error : color code is incorrect/missing" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                        }
                    }
                    if (trimColorway.fieldValues != null)
                    {
                        lstTrimColorways.Add(trimColorway);
                    }
                }
                requestPayload.trimColorways = (lstTrimColorways);

                requestPayload.notificationMessageKey = "UPDATED_TRIM_COLORWAYS";
                requestPayload.userId = userId;
                requestPayload.modifyId = userId;
                requestPayload.moduleCode = trimCode;
                requestPayload.moduleName = trimName;
                requestPayload.moduleId = trimId;
                requestPayload.schema = schema;
                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<TrimColorwaysSaveRequestRoot> request = new ExecuteAPI<TrimColorwaysSaveRequestRoot>(
                      APIList.TRIM_COLORWAYS_SAVE,
                      requestPayload,
                      AppConfigValues.headers
                  );
                    string response = request.GetResponseJson();
                    TrimColorwaysSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimColorwaysSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Error: Trim cannot be imported.Error in colorways section because colorways API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    lst.Add(response);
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
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim Colorways." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
            }
            return "";
        }
    }
}
