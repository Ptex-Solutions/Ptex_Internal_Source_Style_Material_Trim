using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.TrimOverview.Delete.Request;
using ProductDevelopmentCL.TrimOverview.Delete.Response;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ViewCL.OData.TrimRespose;

namespace TrimInbound
{
    public class Program
    {
        static void Main(string[] args)
        {
            string LocalSuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalSuccessfulFolder"].ToString();
            string LocalUnsuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnsuccessfulFolder"].ToString();
            string LocalSrcFolder = System.Configuration.ConfigurationManager.AppSettings["jsonContentFolder"].ToString();
            string unprocessedFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnprocessFolder"];
            string processingFolder = System.Configuration.ConfigurationManager.AppSettings["LocalProcessingFolder"];
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
            string schema = System.Configuration.ConfigurationManager.AppSettings["SCHEMA"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string IDGeneraterCode = System.Configuration.ConfigurationManager.AppSettings["IDGeneraterCode"];
            string fileName = string.Empty;
            string successfileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string destprocessingFolder = string.Empty;
            string destProcessingFile = string.Empty;

            FetchTrimAttachmentValidation attachmentVal = new FetchTrimAttachmentValidation();
            AttachmentImport attachImport = new AttachmentImport();
            FetchTrimImagesValidation imageVal = new FetchTrimImagesValidation();
            ImageImportTrim imgImport = new ImageImportTrim();
            TrimOverViewMapper trimOverViewMapper = new TrimOverViewMapper();

            string destUnprocessedFolder = string.Empty;
            attachmentVal.fetchTrimAttachmentValidation();
            imageVal.fetchTrimImagesValidation();
            int TrimId = 0;
            List<int> TrimIds = new List<int>();
            string filecheck = string.Empty;
            try
            {
                foreach (string file in Directory.EnumerateFiles(LocalSrcFolder, "*.json"))
                {
                    int overviewunsuccess = 0;
                    List<string> lstStatus = new List<string>();
                    string contents = File.ReadAllText(file);
                    string fileNameCheck = System.IO.Path.GetFileName(file);
                    filecheck = fileNameCheck;
                    string trimCode = "";
                    int trimID = 0;
                    try
                    {
                        if (fileNameCheck.StartsWith("TrimImport"))
                        {
                            TrimInbound.TrimInboundClasses.TrimInboundRoot inbound = JsonConvert.DeserializeObject<TrimInbound.TrimInboundClasses.TrimInboundRoot>(contents);
                            Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);
                            var code123 = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);
                            int IDGeneraterCodes = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["IDGeneraterCode"]);

                            //int ModuleID = 3;
                            //String ObjectID = "0";
                            //AutoGenerateIDMapper autoidMapper = new AutoGenerateIDMapper();
                            //AutoGenerateIDGetInfoMapper autoGenerateIDGetInfoMapper = new AutoGenerateIDGetInfoMapper();
                            //var autogenerateinfo = autoGenerateIDGetInfoMapper.AutoIddInfo(ModuleID, ObjectID);
                            //List<int> GLField = new List<int>();
                            //if (autogenerateinfo?.autoNumberVal != null)
                            //{
                            //    //context = autogenerateinfo.autoNumberVal.Count(x => x.formatTypeName == "Contextual Value");
                            //    GLField = autogenerateinfo.autoNumberVal.Where(x => x.formatTypeName == "Contextual Value").Select(x => Convert.ToInt32(x.fieldId)).ToList();
                            //}
                            if (IDGeneraterCodes == 1)
                            {
                                //trimCode = autoidMapper.IDGenerater(ModuleID, ObjectID);
                                trimCode = "";
                            }
                            else
                            {
                                trimCode = Convert.ToString(inbound.TrimOverview.FieldValues.Find(p => p.FieldName == "Number").Value);
                            }

                            var c = trimOverViewMapper.GetTrimOverviewByCode(trimCode);
                            if (c != null)
                            {
                                var rowversiontext = c.column.RowVersionText;
                                #region
                                UpdateTrimInfoRequestPayload trimInfo = new UpdateTrimInfoRequestPayload();
                                string trimInformation = (trimInfo.TrimInfoupdate1(fileNameCheck, contents));
                                if (trimInformation == "success")
                                {
                                    UpdateTrimSupplierRequestPayload trimsup = new UpdateTrimSupplierRequestPayload();
                                    string TrimSupplier = (trimsup.TrimSupplierSave(fileNameCheck, contents));
                                    if (TrimSupplier == "overviewunsuccess")
                                    {
                                        overviewunsuccess = 1;
                                    }
                                    else if (TrimSupplier == "Processing")
                                    {
                                        lstStatus.Add("Processing Supplier");
                                    }
                                    else if (TrimSupplier == "success")
                                    {
                                        string TrimInfoUpdate = (trimInfo.TrimInfoUpdate(fileNameCheck, contents));
                                        if (TrimInfoUpdate == "Processing")
                                        {
                                            lstStatus.Add("Processing TrimInfo Update");
                                        }
                                    }
                                    if (overviewunsuccess == 1)
                                    {
                                        fileName = System.IO.Path.GetFileName(file);
                                        destprocessingFolder = System.IO.Path.Combine(processingFolder, fileName);
                                        System.IO.File.Copy(file, destprocessingFolder, true);
                                        File.Delete(file);
                                        goto error_handler;
                                    }
                                    UpdateTrimColorwaysRequestPayload trimColorIb = new UpdateTrimColorwaysRequestPayload();
                                    string trimColor = (trimColorIb.TrimColorways(fileNameCheck, contents));
                                    if (trimColor == "Processing")
                                    {
                                        lstStatus.Add("ProcessingTrimColor");
                                    }
                                    UpdateTrimSizesRequestPayload trimsizes = new UpdateTrimSizesRequestPayload();
                                    string TrimSizes = (trimsizes.TrimSizes(fileNameCheck, contents));
                                    if (TrimSizes == "Processing")
                                    {
                                        lstStatus.Add("ProcessingTrimSizes");
                                    }
                                    UpdateTrimCaresRequestPayload trimcare = new UpdateTrimCaresRequestPayload();
                                    string Trimcare = (trimcare.TrimCare(fileNameCheck, contents));
                                    if (Trimcare == "Processing")
                                    {
                                        lstStatus.Add("ProcessingTrimcare");
                                    }
                                    UpdateTrimExtraDetailsRequestPayload trimextradetails = new UpdateTrimExtraDetailsRequestPayload();
                                    string Trimextradetails = (trimextradetails.Trimextradetails(fileNameCheck, contents));
                                    if (Trimextradetails == "Processing")
                                    {
                                        lstStatus.Add("ProcessingTrimExtraDetails");
                                    }
                                    OTrimDataGetResponseRoot trimResponseData;
                                    ExecuteODataAPI apiCallerInsert1 = new ExecuteAPICL.ExecuteODataAPI(
                                        APIList.ODATA2_TRIM_GET,
                                        AppConfigValues.headers,
                                        "?$filter= code eq '" + trimCode + "' and IsDeleted eq 0"
                                    );
                                    trimResponseData = apiCallerInsert1.GetResponse<OTrimDataGetResponseRoot>();
                                    TrimId = trimResponseData.value.Select(x => x.Id).FirstOrDefault();
                                    if (lstStatus.Count > 0)
                                    {
                                        if (lstStatus.Any(i => i.StartsWith("Processing")))
                                        {
                                            fileName = System.IO.Path.GetFileName(file);
                                            destProcessingFile = System.IO.Path.Combine(processingFolder, fileName);
                                            System.IO.File.Copy(file, destProcessingFile, true);
                                            File.Delete(file);
                                            goto error_handler;
                                        }
                                    }
                                    else
                                    {
                                        /*Trim Images and Attachment Import*/
                                        int? trimId = 0;
                                        //OTrimDataGetResponseRoot trimResponseData1;
                                        //ExecuteODataAPI apiCallerInsert2 = new ExecuteAPICL.ExecuteODataAPI(
                                        //    APIList.ODATA_TRIM_GET,
                                        //    AppConfigValues.headers,
                                        //     "?$filter= code eq '" + trimCode + "'"
                                        // );
                                        //trimResponseData1 = apiCallerInsert1.GetResponse<OTrimDataGetResponseRoot>();
                                        //foreach (var deleted in trimResponseData.value)
                                        //{
                                        //    if (deleted.IsDeleted == 0)
                                        //    {
                                        //        trimId = deleted.Id;
                                        //        break;
                                        //    }
                                        //}
                                        trimId = TrimId;
                                        imgImport.importImageFromFolder(trimId, trimCode);
                                        attachImport.importAttachmentFromFolder(trimId, trimCode);
                                        /*Trim Images and Attachment Import*/
                                    }
                                }
                                else
                                {
                                    fileName = System.IO.Path.GetFileName(file);
                                    destProcessingFile = System.IO.Path.Combine(processingFolder, fileName);
                                    System.IO.File.Copy(file, destProcessingFile, true);
                                    File.Delete(file);
                                    goto error_handler;
                                }
                                successfileName = System.IO.Path.GetFileName(file);
                                destSuccessfulFile = System.IO.Path.Combine(LocalSuccessfulFolder, successfileName);
                                System.IO.File.Copy(file, destSuccessfulFile, true);
                                File.Delete(file);
                                goto error_handler;
                                #endregion
                            }
                            else
                            {
                                TrimInfoRequestPayload trimInfo = new TrimInfoRequestPayload();
                                string trimInformation = (trimInfo.TrimInfo(fileNameCheck, contents));

                                if (trimInformation.StartsWith("success"))
                                {
                                    trimID = Convert.ToInt32(trimInformation.Split('-').Last());
                                    trimCode = trimInformation.Split('-').Last();
                                    TrimSupplierRequestPayload trimsup = new TrimSupplierRequestPayload();
                                    string TrimSupplier = (trimsup.TrimSupplierSave(fileNameCheck, contents, trimID));
                                    if (TrimSupplier == "overviewunsuccess")
                                    {
                                        lstStatus.Add("unsuccess Supplier");
                                        overviewunsuccess = 1;
                                    }
                                    else if (TrimSupplier == "unsuccess")
                                    {
                                        lstStatus.Add("unsuccess Supplier");
                                    }
                                    else if (TrimSupplier == "success")
                                    {
                                        string TrimInfoUpdate = (trimInfo.TrimInfoUpdate(fileNameCheck, contents, trimID));
                                        if (TrimInfoUpdate == "unsuccess")
                                        {
                                            lstStatus.Add("unsuccess TrimInfo Update");
                                        }
                                        else if (TrimInfoUpdate == "unprocess")
                                        {
                                            lstStatus.Add("unprocess TrimInfo Update");
                                        }
                                        else if (TrimInfoUpdate == "unprocessing")
                                        {
                                            lstStatus.Add("unprocessing");
                                        }
                                    }
                                    else if (TrimSupplier == "unprocess")
                                    {
                                        lstStatus.Add("unprocess");
                                    }
                                    if (overviewunsuccess == 1)
                                    {
                                        fileName = System.IO.Path.GetFileName(file);
                                        destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                        System.IO.File.Copy(file, destUnprocessedFolder, true);
                                        File.Delete(file);
                                        goto error_handler;
                                    }
                                    TrimColorwaysRequestPayload trimColorIb = new TrimColorwaysRequestPayload();
                                    string trimColor = (trimColorIb.TrimColorways(fileNameCheck, contents, trimID));
                                    if (trimColor == "unsuccess")
                                    {
                                        lstStatus.Add("unsuccessTrimColor");
                                    }
                                    else if (trimColor == "unprocess")
                                    {
                                        lstStatus.Add("unprocess");
                                    }
                                    TrimSizesRequestPayload trimsizes = new TrimSizesRequestPayload();
                                    string TrimSizes = (trimsizes.TrimSizes(fileNameCheck, contents, trimID));
                                    if (TrimSizes == "unsuccess")
                                    {
                                        lstStatus.Add("unsuccessStyleSizes");
                                    }
                                    else if (TrimSizes == "unprocess")
                                    {
                                        lstStatus.Add("unprocess");
                                    }
                                    TrimCaresRequestPayload trimcare = new TrimCaresRequestPayload();
                                    string Trimcare = (trimcare.TrimCare(fileNameCheck, contents, trimID));
                                    if (Trimcare == "unsuccess")
                                    {
                                        lstStatus.Add("unsuccessTrimCare");
                                    }
                                    else if (Trimcare == "unprocess")
                                    {
                                        lstStatus.Add("unprocess");
                                    }
                                    TrimExtraDetailsRequestPayload trimextradetails = new TrimExtraDetailsRequestPayload();
                                    string Trimextradetails = (trimextradetails.Trimextradetails(fileNameCheck, contents, trimID));
                                    if (Trimextradetails == "unsuccess")
                                    {
                                        lstStatus.Add("unsuccessTrimextradetails");
                                    }
                                    else if (Trimextradetails == "unprocess")
                                    {
                                        lstStatus.Add("unprocess");
                                    }
                                    TrimId = trimID;

                                    if (lstStatus.Count > 0)
                                    {
                                        try
                                        {
                                            TrimIds.Add(TrimId);
                                            if (lstStatus.Any(i => i.StartsWith("unsuccess")))
                                            {
                                                fileName = System.IO.Path.GetFileName(file);
                                                destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                                                System.IO.File.Copy(file, destUnsuccessfulFile, true);
                                                File.Delete(file);
                                                goto error_handler;
                                            }
                                            else if (lstStatus.Any(i => i.StartsWith("unprocess")))
                                            {
                                                fileName = System.IO.Path.GetFileName(file);
                                                destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                                System.IO.File.Copy(file, destUnprocessedFolder, true);
                                                File.Delete(file);
                                                goto error_handler;
                                            }
                                            else if (lstStatus.Any(i => i.StartsWith("unprocessing")))
                                            {
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + fileNameCheck + " " + " Error : " + ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            fileName = System.IO.Path.GetFileName(file);
                                            destUnprocessedFolder = System.IO.Path.Combine(unprocessedFolder, fileName);
                                            System.IO.File.Copy(file, destUnprocessedFolder, true);
                                            File.Delete(file);
                                            goto error_handler;
                                        }
                                    }
                                    else
                                    {
                                        /*Trim Images and Attachment Import*/
                                        //string trimId = 0;
                                        OTrimDataGetResponseRoot trimResponseData1;
                                        ExecuteODataAPI apiCallerInsert2 = new ExecuteAPICL.ExecuteODataAPI(
                                           APIList.ODATA2_TRIM_GET,
                                           AppConfigValues.headers,
                                           "?$filter= Id eq " + TrimId
                                        );
                                        trimResponseData1 = apiCallerInsert2.GetResponse<OTrimDataGetResponseRoot>();

                                        foreach (var deleted in trimResponseData1.value)
                                        {
                                            if (deleted.IsDeleted == 0)
                                            {
                                                trimCode = deleted.Code;
                                                break;
                                            }
                                        }
                                        // trimId = TrimId;
                                        imgImport.importImageFromFolder(TrimId, trimCode);
                                        attachImport.importAttachmentFromFolder(TrimId, trimCode);
                                        /*Trim Images and Attachment Import*/
                                    }
                                }
                                else
                                {
                                    fileName = System.IO.Path.GetFileName(file);
                                    destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                                    System.IO.File.Copy(file, destUnsuccessfulFile, true);
                                    File.Delete(file);
                                    goto error_handler;
                                }
                            }
                        }
                        else
                        {
                            goto error_handler;
                        }
                        successfileName = System.IO.Path.GetFileName(file);
                        destSuccessfulFile = System.IO.Path.Combine(LocalSuccessfulFolder, successfileName);
                        System.IO.File.Copy(file, destSuccessfulFile, true);
                        File.Delete(file);
                    error_handler:;
                    }
                    catch (Exception e)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n Error : " + e.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                        foreach (var t in TrimIds)
                        {
                            TrimOverviewDeleteRequestRoot deleteReqPayload = new TrimOverviewDeleteRequestRoot();

                            deleteReqPayload.trimIds = new List<int>()
                                            {
                                                t
                                            };
                            deleteReqPayload.userId = userId;
                            deleteReqPayload.notificationMessageKey = "DELETED_TRIM_OVERVIEW";
                            deleteReqPayload.modifyId = userId;
                            deleteReqPayload.schema = schema;

                            ExecuteAPI<TrimOverviewDeleteRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimOverviewDeleteRequestRoot>(
                                            APIList.TRIM_DATA_DELETE,
                                            deleteReqPayload,
                                            AppConfigValues.headers
                                        );
                            System.Threading.Thread.Sleep(8000);
                            string response = request.GetResponseJson();

                            TrimOverviewDeleteResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimOverviewDeleteResponseRoot>(response);
                            if (responseJSON.deletedIds.Count == 0)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filecheck + " " + "Trim imported with partial data due to error.For error please check log file and trim is unable to delete because it is used in other section. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                            }
                        }
                    }
                }

