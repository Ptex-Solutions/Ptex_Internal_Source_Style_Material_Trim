using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimSize.Save.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrimInbound.TrimInboundClasses;
using ViewCL.OData.TrimRespose;

namespace TrimInbound
{
    public class TrimSizesRequestPayload
    {
        List<string> lst = new List<string>();
        SizeRangeMapper sizeRangeMapper = new SizeRangeMapper();
        TempIDGeneration tempIDGeneration = new TempIDGeneration();
        SizeMapper sizeMapper = new SizeMapper();

        public string TrimSizes(string filename, string filecontents, int trimId)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            int DeserializeFlag = 1;
            string ErrormsgTrimFailed = "Error: Trim cannot be imported.Error in TrimSizeRange section";
            string successErrorMsgOverview = "Warning: Trim imported sucessfully.";
            try
            {
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                DeserializeFlag = 2;
                string trimCode = "";
                string trimName = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Name").Value);
                int logflag = 0;
                //int? trimId = 0;
                OTrimDataGetResponseRoot trimResponseData;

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

                //int? trimId = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)) == null ? null : (int?)trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.Id;
                if (trimId == 0 || string.IsNullOrEmpty(Convert.ToString(trimId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error while saving heirarchy data (Herirachy not available for (Brand /Division or Trim Category/Category/category Group or Trim type))," + "\n" + "due to which trimsizes not created." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                TrimSizeSaveRequestRoot requestPayload = new TrimSizeSaveRequestRoot();
                requestPayload.TrimSizeRanges = new List<ProductDevelopmentCL.TrimSize.Save.Request.TrimSizeRange>();
                requestPayload.TrimId = Convert.ToString(trimId);
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_TRIM_SIZES";
                requestPayload.moduleCode = Convert.ToString(trimCode);
                requestPayload.moduleName = Convert.ToString(trimName);
                requestPayload.moduleId = Convert.ToInt32(trimId);
                int key = 0;
                List<TrimInboundClasses.TrimSizeRange> lsttrimSizeRangeIb = inbound.TrimSizeRange;

                #region TrimFieldValues

                foreach (var trimSizeFieldvalues in lsttrimSizeRangeIb)
                {
                    ProductDevelopmentCL.TrimSize.Save.Request.TrimSizeRange ObjtrimSizeRange = new ProductDevelopmentCL.TrimSize.Save.Request.TrimSizeRange();
                    List<FieldValue> trimFieldValuesOp = new List<FieldValue>();

                    ObjtrimSizeRange.Key = Convert.ToInt32(key);

                    FieldValue fvTrimId = new FieldValue()
                    {
                        FieldName = "TrimId",
                        Value = Convert.ToString(trimId)
                    };
                    trimFieldValuesOp.Add(fvTrimId);

                    /*Material SizeRangeCode */
                    FieldValueInbound SizeRangeCodeIb = trimSizeFieldvalues.FieldValues.Find(p => p.FieldName == "SizeRangeCode");
                    var varSizeRangeCode = SizeRangeCodeIb == null || string.IsNullOrEmpty(Convert.ToString(SizeRangeCodeIb.Value)) ? null : (int?)(sizeRangeMapper.GetByName(Convert.ToString(SizeRangeCodeIb.Value)).ID);
                    if (varSizeRangeCode == -99999999)
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Size Range is invalid.)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                        FieldValue SizeRangeCode = new FieldValue()
                        {
                            FieldName = "SizeRangeId",
                            Value = varSizeRangeCode
                        };
                        trimFieldValuesOp.Add(SizeRangeCode);
                    }

                    FieldValue fvTempId = new FieldValue()
                    {
                        FieldName = "TempId",
                        Value = (tempIDGeneration.GetTempID())
                    };
                    trimFieldValuesOp.Add(fvTempId);
                    #endregion TrimFieldValues

                    #region TrimSubEntitiesRegion

                    List<SubEntity> lsttrimSubEntityOp = new List<SubEntity>();
                    List<object> lstDuplicateSizeCode = new List<object>();
                    foreach (var trimsub in trimSizeFieldvalues.SubEntities.FindAll(p => p.subEntity == "TrimSizes"))
                    {
                        SubEntity objtrimSubEntityOp = new SubEntity();
                        List<FieldValue> trimSubentitiesFieldvalues = new List<FieldValue>();
                        objtrimSubEntityOp.key = Convert.ToInt32(key);
                        objtrimSubEntityOp.subEntity = "TrimSizes";

                        FieldValueInbound SizeCodeIb = trimsub.FieldValues.Find(p => p.FieldName == "SizeCode");
                        var varSizeCode = (SizeCodeIb == null || string.IsNullOrEmpty(Convert.ToString(SizeCodeIb.Value)) ? null : (int?)(sizeMapper.GetByName(Convert.ToString(SizeCodeIb.Value)).ID));
                        if (varSizeCode == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Trim Size is invalid.)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            if (lstDuplicateSizeCode.Contains(Convert.ToString(varSizeCode)))
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + ErrormsgTrimFailed + " (Duplicate Size not allowed.)" + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                lstDuplicateSizeCode.Add(Convert.ToString(varSizeCode));
                            }

                            FieldValue fvSizeCode = new FieldValue()
                            {
                                FieldName = "SizeId",
                                Value = varSizeCode
                            };
                            trimSubentitiesFieldvalues.Add(fvSizeCode);
                        }

                        FieldValue fvTrimSizeRangeId = new FieldValue()
                        {
                            FieldName = "TrimSizeRangeId",
                            Value = Convert.ToInt32(key)
                        };
                        trimSubentitiesFieldvalues.Add(fvTrimSizeRangeId);

                        FieldValue fvTrimSizesTempId = new FieldValue()
                        {
                            FieldName = "TempId",
                            Value = (tempIDGeneration.GetTempID())
                        };
                        trimSubentitiesFieldvalues.Add(fvTrimSizesTempId);
                        objtrimSubEntityOp.fieldValues = trimSubentitiesFieldvalues;
                        lsttrimSubEntityOp.Add(objtrimSubEntityOp);
                    }
                    ObjtrimSizeRange.SubEntities = (lsttrimSubEntityOp);
                    #endregion TrimSubEntitiesRegion

                    ObjtrimSizeRange.FieldValues = trimFieldValuesOp;
                    requestPayload.TrimSizeRanges.Add(ObjtrimSizeRange);
                }
                ;
                requestPayload.schema = schema;

                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    /* Create API caller */
                    ExecuteAPI<TrimSizeSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimSizeSaveRequestRoot>(
                        APIList.TRIM_SIZES_SAVE,
                        requestPayload,
                        AppConfigValues.headers
                    );
                    string response = request.GetResponseJson();
                    lst.Add(response);
                    return "success";
                }
            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + "Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in Trim TrimSizeRange." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
            }
        }
    }
}
