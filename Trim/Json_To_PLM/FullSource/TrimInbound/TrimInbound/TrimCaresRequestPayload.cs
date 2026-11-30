using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimCare.Request;
using ProductDevelopmentCL.TrimCare.Response;
using ExecuteAPICL;
using CommonCL;
using TrimInbound.TrimInboundClasses;
using ViewCL.OData.TrimRespose;

namespace TrimInbound
{
    public class TrimCaresRequestPayload
    {
        GenericLookupMapper glMapper = new GenericLookupMapper();
        CareMapper careMapper = new CareMapper();
        DataDictionaryClass dataDictinory = new DataDictionaryClass();

        double num;
        bool isNum;
        int compPercent;
        int validationflag = 1;
        int SectionCareLabelAttributErrorflag = 0;
        int SectionCareSymbolErrorflag = 0;
        public string TrimCare(string filename, string filecontents, int trimId)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            //string LabelAttributeErrorMsg = "Error: Trim cannot be imported.Error while saving Label Attribute information of care section ";
            string CareSymbolErrorMsg = "Error: Trim cannot be imported.Error while saving Care Symbol information of care section ";
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            //int DeserializeFlag = 1;
            try
            {
                TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInboundClasses.TrimInboundRoot>(filecontents);
                //DeserializeFlag = 2;
                //int key = 0;
                //int trimId = 0;
                OTrimDataGetResponseRoot trimResponseData;


                string trimCode = "";
                string trimName = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Name").Value);
                if (inbound.TrimWashCare == null || inbound.TrimWashCare.Count == 0)
                {
                    return "Blank_or_Empty";
                }

                int logflag = 0;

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


                //int trimId = trimOverViewMapper.GetTrimOverviewByCode(Convert.ToString(trimCode)).column.Id;

                if (trimId == 0 || string.IsNullOrEmpty(Convert.ToString(trimId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: Trim cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category)." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                TrimCareSaveRequestRoot requestPayload = new TrimCareSaveRequestRoot();
                requestPayload.TrimId = Convert.ToInt32(trimId);
                requestPayload.modifyId = userId;
                requestPayload.createId = userId;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_TRIM_CARE";
                requestPayload.schema = schema;
                requestPayload.moduleCode = Convert.ToString(trimCode);
                requestPayload.moduleName = Convert.ToString(trimName);
                requestPayload.moduleId = Convert.ToInt32(trimId);

                Carematerial careLst = new Carematerial();
                foreach (TrimInboundClasses.Trimcare trimcare in inbound.TrimWashCare)
                {
                    TrimCare careObj = new TrimCare();
                    //var careData = trimCareMapper.GetCareRowversionText(Convert.ToInt32(trimId));

                    List<FieldValue> FieldValuesIb = new List<FieldValue>();
                    List<SubEntity> lstCareAndContentSubEntities = new List<SubEntity>();

                    if (trimcare.SubEntities.Exists(p => p.subEntity == "TrimCareSymbols"))
                    {
                        List<int> TrimCareSymbolGroupCheck = new List<int>();
                        List<ProductDevelopmentCL.TrimCare.Request.Carematerial> lstTrimcarerequest = new List<ProductDevelopmentCL.TrimCare.Request.Carematerial>();

                        foreach (var careAndContentSub in trimcare.SubEntities.FindAll(p => p.subEntity == "TrimCareSymbols"))
                        {
                            ProductDevelopmentCL.TrimCare.Request.Carematerial trimcaredetails = new ProductDevelopmentCL.TrimCare.Request.Carematerial();
                            if (careAndContentSub.FieldValues.Count > 0)
                            {
                                List<FieldValue> TrimWashCare = new List<FieldValue>();
                                SubEntity TrimCareCareSymbolSubEntityIb = new SubEntity();
                                TrimCareCareSymbolSubEntityIb.subEntity = "TrimCareSymbols";
                                FieldValueInbound Code = careAndContentSub.FieldValues.Find(p => p.FieldName == "CareCode");
                                var varCodeCheck = Code == null || string.IsNullOrEmpty(Convert.ToString(Code.Value)) ? null : Code.Value;

                                if (varCodeCheck == null)
                                {
                                    goto TrimCareSymbolEnd;
                                }
                                else
                                {
                                    var careInfo = Code == null || string.IsNullOrEmpty(Convert.ToString(Code.Value)) ? null : careMapper.GetCareIDByCode(Convert.ToString(Code.Value));
                                    if (careInfo == null || careInfo.column.Code == null)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareSymbolErrorMsg + "(Care symbol code is missing or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        SectionCareSymbolErrorflag = 1;
                                        goto TrimCareSymbolEnd;
                                    }
                                    else
                                    {
                                        var infocare = Code == null || string.IsNullOrEmpty(Convert.ToString(Code.Value)) ? null : careMapper.GetCareIDByCode(Convert.ToString(Code.Value));
                                        if (infocare == null || infocare.column.Code == null)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareSymbolErrorMsg + "(Care symbol code is missing or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            SectionCareSymbolErrorflag = 1;
                                            goto TrimCareSymbolEnd;
                                        }
                                        else
                                        {
                                            List<FieldValue> TrimCareSymbolFieldvalues = new List<FieldValue>();
                                            var care = careMapper.GetAllCare().Where(i => i.column.Code == infocare.column.Code).FirstOrDefault();
                                            var attachment = care.column.Attachments.FirstOrDefault();

                                            FieldValue CareInstIb = new FieldValue()
                                            {
                                                FieldName = "CareInstructionId",
                                                Value = care.column.GlCareInstructionId
                                            };
                                            TrimCareSymbolFieldvalues.Add(CareInstIb);

                                            if (TrimCareSymbolGroupCheck.Contains(Convert.ToInt32(CareInstIb.Value)))
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareSymbolErrorMsg + " (Only one symbol per care group type is allowed)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCareSymbolErrorflag = 1;
                                                goto TrimCareSymbolEnd;
                                            }
                                            else
                                            {
                                                TrimCareSymbolGroupCheck.Add(Convert.ToInt32(CareInstIb.Value));
                                            }

                                            #region styleSymbolFieldValues

                                            FieldValueInbound symbolCode = careAndContentSub.FieldValues.Find(p => p.FieldName == "CareCode");
                                            var Varcarecode = symbolCode == null || string.IsNullOrEmpty(Convert.ToString(symbolCode.Value)) ? null : (int?)(careMapper.GetCareIDByCode(Convert.ToString(symbolCode.Value)).column.Id);

                                            FieldValue symbolCodeIb = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = Varcarecode
                                            };
                                            TrimCareSymbolFieldvalues.Add(symbolCodeIb);

                                            FieldValue DescriptionIb = new FieldValue()
                                            {
                                                FieldName = "Description",
                                                Value = care.column.Description
                                            };
                                            TrimCareSymbolFieldvalues.Add(DescriptionIb);

                                            FieldValue symbolNameIb = new FieldValue()
                                            {
                                                FieldName = "Name",
                                                Value = care.column.Name
                                            };
                                            TrimCareSymbolFieldvalues.Add(symbolNameIb);

                                            FieldValue SeqIb = new FieldValue()
                                            {
                                                FieldName = "Seq",
                                                Value = care.column.Seq
                                            };
                                            TrimCareSymbolFieldvalues.Add(SeqIb);

                                            FieldValue FromCareIdIb = new FieldValue()
                                            {
                                                FieldName = "FromCareId",
                                                Value = Varcarecode
                                            };
                                            TrimCareSymbolFieldvalues.Add(FromCareIdIb);

                                            FieldValue trimidIb = new FieldValue()
                                            {
                                                FieldName = "TrimId",
                                                Value = Convert.ToInt32(trimId)
                                            };
                                            TrimCareSymbolFieldvalues.Add(trimidIb);

                                            //FieldValue TempIdIb = new FieldValue()
                                            //{
                                            //    FieldName = "TempId",
                                            //    Value = tempgenerate.GetTempID()+ Varcarecode
                                            //};
                                            //TrimCareSymbolFieldvalues.Add(TempIdIb);

                                            var status = care.column.Status;
                                            FieldValue StatusIb = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = care.column.Status
                                            };
                                            TrimCareSymbolFieldvalues.Add(StatusIb);

                                            TrimCareCareSymbolSubEntityIb.fieldValues = TrimCareSymbolFieldvalues;

                                            #endregion styleSymbolFieldValues


                                            #region styleSymbolSubEntity

                                            List<SubEntity> trimSymbolSubEntityList = new List<SubEntity>();
                                            List<FieldValue> trimSymbolSubEntityFieldValues = new List<FieldValue>();
                                            SubEntity subEntityObj = new SubEntity();

                                            if (attachment != null)
                                            {
                                                subEntityObj.key = 0;
                                                subEntityObj.tempKey = Convert.ToString(0);
                                                subEntityObj.subEntity = "AttaFileList";

                                                var varCFilenameIb = attachment.CFilename == null || string.IsNullOrEmpty(attachment.CFilename) ? null : attachment.CFilename;

                                                FieldValue CFilenameIb = new FieldValue()
                                                {
                                                    FieldName = "CFilename",
                                                    Value = varCFilenameIb
                                                };
                                                trimSymbolSubEntityFieldValues.Add(CFilenameIb);

                                                var varImageCustomIb = attachment.ImageCustom == null || string.IsNullOrEmpty(attachment.ImageCustom) ? null : attachment.ImageCustom;

                                                FieldValue ImageCustomIb = new FieldValue()
                                                {
                                                    FieldName = "ImageCustom",
                                                    Value = varImageCustomIb//care.column.ImageCustom
                                                };
                                                trimSymbolSubEntityFieldValues.Add(ImageCustomIb);
                                                //}

                                                //var vartempidIb = attachment.TempId;
                                                //FieldValue TempId1Ib = new FieldValue()
                                                //{
                                                //    FieldName = "TempId",
                                                //    Value = tempgenerate.GetTempID()
                                                //};
                                                //trimSymbolSubEntityFieldValues.Add(TempId1Ib);

                                                var varReferenceIdIb = attachment.TempId;
                                                FieldValue ReferenceIdIb = new FieldValue()
                                                {
                                                    FieldName = "ReferenceId",
                                                    Value = varReferenceIdIb
                                                };
                                                trimSymbolSubEntityFieldValues.Add(ReferenceIdIb);


                                                FieldValue subCodeIb = new FieldValue()
                                                {
                                                    FieldName = "Code",
                                                    Value = dataDictinory.DicAttachmentCode["TrimCareSymbols"]
                                                };
                                                trimSymbolSubEntityFieldValues.Add(subCodeIb);

                                                FieldValue OFilenameIb = new FieldValue()
                                                {
                                                    FieldName = "OFilename",
                                                    Value = attachment.OFilename
                                                };
                                                trimSymbolSubEntityFieldValues.Add(OFilenameIb);

                                                FieldValue IsDefaultIb = new FieldValue()
                                                {
                                                    FieldName = "IsDefault",
                                                    Value = attachment.IsDefault
                                                };
                                                trimSymbolSubEntityFieldValues.Add(IsDefaultIb);

                                                FieldValue ImageIb = new FieldValue()
                                                {
                                                    FieldName = "Image",
                                                    Value = attachment.Image
                                                };
                                                trimSymbolSubEntityFieldValues.Add(ImageIb);

                                                FieldValue ImageThumbIb = new FieldValue()
                                                {
                                                    FieldName = "ImageThumb",
                                                    Value = attachment.ImageThumb
                                                };
                                                trimSymbolSubEntityFieldValues.Add(ImageThumbIb);

                                                //subEntityObj.fieldValues = trimSymbolSubEntityFieldValues;
                                                //trimSymbolSubEntityList.Add(subEntityObj);
                                                //TrimCareCareSymbolSubEntityIb.subEntities = trimSymbolSubEntityList;

                                                subEntityObj.fieldValues = trimSymbolSubEntityFieldValues;
                                                trimSymbolSubEntityList.Add(subEntityObj);
                                                trimcaredetails.FieldValues = TrimCareSymbolFieldvalues;
                                                trimcaredetails.SubEntities = trimSymbolSubEntityList;

                                                if (trimcaredetails.FieldValues != null)
                                                {
                                                    lstTrimcarerequest.Add(trimcaredetails);
                                                }
                                            }
                                            else
                                            {
                                                List<SubEntity> styleSymbolSubEntitylst = new List<SubEntity>();
                                                TrimCareCareSymbolSubEntityIb.subEntities = styleSymbolSubEntitylst;
                                            }
                                            //lstCareAndContentSubEntities.Add(TrimCareCareSymbolSubEntityIb);
                                            #endregion styleSymbolSubEntity
                                        }
                                    }
                                    requestPayload.TrimWashCare = lstTrimcarerequest;
                                    //int Key = 0;
                                    //int tempKey = 0;
                                    //int LableId = 0;
                                    //int LayerFlag = 0;
                                    //int CodeFlag = 0;
                                    //int PartNameFlag = 0;
                                }
                            }
                        }
                    }

                TrimCareSymbolEnd:;
                }



                if (logflag == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<TrimCareSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimCareSaveRequestRoot>(
                            APIList.TRIM_CARE_SAVE,
                            requestPayload,
                            AppConfigValues.headers
                        );
                    string response = request.GetResponseJson();

                    TrimCareSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimCareSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: trim cannot be imported.Error in Care section because Care  API has given error message :" + responseJSON.exception.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    return "success";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" care failed.");
                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Trim cannot be imported." + ex.Message + " in TrimCare." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                return "unsuccess";
            }
        }
    }
}
