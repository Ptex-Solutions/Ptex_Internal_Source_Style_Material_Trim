using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleMeasurements.Update.Request;
using ProductDevelopmentCL.StyleRequest.Save.Request;
using ProductDevelopmentCL.StyleRequest.Save.Response;
using ProductDevelopmentCL.StyleSample.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using ViewCL.Layout.DataGet.Response.StyleMeasurement;

namespace StyleInbound
{
    public class StyleRequestPayload
    {
        public string styleRequest(string filename, string filecontents, int msgcheck, int id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string RequestStatus=System.Configuration.ConfigurationManager.AppSettings["RequestStatus"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            string seasonCode= string.Empty;
            string successErrorMsgRequest = "Error: Style cannot be imported.";
            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                if (Inbound.StyleSampleRequests == null || string.IsNullOrEmpty(Convert.ToString(Inbound.StyleSampleRequests)))
                {
                    return "Blank_or_Empty";
                }
                if (msgcheck == 1)
                {
                    return "unsuccess";
                }
                FieldValueInbound styleSeasonIdIb = Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Season");
                if (string.IsNullOrEmpty(Convert.ToString(styleSeasonIdIb)))
                {
                    seasonCode = "";
                }
                else
                {
                    seasonCode = Convert.ToString(styleSeasonIdIb.Value);
                }
                int logflag = 0;
                GenericLookupMapper glMapper = new GenericLookupMapper();
                Helper helper = new Helper();
                SizeRangeMapper sizeRangeMapper = new SizeRangeMapper();
                PartnerMapper supMapper = new PartnerMapper();
                StyleSizeMapper styleSizeMapper = new StyleSizeMapper();
                StyleColorwayMapper stylecolorMappers = new StyleColorwayMapper();
                StyleBomsMapper Boms = new StyleBomsMapper();
                StyleSaveRequestRoot requestPayload=new StyleSaveRequestRoot();

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);
                int? styleId = id;
                var ReqTypeName="";
                var ReqsubTypeName = "";
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) measurement." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                var styleRequestData = Inbound.StyleSampleRequests;
                if (styleRequestData != null) 
                {
                    requestPayload.key = "0";
                    foreach (var styleRequest in styleRequestData)
                    {
                        List<FieldValue> StyleRequestMainField = new List<FieldValue>();
                        var stylesizedata = styleSizeMapper.styleSizeData(styleId);
                        var SizeRangeLists = stylesizedata.Select(x => x.column.SizeRangeName).ToList();
                        string SizeRangeVal = Convert.ToString(styleRequest.FieldValues.Find(p => p.FieldName == "Size Range").Value);
                        if (string.IsNullOrEmpty(Convert.ToString(SizeRangeVal)) && !SizeRangeLists.Contains(SizeRangeVal))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "Error while saving Request information(Size Range cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        var varSizeRangeCode = (sizeRangeMapper.GetByName(Convert.ToString(SizeRangeVal)).ID);
                        if (varSizeRangeCode == -99999999)
                        {

                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + " (Size Range cannot be blank or invalid: " + SizeRangeVal + ")." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            //goto End;
                            return "unsuccess";
                        }
                        else
                        {
                            FieldValue SizeRange = new FieldValue()
                            {
                                FieldName = "SizeRangeId",
                                Value = varSizeRangeCode
                            };
                            StyleRequestMainField.Add(SizeRange);
                        }
                        string RequestIDval = Convert.ToString(styleRequest.FieldValues.Find(p => p.FieldName == "Request ID").Value);
                        if (string.IsNullOrEmpty(RequestIDval))
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "Error while saving Request information(Request ID cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        else
                        {
                            FieldValue RequestID = new FieldValue()
                            {
                                FieldName = "Code",
                                Value = RequestIDval
                            };
                            StyleRequestMainField.Add(RequestID);
                        }
                        FieldValueInbound StatusCode = styleRequest.FieldValues.Find(p => p.FieldName == "Status");
                        var ReqStatusCode = StatusCode == null || string.IsNullOrEmpty(Convert.ToString(StatusCode.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(StatusCode.Value), 68).ID);
                        if (ReqStatusCode == -99999999 || ReqStatusCode == null)
                        {
                            var RequestStatusvalue = (int?)(glMapper.GetByName(RequestStatus, 68).ID);
                            FieldValue Status = new FieldValue()
                            {
                                FieldName = "Status",
                                Value = RequestStatusvalue
                            };
                            StyleRequestMainField.Add(Status);
                        }
                        else
                        {
                            FieldValue Status = new FieldValue()
                            {
                                FieldName = "Status",
                                Value = ReqStatusCode
                            };
                            StyleRequestMainField.Add(Status);
                        }
                        FieldValue RequestFor = new FieldValue()
                        {
                            FieldName = "RequestFor",
                            Value = 1
                        };
                        StyleRequestMainField.Add(RequestFor);

                        var RequestTypeval = styleRequest.FieldValues.Find(p => p.FieldName == "Request Type");
                        ReqTypeName = RequestTypeval == null || string.IsNullOrEmpty(Convert.ToString(RequestTypeval.Value)) ? "": Convert.ToString(RequestTypeval.Value);
                        var ReqTypeCode = RequestTypeval == null || string.IsNullOrEmpty(Convert.ToString(RequestTypeval.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(RequestTypeval.Value), 66).ID);
                        if (ReqTypeCode == -99999999 || ReqTypeCode == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "Error while saving Request information(Request Type cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        else
                        {
                            FieldValue GlReqTypeId = new FieldValue()
                            {
                                FieldName = "GlReqTypeId",
                                Value = ReqTypeCode
                            };
                            StyleRequestMainField.Add(GlReqTypeId);
                        }
                        var RequestSubTypeval = styleRequest.FieldValues.Find(p => p.FieldName == "Request Sub Type");
                        ReqsubTypeName = RequestSubTypeval == null || string.IsNullOrEmpty(Convert.ToString(RequestSubTypeval.Value)) ? "" : Convert.ToString(RequestSubTypeval.Value);
                        var ReqsubTypeCode = RequestSubTypeval == null || string.IsNullOrEmpty(Convert.ToString(RequestSubTypeval.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(RequestSubTypeval.Value), 67).ID);
                        if (ReqsubTypeCode == -99999999 || ReqsubTypeCode == null)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "Error while saving Request information(Request Sub Type cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        else
                        {
                            FieldValue GlReqSubTypeId = new FieldValue()
                            {
                                FieldName = "GlReqSubTypeId",
                                Value = ReqsubTypeCode
                            };
                            StyleRequestMainField.Add(GlReqSubTypeId);
                        }
                        FieldValue Iteration = new FieldValue()
                        {
                            FieldName = "Iteration",
                            Value = 1
                        };
                        StyleRequestMainField.Add(Iteration);
                        var RequestDateVal = styleRequest.FieldValues.Find(p => p.FieldName == "Request Date");
                        DateTime dt = new DateTime();
                        if (RequestDateVal != null && RequestDateVal.Value != null && RequestDateVal.Value != "")
                        {
                            FieldValue RequestDate = new FieldValue()
                            {
                                FieldName = "RequestDate",
                                Value = RequestDateVal.Value
                            };
                            StyleRequestMainField.Add(RequestDate);
                            //if (DateTime.TryParseExact(RequestDateVal.Value.ToString(), "MM/dd/yyyy", null, DateTimeStyles.None, out dt) == true)
                            //{
                            //    var dt1 = DateTime.ParseExact(RequestDateVal.Value.ToString(), "MM/dd/yyyy", null).ToString("MM/dd/yyyy");
                                
                            //}
                            //else
                            //{
                            //    logflag = 1;
                            //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "(Request Date is not in MM/dd/yyyy format)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            //}
                        }
                        var DueDateVal = styleRequest.FieldValues.Find(p => p.FieldName == "Due Date");
                        if (DueDateVal != null && DueDateVal.Value != null && DueDateVal.Value != "")
                        {
                            FieldValue DueDate = new FieldValue()
                            {
                                FieldName = "DueDate",
                                Value = DueDateVal.Value
                            };
                            StyleRequestMainField.Add(DueDate);
                            //if (DateTime.TryParseExact(DueDateVal.Value.ToString(), "MM/dd/yyyy", null, DateTimeStyles.None, out dt) == true)
                            //{
                            //    var dt1 = DateTime.ParseExact(DueDateVal.Value.ToString(), "MM/dd/yyyy", null).ToString("MM/dd/yyyy");
                                
                            //}
                            //else
                            //{
                            //    logflag = 1;
                            //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "(Due Date is not in MM/dd/yyyy format)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            //}
                        }

                        var stylesupp = Inbound.StyleInboundInfo.subEntities.Where(p => p.SubEntity == "StyleSuppliers").ToList();
                        if (stylesupp != null)
                        {
                            List<string> Suppname = new List<string>();
                            foreach (var stylesupplier in stylesupp)
                            {
                                if (stylesupplier.FieldValues.Where(p => p.FieldName == "SupplierCode").Select(x => x.Value).FirstOrDefault() != null && stylesupplier.FieldValues.Where(p => p.FieldName == "SupplierCode").Select(x => x.Value).FirstOrDefault() != "")
                                {
                                    Suppname.Add(stylesupplier.FieldValues.Where(p => p.FieldName == "SupplierCode").Select(x => x.Value).FirstOrDefault().ToString());
                                }
                            }
                            FieldValueInbound supplierval = styleRequest.FieldValues.Find(p => p.FieldName == "Supplier");
                            var suppliervalcode = supplierval == null || string.IsNullOrEmpty(Convert.ToString(supplierval.Value)) ? "" : supplierval.Value.ToString();
                            if (suppliervalcode != "")
                            {
                                if (Suppname.Contains(suppliervalcode))
                                {
                                    var suppliervalid = suppliervalcode == null || string.IsNullOrEmpty(suppliervalcode) ? -99999999 : supMapper.GetSupplierIdbyName(suppliervalcode).ID;
                                    if (suppliervalid != -99999999)
                                    {
                                        FieldValue reqsupplier = new FieldValue()
                                        {
                                            FieldName = "ObjSupplierId",
                                            Value = suppliervalid
                                        };
                                        StyleRequestMainField.Add(reqsupplier);
                                    }
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: While saving Request information (Supplier is not from Style Suppliers). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                        }


                        FieldValueInbound NotesIb = styleRequest.FieldValues.Find(p => p.FieldName == "Notes");
                        var Notes = NotesIb == null || string.IsNullOrEmpty(Convert.ToString(NotesIb.Value)) ? "" : NotesIb.Value.ToString();
                        FieldValue reqnotes = new FieldValue()
                        {
                            FieldName = "Notes",
                            Value = Notes
                        };
                        StyleRequestMainField.Add(reqnotes);
                        //FreeField1
                        FieldValueInbound FreeField1Ib = styleRequest.FieldValues.Find(p => p.FieldName == "PO Number");
                        var FreeField1 = FreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(FreeField1Ib.Value)) ? "" : FreeField1Ib.Value.ToString();
                        FieldValue reqFreeField1 = new FieldValue()
                        {
                            FieldName = "FreeField1",
                            Value = FreeField1
                        };
                        StyleRequestMainField.Add(reqFreeField1);
                        FieldValueInbound ReasonCodeIb = styleRequest.FieldValues.Find(p => p.FieldName == "Reason Code");
                        var ReasonCode = ReasonCodeIb == null || string.IsNullOrEmpty(Convert.ToString(ReasonCodeIb.Value)) ? "" : (helper.GetMultiValueName(Convert.ToString(ReasonCodeIb.Value), 188, "Genericlookup"));
                        {
                            FieldValue reqReasonCode = new FieldValue()
                            {
                                FieldName = "GlReasonCodeIdList",
                                Value = ReasonCode
                            };
                            StyleRequestMainField.Add(reqReasonCode);
                        }
                        FieldValue ModuleId = new FieldValue()
                        {
                            FieldName = "ModuleId",
                            Value = 1
                        };
                        StyleRequestMainField.Add(ModuleId);
                        FieldValue ObjId = new FieldValue()
                        {
                            FieldName = "ObjId",
                            Value = styleId
                        };
                        StyleRequestMainField.Add(ObjId);
                        var styleBOMSID = Boms.GetStyleBombyStyleId(Convert.ToInt32(styleId));
                        if(styleBOMSID != null)
                        {
                            var StyleBOMID = styleBOMSID.Where(x => Convert.ToInt32(x.column.IsMain) == 1).Select(x => x.column.Id).FirstOrDefault();
                            if(StyleBOMID!=null && StyleBOMID != 0)
                            {
                                FieldValue BomId = new FieldValue()
                                {
                                    FieldName = "BomId",
                                    Value = StyleBOMID
                                };
                                StyleRequestMainField.Add(BomId);
                            }
                        }


                        #region StyleRequestVAL
                        List<SubEntity> lstRequestSubEntity = new List<SubEntity>();
                        var styleRequestValDetails = styleRequest.subEntities.FindAll(i => i.SubEntity == "RequestVal").ToList();
                        int key = 0;
                        foreach (var styleRequestVal in styleRequestValDetails)
                        {
                            List<FieldValue> requestSubFieldValuesIb = new List<FieldValue>();
                            SubEntity RequestSubSubEntity = new SubEntity();
                            RequestSubSubEntity.key = --key;
                            RequestSubSubEntity.subEntity = "RequestVal";
                            FieldValue RequestValId = new FieldValue()
                            {
                                FieldName = "RequestValId",
                                Value = key
                            };
                            requestSubFieldValuesIb.Add(RequestValId);
                            //SizeRangeName
                            FieldValue SizeRangeName = new FieldValue()
                            {
                                FieldName = "SizeRangeName",
                                Value = SizeRangeVal
                            };
                            requestSubFieldValuesIb.Add(SizeRangeName);
                            var stylesSizeRange = stylesizedata.Where(x => x.column.SizeRangeName == SizeRangeVal).ToList();
                            var StyleSizes = stylesSizeRange.Select(x => x.column.StyleSizes.Select(y => y.SizeName)).FirstOrDefault().ToList();
                            var Sizenameval = styleRequestVal.FieldValues.Find(p => p.FieldName == "Size");
                            var Sizes = Sizenameval == null || string.IsNullOrEmpty(Convert.ToString(Sizenameval.Value)) ? "" : Sizenameval.Value.ToString();
                            if (Sizes != "")
                            {
                                if (StyleSizes.Contains(Sizes))
                                {
                                    var stylesize = stylesSizeRange.FirstOrDefault(x => x.column.StyleSizes.Any(y => y.SizeName == Sizes));

                                    var stylesizeid = stylesize?.column.StyleSizes.FirstOrDefault(x => x.SizeName == Sizes)?.SizeId;
                                    FieldValue Size = new FieldValue()
                                    {
                                        FieldName = "SizeId",
                                        Value = stylesizeid
                                    };
                                    requestSubFieldValuesIb.Add(Size);
                                }
                                else
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: While saving Request Value information (Size is not from Style Sizes). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            var stylecolormapper = stylecolorMappers.StyleColorwayMappers(Convert.ToInt32(styleId)).entities.Where(x=>x.name== "StyleColorways").Select(x=>x.column).ToList();
                            var Colornameval = styleRequestVal.FieldValues.Find(p => p.FieldName == "Color Name");
                            var Color = Colornameval == null || string.IsNullOrEmpty(Convert.ToString(Colornameval.Value)) ? "" : Colornameval.Value.ToString();
                            if (Color != "")
                            {
                                var Colorlist = stylecolormapper.Select(x => x.Name).ToList();
                                if (Colorlist.Contains(Color))
                                {
                                    FieldValue ModuleColorway = new FieldValue()
                                    {
                                        FieldName = "ModuleColorway",
                                        Value = stylecolormapper.Where(x=>x.Name==Color).Select(x=>x.StyleColorwayId).FirstOrDefault()
                                    };
                                    requestSubFieldValuesIb.Add(ModuleColorway);
                                    FieldValue ColorName = new FieldValue()
                                    {
                                        FieldName = "ColorName",
                                        Value = Color
                                    };
                                    requestSubFieldValuesIb.Add(ColorName);

                                }
                            }
                            var Quantityval = styleRequestVal.FieldValues.Find(p => p.FieldName == "Quantity");
                            var Quant = Quantityval == null || string.IsNullOrEmpty(Convert.ToString(Quantityval.Value)) ? "" : Convert.ToInt32(Quantityval.Value).ToString();
                            FieldValue Quantity = new FieldValue()
                            {
                                FieldName = "Quantity",
                                Value = Quant
                            };
                            requestSubFieldValuesIb.Add(Quantity);
                            var UDF1val = styleRequestVal.FieldValues.Find(p => p.FieldName == "UDF1");
                            var UDF1 = UDF1val == null || string.IsNullOrEmpty(Convert.ToString(UDF1val.Value)) ? "" : UDF1val.Value.ToString();
                            FieldValue UserDef1 = new FieldValue()
                            {
                                FieldName = "UDF1",
                                Value = UDF1
                            };
                            requestSubFieldValuesIb.Add(UserDef1);
                            FieldValueInbound reqvalStatusCode = styleRequestVal.FieldValues.Find(p => p.FieldName == "Status");
                            var RequestValStatusCode = reqvalStatusCode == null || string.IsNullOrEmpty(Convert.ToString(reqvalStatusCode.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(reqvalStatusCode.Value), 68).ID);
                            if (RequestValStatusCode == -99999999 || RequestValStatusCode == null)
                            {
                                var RequestStatusvalue = (int?)(glMapper.GetByName(RequestStatus, 68).ID);
                                FieldValue Status = new FieldValue()
                                {
                                    FieldName = "Status",
                                    Value = RequestStatusvalue
                                };
                                requestSubFieldValuesIb.Add(Status);
                            }
                            else
                            {
                                FieldValue Status = new FieldValue()
                                {
                                    FieldName = "Status",
                                    Value = RequestValStatusCode
                                };
                                requestSubFieldValuesIb.Add(Status);
                            }
                            RequestSubSubEntity.fieldValues = requestSubFieldValuesIb;
                            RequestSubSubEntity.subEntities = new List<SubEntity>();
                            lstRequestSubEntity.Add(RequestSubSubEntity);
                        }
                        requestPayload.fieldValues = StyleRequestMainField;
                        requestPayload.subEntities = lstRequestSubEntity;
                        requestPayload.modifyId = userId;
                        requestPayload.userId = userId;
                        requestPayload.notificationMessageKey = "CREATED_REQUEST_OVERVIEW";
                        requestPayload.rowVersionText = "";
                        requestPayload.Schema = schema;
                        requestPayload.idGenContextVal = "[\"" + ReqTypeName + "\",\"" + ReqsubTypeName + "\"]";
                        requestPayload.idGenContextVal2 = "[]";
                        if (logflag == 1)
                        {
                            return "unsuccess";
                        }
                        else
                        {
                            ExecuteAPI<StyleSaveRequestRoot> request = new ExecuteAPI<StyleSaveRequestRoot>(
                                                APIList.STYLE_REQUEST_SAVE,
                                                requestPayload,
                                                AppConfigValues.headers);

                            string response = request.GetResponseJson();
                            StyleSaveResponseRoot styleSaveResponseRoot = JsonConvert.DeserializeObject<StyleSaveResponseRoot>(response);
                            if (styleSaveResponseRoot.exception != null)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "Error in Style Request section because Request API has given error message :" + styleSaveResponseRoot.exception + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                            else if (styleSaveResponseRoot.brokenRules != null)
                            {
                                var descBrokenRule = styleSaveResponseRoot.brokenRules;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgRequest + "Error in Style Request section because Request API has given error message :" + descBrokenRule + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return "unsuccess";
                            }
                        }


                        #endregion
                    }
                }
                return "success";
            }
            catch (Exception e)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style cannot be imported." + e.Message + " in Style Request." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                return "unprocess";
            }
            return "";
        }
    }
}