                foreach (var t in TrimIds)
                {
                    TrimOverviewDeleteRequestRoot deleteReqPayload = new TrimOverviewDeleteRequestRoot();

                    deleteReqPayload.trimIds = new List<int>()
                                            {
                                                t
                                            };
                    deleteReqPayload.userId = userId;
                    deleteReqPayload.notificationMessageKey = "DELETED_TRIM_OVERVIEW";
                    deleteReqPayload.modifyId = userId;
                    deleteReqPayload.schema = schema;

                    ExecuteAPI<TrimOverviewDeleteRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimOverviewDeleteRequestRoot>(
                                    APIList.TRIM_DATA_DELETE,
                                    deleteReqPayload,
                                    AppConfigValues.headers
                                );
                    System.Threading.Thread.Sleep(8000);
                    string response = request.GetResponseJson();

                    TrimOverviewDeleteResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimOverviewDeleteResponseRoot>(response);
                    if (responseJSON.deletedIds.Count == 0)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filecheck + " " + "Trim imported with partial data due to error.For error please check log file and trim is unable to delete because it is used in other section. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                    }
                }
            }
            catch (Exception e)
            {
                System.IO.File.AppendAllText(LogFile, "\n Error : " + e.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                foreach (var t in TrimIds)
                {
                    TrimOverviewDeleteRequestRoot deleteReqPayload = new TrimOverviewDeleteRequestRoot();
                    deleteReqPayload.trimIds = new List<int>()
                                            {
                                                t
                                            };
                    deleteReqPayload.userId = userId;
                    deleteReqPayload.notificationMessageKey = "DELETED_TRIM_OVERVIEW";
                    deleteReqPayload.modifyId = userId;
                    deleteReqPayload.schema = schema;

                    ExecuteAPI<TrimOverviewDeleteRequestRoot> request = new ExecuteAPICL.ExecuteAPI<TrimOverviewDeleteRequestRoot>(
                                    APIList.TRIM_DATA_DELETE,
                                    deleteReqPayload,
                                    AppConfigValues.headers
                                );
                    System.Threading.Thread.Sleep(8000);
                    string response = request.GetResponseJson();

                    TrimOverviewDeleteResponseRoot responseJSON = JsonConvert.DeserializeObject<TrimOverviewDeleteResponseRoot>(response);
                    if (responseJSON.deletedIds.Count == 0)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filecheck + " " + "Trim imported with partial data due to error.For error please check log file and trim is unable to delete because it is used in other section. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    }
                    else
                    {
                    }
                }
            }
        }
    }
}
