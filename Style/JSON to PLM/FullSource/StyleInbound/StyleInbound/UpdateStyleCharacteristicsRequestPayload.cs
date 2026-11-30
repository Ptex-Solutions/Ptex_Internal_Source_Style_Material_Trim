using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleChar.Save.Request;
using ProductDevelopmentCL.StyleChar.Save.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class UpdateStyleCharacteristicsRequestPayload
    {
        List<string> lst = new List<string>();
        public string updateStyleCharacteristics(string filename, string filecontents, int msgcheck, int style_id)
        {
            GenericLookupMapper glMapper = new GenericLookupMapper();
            StyleInfo styleOverviewInfo = new StyleInfo();
            TempIDGeneration tempIDGeneration = new TempIDGeneration();
            StyleCharMapper StyleCharactersticsMapper = new StyleCharMapper();

            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleUpdateLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int logflag = 0;
            int DeserializeFlag = 1;
            string successErrorMsgOverview = "Error: Style (Updated Information) cannot be imported.Error while saving characterstics information";
            int duplicatecheckFlag = 0;

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                DeserializeFlag = 2;

                if (msgcheck == 1)
                {
                    return "unprocess";
                }

                if (Inbound.StyleCharacteristics == null || Inbound.StyleCharacteristics.Count == 0)
                {
                    return "Blank_or_Empty";
                }
                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);

                StyleCharSaveRequestRoot requestPayload = new StyleCharSaveRequestRoot();
                // int isSkuDriver = 0;

                //requestPayload.styleId = (int)styleOverviewInfo.StyleOverviewGetByCode(styleCode).column.StyleId;
                requestPayload.styleId = style_id;
                int styleid = requestPayload.styleId;
                requestPayload.moduleCode = styleCode;
                requestPayload.moduleName = styleName;
                requestPayload.isSKUUpdate = false;
                List<StyleInboundClasses.StyleCharacteristic> StyleCharacteristics = new List<StyleInboundClasses.StyleCharacteristic>();

                foreach (var value in Inbound.StyleCharacteristics)
                {
                    var valuechecknull = value.CharacteristicValueCode;
                    if (valuechecknull == null || string.IsNullOrEmpty(Convert.ToString(valuechecknull)))
                    {
                        duplicatecheckFlag = 1;
                    }
                }

                if (duplicatecheckFlag == 0)
                {
                    List<string> CharValCode = new List<string>();
                    foreach (var checkvalcode in Inbound.StyleCharacteristics)
                    {
                        var charvaluecode = checkvalcode.CharacteristicValueCode;
                        CharValCode.Add(charvaluecode);

                    }
                    if (CharValCode.Distinct().Count() != CharValCode.Count())
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File name: " + " " + filename + " " + successErrorMsgOverview + "(Characteristic Value Code should be Unique)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unprocess";
                    }
                }

                List<ProductDevelopmentCL.StyleChar.Save.Request.StyleChar> stylecharOp = new List<ProductDevelopmentCL.StyleChar.Save.Request.StyleChar>();
                foreach (StyleInboundClasses.StyleCharacteristic stylechar in Inbound.StyleCharacteristics)
                {
                    var stylehardata = StyleCharactersticsMapper.GetStyleCharacterDataByStyleId(Convert.ToInt32(styleid));
                  //  var stylehardata = StyleCharactersticsMapper.GetStyleCharactersticsByCode(styleCode);

                    if (stylehardata != null)
                    {
                        #region update char if its available
                        var datachar = stylehardata.Where(p => p.column.PdCharVal.CharValName == stylechar.CharacteristicValueCode).ToList();
                        if (datachar.Count > 0)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characteristic Value Code should be unique or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unprocess";
                        }
                        else
                        {
                            var styleCharValId = 0;
                            var CharId = StyleCharactersticsMapper.GetCharctersticsIdbyName(Convert.ToString(stylechar.CharacteristicCode)).ID;
                            if (CharId == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characteristic Code cannot be blank or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unprocess";
                            }
                            else
                            {
                                var isempty = stylechar.CharacteristicValueCode;
                                var t = stylechar.SKUDriver;
                                if (t.ToUpper() == "YES")
                                {
                                    t = Convert.ToString(Convert.ToBoolean(true));
                                }
                                else if (t.ToUpper() == "NO")
                                {
                                    t = Convert.ToString(Convert.ToBoolean(false));
                                }
                                else
                                {
                                    t = Convert.ToString(Convert.ToBoolean(false));
                                }
                                if (isempty == null || string.IsNullOrEmpty(Convert.ToString(isempty)))
                                {
                                    var addallcharval = StyleCharactersticsMapper.GetStyleCharactersticsByName(stylechar.CharacteristicCode);
                                    foreach (var a in addallcharval.column.CharacteristicValues)
                                    {
                                        if (StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode)).column.CharacteristicValues.Exists(p => p.CharValName == a.CharValCode))
                                        {
                                            styleCharValId = StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode)).column.CharacteristicValues.Find(p => p.CharValName == a.CharValCode).CharValId;
                                            ProductDevelopmentCL.StyleChar.Save.Request.StyleChar styleChar1 = new ProductDevelopmentCL.StyleChar.Save.Request.StyleChar()
                                            {
                                                styleCharId = 0,
                                                charValId = styleCharValId,
                                                rowVersionText = null,
                                                isSkuDriver = Convert.ToBoolean(t)

                                            };
                                            if (stylecharOp.Exists(p => p.charValId == styleChar1.charValId))
                                            {

                                            }
                                            else
                                            {
                                                stylecharOp.Add(styleChar1);
                                            }
                                        }
                                        else
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characterstics value code does not matches to the Characterstics code)" + "\n" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            return "unprocess";
                                        }
                                    }
                                }
                                else
                                {
                                    if (((StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode))).column.CharacteristicValues.Exists(p => p.CharValName.ToUpper() == stylechar.CharacteristicValueCode.ToUpper())))
                                    {
                                        styleCharValId = ((StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode))).column.CharacteristicValues.Find(p => p.CharValName.ToUpper() == stylechar.CharacteristicValueCode.ToUpper()).CharValId);
                                        ProductDevelopmentCL.StyleChar.Save.Request.StyleChar styleChar = new ProductDevelopmentCL.StyleChar.Save.Request.StyleChar()
                                        {
                                            styleCharId = 0,
                                            charValId = styleCharValId,
                                            rowVersionText = null,
                                            isSkuDriver = Convert.ToBoolean(t)
                                        };

                                        if (stylecharOp.Exists(p => p.charValId == styleChar.charValId))
                                        {
                                        }
                                        else
                                        {
                                            stylecharOp.Add(styleChar);
                                        }
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characterstics value code does not matches to the Characterstics code)" + "\n" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        return "unprocess";
                                    }
                                }
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        #region add data in char if it is not available in style

                        var styleCharValId = 0;
                        var CharId = StyleCharactersticsMapper.GetCharctersticsIdbyName(Convert.ToString(stylechar.CharacteristicCode)).ID;
                        if (CharId == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characteristic Code cannot be blank or invalid)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unprocess";
                        }
                        else
                        {
                            var isempty = stylechar.CharacteristicValueCode;
                            var t = stylechar.SKUDriver;
                            if (t.ToUpper() == "YES")
                            {
                                t = Convert.ToString(Convert.ToBoolean(true));
                            }
                            else if (t.ToUpper() == "NO")
                            {
                                t = Convert.ToString(Convert.ToBoolean(false));
                            }
                            else
                            {
                                t = Convert.ToString(Convert.ToBoolean(false));
                            }
                            if (isempty == null || string.IsNullOrEmpty(Convert.ToString(isempty)))
                            {
                                var addallcharval = StyleCharactersticsMapper.GetStyleCharactersticsByName(stylechar.CharacteristicCode);
                                foreach (var a in addallcharval.column.CharacteristicValues)
                                {
                                    if (StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode)).column.CharacteristicValues.Exists(p => p.CharValName == a.CharValCode))
                                    {
                                        styleCharValId = StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode)).column.CharacteristicValues.Find(p => p.CharValName == a.CharValCode).CharValId;
                                        ProductDevelopmentCL.StyleChar.Save.Request.StyleChar styleChar1 = new ProductDevelopmentCL.StyleChar.Save.Request.StyleChar()
                                        {
                                            styleCharId = 0,
                                            charValId = styleCharValId,
                                            rowVersionText = null,
                                            isSkuDriver = Convert.ToBoolean(t)

                                        };
                                        if (stylecharOp.Exists(p => p.charValId == styleChar1.charValId))
                                        {

                                        }
                                        else
                                        {
                                            stylecharOp.Add(styleChar1);
                                        }
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characterstics value code does not matches to the Characterstics code)" + "\n" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        return "unprocess";
                                    }
                                }
                            }
                            else
                            {
                                if (((StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode))).column.CharacteristicValues.Exists(p => p.CharValName.ToUpper() == stylechar.CharacteristicValueCode.ToUpper())))
                                {
                                    styleCharValId = ((StyleCharactersticsMapper.GetStyleCharactersticsByName(Convert.ToString(stylechar.CharacteristicCode))).column.CharacteristicValues.Find(p => p.CharValName.ToUpper() == stylechar.CharacteristicValueCode.ToUpper()).CharValId);
                                    ProductDevelopmentCL.StyleChar.Save.Request.StyleChar styleChar = new ProductDevelopmentCL.StyleChar.Save.Request.StyleChar()
                                    {
                                        styleCharId = 0,
                                        charValId = styleCharValId,
                                        rowVersionText = null,
                                        isSkuDriver = Convert.ToBoolean(t)
                                    };

                                    if (stylecharOp.Exists(p => p.charValId == styleChar.charValId))
                                    {
                                    }
                                    else
                                    {
                                        stylecharOp.Add(styleChar);
                                    }
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Characterstics value code does not matches to the Characterstics code)" + "\n" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    return "unprocess";
                                }
                            }
                        }
                        #endregion
                    }
                    End:;
                }
                requestPayload.styleChar = stylecharOp;
                requestPayload.userId = userId;
                requestPayload.createId = userId;
                requestPayload.modifyId = userId;
                requestPayload.notificationMessageKey = "CREATED_STYLE_CHAR";
                requestPayload.moduleId = requestPayload.styleId;
                requestPayload.moduleCode = styleCode;
                requestPayload.moduleName = styleCode;
                requestPayload.schema = schema;

                if (logflag == 1)
                {
                    return "unprocess";
                }
                else
                {
                    ExecuteAPI<StyleCharSaveRequestRoot> request = new ExecuteAPI<StyleCharSaveRequestRoot>(
                            APIList.STYLE_CHAR_DATA_SAVE,
                            requestPayload,
                            AppConfigValues.headers);

                    string response = request.GetResponseJson();

                    StyleCharSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleCharSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " Error: Style cannot be imported.Error in Characteristics section because Characteristics API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unprocess";
                    }
                    lst.Add(response);
                    return "success";
                }

            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in Style Characterstics." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
        }
    }
}
