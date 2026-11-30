using LibraryMapperCL;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StyleInbound.EnumCollections;

namespace StyleInbound
{
    public class CreateMeasurementJSONFromExcel
    {
        public static string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
        public static string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
        string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
        string successErrorMsgOverview = "Error: Style cannot be imported.";
        public List<StyleMeasurementJSON> createJSON(StyleMeasurement MeasurementData, string filename, int id)
        {

            GradRuleMapper gradeRuleMapper = new GradRuleMapper();
            SizeMapper sizeMapper = new SizeMapper();
            SizeRangeMapper sizerangeMapper = new SizeRangeMapper();
            EnumCollections enumObj = new EnumCollections();
            StyleSizeMapper styleSizeMapper = new StyleSizeMapper();
            int logflag = 0;
            try
            {
                if (MeasurementData != null)
                {
                    List<StyleMeasurementJSON> lstStyleMeasurement = new List<StyleMeasurementJSON>();
                    logflag = 0;
                    string sizerangeInJSON = Convert.ToString(MeasurementData.FieldValues.Find(p => p.FieldName == "SizeRangeCode").Value);
                    string sampleSizeInJSON = Convert.ToString(MeasurementData.FieldValues.Find(p => p.FieldName == "SampleSize").Value);
                    string measurementViewInJSON = Convert.ToString(MeasurementData.FieldValues.Find(p => p.FieldName == "Measurement View").Value);
                    string fractionDenominatorInMeasurement = Convert.ToString(MeasurementData.FieldValues.Find(p => p.FieldName == "Fraction Denominator").Value);
                    string gradeRuleFormatInJSON = Convert.ToString(MeasurementData.FieldValues.Find(p => p.FieldName == "GradeRuleFormat").Value);
                    string toleranceFormatInJSON = Convert.ToString(MeasurementData.FieldValues.Find(p => p.FieldName == "Tolerance Format").Value);
                    var styleMeasurementPomDetails = MeasurementData.subEntities.FindAll(i => i.SubEntity == "StyleMeasurementPom").ToList();
                    int fractDenominator = 0;
                    if (measurementViewInJSON.ToUpper() == "METRIC" || measurementViewInJSON.ToUpper() == "IMPERIAL DECIMAL")
                    {
                        fractDenominator = 2;
                    }
                    else if (measurementViewInJSON.ToUpper() == "IMPERIAL FRACTION")
                    {
                        fractDenominator = Convert.ToInt32(fractionDenominatorInMeasurement);
                    }
                    var result = styleMeasurementPomDetails.ToList();

                    var styleSizerng = sizerangeMapper.GetSizes_From_SizeRangeBySizerangeName(sizerangeInJSON);
                    List<string> StyleSizedata=new List<string>();
                    if (styleSizerng != null)
                    {
                        var styleSizemap = styleSizeMapper.styleSizeData(id);
                        if(styleSizemap != null)
                        {
                            var styleSrange = styleSizemap.Where(x => x.column.SizeRangeName == styleSizerng.column.Name).FirstOrDefault();
                            var styleSizes = styleSrange.column.StyleSizes.ToList();
                            foreach(var styleSize in styleSizes)
                            {
                                StyleSizedata.Add(styleSize.SizeName);
                            }
                        }
                    }
                    else
                    {
                        logflag = 1;
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Warning : While saving some Measurement information (Size Range is invalid or blank). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return new List<StyleMeasurementJSON>();
                    }
                    var tt= result.AsEnumerable().Select(p => new
                    {
                        PomCode = p.FieldValues.Where(x => x.FieldName == "PomCode").Select(q => q.Value).FirstOrDefault().ToString().ToUpper(),
                        PomName = p.FieldValues.Where(y => y.FieldName == "PomName").Select(q => q.Value).FirstOrDefault().ToString().ToUpper(),
                        Description=p.FieldValues.Where(z => z.FieldName == "Description").Select(q => q.Value).FirstOrDefault().ToString().ToUpper()
                    }).ToList().Distinct();
                    //var tt = result.AsEnumerable().SelectMany(p => (p.FieldValues.Where(x => x.FieldName == "PomCode").Select(q => q.Value)+"-"+ p.FieldValues.Where(x => x.FieldName == "PomName").Select(q => q.Value)).ToList().Distinct());
                    //tt = tt.Select(x=>x.PomCodeName).ToList().Distinct();
                    var sizesdata = result.AsEnumerable().Select(p => new
                    {
                        PomCode = p.FieldValues.Where(x => x.FieldName == "PomCode").Select(q => q.Value).FirstOrDefault().ToString().ToUpper(),
                        PomName= p.FieldValues.Where(y => y.FieldName == "PomName").Select(q => q.Value).FirstOrDefault().ToString().ToUpper(),
                        Description = p.FieldValues.Where(z => z.FieldName == "Description").Select(q => q.Value).FirstOrDefault().ToString().ToUpper(),
                        Sizes = p.FieldValues.Where(x => x.FieldName == "Sizes").Select(q => q.Value).FirstOrDefault().ToString().ToUpper(),
                        Measure = p.FieldValues.Where(x => x.FieldName == "Initial Measurement").Select(q => q.Value).FirstOrDefault()
                    }).ToList();
                    Dictionary<string,string> Measureval = new Dictionary<string,string>();
                    Dictionary<int, string> Measurevalseq = new Dictionary<int, string>();
                    Dictionary<string, string> InitMeasureval = new Dictionary<string, string>();
                    foreach (var pc in tt.ToList())
                    {
                        var a = pc.PomCode.ToString()+"-"+pc.PomName.ToString()+"-"+pc.Description.ToString();
                        foreach(var sizerec in sizesdata.ToList())
                        {
                            if (sizerec.PomCode.ToString()+"-"+sizerec.PomName.ToString()+"-"+sizerec.Description.ToString() == a)
                            {
                                Measureval.Add(sizerec.Sizes.ToString(), sizerec.Measure.ToString());
                            }
                        }
                        var sizeInfoSizeRng = styleSizerng.column.SizeRangeValues;
                        if (sizeInfoSizeRng != null)
                        {
                            int c = 1;
                            foreach (var data in sizeInfoSizeRng.OrderBy(x => x.Sequence))
                            {
                                string sizeName = data.SizeName;
                                if (StyleSizedata.Contains(sizeName))
                                {
                                    if (Measureval.Keys.Contains(sizeName))
                                    {
                                        Measurevalseq.Add(c, sizeName + ";" + Measureval.Where(x => x.Key == sizeName).Select(x => x.Value).FirstOrDefault());
                                    }
                                    c++;
                                }
                            }
                        }
                        var sampseq = 0;
                        foreach (var measseq in Measurevalseq)
                        {
                            var measval = measseq.Value.Split(';');
                            if (measval[0] == sampleSizeInJSON)
                            {
                                sampseq = measseq.Key;
                            }
                        }
                        if (Measurevalseq.Count > 1)
                        {
                            #region LS
                            for (int i = 1; i < sampseq; i++)
                            {
                                if (gradeRuleFormatInJSON.ToUpper().Trim() == "RELATIVE")
                                {
                                    var meas = Measurevalseq.Where(x => x.Key == i).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var measnext = Measurevalseq.Where(x => x.Key == i + 1).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var cal = Convert.ToDouble(meas[1]) - Convert.ToDouble(measnext[1]);
                                    InitMeasureval.Add(a + ";" + meas[0], cal.ToString("0.00"));
                                }
                                else if (gradeRuleFormatInJSON.ToUpper().Trim() == "ABSOLUTE")
                                {
                                    var meas = Measurevalseq.Where(x => x.Key == i).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var measnext = Measurevalseq.Where(x => x.Key == sampseq).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var cal = Convert.ToDouble(meas[1]) - Convert.ToDouble(measnext[1]);
                                    InitMeasureval.Add(a + ";" + meas[0], cal.ToString("0.00"));
                                }

                            }
                            #endregion LS
                            #region RS
                            for (int i = sampseq + 1; i <= Measurevalseq.Count(); i++)
                            {
                                if (gradeRuleFormatInJSON.ToUpper().Trim() == "RELATIVE")
                                {
                                    var meas = Measurevalseq.Where(x => x.Key == i).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var measnext = Measurevalseq.Where(x => x.Key == i - 1).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var cal = Convert.ToDouble(meas[1]) - Convert.ToDouble(measnext[1]);
                                    InitMeasureval.Add(a + ";" + meas[0], cal.ToString("0.00"));
                                }
                                else if (gradeRuleFormatInJSON.ToUpper().Trim() == "ABSOLUTE")
                                {
                                    var meas = Measurevalseq.Where(x => x.Key == i).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var measnext = Measurevalseq.Where(x => x.Key == sampseq).Select(x => x.Value).FirstOrDefault().Split(';');
                                    var cal = Convert.ToDouble(meas[1]) - Convert.ToDouble(measnext[1]);
                                    InitMeasureval.Add(a + ";" + meas[0], cal.ToString("0.00"));
                                }
                            }
                            #endregion RS
                        }

                        Measureval.Clear();
                        Measurevalseq.Clear();
                    }
                    foreach (var pc in tt.ToList())
                    {
                        int pom = 0;
                        StyleMeasurementJSON styleMeasObj = new StyleMeasurementJSON();
                        styleMeasObj.subEntity = "StyleMeasurementPom";
                        List<SubEntitiesInbound> lstStyleMeasSubEntity = new List<SubEntitiesInbound>();
                        foreach (var styleMeasurementPom in styleMeasurementPomDetails.Where(x=>x.FieldValues.Where(y=>y.FieldName=="PomCode").Select(y=>y.Value).FirstOrDefault().ToString().ToUpper()==pc.PomCode.ToString() && x.FieldValues.Where(y => y.FieldName == "PomName").Select(y => y.Value).FirstOrDefault().ToString().ToUpper() == pc.PomName.ToString() && x.FieldValues.Where(y => y.FieldName == "Description").Select(y => y.Value).FirstOrDefault().ToString().ToUpper() == pc.Description.ToString()))
                        {
                            Dictionary<int, string> sizeDict = new Dictionary<int, string>();
                            Dictionary<int, string> sizeDictSeq = new Dictionary<int, string>();
                            var styleSizeRangeInfo = sizerangeMapper.GetSizes_From_SizeRangeBySizerangeName(sizerangeInJSON);
                            if (styleSizeRangeInfo != null)
                            {
                                var sizeInfoFromSizeRange = styleSizeRangeInfo.column.SizeRangeValues;
                                if (sizeInfoFromSizeRange != null)
                                {
                                    foreach (var data in sizeInfoFromSizeRange.OrderBy(x => x.Sequence))
                                    {
                                        string sizeName = data.SizeName;
                                        int sizeId = data.SizeId;
                                        sizeDict.Add(sizeId, sizeName);
                                        sizeDictSeq.Add(data.Sequence, sizeName);
                                    }
                                }
                            }
                            else
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Warning : While saving some Measurement information (Size Range is invalid or blank). " + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                return new List<StyleMeasurementJSON>();
                            }
                            var sizeDictSequence = sizeDictSeq.OrderBy(x => x.Key);
                            
                            FieldValueInbound gradeRuleIb = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "GradeRule");
                            if(gradeRuleIb.Value != null && gradeRuleIb.Value !="")
                            {
                                var gradeRuleInfo = gradeRuleMapper.getGradeRuleInfoByCode(Convert.ToString(gradeRuleIb.Value));
                                if (gradeRuleInfo != null)
                                {
                                    int? sizeRangeIdInGradeRule = gradeRuleInfo.column.SizeRangeId;
                                    var sizeRangeInGrdRuleData = sizerangeMapper.GetByID((int)sizeRangeIdInGradeRule);
                                    if (sizeRangeInGrdRuleData.Code != "invalid code")
                                    {
                                        //if (sizerangeInJSON.ToUpper().Trim() != sizeRangeInGrdRuleData.Code.ToUpper().Trim())
                                        if (sizerangeInJSON.ToUpper().Trim() != sizeRangeInGrdRuleData.Name.ToUpper().Trim())
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Warning : While saving some Measurement information (Size Range in JSON is not matching with Grade Rule Size Range)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            return new List<StyleMeasurementJSON>();
                                        }
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Warning : While saving some Measurement information (Grade Rule Size Range is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        return new List<StyleMeasurementJSON>();
                                    }
                                }
                            }
                            List<FieldValueInbound> lstStylePOMFieldValues = new List<FieldValueInbound>();

                            var ImperialDeciamlEnumValue = EnumCollections.MeasurementView.Imperial_Decimal.GetEnumDescription();
                            var ImperialFractionEnumValue = EnumCollections.MeasurementView.Imperial_Fraction.GetEnumDescription();
                            var TolerancePlusAndMinus = EnumCollections.ToleranceFormat.PlusAndMinusColumns.GetEnumDescription();
                            var TolerancePlusMinus = EnumCollections.ToleranceFormat.PlusMinusColumns.GetEnumDescription();

                            #region Standard Increment
                            FieldValueInbound standardincrementIB = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "Standard Increment");
                            if (standardincrementIB != null && !string.IsNullOrEmpty(Convert.ToString(standardincrementIB.Value)))
                            {
                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                {
                                    FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                    {
                                        FieldName = "StandardIncrementMetric",
                                        Value = standardincrementIB.Value
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementMetric);

                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                    string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(standardincrementIB.Value));
                                    FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                    {
                                        FieldName = "StandardIncrementDecimal",
                                        Value = decimalValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementDecimal);

                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                    FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                    {
                                        FieldName = "StandardIncrementFraction",
                                        Value = fractionValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementFraction);
                                }
                                else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                {
                                    FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                    {
                                        FieldName = "StandardIncrementDecimal",
                                        Value = standardincrementIB.Value
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementDecimal);

                                    DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                    string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(standardincrementIB.Value));
                                    FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                    {
                                        FieldName = "StandardIncrementMetric",
                                        Value = metricValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementMetric);

                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(standardincrementIB.Value), Convert.ToInt32(fractDenominator));
                                    FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                    {
                                        FieldName = "StandardIncrementFraction",
                                        Value = fractionValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementFraction);
                                }
                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                {
                                    FractionValueValidation validationObj = new FractionValueValidation();
                                    string val = validationObj.fractionValueCheck(Convert.ToString(standardincrementIB.Value));
                                    if (val == "ValidFractionValue")
                                    {
                                        FieldValueInbound tolplusFraction = new FieldValueInbound()
                                        {
                                            FieldName = "StandardIncrementFraction",
                                            Value = Convert.ToString(standardincrementIB.Value)
                                        };
                                        lstStylePOMFieldValues.Add(tolplusFraction);

                                        FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                        decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(standardincrementIB.Value));
                                        FieldValueInbound tolplusDecimal = new FieldValueInbound()
                                        {
                                            FieldName = "StandardIncrementDecimal",
                                            Value = decimalValue
                                        };
                                        lstStylePOMFieldValues.Add(tolplusDecimal);

                                        DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                        string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                        FieldValueInbound tolplusMetric = new FieldValueInbound()
                                        {
                                            FieldName = "StandardIncrementMetric",
                                            Value = metricValue
                                        };
                                        lstStylePOMFieldValues.Add(tolplusMetric);
                                    }
                                    else if (val == "InvalidFractionValue")
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Standard Increment value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }


                                }
                            }

                            #endregion Initial Measurement
                            #region Initial Measurement
                            object initmetric = "";
                            object initdecimal = "";
                            object initfraction = "";

                            FieldValueInbound initialMeasurementIb = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "Initial Measurement");
                            if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                            {
                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                {
                                    FieldValueInbound RevMeasMetric = new FieldValueInbound()
                                    {
                                        FieldName = "RevMeasMetric",
                                        Value = initialMeasurementIb.Value
                                    };
                                    lstStylePOMFieldValues.Add(RevMeasMetric);
                                    initmetric = initialMeasurementIb.Value;
                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                    string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                    FieldValueInbound RevMeasDecimal = new FieldValueInbound()
                                    {
                                        FieldName = "RevMeasDecimal",
                                        Value = decimalValue
                                    };
                                    lstStylePOMFieldValues.Add(RevMeasDecimal);
                                    initdecimal = decimalValue;
                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                    FieldValueInbound RevMeasFraction = new FieldValueInbound()
                                    {
                                        FieldName = "RevMeasFraction",
                                        Value = fractionValue
                                    };
                                    lstStylePOMFieldValues.Add(RevMeasFraction);
                                    initfraction = fractionValue;
                                }
                                else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                {
                                    FieldValueInbound RevMeasDecimal = new FieldValueInbound()
                                    {
                                        FieldName = "RevMeasDecimal",
                                        Value = initialMeasurementIb.Value
                                    };
                                    lstStylePOMFieldValues.Add(RevMeasDecimal);
                                    initdecimal = initialMeasurementIb.Value;
                                    DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                    string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                    FieldValueInbound RevMeasMetric = new FieldValueInbound()
                                    {
                                        FieldName = "RevMeasMetric",
                                        Value = metricValue
                                    };
                                    lstStylePOMFieldValues.Add(RevMeasMetric);
                                    initmetric = metricValue;
                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                    FieldValueInbound RevMeasFraction = new FieldValueInbound()
                                    {
                                        FieldName = "RevMeasFraction",
                                        Value = fractionValue
                                    };
                                    lstStylePOMFieldValues.Add(RevMeasFraction);
                                    initfraction = fractionValue;
                                }
                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                {
                                    FractionValueValidation validationObj = new FractionValueValidation();
                                    string val = validationObj.fractionValueCheck(Convert.ToString(initialMeasurementIb.Value));
                                    if (val == "ValidFractionValue")
                                    {
                                        FieldValueInbound tolplusFraction = new FieldValueInbound()
                                        {
                                            FieldName = "RevMeasFraction",
                                            Value = Convert.ToString(initialMeasurementIb.Value)
                                        };
                                        lstStylePOMFieldValues.Add(tolplusFraction);
                                        initfraction = Convert.ToString(initialMeasurementIb.Value);
                                        FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                        decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                        FieldValueInbound tolplusDecimal = new FieldValueInbound()
                                        {
                                            FieldName = "RevMeasDecimal",
                                            Value = decimalValue
                                        };
                                        lstStylePOMFieldValues.Add(tolplusDecimal);
                                        initdecimal = decimalValue;
                                        DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                        string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                        FieldValueInbound tolplusMetric = new FieldValueInbound()
                                        {
                                            FieldName = "RevMeasMetric",
                                            Value = metricValue
                                        };
                                        lstStylePOMFieldValues.Add(tolplusMetric);
                                        initmetric = metricValue;
                                    }
                                    else if (val == "InvalidFractionValue")
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Initial Measurement value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }


                                }
                            }

                            #endregion Initial Measurement
                            #region TolerancePlusMinus
                            FieldValueInbound TolernacePlusIB = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "Tol +");
                            if (TolernacePlusIB != null && !string.IsNullOrEmpty(Convert.ToString(TolernacePlusIB.Value)))
                            {
                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                {
                                    FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                    {
                                        FieldName = "TolerancePlusMinusMetric",
                                        Value = TolernacePlusIB.Value
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementMetric);

                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                    string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(TolernacePlusIB.Value));
                                    FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                    {
                                        FieldName = "TolerancePlusMinusDecimal",
                                        Value = decimalValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementDecimal);

                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                    FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                    {
                                        FieldName = "TolerancePlusMinusFraction",
                                        Value = fractionValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementFraction);
                                }
                                else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                {
                                    FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                    {
                                        FieldName = "TolerancePlusMinusDecimal",
                                        Value = TolernacePlusIB.Value
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementDecimal);

                                    DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                    string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(TolernacePlusIB.Value));
                                    FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                    {
                                        FieldName = "TolerancePlusMinusMetric",
                                        Value = metricValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementMetric);

                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(TolernacePlusIB.Value), Convert.ToInt32(fractDenominator));
                                    FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                    {
                                        FieldName = "TolerancePlusMinusFraction",
                                        Value = fractionValue
                                    };
                                    lstStylePOMFieldValues.Add(StandardIncrementFraction);
                                }
                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                {
                                    FractionValueValidation validationObj = new FractionValueValidation();
                                    string val = validationObj.fractionValueCheck(Convert.ToString(TolernacePlusIB.Value));
                                    if (val == "ValidFractionValue")
                                    {
                                        FieldValueInbound tolplusFraction = new FieldValueInbound()
                                        {
                                            FieldName = "TolerancePlusMinusFraction",
                                            Value = Convert.ToString(TolernacePlusIB.Value)
                                        };
                                        lstStylePOMFieldValues.Add(tolplusFraction);

                                        FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                        decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(TolernacePlusIB.Value));
                                        FieldValueInbound tolplusDecimal = new FieldValueInbound()
                                        {
                                            FieldName = "TolerancePlusMinusDecimal",
                                            Value = decimalValue
                                        };
                                        lstStylePOMFieldValues.Add(tolplusDecimal);

                                        DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                        string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                        FieldValueInbound tolplusMetric = new FieldValueInbound()
                                        {
                                            FieldName = "TolerancePlusMinusMetric",
                                            Value = metricValue
                                        };
                                        lstStylePOMFieldValues.Add(tolplusMetric);
                                    }
                                    else if (val == "InvalidFractionValue")
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Tolerance value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }

                                }
                                }

                                #endregion TolerancePlusMinus
                                FieldValueInbound SizesIB = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "Sizes");
                            //if ((gradeRuleIb == null && string.IsNullOrEmpty(Convert.ToString(gradeRuleIb.Value))) && (SizesIB != null && !string.IsNullOrEmpty(Convert.ToString(SizesIB.Value))))
                            if (string.IsNullOrEmpty(Convert.ToString(gradeRuleIb.Value)) && !string.IsNullOrEmpty(Convert.ToString(SizesIB.Value)))
                            {
                                foreach (var styleMeasPom in styleMeasurementPomDetails.Where(x => x.FieldValues.Where(y => y.FieldName == "PomCode").Select(y => y.Value).FirstOrDefault().ToString().ToUpper() == styleMeasurementPom.FieldValues.Where(k => k.FieldName == "PomCode").Select(k => k.Value).FirstOrDefault().ToString().ToUpper() &&
                                x.FieldValues.Where(y => y.FieldName == "PomName").Select(y => y.Value).FirstOrDefault().ToString().ToUpper() == styleMeasurementPom.FieldValues.Where(k => k.FieldName == "PomName").Select(k => k.Value).FirstOrDefault().ToString().ToUpper() &&
                                x.FieldValues.Where(y => y.FieldName == "Description").Select(y => y.Value).FirstOrDefault().ToString().ToUpper() == styleMeasurementPom.FieldValues.Where(k => k.FieldName == "Description").Select(k => k.Value).FirstOrDefault().ToString().ToUpper()
                                ))
                                {
                                    FieldValueInbound SizesIBs = styleMeasPom.FieldValues.Find(p => p.FieldName == "Sizes");
                                    if (sampleSizeInJSON == Convert.ToString(SizesIBs.Value) && pom==0)
                                    {
                                        List<FieldValueInbound> lstStylePOMSizeFieldValues = new List<FieldValueInbound>();
                                        #region Standard Increment
                                        FieldValueInbound standardincrementIBs = styleMeasPom.FieldValues.Find(p => p.FieldName == "Standard Increment");
                                        if (standardincrementIBs != null && !string.IsNullOrEmpty(Convert.ToString(standardincrementIBs.Value)))
                                        {
                                            if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                            {
                                                FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "StandardIncrementMetric",
                                                    Value = standardincrementIBs.Value
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementMetric);

                                                MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(standardincrementIBs.Value));
                                                FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "StandardIncrementDecimal",
                                                    Value = decimalValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementDecimal);

                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "StandardIncrementFraction",
                                                    Value = fractionValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementFraction);
                                            }
                                            else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                            {
                                                FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "StandardIncrementDecimal",
                                                    Value = standardincrementIBs.Value
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementDecimal);

                                                DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(standardincrementIBs.Value));
                                                FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "StandardIncrementMetric",
                                                    Value = metricValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementMetric);

                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(standardincrementIBs.Value), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "StandardIncrementFraction",
                                                    Value = fractionValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementFraction);
                                            }
                                            else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                            {
                                                FractionValueValidation validationObj = new FractionValueValidation();
                                                string val = validationObj.fractionValueCheck(Convert.ToString(standardincrementIBs.Value));
                                                if (val == "ValidFractionValue")
                                                {
                                                    FieldValueInbound tolplusFraction = new FieldValueInbound()
                                                    {
                                                        FieldName = "StandardIncrementFraction",
                                                        Value = Convert.ToString(standardincrementIBs.Value)
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusFraction);

                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(standardincrementIBs.Value));
                                                    FieldValueInbound tolplusDecimal = new FieldValueInbound()
                                                    {
                                                        FieldName = "StandardIncrementDecimal",
                                                        Value = decimalValue
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusDecimal);

                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                    FieldValueInbound tolplusMetric = new FieldValueInbound()
                                                    {
                                                        FieldName = "StandardIncrementMetric",
                                                        Value = metricValue
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusMetric);
                                                }
                                                else if (val == "InvalidFractionValue")
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Standard Increment value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }


                                            }
                                        }

                                        #endregion Standard Increment
                                        #region Initial Measurement

                                        FieldValueInbound initialMeasurementIbs = styleMeasPom.FieldValues.Find(p => p.FieldName == "Initial Measurement");
                                        if (initialMeasurementIbs != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIbs.Value)))
                                        {
                                            if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                            {
                                                FieldValueInbound RevMeasMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "RevMeasMetric",
                                                    Value = initialMeasurementIbs.Value
                                                };
                                                lstStylePOMSizeFieldValues.Add(RevMeasMetric);
                                                //initmetric = initialMeasurementIb.Value;
                                                MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIbs.Value));
                                                FieldValueInbound RevMeasDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "RevMeasDecimal",
                                                    Value = decimalValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(RevMeasDecimal);
                                                //initdecimal = decimalValue;
                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound RevMeasFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "RevMeasFraction",
                                                    Value = fractionValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(RevMeasFraction);
                                                //initfraction = fractionValue;
                                            }
                                            else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                            {
                                                FieldValueInbound RevMeasDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "RevMeasDecimal",
                                                    Value = initialMeasurementIbs.Value
                                                };
                                                lstStylePOMSizeFieldValues.Add(RevMeasDecimal);
                                                //initdecimal = initialMeasurementIb.Value;
                                                DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIbs.Value));
                                                FieldValueInbound RevMeasMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "RevMeasMetric",
                                                    Value = metricValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(RevMeasMetric);
                                                //initmetric = metricValue;
                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIbs.Value), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound RevMeasFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "RevMeasFraction",
                                                    Value = fractionValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(RevMeasFraction);
                                                //initfraction = fractionValue;
                                            }
                                            else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                            {
                                                FractionValueValidation validationObj = new FractionValueValidation();
                                                string val = validationObj.fractionValueCheck(Convert.ToString(initialMeasurementIbs.Value));
                                                if (val == "ValidFractionValue")
                                                {
                                                    FieldValueInbound tolplusFraction = new FieldValueInbound()
                                                    {
                                                        FieldName = "RevMeasFraction",
                                                        Value = Convert.ToString(initialMeasurementIbs.Value)
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusFraction);
                                                    //initfraction = Convert.ToString(initialMeasurementIb.Value);
                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIbs.Value));
                                                    FieldValueInbound tolplusDecimal = new FieldValueInbound()
                                                    {
                                                        FieldName = "RevMeasDecimal",
                                                        Value = decimalValue
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusDecimal);
                                                    //initdecimal = decimalValue;
                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                    FieldValueInbound tolplusMetric = new FieldValueInbound()
                                                    {
                                                        FieldName = "RevMeasMetric",
                                                        Value = metricValue
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusMetric);
                                                    //initmetric = metricValue;
                                                }
                                                else if (val == "InvalidFractionValue")
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Initial Measurement value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }


                                            }
                                        }

                                        #endregion Initial Measurement
                                        #region TolerancePlusMinus
                                        FieldValueInbound TolernacePlusIBs = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "Tol +");
                                        if (TolernacePlusIBs != null && !string.IsNullOrEmpty(Convert.ToString(TolernacePlusIBs.Value)))
                                        {
                                            if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                            {
                                                FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "TolerancePlusMinusMetric",
                                                    Value = TolernacePlusIBs.Value
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementMetric);

                                                MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(TolernacePlusIBs.Value));
                                                FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "TolerancePlusMinusDecimal",
                                                    Value = decimalValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementDecimal);

                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "TolerancePlusMinusFraction",
                                                    Value = fractionValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementFraction);
                                            }
                                            else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                            {
                                                FieldValueInbound StandardIncrementDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "TolerancePlusMinusDecimal",
                                                    Value = TolernacePlusIBs.Value
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementDecimal);

                                                DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(TolernacePlusIBs.Value));
                                                FieldValueInbound StandardIncrementMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "TolerancePlusMinusMetric",
                                                    Value = metricValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementMetric);

                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(TolernacePlusIBs.Value), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound StandardIncrementFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "TolerancePlusMinusFraction",
                                                    Value = fractionValue
                                                };
                                                lstStylePOMSizeFieldValues.Add(StandardIncrementFraction);
                                            }
                                            else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                            {
                                                FractionValueValidation validationObj = new FractionValueValidation();
                                                string val = validationObj.fractionValueCheck(Convert.ToString(TolernacePlusIBs.Value));
                                                if (val == "ValidFractionValue")
                                                {
                                                    FieldValueInbound tolplusFraction = new FieldValueInbound()
                                                    {
                                                        FieldName = "TolerancePlusMinusFraction",
                                                        Value = Convert.ToString(TolernacePlusIBs.Value)
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusFraction);

                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(TolernacePlusIBs.Value));
                                                    FieldValueInbound tolplusDecimal = new FieldValueInbound()
                                                    {
                                                        FieldName = "TolerancePlusMinusDecimal",
                                                        Value = decimalValue
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusDecimal);

                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                    FieldValueInbound tolplusMetric = new FieldValueInbound()
                                                    {
                                                        FieldName = "TolerancePlusMinusMetric",
                                                        Value = metricValue
                                                    };
                                                    lstStylePOMSizeFieldValues.Add(tolplusMetric);
                                                }
                                                else if (val == "InvalidFractionValue")
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Tolerance value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }

                                            }
                                        }

                                        #endregion TolerancePlusMinus
                                        styleMeasPom.FieldValues.AddRange(lstStylePOMSizeFieldValues);
                                        styleMeasObj.FieldValues = styleMeasPom.FieldValues;
                                        pom=1;
                                    }
                                }
                            }
                            else
                            {
                                styleMeasurementPom.FieldValues.AddRange(lstStylePOMFieldValues);
                                styleMeasObj.FieldValues = styleMeasurementPom.FieldValues;
                            }

                            #region subentity
                            //List<SubEntitiesInbound> lstStyleMeasSubEntity = new List<SubEntitiesInbound>();
                            var sizesData = Convert.ToString(SizesIB.Value);
                            ViewCL.Layout.DataGet.Response.GradeRule.Entity gradeRuleDatas=null;
                            if (gradeRuleIb.Value != null && gradeRuleIb.Value != "")
                            {
                                gradeRuleDatas = gradeRuleMapper.getGradeRuleInfoByCode(Convert.ToString(gradeRuleIb.Value));
                            }
                            #region IfGradeRulePresent
                            if (gradeRuleDatas != null)
                            {
                                if (gradeRuleFormatInJSON.ToString().ToUpper().Trim() == EnumCollections.GradeRuleFormat.Relative.ToString().ToUpper().Trim()) /*Start 1- If grade rule format is Relative*/
                                {
                                    if (!string.IsNullOrEmpty(Convert.ToString(gradeRuleIb.Value)))
                                    {
                                        ////if (JsonFieldName == "GradeRule" && !string.IsNullOrEmpty(value))
                                        ////{
                                        SubEntitiesInbound SubEntityObj = new SubEntitiesInbound();

                                        List<SubEntitiesInbound> lstNestedSubEntity = new List<SubEntitiesInbound>();
                                        FieldValueInbound currentPomCode = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomCode");
                                        FieldValueInbound currentPomName = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomName");
                                        var gradeRuleData = gradeRuleMapper.getGradeRuleInfoByCode(Convert.ToString(gradeRuleIb.Value));
                                        if (gradeRuleData != null)
                                        {
                                            ////if (sizeRangeName.ToUpper() == sizerangeInJSON.ToUpper())
                                            ////{
                                            string grdSampleSize = "";
                                            string gradeRuleFormat = "";
                                            var grdPomData = gradeRuleData.column.GradeRulePom;
                                            int grdRuleFormatInGradeRule = gradeRuleData.column.GradeRuleFormat;
                                            if (grdRuleFormatInGradeRule == (int)EnumCollections.GradeRuleFormat.Relative)
                                            {
                                                gradeRuleFormat = EnumCollections.GradeRuleFormat.Relative.ToString();
                                            }
                                            else if (grdRuleFormatInGradeRule == (int)EnumCollections.GradeRuleFormat.Absolute)
                                            {
                                                gradeRuleFormat = EnumCollections.GradeRuleFormat.Absolute.ToString();
                                            }
                                            var grdSizeData = gradeRuleData.column.GradeRuleSizes;
                                            int grdRuleSampleSizeId = gradeRuleData.column.SampleSizeId;
                                            var grdRuleSampleSizeData = sizeMapper.GetByID(grdRuleSampleSizeId);
                                            if (grdRuleSampleSizeData != null)
                                            {
                                                //grdSampleSize = grdRuleSampleSizeData.Name;       /*Name basis*/
                                                grdSampleSize = grdRuleSampleSizeData.Code;
                                            }

                                            if (grdPomData != null)
                                            {
                                                var pomData = grdPomData.Find(k => k.PomCode.ToUpper() == Convert.ToString(currentPomCode.Value).ToUpper());
                                                //var pomName = grdPomData.Find(x => x.PomName.Trim().ToUpper() == Convert.ToString(currentPomName.Value).Trim().ToUpper());
                                                Dictionary<string, double> dictPomSize = new Dictionary<string, double>();
                                                Dictionary<string, double> dictPomSizeForFraction = new Dictionary<string, double>();

                                                if (pomData != null)
                                                {
                                                    //if (pomName != null)
                                                    //{
                                                    foreach (string sizeInMeas in sizeDict.Values)
                                                    {
                                                        //if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                        //{
                                                        //Changes by roshan for base on name size 
                                                        //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                        var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                        if (sizeDataFromMapper != null)
                                                        {
                                                            int sizeId = sizeDataFromMapper.ID;

                                                            var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                            if (gradeSizeData != null)
                                                            {
                                                                int gradeRuleSizeID = gradeSizeData.Id;
                                                                var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                if (pomsizeData != null)
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper()) /*Same measuremt view(Metric) in Style Measurement(JSON) and grade rule Library*/
                                                                        {
                                                                            double GradeIncMetricValue = pomsizeData.GradeIncMetric;
                                                                            dictPomSize.Add(sizeInMeas, GradeIncMetricValue);
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())  /*Same measuremt view(Imperial Decimal) in Style Measurement(JSON) and grade rule Library*/
                                                                        {
                                                                            double GradeIncDecimalValue = pomsizeData.GradeIncDecimal;
                                                                            dictPomSize.Add(sizeInMeas, GradeIncDecimalValue);
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper()) /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                                        {
                                                                            double GradeIncFractionValue = pomsizeData.GradeIncDecimal;
                                                                            dictPomSizeForFraction.Add(sizeInMeas, GradeIncFractionValue);
                                                                        }
                                                                    }

                                                                }
                                                            }
                                                        }
                                                        //}
                                                    }
                                                    //}
                                                    //else
                                                    //{
                                                    //    logflag = 1;
                                                    //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Pom Name is mismatched in Grade Rule)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //    return new List<StyleMeasurementJSON>();
                                                    //}

                                                }//Changes Made by VINAY 14/12/2021
                                                else
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Pom Code is mismatched in Grade Rule)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    return new List<StyleMeasurementJSON>();
                                                }
                                                //end

                                                int MeasleftValueFlag = 0;
                                                int MeasRightValueFlag = 0;
                                                double calculatedMeasLeftGrdvalue = 0;
                                                double calculatedMeasRightGrdvalue = 0;
                                                double decimalValueForFraction = 0;
                                                string calculatedMeasRightGrdvalueForFraction = "";
                                                string calculatedMeasleftGrdvalueForFraction = "";



                                                //double samplesizeValue = dictPomSize[sampleSizeInJSON];
                                                double samplesizeValue = Convert.ToDouble(initialMeasurementIb.Value);
                                                Dictionary<string, double> dictGrdMeas = new Dictionary<string, double>();
                                                Dictionary<string, string> dictGrdMeasForFraction = new Dictionary<string, string>();
                                                Dictionary<string, double> dictGrdMeasForDiffSamplesize = new Dictionary<string, double>();
                                                Dictionary<string, string> dictGrdMeasForDiffSamplesizeForFraction = new Dictionary<string, string>();
                                                int index = 0;
                                                int indexForFractionFormat = 0;
                                                int indexForDiffSampleSize = 0;
                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper() || measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper()) /*Same measuremt view(Metric or Imperial Decimal ) in Style Measurement(JSON) and grade rule Library*/
                                                {
                                                    index = Array.IndexOf(dictPomSize.Keys.ToArray(), sampleSizeInJSON);
                                                }
                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())  /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                {
                                                    indexForFractionFormat = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), sampleSizeInJSON);
                                                }

                                                if (gradeRuleFormatInJSON.ToString().ToUpper().Trim() == gradeRuleFormat.ToString().ToUpper().Trim()) /*If GRADE RULE FORMAT is RELATIVE in JSON file and in grade rule from library*/
                                                {
                                                    if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper() || measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper()) /*Same measuremt view(Metric or Imperial Decimal ) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Meas
                                                            for (int le = index - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + calculatedMeasLeftGrdvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                    //dictGrdMeas.Insert(0, new KeyValuePair<string, double>(measGrdKey,calculatedMeasGrdvalue));
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = index + 1; ri >= index && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + calculatedMeasRightGrdvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                double GradeIncDecimalValue = pomsizeData.GradeIncDecimal;
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = GradeIncDecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                string GradeIncFractionValue = pomsizeData.GradeIncFraction;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = GradeIncFractionValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                double GradeIncMetricValue = pomsizeData.GradeIncMetric;
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = GradeIncMetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);

                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    #region Metric
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Imperial Decimal
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int indexSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), sampleSizeInJSON);
                                                            int indexGrdRuleSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), grdSampleSize);
                                                            Dictionary<string, double> dictgrdInc = new Dictionary<string, double>();
                                                            if (indexSampleSize > indexGrdRuleSampleSize)
                                                            {
                                                                #region grd Inc value
                                                                int incValueFlag = 0;
                                                                int loopCount = dictPomSize.Count;

                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSize.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSize.Values.ElementAt(s);
                                                                    if (indexGrdRuleSampleSize != s)
                                                                    {
                                                                        dictgrdInc.Add(incGrdKey, incGrdValue);
                                                                    }
                                                                    else if (indexGrdRuleSampleSize == s)
                                                                    {
                                                                        for (int t = s; t < indexSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSize.Keys.ElementAt(t);
                                                                            double nextIncGrdValue = dictPomSize.Values.ElementAt(t + 1);
                                                                            double calIncgrdValue = 0 - nextIncGrdValue;
                                                                            dictgrdInc.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                        if (indexSampleSize == s)
                                                                        {
                                                                            string incGrdKey1 = dictPomSize.Keys.ElementAt(s);
                                                                            dictgrdInc.Add(incGrdKey1, samplesizeValue);
                                                                        }
                                                                    }

                                                                }
                                                                #endregion grd Inc value
                                                            }
                                                            else if (indexSampleSize < indexGrdRuleSampleSize)
                                                            {
                                                                #region grd Inc value
                                                                int incValueFlag = 0;
                                                                int loopCount = dictPomSize.Count;

                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSize.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSize.Values.ElementAt(s);
                                                                    if (indexSampleSize != s)
                                                                    {
                                                                        dictgrdInc.Add(incGrdKey, incGrdValue);
                                                                    }
                                                                    else if (indexSampleSize == s)
                                                                    {
                                                                        string incGrdKey1 = dictPomSize.Keys.ElementAt(s);
                                                                        dictgrdInc.Add(incGrdKey1, samplesizeValue);
                                                                        for (int t = s; t < indexGrdRuleSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSize.Keys.ElementAt(t + 1);
                                                                            double nextIncGrdValue = dictPomSize.Values.ElementAt(t);
                                                                            double calIncgrdValue = 0 - nextIncGrdValue;
                                                                            dictgrdInc.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                    }

                                                                }
                                                                #endregion grd Inc value
                                                            }
                                                            indexForDiffSampleSize = Array.IndexOf(dictgrdInc.Keys.ToArray(), sampleSizeInJSON);

                                                            #region left size Grd Meas
                                                            for (int le = indexForDiffSampleSize - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + calculatedMeasLeftGrdvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesize.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForDiffSampleSize + 1; ri >= indexForDiffSampleSize && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(ri);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + calculatedMeasRightGrdvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesize.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                double grdIncSizevalue = dictgrdInc[sizeInMeas];
                                                                                decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncSizevalue);

                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = grdIncSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdIncSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = grdIncSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdIncSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdIncSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                }
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                double grdMeasSizevalue = dictGrdMeasForDiffSamplesize[sizeInMeas];
                                                                                decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);

                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    #region Metric
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Imperial Decimal
                                                                                }

                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                    }
                                                    else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())  /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Meas
                                                            for (int le = indexForFractionFormat - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedMeasleftGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForFractionFormat + 1; ri >= indexForFractionFormat && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedMeasRightGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                double GradeIncDecimalValue = pomsizeData.GradeIncDecimal;
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = GradeIncDecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                string GradeIncFractionValue = pomsizeData.GradeIncFraction;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = GradeIncFractionValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                double GradeIncMetricValue = pomsizeData.GradeIncMetric;
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = GradeIncMetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                string grdMeasSizevalue = dictGrdMeasForFraction[sizeInMeas];
                                                                                string grdMeasSizevalueInDeciaml = grdMeasSizevalue;

                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int indexSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), sampleSizeInJSON);
                                                            int indexGrdRuleSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), grdSampleSize);
                                                            Dictionary<string, string> dictgrdInc = new Dictionary<string, string>();
                                                            Dictionary<string, double> dictgrdIncForFraction = new Dictionary<string, double>();
                                                            if (indexSampleSize > indexGrdRuleSampleSize)
                                                            {
                                                                #region grd Inc value
                                                                int loopCount = dictPomSizeForFraction.Count;

                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSizeForFraction.Values.ElementAt(s);
                                                                    if (indexGrdRuleSampleSize != s)
                                                                    {
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(incGrdValue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(incGrdKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(incGrdKey, incGrdValue);
                                                                    }
                                                                    else if (indexGrdRuleSampleSize == s)
                                                                    {
                                                                        for (int t = s; t < indexSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSizeForFraction.Keys.ElementAt(t);
                                                                            double nextIncGrdValue = dictPomSizeForFraction.Values.ElementAt(t + 1);
                                                                            double calIncgrdValue = 0 - nextIncGrdValue;

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calIncgrdValue), Convert.ToInt32(fractDenominator));

                                                                            dictgrdInc.Add(nextIncGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                        if (indexSampleSize == s)
                                                                        {
                                                                            string incGrdKey1 = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(samplesizeValue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey1, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey1, samplesizeValue);
                                                                        }
                                                                    }

                                                                }
                                                                #endregion grd Inc value
                                                            }
                                                            else if (indexSampleSize < indexGrdRuleSampleSize)
                                                            {
                                                                #region grd Inc value
                                                                int incValueFlag = 0;
                                                                int loopCount = dictPomSizeForFraction.Count;

                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSizeForFraction.Values.ElementAt(s);
                                                                    if (indexSampleSize != s)
                                                                    {
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(incGrdValue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(incGrdKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(incGrdKey, incGrdValue);
                                                                    }
                                                                    else if (indexSampleSize == s)
                                                                    {
                                                                        string incGrdKey1 = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(samplesizeValue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(incGrdKey1, fractionValue);
                                                                        dictgrdIncForFraction.Add(incGrdKey1, samplesizeValue);
                                                                        for (int t = s; t < indexGrdRuleSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSizeForFraction.Keys.ElementAt(t + 1);
                                                                            double nextIncGrdValue = dictPomSizeForFraction.Values.ElementAt(t);
                                                                            double calIncgrdValue = 0 - nextIncGrdValue;

                                                                            DecimalToFractionConversion decimaltoFractionObj1 = new DecimalToFractionConversion();
                                                                            string fractionValue1 = decimaltoFractionObj1.decimalToFraction64(Convert.ToDecimal(calIncgrdValue), Convert.ToInt32(fractDenominator));

                                                                            dictgrdInc.Add(nextIncGrdKey, fractionValue1);
                                                                            dictgrdIncForFraction.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                    }

                                                                }
                                                                #endregion grd Inc value
                                                            }
                                                            indexForDiffSampleSize = Array.IndexOf(dictgrdInc.Keys.ToArray(), sampleSizeInJSON);

                                                            #region left size Grd Meas
                                                            for (int le = indexForDiffSampleSize - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, calculatedMeasleftGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForDiffSampleSize + 1; ri >= indexForDiffSampleSize && ri < dictgrdIncForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, calculatedMeasRightGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                string grdIncSizevalue = dictgrdInc[sizeInMeas];
                                                                                string grdIncSizevalueInFraction = grdIncSizevalue;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = grdIncSizevalueInFraction
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                FractionToDecimalConversion IncfractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal IncdecimalValue = IncfractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncSizevalueInFraction));
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = IncdecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                DecimalToMetricConversionClass IncdecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string IncmetricValue = IncdecimalMeticObj.decimalToMetric(IncdecimalValue);
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = IncmetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                string grdMeasSizevalue = dictGrdMeasForDiffSamplesizeForFraction[sizeInMeas];
                                                                                string grdMeasSizevalueInDeciaml = grdMeasSizevalue;

                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                    }

                                                }
                                                else if (gradeRuleFormatInJSON.ToString().ToUpper().Trim() != gradeRuleFormat.ToString().ToUpper().Trim()) /* else if GRADE RULE FORMAT is RELATIVE in JSON file and ABSOLUTE in grade rule from library*/
                                                {
                                                    Dictionary<string, double> dictGrdIncrement = new Dictionary<string, double>();
                                                    Dictionary<string, string> dictGrdIncrementForFraction = new Dictionary<string, string>();
                                                    Dictionary<string, double> dictGrdMIncForFractionDecimalValue = new Dictionary<string, double>();

                                                    int IncrementleftValueFlag = 0;
                                                    int IncrementRightValueFlag = 0;
                                                    double calculatedIncrementLeftvalue = 0;
                                                    double calculatedIncrementRightvalue = 0;
                                                    string calculatedIncrementLeftvalueForFraaction = "";
                                                    string calculatedIncrementRightvalueForFraaction = "";
                                                    var grdRuleSampleSize = dictPomSize.Where(i => i.Key.ToString().ToUpper().Trim() == sampleSizeInJSON.ToString().ToUpper().Trim()).SingleOrDefault();
                                                    double grdRuleSampleSizeValue = grdRuleSampleSize.Value;

                                                    if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper() || measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper()) /*Same measuremt view(Metric or Imperial Decimal ) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Inc
                                                            for (int le = index - 1; le >= 0; le--)
                                                            {
                                                                string measIncKey = dictPomSize.Keys.ElementAt(le);
                                                                double measIncValue = dictPomSize.Values.ElementAt(le);

                                                                double doMinusValue = dictPomSize.Values.ElementAt(le + 1);

                                                                if (IncrementleftValueFlag == 0)
                                                                {
                                                                    calculatedIncrementLeftvalue = measIncValue - grdRuleSampleSizeValue;
                                                                    IncrementleftValueFlag = 1;
                                                                }
                                                                else if (IncrementleftValueFlag == 1)
                                                                {
                                                                    calculatedIncrementLeftvalue = measIncValue - doMinusValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrement.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Inc

                                                            #region right size Grd Inc
                                                            for (int ri = index + 1; ri >= index && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measIncKey = dictPomSize.Keys.ElementAt(ri);
                                                                double measIncValue = dictPomSize.Values.ElementAt(ri);

                                                                double preMeasIncValue = dictPomSize.Values.ElementAt(ri - 1);
                                                                if (IncrementRightValueFlag == 0)
                                                                {
                                                                    calculatedIncrementRightvalue = measIncValue - grdRuleSampleSizeValue;
                                                                    IncrementRightValueFlag = 1;
                                                                }
                                                                else if (IncrementRightValueFlag == 1)
                                                                {
                                                                    calculatedIncrementRightvalue = measIncValue - preMeasIncValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrement.Add(measIncKey, calculatedIncrementRightvalue);
                                                                }
                                                            }

                                                            #endregion right size Grd Inc

                                                            #region left size Grd Meas
                                                            int inc = 0;
                                                            for (int le = index - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(le);
                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    inc++;
                                                                    string measIncKeyUsed = dictGrdIncrement.Keys.ElementAt(inc);
                                                                    double measIncValueUsed = dictGrdIncrement.Values.ElementAt(inc);
                                                                    calculatedMeasLeftGrdvalue = calculatedMeasLeftGrdvalue + measIncValueUsed;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = index + 1; ri >= index && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(ri);

                                                                string measIncKeyUsed = dictGrdIncrement.Keys.ElementAt(ri - 1);
                                                                double measIncValueUsed = dictGrdIncrement.Values.ElementAt(ri - 1);
                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = calculatedMeasRightGrdvalue + measIncValueUsed;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Metric
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictGrdIncrement[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = grdIncrementSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    MetricToDecimalConversionClass IncMetricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string GradeIncDecimalValue = IncMetricDecimalObj.metricToDecimal(grdIncSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = GradeIncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string GradeIncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(GradeIncDecimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = GradeIncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictGrdIncrement[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = grdIncSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(grdIncSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string IncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdIncSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = IncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Imperial Decimal
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Fraction

                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictGrdIncrement[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = Convert.ToString(grdIncrementSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                    FractionToDecimalConversion IncFractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal IncDecimalValue = IncFractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncrementSizevalue));
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = IncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(IncDecimalValue));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(decimalValue));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);


                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            //dictPomSize.Add(sizeInMeas, Convert.ToDouble(initialMeasurementIb.Value));

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int rightSideValue = 0;
                                                            int indexSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), sampleSizeInJSON);
                                                            int indexGrdRuleSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), grdSampleSize);
                                                            Dictionary<string, double> dictgrdInc = new Dictionary<string, double>();
                                                            if (indexSampleSize > indexGrdRuleSampleSize)
                                                            {
                                                                #region Grd Inc

                                                                int loopCount = dictPomSize.Count;
                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSize.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSize.Values.ElementAt(s);
                                                                    if (indexGrdRuleSampleSize != s)
                                                                    {
                                                                        if (rightSideValue == 0)
                                                                        {
                                                                            double doMinusValue = dictPomSize.Values.ElementAt(s + 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            dictgrdInc.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                        else if (rightSideValue == 1)
                                                                        {
                                                                            double doMinusValue = dictPomSize.Values.ElementAt(s - 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            dictgrdInc.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                    }
                                                                    else if (indexGrdRuleSampleSize == s)
                                                                    {
                                                                        for (int t = s; t < indexSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSize.Keys.ElementAt(t);
                                                                            double nextIncGrdValue = dictPomSize.Values.ElementAt(t + 1);
                                                                            double preIncGrdValue = dictPomSize.Values.ElementAt(t);
                                                                            double calIncgrdValue = preIncGrdValue - nextIncGrdValue;
                                                                            dictgrdInc.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                        if (indexSampleSize == s)
                                                                        {
                                                                            string incGrdKey1 = dictPomSize.Keys.ElementAt(s);
                                                                            dictgrdInc.Add(incGrdKey1, samplesizeValue);
                                                                            rightSideValue = 1;

                                                                        }
                                                                    }
                                                                }
                                                                #endregion Grd Inc
                                                            }
                                                            else if (indexSampleSize < indexGrdRuleSampleSize)
                                                            {
                                                                #region Grd Inc

                                                                int loopCount = dictPomSize.Count;
                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSize.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSize.Values.ElementAt(s);
                                                                    if (indexSampleSize != s)
                                                                    {
                                                                        if (rightSideValue == 0)
                                                                        {
                                                                            double doMinusValue = dictPomSize.Values.ElementAt(s + 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            dictgrdInc.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                        else if (rightSideValue == 1)
                                                                        {
                                                                            double doMinusValue = dictPomSize.Values.ElementAt(s - 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            dictgrdInc.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                    }
                                                                    else if (indexSampleSize == s)
                                                                    {
                                                                        for (int t = s; t < indexSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSize.Keys.ElementAt(t);
                                                                            double nextIncGrdValue = dictPomSize.Values.ElementAt(t + 1);
                                                                            double preIncGrdValue = dictPomSize.Values.ElementAt(t);
                                                                            double calIncgrdValue = preIncGrdValue - nextIncGrdValue;
                                                                            dictgrdInc.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                        if (indexSampleSize == s)
                                                                        {
                                                                            string incGrdKey1 = dictPomSize.Keys.ElementAt(s);
                                                                            dictgrdInc.Add(incGrdKey1, samplesizeValue);
                                                                            rightSideValue = 1;

                                                                        }
                                                                    }
                                                                }
                                                                #endregion Grd Inc
                                                            }

                                                            #region left size Grd Meas
                                                            for (int le = indexSampleSize - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(le);
                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = calculatedMeasLeftGrdvalue + measGrdValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(ri);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(ri);

                                                                string measIncKeyUsed = dictgrdInc.Keys.ElementAt(ri - 1);
                                                                double measIncValueUsed = dictgrdInc.Values.ElementAt(ri - 1);
                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = calculatedMeasRightGrdvalue + measGrdValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Metric
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictgrdInc[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = grdIncrementSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    MetricToDecimalConversionClass IncMetricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string GradeIncDecimalValue = IncMetricDecimalObj.metricToDecimal(grdIncSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = GradeIncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string GradeIncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(GradeIncDecimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = GradeIncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictgrdInc[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = grdIncSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(grdIncSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string IncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdIncSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = IncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Imperial Decimal
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            //dictPomSize.Add(sizeInMeas, Convert.ToDouble(initialMeasurementIb.Value));

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                    }
                                                    else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())  /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Inc
                                                            for (int le = indexForFractionFormat - 1; le >= 0; le--)
                                                            {
                                                                string measIncKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                double measIncValue = dictPomSizeForFraction.Values.ElementAt(le);
                                                                double doMinusValue = dictPomSizeForFraction.Values.ElementAt(le + 1);

                                                                if (IncrementleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measIncValue - grdRuleSampleSizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementLeftvalueForFraaction = fractionValue;
                                                                    IncrementleftValueFlag = 1;
                                                                }
                                                                else if (IncrementleftValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measIncValue - doMinusValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementLeftvalueForFraaction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrementForFraction.Add(measIncKey, calculatedIncrementLeftvalueForFraaction);
                                                                    dictGrdMIncForFractionDecimalValue.Add(measIncKey, decimalValueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Inc

                                                            #region right size Grd Inc
                                                            for (int ri = indexForFractionFormat + 1; ri >= indexForFractionFormat && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measIncKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                double measIncValue = dictPomSizeForFraction.Values.ElementAt(ri);
                                                                double preMeasIncValue = dictPomSizeForFraction.Values.ElementAt(ri - 1);
                                                                if (IncrementRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measIncValue - grdRuleSampleSizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementRightvalueForFraaction = fractionValue;
                                                                    IncrementRightValueFlag = 1;
                                                                }
                                                                else if (IncrementRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measIncValue - preMeasIncValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementRightvalueForFraaction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrementForFraction.Add(measIncKey, calculatedIncrementRightvalueForFraaction);
                                                                    dictGrdMIncForFractionDecimalValue.Add(measIncKey, decimalValueForFraction);
                                                                }
                                                            }

                                                            #endregion right size Grd Inc

                                                            #region left size Grd Meas
                                                            int inc = 0;
                                                            for (int le = indexForFractionFormat - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(le);
                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementLeftvalueForFraaction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    inc++;
                                                                    string measIncKeyUsed = dictGrdMIncForFractionDecimalValue.Keys.ElementAt(inc);
                                                                    double measIncValueUsed = dictGrdMIncForFractionDecimalValue.Values.ElementAt(inc);
                                                                    decimalValueForFraction = decimalValueForFraction + measIncValueUsed;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementLeftvalueForFraaction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedIncrementLeftvalueForFraaction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForFractionFormat + 1; ri >= indexForFractionFormat && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(ri);

                                                                string measIncKeyUsed = dictGrdMIncForFractionDecimalValue.Keys.ElementAt(ri - 1);
                                                                double measIncValueUsed = dictGrdMIncForFractionDecimalValue.Values.ElementAt(ri - 1);
                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementRightvalueForFraaction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = decimalValueForFraction + measIncValueUsed;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementRightvalueForFraaction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedIncrementRightvalueForFraaction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Fraction

                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    string grdIncrementSizevalue = dictGrdIncrementForFraction[sizeInMeas];
                                                                                    string grdIncSizevalueInDeciaml = grdIncrementSizevalue;
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = Convert.ToString(grdIncrementSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                    FractionToDecimalConversion IncFractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal IncDecimalValue = IncFractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncrementSizevalue));
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = IncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(IncDecimalValue));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    string grdMeasSizevalue = dictGrdMeasForFraction[sizeInMeas];
                                                                                    string grdMeasSizevalueInDeciaml = grdMeasSizevalue;
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(decimalValue));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);


                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int rightSideValue = 0;
                                                            int indexSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), sampleSizeInJSON);
                                                            int indexGrdRuleSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), grdSampleSize);
                                                            Dictionary<string, string> dictgrdInc = new Dictionary<string, string>();
                                                            Dictionary<string, double> dictgrdIncForFraction = new Dictionary<string, double>();
                                                            if (indexSampleSize > indexGrdRuleSampleSize)
                                                            {
                                                                #region Grd Inc

                                                                int loopCount = dictPomSizeForFraction.Count;
                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSizeForFraction.Values.ElementAt(s);
                                                                    if (indexGrdRuleSampleSize != s)
                                                                    {
                                                                        if (rightSideValue == 0)
                                                                        {
                                                                            double doMinusValue = dictPomSizeForFraction.Values.ElementAt(s + 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                        else if (rightSideValue == 1)
                                                                        {
                                                                            double doMinusValue = dictPomSizeForFraction.Values.ElementAt(s - 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                    }
                                                                    else if (indexGrdRuleSampleSize == s)
                                                                    {
                                                                        for (int t = s; t < indexSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSizeForFraction.Keys.ElementAt(t);
                                                                            double nextIncGrdValue = dictPomSizeForFraction.Values.ElementAt(t + 1);
                                                                            double preIncGrdValue = dictPomSizeForFraction.Values.ElementAt(t);
                                                                            double calIncgrdValue = preIncGrdValue - nextIncGrdValue;
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calIncgrdValue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(nextIncGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                        if (indexSampleSize == s)
                                                                        {
                                                                            string incGrdKey1 = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(samplesizeValue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey1, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey1, samplesizeValue);
                                                                            rightSideValue = 1;

                                                                        }
                                                                    }
                                                                }
                                                                #endregion Grd Inc
                                                            }
                                                            else if (indexSampleSize < indexGrdRuleSampleSize)
                                                            {
                                                                #region Grd Inc

                                                                int loopCount = dictPomSizeForFraction.Count;
                                                                for (int s = 0; s < loopCount; s++)
                                                                {
                                                                    string incGrdKey = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                    double incGrdValue = dictPomSizeForFraction.Values.ElementAt(s);
                                                                    if (indexSampleSize != s)
                                                                    {
                                                                        if (rightSideValue == 0)
                                                                        {
                                                                            double doMinusValue = dictPomSizeForFraction.Values.ElementAt(s + 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                                        }
                                                                        else if (rightSideValue == 1)
                                                                        {
                                                                            double doMinusValue = dictPomSizeForFraction.Values.ElementAt(s - 1);
                                                                            calculatedIncrementLeftvalue = incGrdValue - doMinusValue;
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey, calculatedIncrementLeftvalue);

                                                                        }
                                                                    }
                                                                    else if (indexSampleSize == s)
                                                                    {
                                                                        for (int t = s; t < indexSampleSize; t++)
                                                                        {
                                                                            string nextIncGrdKey = dictPomSizeForFraction.Keys.ElementAt(t);
                                                                            double nextIncGrdValue = dictPomSizeForFraction.Values.ElementAt(t + 1);
                                                                            double preIncGrdValue = dictPomSizeForFraction.Values.ElementAt(t);
                                                                            double calIncgrdValue = preIncGrdValue - nextIncGrdValue;
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(nextIncGrdKey, fractionValue);
                                                                            dictgrdIncForFraction.Add(nextIncGrdKey, calIncgrdValue);
                                                                            s++;
                                                                        }
                                                                        if (indexSampleSize == s)
                                                                        {
                                                                            string incGrdKey1 = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(samplesizeValue), Convert.ToInt32(fractDenominator));
                                                                            dictgrdInc.Add(incGrdKey1, fractionValue);
                                                                            dictgrdIncForFraction.Add(incGrdKey1, samplesizeValue);
                                                                            rightSideValue = 1;
                                                                        }
                                                                    }
                                                                }
                                                                #endregion Grd Inc
                                                            }

                                                            indexForDiffSampleSize = Array.IndexOf(dictgrdInc.Keys.ToArray(), sampleSizeInJSON);

                                                            #region left size Grd Meas
                                                            for (int le = indexForDiffSampleSize - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(le);
                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasLeftGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = calculatedMeasLeftGrdvalue + measGrdValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasLeftGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, calculatedMeasleftGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForDiffSampleSize + 1; ri >= indexForDiffSampleSize && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(ri);

                                                                string measIncKeyUsed = dictgrdIncForFraction.Keys.ElementAt(ri - 1);
                                                                double measIncValueUsed = dictgrdIncForFraction.Values.ElementAt(ri - 1);
                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasRightGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = calculatedMeasRightGrdvalue + measGrdValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasRightGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, calculatedMeasRightGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                string grdIncSizevalue = dictgrdInc[sizeInMeas];
                                                                                string grdIncSizevalueInFraction = grdIncSizevalue;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = grdIncSizevalueInFraction
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                FractionToDecimalConversion IncfractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal IncdecimalValue = IncfractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncSizevalueInFraction));
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = IncdecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                DecimalToMetricConversionClass IncdecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string IncmetricValue = IncdecimalMeticObj.decimalToMetric(IncdecimalValue);
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = IncmetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                string grdMeasSizevalue = dictGrdMeasForDiffSamplesizeForFraction[sizeInMeas];
                                                                                string grdMeasSizevalueInDeciaml = grdMeasSizevalue;

                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }

                                                    }

                                                }

                                            }
                                        }
                                        else
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Grade Rule name is invalid or blank." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        SubEntityObj.SubEntities = lstNestedSubEntity;
                                        lstStyleMeasSubEntity.Add(SubEntityObj);
                                    }

                                }
                                else if (gradeRuleFormatInJSON.ToString().ToUpper().Trim() == EnumCollections.GradeRuleFormat.Absolute.ToString().ToUpper().Trim()) /*End 1- else if grade rule format is Absolute*/
                                {
                                    if (!string.IsNullOrEmpty(Convert.ToString(gradeRuleIb.Value)))
                                    {
                                        SubEntitiesInbound SubEntityObj = new SubEntitiesInbound();

                                        List<SubEntitiesInbound> lstNestedSubEntity = new List<SubEntitiesInbound>();
                                        FieldValueInbound currentPomCode = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomCode");
                                        var gradeRuleData = gradeRuleMapper.getGradeRuleInfoByCode(Convert.ToString(gradeRuleIb.Value));
                                        if (gradeRuleData != null)
                                        {
                                            string grdSampleSize = "";
                                            string gradeRuleFormat = "";
                                            var grdPomData = gradeRuleData.column.GradeRulePom;
                                            var grdSizeData = gradeRuleData.column.GradeRuleSizes;
                                            int grdRuleSampleSizeId = gradeRuleData.column.SampleSizeId;
                                            int grdRuleFormatInGradeRule = gradeRuleData.column.GradeRuleFormat;
                                            if (grdRuleFormatInGradeRule == (int)EnumCollections.GradeRuleFormat.Relative)
                                            {
                                                gradeRuleFormat = EnumCollections.GradeRuleFormat.Relative.ToString();
                                            }
                                            else if (grdRuleFormatInGradeRule == (int)EnumCollections.GradeRuleFormat.Absolute)
                                            {
                                                gradeRuleFormat = EnumCollections.GradeRuleFormat.Absolute.ToString();
                                            }
                                            var grdRuleSampleSizeData = sizeMapper.GetByID(grdRuleSampleSizeId);
                                            if (grdRuleSampleSizeData != null)
                                            {
                                                //grdSampleSize = grdRuleSampleSizeData.Name;       /*Name basis*/
                                                grdSampleSize = grdRuleSampleSizeData.Code;
                                            }

                                            if (grdPomData != null)
                                            {
                                                var pomData = grdPomData.Find(k => k.PomCode.ToUpper() == Convert.ToString(currentPomCode.Value).ToUpper());
                                                Dictionary<string, double> dictPomSize = new Dictionary<string, double>();
                                                Dictionary<string, double> dictPomSizeForFraction = new Dictionary<string, double>();

                                                foreach (string sizeInMeas in sizeDict.Values)
                                                {
                                                    //Changes by roshan for base on name size 
                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                    if (sizeDataFromMapper != null)
                                                    {
                                                        int sizeId = sizeDataFromMapper.ID;

                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                        if (gradeSizeData != null)
                                                        {
                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                            if (pomsizeData != null)
                                                            {
                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper()) /*Same measuremt view(Metric) in Style Measurement(JSON) and grade rule Library*/
                                                                {
                                                                    double GradeIncMetricValue = pomsizeData.GradeIncMetric;
                                                                    dictPomSize.Add(sizeInMeas, GradeIncMetricValue);
                                                                }
                                                                else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())  /*Same measuremt view(Imperial Decimal) in Style Measurement(JSON) and grade rule Library*/
                                                                {
                                                                    double GradeIncDecimalValue = pomsizeData.GradeIncDecimal;
                                                                    dictPomSize.Add(sizeInMeas, GradeIncDecimalValue);
                                                                }
                                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper()) /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                                {
                                                                    double GradeIncFractionValue = pomsizeData.GradeIncDecimal;
                                                                    dictPomSizeForFraction.Add(sizeInMeas, GradeIncFractionValue);
                                                                }

                                                            }
                                                        }
                                                    }
                                                }

                                                int MeasleftValueFlag = 0;
                                                int MeasRightValueFlag = 0;
                                                double calculatedMeasLeftGrdvalue = 0;
                                                double calculatedMeasRightGrdvalue = 0;
                                                int IncrementleftValueFlag = 0;
                                                int IncrementRightValueFlag = 0;
                                                double calculatedIncrementLeftvalue = 0;
                                                double calculatedIncrementRightvalue = 0;
                                                double decimalValueForFraction = 0;
                                                string calculatedMeasRightGrdvalueForFraction = "";
                                                string calculatedMeasleftGrdvalueForFraction = "";
                                                string calculatedIncrementLeftvalueForFraction = "";
                                                string calculatedIncrementRightvalueForFraction = "";
                                                int index = 0;
                                                int indexForFractionFormat = 0;
                                                int indexForDiffSampleSize = 0;
                                                double samplesizeValue = Convert.ToDouble(initialMeasurementIb.Value);
                                                Dictionary<string, double> dictGrdMeas = new Dictionary<string, double>();
                                                Dictionary<string, string> dictGrdMeasForFraction = new Dictionary<string, string>();
                                                Dictionary<string, double> dictGrdIncrement = new Dictionary<string, double>();
                                                Dictionary<string, string> dictGrdIncrementForFraction = new Dictionary<string, string>();
                                                Dictionary<string, double> dictGrdMeasForDiffSamplesize = new Dictionary<string, double>();
                                                Dictionary<string, string> dictGrdMeasForDiffSamplesizeForFraction = new Dictionary<string, string>();
                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper() || measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper()) /*Same measuremt view(Metric or Imperial Decimal ) in Style Measurement(JSON) and grade rule Library*/
                                                {
                                                    index = Array.IndexOf(dictPomSize.Keys.ToArray(), sampleSizeInJSON);
                                                }
                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())  /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                {
                                                    indexForFractionFormat = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), sampleSizeInJSON);
                                                }

                                                if (gradeRuleFormatInJSON.ToString().ToUpper().Trim() == gradeRuleFormat.ToString().ToUpper().Trim()) /*If GRADE RULE FORMAT is ABSOLUTE in JSON file and in grade rule from library*/
                                                {
                                                    if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper() || measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper()) /*Same measuremt view(Metric or Imperial Decimal ) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Meas
                                                            for (int le = index - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                    //dictGrdMeas.Insert(0, new KeyValuePair<string, double>(measGrdKey,calculatedMeasGrdvalue));
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = index + 1; ri >= index && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                double GradeIncDecimalValue = pomsizeData.GradeIncDecimal;
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = GradeIncDecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                string GradeIncFractionValue = pomsizeData.GradeIncFraction;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = GradeIncFractionValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                double GradeIncMetricValue = pomsizeData.GradeIncMetric;
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = GradeIncMetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);

                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    #region Metric
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Imperial Decimal
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int indexSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), sampleSizeInJSON);
                                                            double valueSampleSize = dictPomSize.Values.ElementAt(indexSampleSize);
                                                            Dictionary<string, double> dictgrdInc = new Dictionary<string, double>();

                                                            #region Grd Inc

                                                            int loopCount = dictPomSize.Count;
                                                            for (int s = 0; s < loopCount; s++)
                                                            {
                                                                string incGrdKey = dictPomSize.Keys.ElementAt(s);
                                                                double incGrdValue = dictPomSize.Values.ElementAt(s);
                                                                calculatedIncrementLeftvalue = incGrdValue - valueSampleSize;
                                                                dictgrdInc.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                            }
                                                            #endregion Grd Inc

                                                            #region left size Grd Meas
                                                            for (int le = indexSampleSize - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesize.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(ri);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesize.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                double grdIncSizevalue = dictgrdInc[sizeInMeas];
                                                                                decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncSizevalue);

                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = grdIncSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdIncSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = grdIncSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdIncSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdIncSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                }
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                double grdMeasSizevalue = dictGrdMeasForDiffSamplesize[sizeInMeas];
                                                                                decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);

                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    #region Metric
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion Imperial Decimal
                                                                                }

                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values

                                                        }
                                                    }
                                                    else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())  /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Meas
                                                            for (int le = indexForFractionFormat - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedMeasleftGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForFractionFormat + 1; ri >= indexForFractionFormat && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedMeasRightGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                double GradeIncDecimalValue = pomsizeData.GradeIncDecimal;
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = GradeIncDecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                string GradeIncFractionValue = pomsizeData.GradeIncFraction;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = GradeIncFractionValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                double GradeIncMetricValue = pomsizeData.GradeIncMetric;
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = GradeIncMetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                string grdMeasSizevalue = dictGrdMeasForFraction[sizeInMeas];
                                                                                string grdMeasSizevalueInDeciaml = grdMeasSizevalue;

                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int indexSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), sampleSizeInJSON);
                                                            double valueSampleSize = dictPomSizeForFraction.Values.ElementAt(indexSampleSize);
                                                            Dictionary<string, string> dictgrdInc = new Dictionary<string, string>();
                                                            Dictionary<string, double> dictgrdIncForFraction = new Dictionary<string, double>();

                                                            #region Grd Inc

                                                            int loopCount = dictPomSizeForFraction.Count;
                                                            for (int s = 0; s < loopCount; s++)
                                                            {
                                                                string incGrdKey = dictPomSizeForFraction.Keys.ElementAt(s);
                                                                double incGrdValue = dictPomSizeForFraction.Values.ElementAt(s);
                                                                calculatedIncrementLeftvalue = incGrdValue - valueSampleSize;
                                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                dictgrdInc.Add(incGrdKey, fractionValue);
                                                                dictgrdIncForFraction.Add(incGrdKey, calculatedIncrementLeftvalue);
                                                            }
                                                            #endregion Grd Inc

                                                            #region left size Grd Meas
                                                            for (int le = indexSampleSize - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasLeftGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasLeftGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, calculatedMeasleftGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictgrdIncForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasRightGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasRightGrdvalue), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, calculatedMeasRightGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                string grdIncSizevalue = dictgrdInc[sizeInMeas];
                                                                                string grdIncSizevalueInFraction = grdIncSizevalue;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = grdIncSizevalueInFraction
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                FractionToDecimalConversion IncfractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal IncdecimalValue = IncfractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncSizevalueInFraction));
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = IncdecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                DecimalToMetricConversionClass IncdecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string IncmetricValue = IncdecimalMeticObj.decimalToMetric(IncdecimalValue);
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = IncmetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                string grdMeasSizevalue = dictGrdMeasForDiffSamplesizeForFraction[sizeInMeas];
                                                                                string grdMeasSizevalueInDeciaml = grdMeasSizevalue;

                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                    }

                                                }
                                                else if (gradeRuleFormatInJSON.ToString().ToUpper().Trim() != gradeRuleFormat.ToString().ToUpper().Trim()) /* else if GRADE RULE FORMAT is ABSOLUTE in JSON file and RELATIVE in grade rule from library*/
                                                {
                                                    var grdRuleSampleSize = dictPomSize.Where(i => i.Key.ToString().ToUpper().Trim() == sampleSizeInJSON.ToString().ToUpper().Trim()).SingleOrDefault();
                                                    double grdRuleSampleSizeValue = grdRuleSampleSize.Value;

                                                    if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper() || measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper()) /*Same measuremt view(Metric or Imperial Decimal ) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Inc
                                                            for (int le = index - 1; le >= 0; le--)
                                                            {
                                                                string measIncKey = dictPomSize.Keys.ElementAt(le);
                                                                double measIncValue = dictPomSize.Values.ElementAt(le);

                                                                if (IncrementleftValueFlag == 0)
                                                                {
                                                                    calculatedIncrementLeftvalue = measIncValue + grdRuleSampleSizeValue;
                                                                    IncrementleftValueFlag = 1;
                                                                }
                                                                else if (IncrementleftValueFlag == 1)
                                                                {
                                                                    calculatedIncrementLeftvalue = measIncValue + calculatedIncrementLeftvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrement.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Inc

                                                            #region right size Grd Inc
                                                            for (int ri = index + 1; ri >= index && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measIncKey = dictPomSize.Keys.ElementAt(ri);
                                                                double measIncValue = dictPomSize.Values.ElementAt(ri);

                                                                if (IncrementRightValueFlag == 0)
                                                                {
                                                                    calculatedIncrementRightvalue = measIncValue + grdRuleSampleSizeValue;
                                                                    IncrementRightValueFlag = 1;
                                                                }
                                                                else if (IncrementRightValueFlag == 1)
                                                                {
                                                                    calculatedIncrementRightvalue = measIncValue + calculatedIncrementRightvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrement.Add(measIncKey, calculatedIncrementRightvalue);
                                                                }
                                                            }

                                                            #endregion right size Grd Inc

                                                            #region left size Grd Meas
                                                            for (int le = index - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    calculatedMeasLeftGrdvalue = measGrdValue + calculatedMeasLeftGrdvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = index + 1; ri >= index && ri < dictPomSize.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSize.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSize.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + samplesizeValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    calculatedMeasRightGrdvalue = measGrdValue + calculatedMeasRightGrdvalue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasRightGrdvalue);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Metric
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictGrdIncrement[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = grdIncrementSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    MetricToDecimalConversionClass IncMetricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string GradeIncDecimalValue = IncMetricDecimalObj.metricToDecimal(grdIncSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = GradeIncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string GradeIncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(GradeIncDecimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = GradeIncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictGrdIncrement[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = grdIncSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(grdIncSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string IncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdIncSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = IncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Imperial Decimal
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Fraction

                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictGrdIncrement[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = Convert.ToString(grdIncrementSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                    FractionToDecimalConversion IncFractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal IncDecimalValue = IncFractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncrementSizevalue));
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = IncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(IncDecimalValue));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(decimalValue));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);


                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            //dictPomSize.Add(sizeInMeas, Convert.ToDouble(initialMeasurementIb.Value));

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int indexSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), sampleSizeInJSON);
                                                            double valueSampleSize = dictPomSize.Values.ElementAt(indexSampleSize);
                                                            int indexgrdSampleSize = Array.IndexOf(dictPomSize.Keys.ToArray(), grdSampleSize);
                                                            double valuegrdSampleSize = dictPomSize.Values.ElementAt(indexgrdSampleSize);
                                                            Dictionary<string, double> dictgrdInc = new Dictionary<string, double>();

                                                            if (indexSampleSize > indexgrdSampleSize)
                                                            {
                                                                #region left size Grd Inc
                                                                for (int g = indexgrdSampleSize + 1; g <= indexSampleSize; g++)
                                                                {
                                                                    string keyPreSampleSize = dictPomSize.Keys.ElementAt(g - 1);
                                                                    double valuePreSampleSize = dictPomSize.Values.ElementAt(g);
                                                                    double calNewValue = valuegrdSampleSize - valuePreSampleSize;
                                                                    dictPomSize[keyPreSampleSize] = calNewValue;
                                                                }

                                                                for (int le = indexSampleSize - 1; le >= 0; le--)
                                                                {
                                                                    string measIncKey = dictPomSize.Keys.ElementAt(le);
                                                                    double measIncValue = dictPomSize.Values.ElementAt(le);

                                                                    if (IncrementleftValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementLeftvalue = valuegrdSampleSize - valueSampleSize;
                                                                        IncrementleftValueFlag = 1;
                                                                    }
                                                                    else if (IncrementleftValueFlag == 1)
                                                                    {
                                                                        double doMinusMeasIncValue = dictPomSize.Values.ElementAt(le);
                                                                        calculatedIncrementLeftvalue = calculatedIncrementLeftvalue + doMinusMeasIncValue;
                                                                    }

                                                                    if (!string.IsNullOrEmpty(measIncKey))
                                                                    {
                                                                        dictgrdInc.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                    }
                                                                }
                                                                #endregion left size Grd Inc

                                                                #region right size Grd Inc
                                                                for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictPomSize.Count; ri++)
                                                                {
                                                                    string measIncKey = dictPomSize.Keys.ElementAt(ri);
                                                                    double measIncValue = dictPomSize.Values.ElementAt(ri);

                                                                    if (IncrementRightValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue - valuegrdSampleSize;
                                                                        IncrementRightValueFlag = 1;
                                                                    }
                                                                    else if (IncrementRightValueFlag == 1)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue + calculatedIncrementRightvalue;
                                                                    }

                                                                    if (!string.IsNullOrEmpty(measIncKey))
                                                                    {
                                                                        dictgrdInc.Add(measIncKey, calculatedIncrementRightvalue);
                                                                    }
                                                                }

                                                                #endregion right size Grd Inc
                                                            }
                                                            else if (indexSampleSize < indexgrdSampleSize)
                                                            {
                                                                #region left size Grd Inc
                                                                for (int g = indexgrdSampleSize; g > indexSampleSize; g--)
                                                                {
                                                                    string keyPreSampleSize = dictPomSize.Keys.ElementAt(g);
                                                                    double valuePreSampleSize = dictPomSize.Values.ElementAt(g - 1);
                                                                    double calNewValue = valuegrdSampleSize - valuePreSampleSize;
                                                                    dictPomSize[keyPreSampleSize] = calNewValue;
                                                                }


                                                                for (int le = indexSampleSize - 1; le >= 0; le--)
                                                                {
                                                                    string measIncKey = dictPomSize.Keys.ElementAt(le);
                                                                    double measIncValue = dictPomSize.Values.ElementAt(le);
                                                                    double doMinusMeasIncValue = dictPomSize.Values.ElementAt(le);
                                                                    if (IncrementleftValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementLeftvalue = measIncValue + valuegrdSampleSize;
                                                                        IncrementleftValueFlag = 1;
                                                                    }
                                                                    else if (IncrementleftValueFlag == 1)
                                                                    {
                                                                        calculatedIncrementLeftvalue = calculatedIncrementLeftvalue + doMinusMeasIncValue;
                                                                    }

                                                                    if (!string.IsNullOrEmpty(measIncKey))
                                                                    {
                                                                        dictgrdInc.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                    }
                                                                }
                                                                #endregion left size Grd Inc

                                                                #region right size Grd Inc
                                                                for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictPomSize.Count; ri++)
                                                                {
                                                                    string measIncKey = dictPomSize.Keys.ElementAt(ri);
                                                                    double measIncValue = dictPomSize.Values.ElementAt(ri);
                                                                    double doMinusMeasIncValue = dictPomSize.Values.ElementAt(ri - 1);
                                                                    if (IncrementRightValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue + valuegrdSampleSize;
                                                                        IncrementRightValueFlag = 1;
                                                                    }
                                                                    else if (IncrementRightValueFlag == 1)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue + calculatedIncrementRightvalue;
                                                                    }

                                                                    if (!string.IsNullOrEmpty(measIncKey))
                                                                    {
                                                                        dictgrdInc.Add(measIncKey, calculatedIncrementRightvalue);
                                                                    }
                                                                }

                                                                #endregion right size Grd Inc
                                                            }


                                                            #region  Grd Meas
                                                            for (int le = 0; le < dictgrdInc.Count; le++)
                                                            {
                                                                string measGrdKey = dictgrdInc.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdInc.Values.ElementAt(le);
                                                                calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeas.Add(measGrdKey, calculatedMeasLeftGrdvalue);
                                                                }
                                                            }
                                                            #endregion  Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Metric
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictgrdInc[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = grdIncrementSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    MetricToDecimalConversionClass IncMetricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string GradeIncDecimalValue = IncMetricDecimalObj.metricToDecimal(grdIncSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = GradeIncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string GradeIncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(GradeIncDecimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = GradeIncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = grdMeasSizevalue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                                    string decimalValue = metricDecimalObj.metricToDecimal(grdMeasSizevalueInDeciaml);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Metric
                                                                                }
                                                                                else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Decimal
                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    double grdIncrementSizevalue = dictgrdInc[sizeInMeas];
                                                                                    decimal grdIncSizevalueInDeciaml = Convert.ToDecimal(grdIncrementSizevalue);
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = grdIncSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(grdIncSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                                    DecimalToFractionConversion IncDecimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string IncFractionValue = IncDecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdIncSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = IncFractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    double grdMeasSizevalue = dictGrdMeas[sizeInMeas];
                                                                                    decimal grdMeasSizevalueInDeciaml = Convert.ToDecimal(grdMeasSizevalue);
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = grdMeasSizevalueInDeciaml
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(grdMeasSizevalueInDeciaml));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(grdMeasSizevalueInDeciaml), Convert.ToInt32(fractDenominator));
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = fractionValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);
                                                                                    #endregion Imperial Decimal
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Metric
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            //dictPomSize.Add(sizeInMeas, Convert.ToDouble(initialMeasurementIb.Value));

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            MetricToDecimalConversionClass MeasmetricDecimalObj = new MetricToDecimalConversionClass();
                                                                            string MeasdecimalValue = MeasmetricDecimalObj.metricToDecimal(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = MeasdecimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            DecimalToFractionConversion MeasdecimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string MeasfractionValue = MeasdecimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(MeasdecimalValue), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = MeasfractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);

                                                                            #endregion Metric
                                                                        }
                                                                        else if (measurementViewInJSON.ToUpper().Trim() == ImperialDeciamlEnumValue.ToString().ToUpper().Trim())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Deciaml
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                            string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(initialMeasurementIb.Value), Convert.ToInt32(fractDenominator));
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = fractionValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Deciaml
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                    }
                                                    else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())  /*Same measuremt view(Imperial Fraction) in Style Measurement(JSON) and grade rule Library*/
                                                    {
                                                        if (sampleSizeInJSON.ToUpper().Trim() == grdSampleSize.ToUpper().Trim())
                                                        {
                                                            #region left size Grd Inc
                                                            for (int le = indexForFractionFormat - 1; le >= 0; le--)
                                                            {
                                                                string measIncKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                double measIncValue = dictPomSizeForFraction.Values.ElementAt(le);

                                                                if (IncrementleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measIncValue + grdRuleSampleSizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementLeftvalueForFraction = fractionValue;
                                                                    IncrementleftValueFlag = 1;
                                                                }
                                                                else if (IncrementleftValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measIncValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementLeftvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrementForFraction.Add(measIncKey, calculatedIncrementLeftvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Inc

                                                            #region right size Grd Inc
                                                            for (int ri = indexForFractionFormat + 1; ri >= indexForFractionFormat && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measIncKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                double measIncValue = dictPomSizeForFraction.Values.ElementAt(ri);

                                                                if (IncrementRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measIncValue + grdRuleSampleSizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementRightvalueForFraction = fractionValue;
                                                                    IncrementRightValueFlag = 1;
                                                                }
                                                                else if (IncrementRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measIncValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedIncrementRightvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measIncKey))
                                                                {
                                                                    dictGrdIncrementForFraction.Add(measIncKey, calculatedIncrementRightvalueForFraction);
                                                                }
                                                            }

                                                            #endregion right size Grd Inc

                                                            #region left size Grd Meas
                                                            for (int le = indexForFractionFormat - 1; le >= 0; le--)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(le);

                                                                if (MeasleftValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                    MeasleftValueFlag = 1;
                                                                }
                                                                else if (MeasleftValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasleftGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedMeasleftGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion left size Grd Meas

                                                            #region right side Grd Meas
                                                            for (int ri = indexForFractionFormat + 1; ri >= indexForFractionFormat && ri < dictPomSizeForFraction.Count; ri++)
                                                            {
                                                                string measGrdKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                double measGrdValue = dictPomSizeForFraction.Values.ElementAt(ri);

                                                                if (MeasRightValueFlag == 0)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + samplesizeValue;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                    MeasRightValueFlag = 1;
                                                                }
                                                                else if (MeasRightValueFlag == 1)
                                                                {
                                                                    decimalValueForFraction = measGrdValue + decimalValueForFraction;
                                                                    DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                    string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValueForFraction), Convert.ToInt32(fractDenominator));
                                                                    calculatedMeasRightGrdvalueForFraction = fractionValue;
                                                                }

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForFraction.Add(measGrdKey, calculatedMeasRightGrdvalueForFraction);
                                                                }
                                                            }
                                                            #endregion right side Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                    subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                    List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                    #region Imperial Fraction

                                                                                    FieldValueInbound size = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "Size",
                                                                                        Value = sizeInMeas
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(size);

                                                                                    #region increment Value
                                                                                    string grdIncrementSizevalue = dictGrdIncrementForFraction[sizeInMeas];
                                                                                    string grdIncSizevalueInDeciaml = grdIncrementSizevalue;
                                                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncFraction",
                                                                                        Value = Convert.ToString(grdIncrementSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                    FractionToDecimalConversion IncFractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal IncDecimalValue = IncFractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncrementSizevalue));
                                                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncDecimal",
                                                                                        Value = IncDecimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                    DecimalToMetricConversionClass IncDecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string IncMetricValue = IncDecimalMeticObj.decimalToMetric(Convert.ToDecimal(IncDecimalValue));
                                                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeIncMetric",
                                                                                        Value = IncMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                    #endregion increment Value

                                                                                    #region measurement value
                                                                                    string grdMeasSizevalue = dictGrdMeasForFraction[sizeInMeas];
                                                                                    string grdMeasSizevalueInDeciaml = grdMeasSizevalue;
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string MeasMetricValue = decimalMeticObj.decimalToMetric(Convert.ToDecimal(decimalValue));
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = MeasMetricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion measurement value

                                                                                    subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                    lstNestedSubEntity.Add(subSubEntityObj);


                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                        else if (sampleSizeInJSON.ToUpper().Trim() != grdSampleSize.ToUpper().Trim()) /*sample size different*/
                                                        {
                                                            int indexSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), sampleSizeInJSON);
                                                            double valueSampleSize = dictPomSizeForFraction.Values.ElementAt(indexSampleSize);
                                                            int indexgrdSampleSize = Array.IndexOf(dictPomSizeForFraction.Keys.ToArray(), grdSampleSize);
                                                            double valuegrdSampleSize = dictPomSizeForFraction.Values.ElementAt(indexgrdSampleSize);
                                                            Dictionary<string, string> dictgrdInc = new Dictionary<string, string>();
                                                            Dictionary<string, double> dictgrdIncForFraction = new Dictionary<string, double>();

                                                            if (indexSampleSize > indexgrdSampleSize)
                                                            {
                                                                #region left size Grd Inc
                                                                for (int g = indexgrdSampleSize + 1; g <= indexSampleSize; g++)
                                                                {
                                                                    string keyPreSampleSize = dictPomSizeForFraction.Keys.ElementAt(g - 1);
                                                                    double valuePreSampleSize = dictPomSizeForFraction.Values.ElementAt(g);
                                                                    double calNewValue = valuegrdSampleSize - valuePreSampleSize;
                                                                    dictPomSizeForFraction[keyPreSampleSize] = calNewValue;
                                                                }

                                                                for (int le = indexSampleSize - 1; le >= 0; le--)
                                                                {
                                                                    string measIncKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                    double measIncValue = dictPomSizeForFraction.Values.ElementAt(le);

                                                                    if (IncrementleftValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementLeftvalue = valuegrdSampleSize - valueSampleSize;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                        IncrementleftValueFlag = 1;
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                    }
                                                                    else if (IncrementleftValueFlag == 1)
                                                                    {
                                                                        double doMinusMeasIncValue = dictPomSizeForFraction.Values.ElementAt(le);
                                                                        calculatedIncrementLeftvalue = calculatedIncrementLeftvalue + doMinusMeasIncValue;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                    }
                                                                }
                                                                #endregion left size Grd Inc

                                                                #region right size Grd Inc
                                                                for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictPomSizeForFraction.Count; ri++)
                                                                {
                                                                    string measIncKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                    double measIncValue = dictPomSizeForFraction.Values.ElementAt(ri);

                                                                    if (IncrementRightValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue - valuegrdSampleSize;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementRightvalue), Convert.ToInt32(fractDenominator));
                                                                        IncrementRightValueFlag = 1;
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementRightvalue);
                                                                    }
                                                                    else if (IncrementRightValueFlag == 1)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue + calculatedIncrementRightvalue;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementRightvalue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementRightvalue);
                                                                    }
                                                                }
                                                                #endregion right size Grd Inc
                                                            }
                                                            else if (indexSampleSize < indexgrdSampleSize)
                                                            {
                                                                #region left size Grd Inc
                                                                for (int g = indexgrdSampleSize; g > indexSampleSize; g--)
                                                                {
                                                                    string keyPreSampleSize = dictPomSizeForFraction.Keys.ElementAt(g);
                                                                    double valuePreSampleSize = dictPomSizeForFraction.Values.ElementAt(g - 1);
                                                                    double calNewValue = valuegrdSampleSize - valuePreSampleSize;
                                                                    dictPomSizeForFraction[keyPreSampleSize] = calNewValue;
                                                                }


                                                                for (int le = indexSampleSize - 1; le >= 0; le--)
                                                                {
                                                                    string measIncKey = dictPomSizeForFraction.Keys.ElementAt(le);
                                                                    double measIncValue = dictPomSizeForFraction.Values.ElementAt(le);
                                                                    double doMinusMeasIncValue = dictPomSizeForFraction.Values.ElementAt(le);
                                                                    if (IncrementleftValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementLeftvalue = measIncValue + valuegrdSampleSize;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                        IncrementleftValueFlag = 1;
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                    }
                                                                    else if (IncrementleftValueFlag == 1)
                                                                    {
                                                                        calculatedIncrementLeftvalue = calculatedIncrementLeftvalue + doMinusMeasIncValue;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementLeftvalue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementLeftvalue);
                                                                    }
                                                                }
                                                                #endregion left size Grd Inc

                                                                #region right size Grd Inc
                                                                for (int ri = indexSampleSize + 1; ri >= indexSampleSize && ri < dictPomSizeForFraction.Count; ri++)
                                                                {
                                                                    string measIncKey = dictPomSizeForFraction.Keys.ElementAt(ri);
                                                                    double measIncValue = dictPomSizeForFraction.Values.ElementAt(ri);
                                                                    double doMinusMeasIncValue = dictPomSizeForFraction.Values.ElementAt(ri - 1);
                                                                    if (IncrementRightValueFlag == 0)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue + valuegrdSampleSize;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementRightvalue), Convert.ToInt32(fractDenominator));
                                                                        IncrementRightValueFlag = 1;
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementRightvalue);
                                                                    }
                                                                    else if (IncrementRightValueFlag == 1)
                                                                    {
                                                                        calculatedIncrementRightvalue = measIncValue + calculatedIncrementRightvalue;
                                                                        DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                        string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedIncrementRightvalue), Convert.ToInt32(fractDenominator));
                                                                        dictgrdInc.Add(measIncKey, fractionValue);
                                                                        dictgrdIncForFraction.Add(measIncKey, calculatedIncrementRightvalue);
                                                                    }
                                                                }
                                                                #endregion right size Grd Inc
                                                            }
                                                            #region  Grd Meas
                                                            for (int le = 0; le < dictgrdIncForFraction.Count; le++)
                                                            {
                                                                string measGrdKey = dictgrdIncForFraction.Keys.ElementAt(le);
                                                                double measGrdValue = dictgrdIncForFraction.Values.ElementAt(le);
                                                                calculatedMeasLeftGrdvalue = measGrdValue + samplesizeValue;
                                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(calculatedMeasLeftGrdvalue), Convert.ToInt32(fractDenominator));

                                                                if (!string.IsNullOrEmpty(measGrdKey))
                                                                {
                                                                    dictGrdMeasForDiffSamplesizeForFraction.Add(measGrdKey, fractionValue);
                                                                }
                                                            }
                                                            #endregion Grd Meas

                                                            #region Mapping of Graded Increment & Measurement values
                                                            foreach (string sizeInMeas in sizeDict.Values)
                                                            {
                                                                if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                                                {
                                                                    //Changes by roshan for base on name size 
                                                                    //var sizeDataFromMapper = sizeMapper.GetByCode(sizeInMeas);
                                                                    var sizeDataFromMapper = sizeMapper.GetByName(sizeInMeas);
                                                                    if (sizeDataFromMapper != null)
                                                                    {
                                                                        int sizeId = sizeDataFromMapper.ID;

                                                                        var gradeSizeData = grdSizeData.Find(k => k.SizeId == sizeId);
                                                                        if (gradeSizeData != null)
                                                                        {
                                                                            int gradeRuleSizeID = gradeSizeData.Id;
                                                                            var pomsizeData = pomData.GradeRulePomSizes.Find(k => k.GradeRuleSizeId == gradeRuleSizeID);

                                                                            if (pomsizeData != null)
                                                                            {
                                                                                SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                                subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                                List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                                FieldValueInbound size = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "Size",
                                                                                    Value = sizeInMeas
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(size);

                                                                                #region Increment Value
                                                                                string grdIncSizevalue = dictgrdInc[sizeInMeas];
                                                                                string grdIncSizevalueInFraction = grdIncSizevalue;
                                                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncFraction",
                                                                                    Value = grdIncSizevalueInFraction
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                                FractionToDecimalConversion IncfractToDecimalObj = new FractionToDecimalConversion();
                                                                                decimal IncdecimalValue = IncfractToDecimalObj.fractionToDecimal(Convert.ToString(grdIncSizevalueInFraction));
                                                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncDecimal",
                                                                                    Value = IncdecimalValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                                DecimalToMetricConversionClass IncdecimalMeticObj = new DecimalToMetricConversionClass();
                                                                                string IncmetricValue = IncdecimalMeticObj.decimalToMetric(IncdecimalValue);
                                                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                                {
                                                                                    FieldName = "GradeIncMetric",
                                                                                    Value = IncmetricValue
                                                                                };
                                                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                                #endregion Increment Value

                                                                                #region Measurement Value
                                                                                string grdMeasSizevalue = dictGrdMeasForDiffSamplesizeForFraction[sizeInMeas];
                                                                                string grdMeasSizevalueInDeciaml = grdMeasSizevalue;

                                                                                if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                                {
                                                                                    #region Imperial Fraction
                                                                                    FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasFraction",
                                                                                        Value = Convert.ToString(grdMeasSizevalue)
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(grdMeasSizevalue));
                                                                                    FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasDecimal",
                                                                                        Value = decimalValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                                    FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                                    {
                                                                                        FieldName = "GradeMeasMetric",
                                                                                        Value = metricValue
                                                                                    };
                                                                                    lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                                    #endregion Imperial Fraction
                                                                                }
                                                                                #endregion Measurement Value

                                                                                subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                                lstNestedSubEntity.Add(subSubEntityObj);
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper())
                                                                {
                                                                    if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                                                    {
                                                                        if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToString().ToUpper())
                                                                        {
                                                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                                                            #region Imperial Fraction
                                                                            FieldValueInbound size = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "Size",
                                                                                Value = sizeInMeas
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(size);

                                                                            #region Increment Value
                                                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                                                            FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                                            decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(initialMeasurementIb.Value));
                                                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);

                                                                            DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                                            string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeIncMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                                            #endregion Increment Value

                                                                            #region Measurement Value
                                                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasFraction",
                                                                                Value = initialMeasurementIb.Value
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasDecimal",
                                                                                Value = decimalValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                                                            {
                                                                                FieldName = "GradeMeasMetric",
                                                                                Value = metricValue
                                                                            };
                                                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                                                            #endregion Measurement Value

                                                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                                                            lstNestedSubEntity.Add(subSubEntityObj);
                                                                            #endregion Imperial Fraction

                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            #endregion Mapping of Graded Increment & Measurement values
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Grade Rule name is invalid or blank." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        SubEntityObj.SubEntities = lstNestedSubEntity;
                                        lstStyleMeasSubEntity.Add(SubEntityObj);
                                    }

                                }
                            }
                            #endregion IfGradeRulePresent
                            #region If GradeRule and Size both not Present
                            else if (gradeRuleDatas == null && string.IsNullOrEmpty(sizesData))
                            {
                                SubEntitiesInbound SubEntityObj = new SubEntitiesInbound();
                                List<SubEntitiesInbound> lstNestedSubEntity = new List<SubEntitiesInbound>();
                                FieldValueInbound currentPomCode = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomCode");
                                FieldValueInbound currentPomName = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomName");
                                var gradeSizeData = sampleSizeInJSON;
                                Dictionary<string, double> dictPomSizeForMeas = new Dictionary<string, double>();
                                Dictionary<string, double> dictPomSizeForDecimal = new Dictionary<string, double>();
                                Dictionary<string, string> dictPomSizeForFraction = new Dictionary<string, string>();

                                foreach (string sizeInMeas in sizeDictSequence.Select(x => x.Value).ToList())
                                {
                                    if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper())
                                    {
                                        if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                        {
                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                            #region Metric
                                            FieldValueInbound size = new FieldValueInbound()
                                            {
                                                FieldName = "Size",
                                                Value = sizeInMeas
                                            };
                                            lstStyleMeasPomSizesFields.Add(size);

                                            #region Increment Value
                                            var InitialMeas = styleMeasurementPom.FieldValues.Where(x => x.FieldName == "Initial Measurement").Select(x => x.Value).ToString();

                                            double GradeIncDecimalValue = Convert.ToDouble(initdecimal);
                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasDecimal",
                                                Value = GradeIncDecimalValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                            string GradeIncFractionValue = initfraction.ToString();
                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasFraction",
                                                Value = GradeIncFractionValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                            double GradeIncMetricValue = Convert.ToDouble(initmetric);
                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasMetric",
                                                Value = GradeIncMetricValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                            #endregion Increment Value

                                            #region Measurement Value
                                            var pomcode = currentPomCode.Value.ToString();
                                            #region Metric/Decimal/Fraction
                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncMetric",
                                                Value = 0
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncDecimal",
                                                Value = 0
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);
                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncFraction",
                                                Value = 0
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                            #endregion Metric/Decimal/Fraction
                                            #endregion Measurement Value
                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                            lstNestedSubEntity.Add(subSubEntityObj);
                                            #endregion Metric
                                        }
                                    }
                                    else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper() && sizeInMeas.ToUpper() == gradeSizeData.ToUpper())
                                    {
                                        if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                        {
                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                            #region Metric
                                            FieldValueInbound size = new FieldValueInbound()
                                            {
                                                FieldName = "Size",
                                                Value = sizeInMeas
                                            };
                                            lstStyleMeasPomSizesFields.Add(size);

                                            #region Increment Value
                                            var InitialMeas = styleMeasurementPom.FieldValues.Where(x => x.FieldName == "Initial Measurement").Select(x => x.Value).ToString();

                                            double GradeIncDecimalValue = Convert.ToDouble(initdecimal);
                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasDecimal",
                                                Value = GradeIncDecimalValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                            string GradeIncFractionValue = initfraction.ToString();
                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasFraction",
                                                Value = GradeIncFractionValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                            double GradeIncMetricValue = Convert.ToDouble(initmetric);
                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasMetric",
                                                Value = GradeIncMetricValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                            #endregion Increment Value

                                            #region Measurement Value

                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncMetric",
                                                Value = GradeIncMetricValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncDecimal",
                                                Value = GradeIncDecimalValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);
                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncFraction",
                                                Value = GradeIncFractionValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                            #endregion Measurement Value

                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                            lstNestedSubEntity.Add(subSubEntityObj);

                                            #endregion Metric
                                        }
                                    }
                                    SubEntityObj.SubEntities = lstNestedSubEntity;
                                }
                                if (SubEntityObj.SubEntities.Count > 0)
                                {
                                    lstStyleMeasSubEntity.Add(SubEntityObj);
                                    //styleMeasObj.SubEntities = lstStyleMeasSubEntity;
                                }
                            }
                            #endregion If GradeRule and Size both not Present
                            else
                            {
                                SubEntitiesInbound SubEntityObj = new SubEntitiesInbound();
                                List<SubEntitiesInbound> lstNestedSubEntity = new List<SubEntitiesInbound>();
                                FieldValueInbound currentPomCode = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomCode");
                                FieldValueInbound currentPomName = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "PomName");
                                FieldValueInbound currentDescription = styleMeasurementPom.FieldValues.Find(p => p.FieldName == "Description");
                                var gradeSizeData = styleMeasurementPom.FieldValues.Where(k => k.FieldName == "Sizes").Select(x => x.Value).FirstOrDefault().ToString();
                                Dictionary<string, double> dictPomSizeForMeas = new Dictionary<string, double>();
                                Dictionary<string, double> dictPomSizeForDecimal = new Dictionary<string, double>();
                                Dictionary<string, string> dictPomSizeForFraction = new Dictionary<string, string>();

                                foreach (string sizeInMeas in sizeDictSequence.Select(x=>x.Value).ToList())
                                {
                                    if (sizeInMeas.ToUpper() != sampleSizeInJSON.ToUpper() && sizeInMeas.ToUpper() == gradeSizeData.ToUpper())
                                    {
                                        if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                        {
                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                            #region Metric
                                            FieldValueInbound size = new FieldValueInbound()
                                            {
                                                FieldName = "Size",
                                                Value = sizeInMeas
                                            };
                                            lstStyleMeasPomSizesFields.Add(size);

                                            #region Increment Value
                                            var InitialMeas = styleMeasurementPom.FieldValues.Where(x => x.FieldName == "Initial Measurement").Select(x => x.Value).ToString();

                                            double GradeIncDecimalValue = Convert.ToDouble(initdecimal);
                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasDecimal",
                                                Value = GradeIncDecimalValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                            string GradeIncFractionValue = initfraction.ToString();
                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasFraction",
                                                Value = GradeIncFractionValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                            double GradeIncMetricValue = Convert.ToDouble(initmetric);
                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasMetric",
                                                Value = GradeIncMetricValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                            #endregion Increment Value

                                            #region Measurement Value
                                            var pomcode = currentPomCode.Value.ToString().ToUpper();
                                            var pomname= currentPomName.Value.ToString().ToUpper();
                                            var desc = currentDescription.Value.ToString().ToUpper();
                                            #region Metric
                                            if (measurementViewInJSON.ToUpper() == EnumCollections.MeasurementView.Metric.ToString().ToUpper())
                                            {
                                                var metricvalue = InitMeasureval.Where(x => x.Key == pomcode+"-"+ pomname+"-"+ desc + ";" + sizeInMeas).Select(x => x.Value).FirstOrDefault();
                                                double GradeIncMetricvalue = Convert.ToDouble(metricvalue);
                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "GradeIncMetric",
                                                    Value = GradeIncMetricvalue
                                                };
                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                MetricToDecimalConversionClass metricDecimalObj = new MetricToDecimalConversionClass();
                                                string decimalValue = metricDecimalObj.metricToDecimal(Convert.ToDecimal(GradeIncMetricvalue));
                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "GradeIncDecimal",
                                                    Value = decimalValue
                                                };
                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);
                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "GradeIncFraction",
                                                    Value = fractionValue
                                                };
                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                            }
                                            #endregion Metric
                                            #region Decimal
                                            else if (measurementViewInJSON.ToUpper() == ImperialDeciamlEnumValue.ToUpper())
                                            {
                                                var decimalValue = InitMeasureval.Where(x => x.Key == pomcode + "-" + pomname +"-"+desc+ ";" + sizeInMeas).Select(x => x.Value).FirstOrDefault();
                                                FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                {
                                                    FieldName = "GradeIncDecimal",
                                                    Value = decimalValue
                                                };
                                                lstStyleMeasPomSizesFields.Add(GradeIncDecimal);
                                                DecimalToMetricConversionClass decimaltoMetricObj = new DecimalToMetricConversionClass();
                                                string metricValue = decimaltoMetricObj.decimalToMetric(Convert.ToDecimal(decimalValue));
                                                FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                {
                                                    FieldName = "GradeIncMetric",
                                                    Value = metricValue
                                                };
                                                lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                DecimalToFractionConversion decimaltoFractionObj = new DecimalToFractionConversion();
                                                string fractionValue = decimaltoFractionObj.decimalToFraction64(Convert.ToDecimal(decimalValue), Convert.ToInt32(fractDenominator));
                                                FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                {
                                                    FieldName = "GradeIncFraction",
                                                    Value = fractionValue
                                                };
                                                lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                            }
                                            #endregion Decimal
                                            #region Fraction
                                            else if (measurementViewInJSON.ToUpper() == ImperialFractionEnumValue.ToUpper())
                                            {
                                                var fractValue = InitMeasureval.Where(x => x.Key == pomcode + "-" + pomname +"-"+ desc + ";" + sizeInMeas).Select(x => x.Value).FirstOrDefault();
                                                FractionValueValidation validationObj = new FractionValueValidation();
                                                string val = validationObj.fractionValueCheck(Convert.ToString(fractValue));
                                                if (val == "ValidFractionValue")
                                                {
                                                    FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                                    {
                                                        FieldName = "GradeIncFraction",
                                                        Value = fractValue
                                                    };
                                                    lstStyleMeasPomSizesFields.Add(GradeIncFraction);
                                                    FractionToDecimalConversion fractToDecimalObj = new FractionToDecimalConversion();
                                                    decimal decimalValue = fractToDecimalObj.fractionToDecimal(Convert.ToString(fractValue));
                                                    FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                                    {
                                                        FieldName = "GradeIncDecimal",
                                                        Value = decimalValue
                                                    };
                                                    lstStyleMeasPomSizesFields.Add(GradeIncDecimal);
                                                    DecimalToMetricConversionClass decimalMeticObj = new DecimalToMetricConversionClass();
                                                    string metricValue = decimalMeticObj.decimalToMetric(decimalValue);
                                                    FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                                    {
                                                        FieldName = "GradeIncMetric",
                                                        Value = metricValue
                                                    };
                                                    lstStyleMeasPomSizesFields.Add(GradeIncMetric);
                                                }
                                                else if (val == "InvalidFractionValue")
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Initial Measurement value should be fraction)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                            }
                                            #endregion Fraction
                                            #endregion Measurement Value
                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                            lstNestedSubEntity.Add(subSubEntityObj);
                                            #endregion Metric
                                        }
                                    }
                                    else if (sizeInMeas.ToUpper() == sampleSizeInJSON.ToUpper() && sizeInMeas.ToUpper() == gradeSizeData.ToUpper())
                                    {
                                        if (initialMeasurementIb != null && !string.IsNullOrEmpty(Convert.ToString(initialMeasurementIb.Value)))
                                        {
                                            SubEntitiesInbound subSubEntityObj = new SubEntitiesInbound();
                                            subSubEntityObj.SubEntity = "StyleMeasurementPomSizes";
                                            List<FieldValueInbound> lstStyleMeasPomSizesFields = new List<FieldValueInbound>();

                                            #region Metric
                                            FieldValueInbound size = new FieldValueInbound()
                                            {
                                                FieldName = "Size",
                                                Value = sizeInMeas
                                            };
                                            lstStyleMeasPomSizesFields.Add(size);

                                            #region Increment Value
                                            var InitialMeas = styleMeasurementPom.FieldValues.Where(x => x.FieldName == "Initial Measurement").Select(x => x.Value).ToString();

                                            double GradeIncDecimalValue = Convert.ToDouble(initdecimal);
                                            FieldValueInbound GradeMeasDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasDecimal",
                                                Value = GradeIncDecimalValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasDecimal);

                                            string GradeIncFractionValue = initfraction.ToString();
                                            FieldValueInbound GradeMeasFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasFraction",
                                                Value = GradeIncFractionValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasFraction);

                                            double GradeIncMetricValue = Convert.ToDouble(initmetric);
                                            FieldValueInbound GradeMeasMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeMeasMetric",
                                                Value = GradeIncMetricValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeMeasMetric);
                                            #endregion Increment Value

                                            #region Measurement Value

                                            FieldValueInbound GradeIncMetric = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncMetric",
                                                Value = GradeIncMetricValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncMetric);

                                            FieldValueInbound GradeIncDecimal = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncDecimal",
                                                Value = GradeIncDecimalValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncDecimal);
                                            FieldValueInbound GradeIncFraction = new FieldValueInbound()
                                            {
                                                FieldName = "GradeIncFraction",
                                                Value = GradeIncFractionValue
                                            };
                                            lstStyleMeasPomSizesFields.Add(GradeIncFraction);

                                            #endregion Measurement Value

                                            subSubEntityObj.FieldValues = lstStyleMeasPomSizesFields;
                                            lstNestedSubEntity.Add(subSubEntityObj);

                                            #endregion Metric
                                        }
                                    }
                                    SubEntityObj.SubEntities = lstNestedSubEntity;
                                }
                                if (SubEntityObj.SubEntities.Count > 0)
                                {
                                    lstStyleMeasSubEntity.Add(SubEntityObj);
                                    //styleMeasObj.SubEntities = lstStyleMeasSubEntity;
                                }
                            }
                            styleMeasObj.SubEntities = lstStyleMeasSubEntity;
                            #endregion subentity

                        }
                        lstStyleMeasurement.Add(styleMeasObj);
                    }
                    
                    if (logflag == 0)
                    {
                        return lstStyleMeasurement;
                    }
                    else if (logflag == 1)
                    {
                        return new List<StyleMeasurementJSON>();
                    }
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "Error: While saving some Measurement information (Pom Code,Pom Name,Description and Sizes having Duplicates). " + " " + " OR  "+ex.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
            }
            return new List<StyleMeasurementJSON>();
        }


    }

    public static class EnumExtensionMethods
    {
        public static string GetEnumDescription(this Enum enumValue)
        {
            var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());

            var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

            return descriptionAttributes.Length > 0 ? descriptionAttributes[0].Description : enumValue.ToString();
        }
    }
}
