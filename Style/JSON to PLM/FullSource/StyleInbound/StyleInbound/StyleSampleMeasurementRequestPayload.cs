using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleMeasurements.Save.Request;
using ProductDevelopmentCL.StyleMeasurements.Update.Request;
using ProductDevelopmentCL.StyleMeasurements.Update.Response;
using ProductDevelopmentCL.StyleSample.Save.Request;
using ProductDevelopmentCL.StyleSample.Save.Response;
using ProductDevelopmentCL.StyleSize.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class StyleSampleMeasurementRequestPayload
    {
        public string stylesampleMeasurement(string filename, string filecontents, int msgcheck,int id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string SampleStatus = System.Configuration.ConfigurationManager.AppSettings["SampleStatus"].ToString();
            string SampleApprovedStatus = System.Configuration.ConfigurationManager.AppSettings["SampleApprovedStatus"].ToString();
            string SampleRejectedStatus = System.Configuration.ConfigurationManager.AppSettings["SampleRejectedStatus"].ToString();
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            string successErrorMsgOverview = "Error : Style cannot be imported.";
            int DeserializeFlag = 1;
            string seasonCode = "";
            string sampleCodeValue = "";
            string sizerangeInJSON = "";
            string POMCode = "";
            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                if (Inbound.StyleMeasurementSamples == null || string.IsNullOrEmpty(Convert.ToString(Inbound.StyleMeasurementSamples)))
                {
                    return "Blank_or_Empty";
                }
                if (msgcheck == 1)
                {
                    return "unsuccess";
                }
                GenericLookupMapper glMapper = new GenericLookupMapper();
                Helper helper = new Helper();
                StyleInfo styleOverviewInfo = new StyleInfo();
                StyleMeasurementMapper stylemeasmapper = new StyleMeasurementMapper();
                //StyleMeasurementSaveRequestRoot requestPayload = new StyleMeasurementSaveRequestRoot();
                UpdateStyleMeasurementsRequestRoot requestPayload = new UpdateStyleMeasurementsRequestRoot();
                TempIDGeneration tempIDGeneration = new TempIDGeneration();
                SizeRangeMapper sizerangeMapper = new SizeRangeMapper();
                PartnerMapper supMapper = new PartnerMapper();
                StyleSizeMapper stylesizemapper = new StyleSizeMapper();
                PointOfMeasureMapper pomMapper = new PointOfMeasureMapper();
                StyleSizeMapper styleSizeMapper = new StyleSizeMapper();
                StyleColorwayMapper stylecolorMappers = new StyleColorwayMapper();
                var allPOMLibraryData = pomMapper.getAllPOMInfo();
                var allSizerange = sizerangeMapper.GetAll();
                int sizerangeid = 0;
                FieldValueInbound styleSeasonIdIb = Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Season");
                if (string.IsNullOrEmpty(Convert.ToString(styleSeasonIdIb)))
                {
                    seasonCode = "";
                }
                else
                {
                    seasonCode = Convert.ToString(styleSeasonIdIb.Value);
                }
                int logflagStyle = 0;
                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);
                int? styleId = id;//styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)))
                {
                    logflagStyle = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) measurement." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                var SampMeasurementDatas = Inbound.StyleMeasurement;
                if (SampMeasurementDatas != null)
                {
                    foreach (var SampMeasurementData in SampMeasurementDatas)
                    {
                        //var stylesamplemeasdetails = stylemeasmapper.styleMeasurementInfoByStyleId(styleId, 1);
                        string fractionDenominatorInMeasurement = Convert.ToString(SampMeasurementData.FieldValues.Find(p => p.FieldName == "Fraction Denominator").Value);

                        sizerangeInJSON = Convert.ToString(SampMeasurementData.FieldValues.Find(p => p.FieldName == "SizeRangeCode").Value);
                        var sizerangeInfo = allSizerange.Find(i => i.Name == sizerangeInJSON);
                        if (sizerangeInfo != null)
                        {
                            sizerangeid = sizerangeInfo.ID;
                            requestPayload.SizeRangeId = sizerangeid;
                        }
                        else
                        {
                            logflagStyle = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " Error : Error while saving some Measurement information (Size Range is mandatory). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        var styleSizemap = styleSizeMapper.styleSizeData(id);
                        if (styleSizemap != null)
                        {
                            var styleSrange = styleSizemap.Where(x => x.column.SizeRangeName == sizerangeInJSON).FirstOrDefault();
                            
                            var styleSizes = styleSrange.column.StyleSizes.ToList();
                            foreach (var styleSize in styleSizes)
                            {
                                var styleMeasurementSampleDetails = Inbound.StyleMeasurementSamples.ToList();
                                int logflag = 0;
                                var tst = styleMeasurementSampleDetails.Select(x => (x.FieldValues.Where(y => y.FieldName == "SampleSize").Select(y => y.Value)).ToString()).ToList();
                                var tt = styleMeasurementSampleDetails.SelectMany(p => p.FieldValues.Where(y => y.FieldName == "SampleSize").Select(y => y.Value)).ToList();

                                foreach (var styleMeasurementSample in styleMeasurementSampleDetails.Where(z=>z.FieldValues.Where(x => x.FieldName == "SampleSize").Select(x => x.Value.ToString()).FirstOrDefault()== styleSize.SizeName))
                                {
                                    //var qq = styleMeasurementSample.FieldValues.Where(x => x.FieldName == "SampleSize").Select(x => x.Value.ToString()).FirstOrDefault();
                                    //if (qq == styleSize.SizeName)
                                    {
                                        //var stylesamplemeasdetails = stylemeasmapper.styleMeasurementInfoByStyleIdBySizeId(styleId, sizerangeid);
                                        var stylesamplemeasdetails = stylemeasmapper.styleMeasInfoByStyleIdandSizerange(styleId, sizerangeid);
                                        if (stylesamplemeasdetails != null && stylesamplemeasdetails.column.StyleMeasurements != null && stylesamplemeasdetails.column.StyleMeasurements.Count > 0)
                                        {
                                            var stylemeasdata = stylesamplemeasdetails.column.StyleMeasurements.FirstOrDefault();
                                            int measurementview = stylemeasdata.MeasurementView;
                                            int fractDenominator = 0;
                                            int mastersamplesize = 0;
                                            if (measurementview == EnumCollections.MeasurementView.Metric.GetHashCode() || measurementview == EnumCollections.MeasurementView.Imperial_Decimal.GetHashCode())
                                            {
                                                fractDenominator = 2;
                                            }
                                            else if (measurementview == EnumCollections.MeasurementView.Imperial_Fraction.GetHashCode())
                                            {
                                                fractDenominator = Convert.ToInt32(fractionDenominatorInMeasurement);
                                            }
                                            requestPayload.Key = stylemeasdata.Id;
                                            requestPayload.RowVersionText = stylemeasdata.RowVersionText;
                                            mastersamplesize = stylemeasdata.SampleSizeId;
                                            var PomCode = Inbound.StyleMeasurementSamples.Select(x => x.subEntities.Select(y => y.SubEntity == "StyleSamplePom")).ToList();
                                            #region StyleMeasFieldvalues
                                            List<FieldValue> sampmeasFieldValuesIb = new List<FieldValue>();
                                            FieldValue StyleIdmeas = new FieldValue()
                                            {
                                                FieldName = "StyleId",
                                                Value = styleId
                                            };
                                            sampmeasFieldValuesIb.Add(StyleIdmeas);
                                            FieldValue RowVersionmeas = new FieldValue()
                                            {
                                                FieldName = "RowVersionText",
                                                Value = stylemeasdata.RowVersionText
                                            };
                                            sampmeasFieldValuesIb.Add(RowVersionmeas);
                                            //requestPayload.FieldValues = sampmeasFieldValuesIb;
                                            #endregion StyleMeasFieldvalues

                                            #region StylemeasSubentity
                                            List<SubEntity> lstsampSubEntityIb = new List<SubEntity>();
                                            List<FieldValue> sampleFieldValuesIb = new List<FieldValue>();
                                            List<SubEntity> lstSampleSubEntity = new List<SubEntity>();
                                            SubEntity sampleSubEntity = new SubEntity();
                                            #region StyleMeasurementsamples
                                            string StyleMeasurementSamplesTempId = tempIDGeneration.GetTempIDMeasurement();
                                            sampleSubEntity.key = 0;
                                            sampleSubEntity.tempKey = StyleMeasurementSamplesTempId;
                                            sampleSubEntity.subEntity = "StyleMeasurementSamples";
                                            //Sample Code
                                            FieldValueInbound SampleCode = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "SampleCode");
                                            sampleCodeValue = Convert.ToString(SampleCode.Value);
                                            if (SampleCode == null && string.IsNullOrEmpty(Convert.ToString(SampleCode.Value)))
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement Sample information (sample Code is mandatory). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue sampleCode = new FieldValue()
                                                {
                                                    FieldName = "Code",
                                                    Value = Convert.ToString(SampleCode.Value)
                                                };
                                                sampleFieldValuesIb.Add(sampleCode);
                                            }
                                            //Request Sub Type
                                            FieldValueInbound RequestSubTypeIb = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "RequestSubType");
                                            var varRequestSubTypeIb = RequestSubTypeIb == null || string.IsNullOrEmpty(Convert.ToString(RequestSubTypeIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(RequestSubTypeIb.Value), 67).ID);//Request Subtype Ref ID=67
                                            if (varRequestSubTypeIb == -99999999 || varRequestSubTypeIb == null)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement Sample information (Request Subtype dropdown value is invalid). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue RequestSubTypeId = new FieldValue()
                                                {
                                                    FieldName = "RequestSubTypeId",
                                                    Value = varRequestSubTypeIb
                                                };
                                                sampleFieldValuesIb.Add(RequestSubTypeId);
                                            }
                                            //Sample Size
                                            FieldValueInbound SampleSizeIb = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "SampleSize");
                                            var samplesize = SampleSizeIb == null || String.IsNullOrEmpty(Convert.ToString(SampleSizeIb.Value)) ? null : SampleSizeIb.Value;
                                            var stylesizedata = stylesizemapper.styleSizeData(styleId);
                                            int samplesizeId = 0;
                                            if (samplesize != null)
                                            {

                                                samplesizeId = stylesizedata.Where(x => x.column.SizeRangeId == sizerangeid).Select(x => x.column.StyleSizes.Where(y => y.Size.Name == samplesize.ToString()).Select(y => y.Size.SizeId).FirstOrDefault()).FirstOrDefault();
                                                FieldValue sampleSampleSizeId = new FieldValue()
                                                {
                                                    FieldName = "SampleSizeId",
                                                    Value = samplesizeId
                                                };
                                                sampleFieldValuesIb.Add(sampleSampleSizeId);
                                            }
                                            else if (samplesize == null)
                                            {
                                                //logflag = 1;
                                                //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: While saving some Measurement information (Sample Size is mandatory). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                FieldValue sampleSampleSizeId = new FieldValue()
                                                {
                                                    FieldName = "SampleSizeId",
                                                    Value = mastersamplesize
                                                };
                                                sampleFieldValuesIb.Add(sampleSampleSizeId);
                                            }

                                            //Status
                                            FieldValueInbound sampleStatusCodeIb = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "Status");
                                            var sampleStatusCode = sampleStatusCodeIb == null || string.IsNullOrEmpty(Convert.ToString(sampleStatusCodeIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(sampleStatusCodeIb.Value), 52).ID);//Sample Evaluation Status Ref ID=52
                                            if (sampleStatusCode == -99999999 || sampleStatusCode == null)
                                            {
                                                var sampleStatusCodeValue = (int?)(glMapper.GetByName(SampleStatus, 52).ID);//Sample Evaluation Status Ref ID=52
                                                FieldValue sampleStatus = new FieldValue()
                                                {
                                                    FieldName = "Status",
                                                    Value = sampleStatusCodeValue
                                                };
                                                sampleFieldValuesIb.Add(sampleStatus);
                                                requestPayload.FieldValues = sampmeasFieldValuesIb;
                                            }
                                            else
                                            {
                                                FieldValue sampleStatus = new FieldValue()
                                                {
                                                    FieldName = "Status",
                                                    Value = sampleStatusCode
                                                };
                                                sampleFieldValuesIb.Add(sampleStatus);
                                                if (Convert.ToString(sampleStatusCodeIb.Value) == SampleRejectedStatus || Convert.ToString(sampleStatusCodeIb.Value) == SampleApprovedStatus)
                                                {
                                                    DateTime at = DateTime.Now;
                                                    string date = at.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

                                                    FieldValue ApprovedDate = new FieldValue()
                                                    {
                                                        FieldName = "ApprovedDate",
                                                        Value = date
                                                    };
                                                    sampleFieldValuesIb.Add(ApprovedDate);
                                                    FieldValue SampleSizeIdmeas = new FieldValue()
                                                    {
                                                        FieldName = "SampleSizeId",
                                                        Value = samplesizeId
                                                    };
                                                    sampmeasFieldValuesIb.Add(SampleSizeIdmeas);
                                                    requestPayload.FieldValues = sampmeasFieldValuesIb;
                                                }
                                                else
                                                {
                                                    FieldValue SampleSizeIdmeas = new FieldValue()
                                                    {
                                                        FieldName = "SampleSizeId",
                                                        Value = mastersamplesize
                                                    };
                                                    sampmeasFieldValuesIb.Add(SampleSizeIdmeas);
                                                    requestPayload.FieldValues = sampmeasFieldValuesIb;
                                                }
                                            }

                                            //Supplier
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
                                                FieldValueInbound supplierval = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "Supplier");
                                                var suppliervalcode = supplierval == null || string.IsNullOrEmpty(Convert.ToString(supplierval.Value)) ? "" : supplierval.Value.ToString();
                                                if (suppliervalcode != "")
                                                {
                                                    if (Suppname.Contains(suppliervalcode))
                                                    {
                                                        var suppliervalid = suppliervalcode == null || string.IsNullOrEmpty(suppliervalcode) ? -99999999 : supMapper.GetSupplierIdbyName(suppliervalcode).ID;
                                                        if (suppliervalid != -99999999)
                                                        {
                                                            FieldValue samplesupplier = new FieldValue()
                                                            {
                                                                FieldName = "SupplierId",
                                                                Value = suppliervalid
                                                            };
                                                            sampleFieldValuesIb.Add(samplesupplier);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: While saving some Measurement information (Supplier is not from Style Suppliers). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }
                                            }
                                            //Notes
                                            FieldValueInbound NotesIb = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "Notes");
                                            var Notes = NotesIb == null || string.IsNullOrEmpty(Convert.ToString(NotesIb.Value)) ? "" : NotesIb.Value.ToString();
                                            FieldValue samplenotes = new FieldValue()
                                            {
                                                FieldName = "Notes",
                                                Value = Notes
                                            };
                                            sampleFieldValuesIb.Add(samplenotes);
                                            //FreeField1
                                            FieldValueInbound FreeField1Ib = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "FreeField1");
                                            var FreeField1 = FreeField1Ib == null || string.IsNullOrEmpty(Convert.ToString(FreeField1Ib.Value)) ? "" : FreeField1Ib.Value.ToString();
                                            FieldValue sampleFreeField1 = new FieldValue()
                                            {
                                                FieldName = "FreeField1",
                                                Value = FreeField1
                                            };
                                            sampleFieldValuesIb.Add(sampleFreeField1);
                                            //FreeField2
                                            FieldValueInbound FreeField2Ib = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "FreeField2");
                                            var FreeField2 = FreeField2Ib == null || string.IsNullOrEmpty(Convert.ToString(FreeField2Ib.Value)) ? "" : FreeField2Ib.Value.ToString();
                                            FieldValue sampleFreeField2 = new FieldValue()
                                            {
                                                FieldName = "FreeField2",
                                                Value = FreeField2
                                            };
                                            sampleFieldValuesIb.Add(sampleFreeField2);
                                            //DateField1
                                            var DateField1 = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "DateField1");
                                            DateTime dt = new DateTime();
                                            if (DateField1 != null && DateField1.Value != null && DateField1.Value != "")
                                            {
                                                if (DateTime.TryParseExact(DateField1.Value.ToString(), "MM/dd/yyyy", null, DateTimeStyles.None, out dt) == true)
                                                {
                                                    var dt1 = DateTime.ParseExact(DateField1.Value.ToString(), "MM/dd/yyyy", null).ToString("MM/dd/yyyy");
                                                    FieldValue sampleDateField1 = new FieldValue()
                                                    {
                                                        FieldName = "DateField1",
                                                        Value = dt1
                                                    };
                                                    sampleFieldValuesIb.Add(sampleDateField1);
                                                }
                                                else
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(DateField1 is not in MM/dd/yyyy format)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                            }
                                            //Iteration
                                            FieldValueInbound IterationIb = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "Iteration");
                                            var Iteration = IterationIb == null || string.IsNullOrEmpty(Convert.ToString(IterationIb.Value)) ? "0" : IterationIb.Value.ToString();
                                            FieldValue sampleIteration = new FieldValue()
                                            {
                                                FieldName = "Iteration",
                                                Value = Convert.ToInt32(Iteration)
                                            };
                                            sampleFieldValuesIb.Add(sampleIteration);
                                            //ReasonCode
                                            FieldValueInbound ReasonCodeIb = styleMeasurementSample.FieldValues.Find(p => p.FieldName == "ReasonCode");
                                            var ReasonCode = ReasonCodeIb == null || string.IsNullOrEmpty(Convert.ToString(ReasonCodeIb.Value)) ? "" : (helper.GetMultiValueName(Convert.ToString(ReasonCodeIb.Value), 223, "Genericlookup"));//Sample Page Reason Code Ref Id=223
                                            if (ReasonCode != "")
                                            {
                                                FieldValue sampleReasonCode = new FieldValue()
                                                {
                                                    FieldName = "ReasonCodeList",
                                                    Value = ReasonCode
                                                };
                                                sampleFieldValuesIb.Add(sampleReasonCode);
                                            }
                                            sampleSubEntity.fieldValues = sampleFieldValuesIb;
                                            #endregion StyleMeasurementsamples
                                            #region StyleSamplePom
                                            var styleSamplePomDetails = styleMeasurementSample.subEntities.FindAll(i => i.SubEntity == "StyleSamplePom").ToList();
                                            int tempKey3 = 0;
                                            Double num1 = 0;
                                            bool isNum;
                                            double num;
                                            string StyleSamplePomDetailsTempId = tempIDGeneration.GetTempIDMeasurement();
                                            foreach (var SamplePom in styleSamplePomDetails)
                                            {
                                                #region StyleSamplePomDetails
                                                List<FieldValue> sampleSubFieldValuesIb = new List<FieldValue>();
                                                SubEntity sampleSubSubEntity = new SubEntity();
                                                sampleSubSubEntity.key = 0;
                                                sampleSubSubEntity.tempKey = StyleSamplePomDetailsTempId + tempKey3;
                                                sampleSubSubEntity.subEntity = "StyleSamplePomDetails";
                                                var measData = stylesamplemeasdetails.column.StyleMeasurements.Find(i => i.SizeRangeId == sizerangeid);
                                                if (measData != null)
                                                {
                                                    FieldValueInbound PomCodeIb = SamplePom.FieldValues.Find(p => p.FieldName == "POMCode");
                                                    FieldValueInbound PomNameIb = SamplePom.FieldValues.Find(p => p.FieldName == "POMName");
                                                    FieldValueInbound PomDescriptionIb = SamplePom.FieldValues.Find(p => p.FieldName == "Description");
                                                    if (measData.StyleMeasurementPom != null)
                                                    {
                                                        var pomData = measData.StyleMeasurementPom.Find(i => i.PomCode.ToUpper() == Convert.ToString(PomCodeIb.Value).ToUpper() && i.IsDeleted == 0);
                                                        if (PomNameIb != null && PomNameIb.Value != null)
                                                        {
                                                            if (allPOMLibraryData != null)
                                                            {
                                                                var pomInLibraryData1 = allPOMLibraryData.Find(i => i.column.Code.ToString().ToUpper() == PomCodeIb.Value.ToString().ToUpper());
                                                                if (pomInLibraryData1 != null)
                                                                {
                                                                    if (PomDescriptionIb != null && PomDescriptionIb.Value != null && PomDescriptionIb.Value.ToString() != "")
                                                                    {
                                                                        pomData = measData.StyleMeasurementPom.Find(i => i.PomCode.ToUpper() == Convert.ToString(PomCodeIb.Value).ToUpper() && i.Description.ToUpper() == Convert.ToString(PomDescriptionIb.Value).ToUpper() && i.IsDeleted == 0);
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    if (PomDescriptionIb != null && PomDescriptionIb.Value != null && PomDescriptionIb.Value.ToString() != "")
                                                                    {
                                                                        pomData = measData.StyleMeasurementPom.Find(i => i.PomCode.ToUpper() == Convert.ToString(PomCodeIb.Value).ToUpper() && i.PomName.ToUpper() == Convert.ToString(PomNameIb.Value).ToUpper() && i.Description.ToUpper() == Convert.ToString(PomDescriptionIb.Value).ToUpper() && i.IsDeleted == 0);
                                                                    }
                                                                    else
                                                                    {
                                                                        pomData = measData.StyleMeasurementPom.Find(i => i.PomCode.ToUpper() == Convert.ToString(PomCodeIb.Value).ToUpper() && i.PomName.ToUpper() == Convert.ToString(PomNameIb.Value).ToUpper() && i.IsDeleted == 0);
                                                                    }

                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (PomDescriptionIb != null && PomDescriptionIb.Value != null)
                                                                {
                                                                    pomData = measData.StyleMeasurementPom.Find(i => i.PomCode.ToUpper() == Convert.ToString(PomCodeIb.Value).ToUpper() && i.PomName.ToUpper() == Convert.ToString(PomNameIb.Value).ToUpper() && i.Description.ToUpper() == Convert.ToString(PomDescriptionIb.Value).ToUpper() && i.IsDeleted == 0);
                                                                }
                                                                else
                                                                {
                                                                    pomData = measData.StyleMeasurementPom.Find(i => i.PomCode.ToUpper() == Convert.ToString(PomCodeIb.Value).ToUpper() && i.PomName.ToUpper() == Convert.ToString(PomNameIb.Value).ToUpper() && i.IsDeleted == 0);
                                                                }
                                                            }
                                                        }
                                                        if (pomData != null)
                                                        {
                                                            //StyleMeasurementPomId
                                                            FieldValue StyleMeasurementPomId = new FieldValue()
                                                            {
                                                                FieldName = "StyleMeasurementPomId",
                                                                Value = pomData.Id
                                                            };
                                                            sampleSubFieldValuesIb.Add(StyleMeasurementPomId);
                                                            //Seq
                                                            FieldValue Seq = new FieldValue()
                                                            {
                                                                FieldName = "Seq",
                                                                Value = pomData.Seq
                                                            };
                                                            sampleSubFieldValuesIb.Add(Seq);
                                                            //Priority
                                                            FieldValue Priority = new FieldValue()
                                                            {
                                                                FieldName = "Priority",
                                                                Value = pomData.Priority
                                                            };
                                                            sampleSubFieldValuesIb.Add(Priority);
                                                            //PomCode
                                                            if (PomCodeIb == null || string.IsNullOrEmpty(Convert.ToString(PomCodeIb.Value)))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement information (Pom Code is mandatory). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                FieldValue detailsPomCode = new FieldValue()
                                                                {
                                                                    FieldName = "PomCode",
                                                                    Value = PomCodeIb.Value
                                                                };
                                                                sampleSubFieldValuesIb.Add(detailsPomCode);
                                                            }
                                                            POMCode = Convert.ToString(PomCodeIb.Value);
                                                            //PomName

                                                            if (PomNameIb == null || string.IsNullOrEmpty(Convert.ToString(PomNameIb.Value)))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement information (Pom Name is mandatory). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                FieldValue detailsPomName = new FieldValue()
                                                                {
                                                                    FieldName = "PomName",
                                                                    Value = PomNameIb.Value
                                                                };
                                                                sampleSubFieldValuesIb.Add(detailsPomName);
                                                            }
                                                            //Description

                                                            if (PomDescriptionIb == null || string.IsNullOrEmpty(Convert.ToString(PomDescriptionIb.Value)))
                                                            {
                                                                FieldValue detailsDescription = new FieldValue()
                                                                {
                                                                    FieldName = "Description",
                                                                    Value = pomData.Description
                                                                };
                                                                sampleSubFieldValuesIb.Add(detailsDescription);
                                                            }
                                                            else
                                                            {
                                                                FieldValue detailsDescription = new FieldValue()
                                                                {
                                                                    FieldName = "Description",
                                                                    Value = PomDescriptionIb.Value.ToString()
                                                                };
                                                                sampleSubFieldValuesIb.Add(detailsDescription);
                                                            }
                                                            //OperationalStatus
                                                            FieldValue OperationalStatus = new FieldValue()
                                                            {
                                                                FieldName = "OperationalStatus",
                                                                Value = pomData.OperationalStatus
                                                            };
                                                            sampleSubFieldValuesIb.Add(OperationalStatus);
                                                            FieldValueInbound PomNotesIb = SamplePom.FieldValues.Find(p => p.FieldName == "Notes");
                                                            if (PomNotesIb == null || string.IsNullOrEmpty(Convert.ToString(PomNotesIb.Value)))
                                                            {
                                                                FieldValue detailsnotes = new FieldValue()
                                                                {
                                                                    FieldName = "Notes",
                                                                    Value = ""
                                                                };
                                                                sampleSubFieldValuesIb.Add(detailsnotes);
                                                            }
                                                            else
                                                            {
                                                                FieldValue detailsnotes = new FieldValue()
                                                                {
                                                                    FieldName = "Notes",
                                                                    Value = PomNotesIb.Value.ToString()
                                                                };
                                                                sampleSubFieldValuesIb.Add(detailsnotes);
                                                            }

                                                            #region tol
                                                            decimal? tolplusMetric = Convert.ToDecimal(pomData.TolerancePlusMetric);
                                                            decimal? tolminusMetric = Convert.ToDecimal(pomData.ToleranceMinusMetric);
                                                            decimal? tolplusDecimal = Convert.ToDecimal(pomData.TolerancePlusDecimal);
                                                            decimal? tolminusDecimal = Convert.ToDecimal(pomData.ToleranceMinusDecimal);
                                                            string tolplusFraction = Convert.ToString(pomData.TolerancePlusFraction);
                                                            string tolminusFraction = Convert.ToString(pomData.ToleranceMinusFraction);
                                                            FieldValue tolplusSamplePomDetails = new FieldValue()
                                                            {
                                                                FieldName = "TolerancePlusMetric",
                                                                Value = tolplusMetric
                                                            };
                                                            sampleSubFieldValuesIb.Add(tolplusSamplePomDetails);

                                                            FieldValue tolminusSamplePomDetails = new FieldValue()
                                                            {
                                                                FieldName = "ToleranceMinusMetric",
                                                                Value = tolminusMetric
                                                            };
                                                            sampleSubFieldValuesIb.Add(tolminusSamplePomDetails);

                                                            FieldValue TolerancePlusDecimalSamplePomDetails = new FieldValue()
                                                            {
                                                                FieldName = "TolerancePlusDecimal",
                                                                Value = tolplusDecimal
                                                            };
                                                            sampleSubFieldValuesIb.Add(TolerancePlusDecimalSamplePomDetails);

                                                            FieldValue ToleranceMinusDecimalSamplePomDetails = new FieldValue()
                                                            {
                                                                FieldName = "ToleranceMinusDecimal",
                                                                Value = tolminusDecimal
                                                            };
                                                            sampleSubFieldValuesIb.Add(ToleranceMinusDecimalSamplePomDetails);

                                                            FieldValue TolerancePlusFractionSamplePomDetails = new FieldValue()
                                                            {
                                                                FieldName = "TolerancePlusFraction",
                                                                Value = tolplusFraction
                                                            };
                                                            sampleSubFieldValuesIb.Add(TolerancePlusFractionSamplePomDetails);

                                                            FieldValue ToleranceMinusFractionSamplePomDetails = new FieldValue()
                                                            {
                                                                FieldName = "ToleranceMinusFraction",
                                                                Value = tolminusFraction
                                                            };
                                                            sampleSubFieldValuesIb.Add(ToleranceMinusFractionSamplePomDetails);
                                                            #endregion  tol
                                                            sampleSubSubEntity.fieldValues = sampleSubFieldValuesIb;
                                                            lstSampleSubEntity.Add(sampleSubSubEntity);
                                                            sampleSubEntity.subEntities = lstSampleSubEntity;
                                                            #region StyleSamplePomSizes
                                                            var styleSamplePomSizes = styleMeasurementSample.subEntities.FindAll(i => i.SubEntity == "StyleSamplePomSizes").ToList();
                                                            //var styleSamplePomSizes = styleMeasurementSample.subEntities.FindAll(i => i.SubEntity == "StyleSamplePomSizes").Where(x => x.FieldValues.Where(y => y.FieldName == "Size").Select(y => y.Value.ToString()).ToList().Contains(styleSize.SizeName)).ToList();
                                                            int styleMeasurementPomSizeId = 0;
                                                            List<int> lststyleMeasurementPomSizeId = new List<int>();
                                                            int revcount = 0;
                                                            string revmetric = "0";
                                                            string revdecimal = "0";
                                                            string revfraction = "0";
                                                            List<string> Sizecolorlist = new List<string>();
                                                            List<string> colorlist = new List<string>();
                                                            Dictionary<string, string> Sizeverlist = new Dictionary<string, string>();
                                                            var dresult = styleSamplePomSizes.AsEnumerable()
                                                                               .Select(p => new
                                                                               {
                                                                                   Size = p.FieldValues.Where(x => x.FieldName == "Size").Select(x => x.Value).FirstOrDefault(),
                                                                                   Color = p.FieldValues.Where(x => x.FieldName == "Color").Select(x => x.Value).FirstOrDefault()
                                                                               }).Distinct().ToList();
                                                            foreach (var sampleSize in dresult)
                                                            {
                                                                if (sampleSize.Size != null && sampleSize.Size != "")
                                                                {
                                                                    var size = sampleSize.Size.ToString();
                                                                    var col = "";
                                                                    if (sampleSize.Color != null && sampleSize.Color != "")
                                                                    {
                                                                        col = sampleSize.Color.ToString();
                                                                    }
                                                                    if (Sizecolorlist.Contains(size))
                                                                    {
                                                                        Sizecolorlist.Add(size);
                                                                        var c = Sizecolorlist.Select(x => size.Count()).FirstOrDefault() - 1;
                                                                        Sizeverlist.Add(size + "-" + col, c.ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        Sizecolorlist.Add(size);
                                                                        Sizeverlist.Add(size + "-" + col, "0");
                                                                    }
                                                                }
                                                            }
                                                            //foreach (var sampleSize in styleSamplePomSizes)
                                                            //{
                                                            //    var color = "";
                                                            //    FieldValueInbound SampleSizepom = sampleSize.FieldValues.Find(p => p.FieldName == "Size");
                                                            //    if (SampleSizepom != null || !string.IsNullOrEmpty(Convert.ToString(SampleSizepom.Value)))
                                                            //    {
                                                            //        FieldValueInbound SampleColorpom = sampleSize.FieldValues.Find(p => p.FieldName == "Color");
                                                            //        if (SampleColorpom != null || !string.IsNullOrEmpty(Convert.ToString(SampleColorpom.Value)))
                                                            //        {
                                                            //            color = SampleColorpom.Value.ToString();
                                                            //        }
                                                            //        if (Sizecolorlist.Contains(SampleSizepom.Value.ToString()))
                                                            //        {
                                                            //            Sizecolorlist.Add(SampleSizepom.Value.ToString());
                                                            //            if (colorlist.Contains(color))
                                                            //            {
                                                            //                if (Sizeverlist.ContainsKey(SampleSizepom.Value.ToString() + "-" + color))
                                                            //                {

                                                            //                }
                                                            //                else
                                                            //                {
                                                            //                    Sizeverlist.Add(SampleSizepom.Value.ToString() + "-" + color, "0");
                                                            //                }
                                                            //            }
                                                            //            else
                                                            //            {

                                                            //                var c = Sizecolorlist.Select(x => SampleSizepom.Value.ToString().Count()).FirstOrDefault();
                                                            //                colorlist.Add(color);
                                                            //                if (Sizeverlist.ContainsKey(SampleSizepom.Value.ToString() + "-" + color))
                                                            //                {

                                                            //                }
                                                            //                else
                                                            //                {
                                                            //                    var version = c - 1;
                                                            //                    Sizeverlist.Add(SampleSizepom.Value.ToString() + "-" + color, version.ToString());
                                                            //                }
                                                            //            }
                                                            //        }
                                                            //        else
                                                            //        {
                                                            //            Sizeverlist.Add(SampleSizepom.Value.ToString() + "-" + color, "0");
                                                            //            Sizecolorlist.Add(SampleSizepom.Value.ToString());
                                                            //            colorlist.Add(color);
                                                            //        }

                                                            //    }
                                                            //}
                                                            foreach (var sampleSize in styleSamplePomSizes)
                                                            {
                                                                FieldValueInbound SampleSpomcode = sampleSize.FieldValues.Find(p => p.FieldName == "POMCode");
                                                                FieldValueInbound SampleSDesc = sampleSize.FieldValues.Find(p => p.FieldName == "Description");
                                                                var PomDesc = "";
                                                                var SampleDesc = "";
                                                                if (SampleSDesc != null || !string.IsNullOrEmpty(SampleSpomcode.Value.ToString()))
                                                                {
                                                                    PomDesc = pomData.Description.ToUpper();
                                                                    SampleDesc = SampleSDesc.Value.ToString().ToUpper();
                                                                }
                                                                if (SampleSpomcode == null || string.IsNullOrEmpty(SampleSpomcode.Value.ToString()))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement information (Pom Code is mandatory). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                else if ((pomData.PomCode.ToUpper() == SampleSpomcode.Value.ToString().ToUpper()) && (PomDesc == SampleDesc) && pomData.StyleMeasurementPomSizes!=null)
                                                                {
                                                                    int sizesid = 0;
                                                                    FieldValueInbound SampleSizepom = sampleSize.FieldValues.Find(p => p.FieldName == "Size");
                                                                    if (SampleSizepom == null || string.IsNullOrEmpty(Convert.ToString(SampleSizepom.Value)))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement information (Size is mandatory in Sample Meas Page). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                    else
                                                                    {
                                                                        sizesid = stylesizedata.Where(x => x.column.SizeRangeId == sizerangeid).Select(x => x.column.StyleSizes.Where(y => y.Size.Name == SampleSizepom.Value.ToString()).Select(y => y.Size.SizeId).FirstOrDefault()).FirstOrDefault();
                                                                    }
                                                                    if (sizesid == 0)
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement information (Size is not matched with Style Sizes from Sample Meas Page). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        return "unsuccess";
                                                                    }
                                                                    var pomSizeData = measData.StyleMeasurementSizes;
                                                                    var pomSampleSizeIdData = pomSizeData.Find(i => i.SizeId == sizesid);
                                                                    var getstyleMeasurementPomSizeId = pomData.StyleMeasurementPomSizes.Find(i => i.StyleMeasurementSizeId == pomSampleSizeIdData.Id);
                                                                    styleMeasurementPomSizeId = getstyleMeasurementPomSizeId.Id;
                                                                    List<FieldValue> sampleSubFieldValuesPOMSizesIb = new List<FieldValue>();
                                                                    SubEntity sampleSubSubEntityPOMSizes = new SubEntity();
                                                                    sampleSubSubEntityPOMSizes.key = 0;
                                                                    sampleSubSubEntityPOMSizes.tempKey = StyleSamplePomDetailsTempId + tempKey3;
                                                                    sampleSubSubEntityPOMSizes.subEntity = "StyleSamplePomSizes";
                                                                    //SizeVersion
                                                                    FieldValueInbound Sizes = sampleSize.FieldValues.Find(p => p.FieldName == "Size");
                                                                    if (Sizes != null && !string.IsNullOrEmpty(Convert.ToString(Sizes.Value)))
                                                                    {
                                                                        var sizeval = Sizes.Value.ToString();
                                                                        var colval = "";
                                                                        FieldValueInbound Color = sampleSize.FieldValues.Find(p => p.FieldName == "Color");
                                                                        if (Color != null && !string.IsNullOrEmpty(Convert.ToString(Color.Value)))
                                                                        {
                                                                            colval = Color.Value.ToString();
                                                                        }
                                                                        var version = Sizeverlist.Where(x => x.Key == sizeval + "-" + colval).Select(x => x.Value).FirstOrDefault();
                                                                        if (version != null && version != "")
                                                                        {
                                                                            FieldValue SizeVersion = new FieldValue()
                                                                            {
                                                                                FieldName = "SizeVersion",
                                                                                Value = Convert.ToInt32(version)
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SizeVersion);
                                                                        }
                                                                    }
                                                                    //StyleMeasurementPomSizeId
                                                                    FieldValue StyleMeasurementPomSizeId = new FieldValue()
                                                                    {
                                                                        FieldName = "StyleMeasurementPomSizeId",
                                                                        Value = styleMeasurementPomSizeId
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(StyleMeasurementPomSizeId);
                                                                    //SampleSizeId
                                                                    FieldValue SampleSizeId = new FieldValue()
                                                                    {
                                                                        FieldName = "SampleSizeId",
                                                                        Value = sizesid
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(SampleSizeId);
                                                                    FieldValue TolerancePlusMetric = new FieldValue()
                                                                    {
                                                                        FieldName = "TolerancePlusMetric",
                                                                        Value = tolplusMetric
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(TolerancePlusMetric);

                                                                    FieldValue ToleranceMinusMetric = new FieldValue()
                                                                    {
                                                                        FieldName = "ToleranceMinusMetric",
                                                                        Value = tolminusMetric
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(ToleranceMinusMetric);

                                                                    FieldValue TolerancePlusDecimal = new FieldValue()
                                                                    {
                                                                        FieldName = "TolerancePlusDecimal",
                                                                        Value = tolplusDecimal
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(TolerancePlusDecimal);

                                                                    FieldValue ToleranceMinusDecimal = new FieldValue()
                                                                    {
                                                                        FieldName = "ToleranceMinusDecimal",
                                                                        Value = tolminusDecimal
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(ToleranceMinusDecimal);

                                                                    FieldValue TolerancePlusFraction = new FieldValue()
                                                                    {
                                                                        FieldName = "TolerancePlusFraction",
                                                                        Value = tolplusFraction
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(TolerancePlusFraction);

                                                                    FieldValue ToleranceMinusFraction = new FieldValue()
                                                                    {
                                                                        FieldName = "ToleranceMinusFraction",
                                                                        Value = tolminusFraction
                                                                    };
                                                                    sampleSubFieldValuesPOMSizesIb.Add(ToleranceMinusFraction);
                                                                    //Sample
                                                                    FieldValueInbound Sample = sampleSize.FieldValues.Find(p => p.FieldName == "Sample");
                                                                    if (Sample != null && !string.IsNullOrEmpty(Convert.ToString(Sample.Value)))
                                                                    {
                                                                        if (measurementview == EnumCollections.MeasurementView.Metric.GetHashCode())
                                                                        {
                                                                            FieldValue SampMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "SampMeasMetric",
                                                                                Value = Sample.Value
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SampMeasMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(Sample.Value));
                                                                            FieldValue SampMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "SampMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SampMeasDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValue SampMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "SampMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SampMeasFraction);
                                                                        }
                                                                        else if (measurementview == EnumCollections.MeasurementView.Imperial_Decimal.GetHashCode())
                                                                        {
                                                                            FieldValue SampMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "SampMeasDecimal",
                                                                                Value = Sample.Value
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SampMeasDecimal);
                                                                            DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(Sample.Value));
                                                                            FieldValue SampMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "SampMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SampMeasMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(Sample.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValue SampMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "SampMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SampMeasFraction);
                                                                        }
                                                                        else if (measurementview == EnumCollections.MeasurementView.Imperial_Fraction.GetHashCode())
                                                                        {
                                                                            FractionValueValidation validationObj = new FractionValueValidation();
                                                                            string val = validationObj.fractionValueCheck(Convert.ToString(Sample.Value));
                                                                            if (val == "ValidFractionValue")
                                                                            {
                                                                                FieldValue SampMeasFraction = new FieldValue()
                                                                                {
                                                                                    FieldName = "SampMeasFraction",
                                                                                    Value = Convert.ToString(Sample.Value)
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(SampMeasFraction);

                                                                                FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(Sample.Value));
                                                                                FieldValue SampMeasDecimal = new FieldValue()
                                                                                {
                                                                                    FieldName = "SampMeasDecimal",
                                                                                    Value = decimalValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(SampMeasDecimal);

                                                                                DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                FieldValue SampMeasMetric = new FieldValue()
                                                                                {
                                                                                    FieldName = "SampMeasMetric",
                                                                                    Value = metricValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(SampMeasMetric);
                                                                            }
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        FieldValue SampMeasMetric = new FieldValue()
                                                                        {
                                                                            FieldName = "SampMeasMetric",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(SampMeasMetric);
                                                                        FieldValue SampMeasDecimal = new FieldValue()
                                                                        {
                                                                            FieldName = "SampMeasDecimal",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(SampMeasDecimal);
                                                                        FieldValue SampMeasFraction = new FieldValue()
                                                                        {
                                                                            FieldName = "SampMeasFraction",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(SampMeasFraction);
                                                                    }
                                                                    //Supplier
                                                                    FieldValueInbound Supplier = sampleSize.FieldValues.Find(p => p.FieldName == "Supplier");
                                                                    if (Supplier != null && !string.IsNullOrEmpty(Convert.ToString(Supplier.Value)))
                                                                    {
                                                                        if (measurementview == EnumCollections.MeasurementView.Metric.GetHashCode())
                                                                        {
                                                                            FieldValue SuppMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "SuppMeasMetric",
                                                                                Value = Supplier.Value
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SuppMeasMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(Supplier.Value));
                                                                            FieldValue SuppMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "SuppMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SuppMeasDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValue SuppMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "SuppMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SuppMeasFraction);
                                                                        }
                                                                        else if (measurementview == EnumCollections.MeasurementView.Imperial_Decimal.GetHashCode())
                                                                        {
                                                                            FieldValue SuppMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "SuppMeasDecimal",
                                                                                Value = Supplier.Value
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SuppMeasDecimal);
                                                                            DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(Supplier.Value));
                                                                            FieldValue SuppMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "SuppMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SuppMeasMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(Supplier.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValue SuppMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "SuppMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(SuppMeasFraction);
                                                                        }
                                                                        else if (measurementview == EnumCollections.MeasurementView.Imperial_Fraction.GetHashCode())
                                                                        {
                                                                            FractionValueValidation validationObj = new FractionValueValidation();
                                                                            string val = validationObj.fractionValueCheck(Convert.ToString(Supplier.Value));
                                                                            if (val == "ValidFractionValue")
                                                                            {
                                                                                FieldValue SuppMeasFraction = new FieldValue()
                                                                                {
                                                                                    FieldName = "SuppMeasFraction",
                                                                                    Value = Convert.ToString(Supplier.Value)
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(SuppMeasFraction);

                                                                                FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(Supplier.Value));
                                                                                FieldValue SuppMeasDecimal = new FieldValue()
                                                                                {
                                                                                    FieldName = "SuppMeasDecimal",
                                                                                    Value = decimalValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(SuppMeasDecimal);

                                                                                DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                FieldValue SuppMeasMetric = new FieldValue()
                                                                                {
                                                                                    FieldName = "SuppMeasMetric",
                                                                                    Value = metricValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(SuppMeasMetric);
                                                                            }
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        FieldValue SuppMeasMetric = new FieldValue()
                                                                        {
                                                                            FieldName = "SuppMeasMetric",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(SuppMeasMetric);
                                                                        FieldValue SuppMeasDecimal = new FieldValue()
                                                                        {
                                                                            FieldName = "SuppMeasDecimal",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(SuppMeasDecimal);
                                                                        FieldValue SuppMeasFraction = new FieldValue()
                                                                        {
                                                                            FieldName = "SuppMeasFraction",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(SuppMeasFraction);
                                                                    }
                                                                    //Own
                                                                    FieldValueInbound Own = sampleSize.FieldValues.Find(p => p.FieldName == "Own");
                                                                    if (Own != null && !string.IsNullOrEmpty(Convert.ToString(Own.Value)))
                                                                    {
                                                                        if (measurementview == EnumCollections.MeasurementView.Metric.GetHashCode())
                                                                        {
                                                                            FieldValue GradeMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = Own.Value
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(Own.Value));
                                                                            FieldValue GradeMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValue GradeMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(GradeMeasFraction);
                                                                        }
                                                                        else if (measurementview == EnumCollections.MeasurementView.Imperial_Decimal.GetHashCode())
                                                                        {
                                                                            FieldValue GradeMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = Own.Value
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(GradeMeasDecimal);
                                                                            DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(Own.Value));
                                                                            FieldValue GradeMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(GradeMeasMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(Own.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValue GradeMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(GradeMeasFraction);
                                                                        }
                                                                        else if (measurementview == EnumCollections.MeasurementView.Imperial_Fraction.GetHashCode())
                                                                        {
                                                                            FractionValueValidation validationObj = new FractionValueValidation();
                                                                            string val = validationObj.fractionValueCheck(Convert.ToString(Own.Value));
                                                                            if (val == "ValidFractionValue")
                                                                            {
                                                                                FieldValue GradeMeasFraction = new FieldValue()
                                                                                {
                                                                                    FieldName = "GradeMeasFraction",
                                                                                    Value = Convert.ToString(Own.Value)
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(GradeMeasFraction);

                                                                                FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(Own.Value));
                                                                                FieldValue GradeMeasDecimal = new FieldValue()
                                                                                {
                                                                                    FieldName = "GradeMeasDecimal",
                                                                                    Value = decimalValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(GradeMeasDecimal);

                                                                                DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                FieldValue GradeMeasMetric = new FieldValue()
                                                                                {
                                                                                    FieldName = "GradeMeasMetric",
                                                                                    Value = metricValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(GradeMeasMetric);
                                                                            }
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        FieldValue GradeMeasMetric = new FieldValue()
                                                                        {
                                                                            FieldName = "GradeMeasMetric",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(GradeMeasMetric);
                                                                        FieldValue GradeMeasDecimal = new FieldValue()
                                                                        {
                                                                            FieldName = "GradeMeasDecimal",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(GradeMeasDecimal);
                                                                        FieldValue GradeMeasFraction = new FieldValue()
                                                                        {
                                                                            FieldName = "GradeMeasFraction",
                                                                            Value = 0
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(GradeMeasFraction);
                                                                    }
                                                                    //Revised
                                                                    if (revcount == 0)
                                                                    {
                                                                        FieldValueInbound Revised = sampleSize.FieldValues.Find(p => p.FieldName == "Revised");
                                                                        if (Revised != null && !string.IsNullOrEmpty(Convert.ToString(Revised.Value)))
                                                                        {
                                                                            if (measurementview == EnumCollections.MeasurementView.Metric.GetHashCode())
                                                                            {
                                                                                FieldValue RevGradeMeasMetric = new FieldValue()
                                                                                {
                                                                                    FieldName = "RevGradeMeasMetric",
                                                                                    Value = Revised.Value
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasMetric);
                                                                                revmetric = Revised.Value.ToString();
                                                                                MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(Revised.Value));
                                                                                FieldValue RevGradeMeasDecimal = new FieldValue()
                                                                                {
                                                                                    FieldName = "RevGradeMeasDecimal",
                                                                                    Value = decimalValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasDecimal);
                                                                                revdecimal = decimalValue;
                                                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                FieldValue RevGradeMeasFraction = new FieldValue()
                                                                                {
                                                                                    FieldName = "RevGradeMeasFraction",
                                                                                    Value = fractionValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasFraction);
                                                                                revfraction = fractionValue;
                                                                            }
                                                                            else if (measurementview == EnumCollections.MeasurementView.Imperial_Decimal.GetHashCode())
                                                                            {
                                                                                FieldValue RevGradeMeasDecimal = new FieldValue()
                                                                                {
                                                                                    FieldName = "RevGradeMeasDecimal",
                                                                                    Value = Revised.Value
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasDecimal);
                                                                                revdecimal = Revised.Value.ToString();
                                                                                DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                                                string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(Revised.Value));
                                                                                FieldValue RevGradeMeasMetric = new FieldValue()
                                                                                {
                                                                                    FieldName = "RevGradeMeasMetric",
                                                                                    Value = metricValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasMetric);
                                                                                revmetric = metricValue;
                                                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(Revised.Value), Convert.ToInt32(fractDenominator));
                                                                                FieldValue RevGradeMeasFraction = new FieldValue()
                                                                                {
                                                                                    FieldName = "RevGradeMeasFraction",
                                                                                    Value = fractionValue
                                                                                };
                                                                                sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasFraction);
                                                                                revfraction = fractionValue;
                                                                            }
                                                                            else if (measurementview == EnumCollections.MeasurementView.Imperial_Fraction.GetHashCode())
                                                                            {
                                                                                FractionValueValidation validationObj = new FractionValueValidation();
                                                                                string val = validationObj.fractionValueCheck(Convert.ToString(Revised.Value));
                                                                                if (val == "ValidFractionValue")
                                                                                {
                                                                                    FieldValue RevGradeMeasFraction = new FieldValue()
                                                                                    {
                                                                                        FieldName = "RevGradeMeasFraction",
                                                                                        Value = Convert.ToString(Revised.Value)
                                                                                    };
                                                                                    sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasFraction);
                                                                                    revfraction = Revised.Value.ToString();
                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(Revised.Value));
                                                                                    FieldValue RevGradeMeasDecimal = new FieldValue()
                                                                                    {
                                                                                        FieldName = "RevGradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasDecimal);
                                                                                    revdecimal = decimalValue.ToString();
                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValue RevGradeMeasMetric = new FieldValue()
                                                                                    {
                                                                                        FieldName = "RevGradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasMetric);
                                                                                    revmetric = metricValue;
                                                                                }
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            FieldValue RevGradeMeasMetric = new FieldValue()
                                                                            {
                                                                                FieldName = "RevGradeMeasMetric",
                                                                                Value = 0
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasMetric);
                                                                            FieldValue RevGradeMeasDecimal = new FieldValue()
                                                                            {
                                                                                FieldName = "RevGradeMeasDecimal",
                                                                                Value = 0
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasDecimal);
                                                                            FieldValue RevGradeMeasFraction = new FieldValue()
                                                                            {
                                                                                FieldName = "RevGradeMeasFraction",
                                                                                Value = 0
                                                                            };
                                                                            sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasFraction);
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        FieldValue RevGradeMeasMetric = new FieldValue()
                                                                        {
                                                                            FieldName = "RevGradeMeasMetric",
                                                                            Value = revmetric
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasMetric);
                                                                        FieldValue RevGradeMeasDecimal = new FieldValue()
                                                                        {
                                                                            FieldName = "RevGradeMeasDecimal",
                                                                            Value = revdecimal
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasDecimal);
                                                                        FieldValue RevGradeMeasFraction = new FieldValue()
                                                                        {
                                                                            FieldName = "RevGradeMeasFraction",
                                                                            Value = revfraction
                                                                        };
                                                                        sampleSubFieldValuesPOMSizesIb.Add(RevGradeMeasFraction);
                                                                    }

                                                                    sampleSubSubEntityPOMSizes.fieldValues = sampleSubFieldValuesPOMSizesIb;
                                                                    lstSampleSubEntity.Add(sampleSubSubEntityPOMSizes);
                                                                    sampleSubEntity.subEntities = lstSampleSubEntity;
                                                                }

                                                            }
                                                            #endregion StyleSamplePomSizes
                                                        }
                                                        else
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some sample Measurement information (Pom Code is not matched with Measurement POM). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            return "unsuccess";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some sample Measurement information (No POMs is present in Style Measurements). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        return "unsuccess";
                                                    }
                                                }
                                                else
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some sample Measurement information (No such sample size is present in Style Sizes). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    return "unsuccess";
                                                }
                                                ////var pomData = measData.StyleMeasurementPom.Find(i => i.PomCode == Convert.ToString(PomCodeIb.Value));
                                                //var pomData = measData.StyleMeasurementPom.Find(i => i.PomCode == Convert.ToString(PomCodeIb.Value) && i.Seq == Convert.ToInt32(SeqIb.Value));
                                                #endregion StyleSamplePomDetails
                                                tempKey3++;
                                            }
                                            #endregion StyleSamplePomDetails
                                           
                                            #region Style Sample Colors
                                            var styleSampleColorDetails = styleMeasurementSample.subEntities.FindAll(i => i.SubEntity == "StyleMeasurementSampleColors").ToList();
                                           
                                            //StyleColorwayMapper stylecolormapper = new StyleColorwayMapper(Convert.ToInt32(styleId));
                                            var stylecolormapper = stylecolorMappers.GetStyleColordatabyID(Convert.ToInt32(styleId));
                                            int colkey = 0;
                                            List<int> Sizelist = new List<int>();
                                            List<string> Sizecollist = new List<string>();
                                            int colCount = 0;
                                            foreach (var colorsamp in styleSampleColorDetails)
                                            {
                                                List<FieldValue> sampleSubcolFieldValuesIb = new List<FieldValue>();
                                                SubEntity sampleSubSubcolEntity = new SubEntity();
                                                sampleSubSubcolEntity.key = --colkey;
                                                sampleSubSubcolEntity.tempKey = colkey.ToString();
                                                sampleSubSubcolEntity.subEntity = "StyleMeasurementSampleColors";
                                                FieldValueInbound ColorSampleSize = colorsamp.FieldValues.Find(p => p.FieldName == "Size");
                                                if (ColorSampleSize != null && !string.IsNullOrEmpty(Convert.ToString(ColorSampleSize.Value)))
                                                {
                                                    var Sizeid = stylesizedata.Where(x => x.column.SizeRangeId == sizerangeid).Select(x => x.column.StyleSizes.Where(y => y.Size.Name == ColorSampleSize.Value.ToString()).Select(y => y.Size.SizeId).FirstOrDefault()).FirstOrDefault();
                                                    //StyleMeasurementColorSizeId
                                                    FieldValue StyleMeasurementColorSizeId = new FieldValue()
                                                    {
                                                        FieldName = "StyleMeasurementColorSizeId",
                                                        Value = colkey
                                                    };
                                                    sampleSubcolFieldValuesIb.Add(StyleMeasurementColorSizeId);
                                                    FieldValue StyleMeasurementSizeId = new FieldValue()
                                                    {
                                                        FieldName = "StyleMeasurementSizeId",
                                                        Value = Sizeid
                                                    };
                                                    sampleSubcolFieldValuesIb.Add(StyleMeasurementSizeId);
                                                    //Blank colors on the header for at least 2 the same sizes are not allowed. Select a color or delete the extra size.
                                                    FieldValueInbound SampColor = colorsamp.FieldValues.Find(p => p.FieldName == "Color");
                                                    if (SampColor != null && !string.IsNullOrEmpty(Convert.ToString(SampColor.Value)))
                                                    {
                                                        if (Sizecollist.Contains(Sizeid + "-" + SampColor.Value.ToString().ToUpper()))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some sample Measurement information (Same colors on the header for at least 2 the same sizes are not allowed. Select a color or delete the extra size.). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            var color = stylecolorMappers.GetByCode(Convert.ToString(SampColor.Value)).ID;
                                                            if (color == -99999999)
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some sample Measurement information (No such color is present in Style Colorways). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                FieldValue StyleColorRangeId = new FieldValue()
                                                                {
                                                                    FieldName = "StyleColorRangeId",
                                                                    Value = color
                                                                };
                                                                sampleSubcolFieldValuesIb.Add(StyleColorRangeId);
                                                            }
                                                            Sizecollist.Add(Sizeid + "-" + SampColor.Value.ToString().ToUpper());
                                                        }

                                                    }
                                                    else
                                                    {
                                                        if (Sizecollist.Contains(Sizeid + "-" + SampColor.Value.ToString().ToUpper()))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some sample Measurement information (Blank colors on the header for at least 2 the same sizes are not allowed. Select a color or delete the extra size.). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue StyleColorRangeId = new FieldValue()
                                                            {
                                                                FieldName = "StyleColorRangeId",
                                                                Value = 0
                                                            };
                                                            sampleSubcolFieldValuesIb.Add(StyleColorRangeId);
                                                            Sizecollist.Add(Sizeid + "-" + SampColor.Value.ToString().ToUpper());
                                                        }
                                                    }
                                                    //
                                                    if (Sizelist.Contains(Sizeid))
                                                    {
                                                        FieldValue PreferredGroup = new FieldValue()
                                                        {
                                                            FieldName = "PreferredGroup",
                                                            Value = false
                                                        };
                                                        sampleSubcolFieldValuesIb.Add(PreferredGroup);
                                                        colCount++;
                                                        //SizeVersion
                                                        FieldValue SizeVersion = new FieldValue()
                                                        {
                                                            FieldName = "SizeVersion",
                                                            Value = colCount
                                                        };
                                                        sampleSubcolFieldValuesIb.Add(SizeVersion);
                                                    }
                                                    else
                                                    {
                                                        Sizelist.Add(Sizeid);
                                                        FieldValue PreferredGroup = new FieldValue()
                                                        {
                                                            FieldName = "PreferredGroup",
                                                            Value = true
                                                        };
                                                        sampleSubcolFieldValuesIb.Add(PreferredGroup);
                                                        FieldValue SizeVersion = new FieldValue()
                                                        {
                                                            FieldName = "SizeVersion",
                                                            Value = 0
                                                        };
                                                        sampleSubcolFieldValuesIb.Add(SizeVersion);
                                                    }

                                                    sampleSubSubcolEntity.fieldValues = sampleSubcolFieldValuesIb;
                                                    lstSampleSubEntity.Add(sampleSubSubcolEntity);
                                                    sampleSubEntity.subEntities = lstSampleSubEntity;
                                                }

                                            }

                                            #endregion Style Sample Colors
                                            if (lstSampleSubEntity.Count == 0)
                                            {
                                                sampleSubEntity.subEntities = new List<SubEntity>();
                                            }
                                            lstsampSubEntityIb.Add(sampleSubEntity);
                                            requestPayload.SubEntities = lstsampSubEntityIb;
                                            #endregion StylemeasSubentity
                                            requestPayload.StyleId = Convert.ToInt32(styleId);
                                            requestPayload.ModuleCode = Convert.ToString(styleCode);
                                            requestPayload.ModuleName = Convert.ToString(styleName);

                                            requestPayload.ModifyId = userId;
                                            requestPayload.userId = userId;
                                            requestPayload.Schema = schema;

                                            if (logflag == 1)
                                            {
                                                return "unsuccess";  //1106
                                            }
                                            else
                                            {
                                                ExecuteAPI<UpdateStyleMeasurementsRequestRoot> request = new ExecuteAPI<UpdateStyleMeasurementsRequestRoot>(
                                                APIList.STYLE_MEASUREMENT_SAVE,
                                                requestPayload,
                                                AppConfigValues.headers);

                                                string response = request.GetResponseJson();

                                                UpdateStyleMeasurementsResponseRoot responseJSON = JsonConvert.DeserializeObject<UpdateStyleMeasurementsResponseRoot>(response);
                                                if (responseJSON.exception != null)
                                                {
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error in Sample Measurement section because Measurement API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    return "unsuccess";
                                                }
                                                else if (responseJSON.brokenRules != null)
                                                {
                                                    string descBrokenRule = responseJSON.brokenRules[0].ruleDescription;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error in Sample Measurement section because Measurement API has given error message :" + descBrokenRule + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    return "unsuccess";
                                                }
                                                #region SampleComments
                                                var sampid = responseJSON.styleMeasurementDto.styleMeasSampleDto[0].id;
                                                CommentSettingsMapper com = new CommentSettingsMapper();
                                                var styleSampleComments = styleMeasurementSample.subEntities.FindAll(i => i.SubEntity == "StyleSampleComments").ToList();
                                                foreach (var SampleComments in styleSampleComments)
                                                {

                                                    FieldValueInbound SampleDesc = SampleComments.FieldValues.Find(p => p.FieldName == "Sample Comments");
                                                    if (SampleDesc != null && SampleDesc.Value != null && SampleDesc.Value != "")
                                                    {
                                                        StyleSampleCommentSaveRequestRoot commentrequestPayload = new StyleSampleCommentSaveRequestRoot();
                                                        commentrequestPayload.userId = userId;
                                                        commentrequestPayload.roleCanPublish = "true";
                                                        commentrequestPayload.notificationMessageKey = "COMMENTED_STYLE";

                                                        //SampleTag
                                                        var sample = "Sample";
                                                        var Public = "false";
                                                        FieldValueInbound SampleTag = SampleComments.FieldValues.Find(p => p.FieldName == "SampleTag");
                                                        if (SampleTag != null && SampleTag.Value != null && SampleTag.Value != "")
                                                        {
                                                            sample = com.GetByName(SampleTag.Value.ToString());
                                                            if (sample == "Invalid Name")
                                                            {
                                                                sample = "Sample";
                                                            }
                                                        }
                                                        //Public
                                                        FieldValueInbound isPublic = SampleComments.FieldValues.Find(p => p.FieldName == "Public");
                                                        if (isPublic != null && isPublic.Value != null && isPublic.Value != "")
                                                        {
                                                            if (isPublic.Value.ToString().ToUpper() == "YES")
                                                            {
                                                                Public = "true";
                                                            }
                                                        }
                                                        commentrequestPayload.comment = new Comment()
                                                        {
                                                            entity = "request_overview_" + sample,
                                                            moduleId = 0,
                                                            parentId = null,
                                                            subModuleId = sampid,
                                                            isPublic = Public,
                                                            supplierId = null,
                                                            userId = userId,
                                                            commentDetails = new List<CommentDetailsItem>()
                                                        {
                                                            new CommentDetailsItem()
                                                            {
                                                                type=0,
                                                                value= SampleDesc.Value.ToString(),
                                                                seq=0,
                                                            }
                                                        },
                                                            moduleCode = styleCode,
                                                            moduleName = styleName,
                                                            workflowTagParentEntity = "measurements",
                                                            workflowTagEntity = "measurements",
                                                            workflowTagModuleId = styleId,
                                                            workflowTagModuleName = styleName
                                                        };
                                                        commentrequestPayload.Schema = schema;
                                                        ExecuteAPI<StyleSampleCommentSaveRequestRoot> commentrequest = new ExecuteAPI<StyleSampleCommentSaveRequestRoot>(
                                                                        APIList.COMMENT_CREATE_SAVE,
                                                                        commentrequestPayload,
                                                                        AppConfigValues.headers);

                                                        string commentresponse = commentrequest.GetResponseJson();

                                                        StyleSampleCommentSaveResponseRoot commentresponseJSON = JsonConvert.DeserializeObject<StyleSampleCommentSaveResponseRoot>(commentresponse);
                                                        if (responseJSON.exception != null)
                                                        {
                                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + " " + successErrorMsgOverview + "Error in Sample Comment section because Sample API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                #endregion SampleComments
                                            }

                                        }
                                    }
                                    

                                }
                            }
                        }
                        
                    }
                }


                return "success";
            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error : Style cannot be imported." + ex.Message + " in Style Measurement." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }

        }
    }
}
