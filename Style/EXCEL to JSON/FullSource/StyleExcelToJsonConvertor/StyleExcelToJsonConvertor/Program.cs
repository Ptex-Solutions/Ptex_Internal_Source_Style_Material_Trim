using ExcelDataReader;
using Newtonsoft.Json;
using StyleExcelToJsonConvertor.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Interop.Excel;
using _excel = Microsoft.Office.Interop.Excel;
using static System.Net.Mime.MediaTypeNames;

namespace StyleExcelToJsonConvertor
{
    class Program
    {
        static void Main(string[] args)
        {
            string inFilePath = System.Configuration.ConfigurationManager.AppSettings["LocalSourceFolder"].ToString();
            string outFilePath = System.Configuration.ConfigurationManager.AppSettings["JsonFolder"].ToString();
            string LocalSuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalSuccessfulFolder"].ToString();
            string LocalUnsuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnsuccessfulFolder"].ToString();
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            List<string> fileextension = System.Configuration.ConfigurationManager.AppSettings["FileExtension"].Split(',').ToList();
            createjsonfile(inFilePath, outFilePath, LogFile, fileextension, LocalSuccessfulFolder, LocalUnsuccessfulFolder);
        }
        public static string ReplaceSpecChar(string value)
        {
            string specialChar = @"\";
            value = value.Replace('\"', '\"');
            value = value.Replace(Convert.ToChar(specialChar), '\\');
            return value;
        }
        public static string createjsonfile(string inputFile, string outputFile, string LogFile, List<string> fileextension, string LocalSuccessfulFolder, string LocalUnsuccessfulFolder)
        {
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string primarykey;
            string secondprimarykey;
            string expression1;
            string expression2;
            string expression3;
            string expression4;
            string expression5;
            string expression6;
            string expression8;
            string expression9;
            string expression10;
            string expression11;
            string expression12;
            string expression13;
            string expression14;
            string expression15;
            string expression16;
            string expression17;
            string expression18;
            string expression19;
            string errorMsg = "Error: Json file not created for Style Number ";

            string workingDirectory = Environment.CurrentDirectory;

            // This will get the current PROJECT directory debug and deployment folders
            string ExcelToJsonFieldslistfile = Path.Combine((workingDirectory), @"Scripts\ExcelToJsonFieldslist.json");

            // actual project folder
            //string ExcelToJsonFieldslistfile = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName, @"Scripts\ExcelToJsonFieldslist.json");
            string contents = File.ReadAllText(ExcelToJsonFieldslistfile);
            ScriptClasses.Styleworkbook fieldslisting = JsonConvert.DeserializeObject<ScriptClasses.Styleworkbook>(contents);


            foreach (string file in Directory.EnumerateFiles(inputFile, "*.*"))
            {
                int excelfilestatus = 0;
                var sheetName = System.IO.Path.GetFileName(file);

                try
                {
                    var lstExtension = fileextension.Distinct().ToList();
                    var str = sheetName.Split('.');
                    string excelworkbookname = str[0];
                    string ext = str[1];
                    string extName = "*." + str[1];

                    if (lstExtension.Contains(extName))
                    {
                        #region adding excel data in dictionary for field type n json name
                        //Dictionary<int, string> dic_Zero = new Dictionary<int, string>();
                        Dictionary<int, string> dic_first = new Dictionary<int, string>();
                        Dictionary<int, string> dic_Second = new Dictionary<int, string>();
                        Dictionary<int, string> dic_third = new Dictionary<int, string>();
                        Dictionary<int, string> dic_four = new Dictionary<int, string>();
                        Dictionary<int, string> dic_five = new Dictionary<int, string>();
                        Dictionary<int, string> dic_six = new Dictionary<int, string>();
                        Dictionary<int, string> dic_seven = new Dictionary<int, string>();
                        Dictionary<int, string> dic_eight = new Dictionary<int, string>();
                        Dictionary<int, string> dic_nine = new Dictionary<int, string>();
                        Dictionary<int, string> dic_ten = new Dictionary<int, string>();
                        Dictionary<int, string> dic_eleven = new Dictionary<int, string>();
                        Dictionary<int, string> dic_twelve = new Dictionary<int, string>();
                        Dictionary<int, string> dic_thirteen = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fourteen = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fifteen = new Dictionary<int, string>();
                        Dictionary<int, string> dic_sixteen = new Dictionary<int, string>();
                        Dictionary<int, string> dic_seventeen = new Dictionary<int, string>();
                        Dictionary<int, string> dic_eightteen = new Dictionary<int, string>();//SampleMaininfo
                        Dictionary<int, string> dic_nineteen = new Dictionary<int, string>();//SampleMainmeas
                        Dictionary<int, string> dic_twenty = new Dictionary<int, string>();//SampleComments
                        Dictionary<int, string> dic_twentyone= new Dictionary<int, string>();//Sample Request Main Info
                        Dictionary<int, string> dic_twentytwo= new Dictionary<int, string>();//Sample Request Detail


                        //Dictionary<int, string> dic_ZeroFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_firstFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_SecondFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_thirdFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fourFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fiveFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_sixFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_sevenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_eightFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_nineFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_tenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_elevenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_twelveFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_thirteenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fourteenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fifteenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_sixteenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_seventeenFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_eightteenFieldtype = new Dictionary<int, string>();//SampleMaininfo
                        Dictionary<int, string> dic_nineteenFieldtype = new Dictionary<int, string>();//SampleMainmeas
                        Dictionary<int, string> dic_twentyFieldtype = new Dictionary<int, string>();//SampleComments
                        Dictionary<int, string> dic_twentyoneFieldtype = new Dictionary<int, string>();//Sample Request Main Info
                        Dictionary<int, string> dic_twentytwoFieldtype = new Dictionary<int, string>();//Sample Request Detail

                        foreach (var overviewfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "overview" && p.sheet == "1"))
                        {
                            dic_first.Add(overviewfieldslisting.colpostion, overviewfieldslisting.jsonfieldName);
                            dic_firstFieldtype.Add(overviewfieldslisting.colpostion, overviewfieldslisting.fieldtype);
                        }

                        foreach (var charfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Characteristics" && p.sheet == "2"))
                        {
                            dic_Second.Add(charfieldslisting.colpostion, charfieldslisting.jsonfieldName);
                            dic_SecondFieldtype.Add(charfieldslisting.colpostion, charfieldslisting.fieldtype);
                        }

                        foreach (var supplierfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Supplier" && p.sheet == "3"))
                        {
                            dic_third.Add(supplierfieldslisting.colpostion, supplierfieldslisting.jsonfieldName);
                            dic_thirdFieldtype.Add(supplierfieldslisting.colpostion, supplierfieldslisting.fieldtype);
                        }

                        foreach (var extendedfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Extended" && p.sheet == "4"))
                        {
                            dic_four.Add(extendedfieldslisting.colpostion, extendedfieldslisting.jsonfieldName);
                            dic_fourFieldtype.Add(extendedfieldslisting.colpostion, extendedfieldslisting.fieldtype);
                        }

                        foreach (var overview2fieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Overview2" && p.sheet == "5"))
                        {
                            dic_five.Add(overview2fieldslisting.colpostion, overview2fieldslisting.jsonfieldName);
                            dic_fiveFieldtype.Add(overview2fieldslisting.colpostion, overview2fieldslisting.fieldtype);
                        }

                        foreach (var Colorwayfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Colorway" && p.sheet == "6"))
                        {
                            dic_six.Add(Colorwayfieldslisting.colpostion, Colorwayfieldslisting.jsonfieldName);
                            dic_sixFieldtype.Add(Colorwayfieldslisting.colpostion, Colorwayfieldslisting.fieldtype);
                        }

                        foreach (var SizeRangesfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "SizeRanges" && p.sheet == "7"))
                        {
                            dic_seven.Add(SizeRangesfieldslisting.colpostion, SizeRangesfieldslisting.jsonfieldName);
                            dic_sevenFieldtype.Add(SizeRangesfieldslisting.colpostion, SizeRangesfieldslisting.fieldtype);
                        }

                        foreach (var MeasMainInfofieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Meas Main Info" && p.sheet == "8"))
                        {
                            dic_eight.Add(MeasMainInfofieldslisting.colpostion, MeasMainInfofieldslisting.jsonfieldName);
                            dic_eightFieldtype.Add(MeasMainInfofieldslisting.colpostion, MeasMainInfofieldslisting.fieldtype);
                        }

                        foreach (var MeasSummaryfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Meas Summary" && p.sheet == "9"))
                        {
                            dic_nine.Add(MeasSummaryfieldslisting.colpostion, MeasSummaryfieldslisting.jsonfieldName);
                            dic_nineFieldtype.Add(MeasSummaryfieldslisting.colpostion, MeasSummaryfieldslisting.fieldtype);
                        }

                        foreach (var BOMMainInfofieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "BOM-Main Info" && p.sheet == "13"))
                        {
                            dic_ten.Add(BOMMainInfofieldslisting.colpostion, BOMMainInfofieldslisting.jsonfieldName);
                            dic_tenFieldtype.Add(BOMMainInfofieldslisting.colpostion, BOMMainInfofieldslisting.fieldtype);
                        }

                        foreach (var BOMLinesfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "BOM-Lines" && p.sheet == "14"))
                        {
                            dic_eleven.Add(BOMLinesfieldslisting.colpostion, BOMLinesfieldslisting.jsonfieldName);
                            dic_elevenFieldtype.Add(BOMLinesfieldslisting.colpostion, BOMLinesfieldslisting.fieldtype);
                        }

                        foreach (var CareLblOtherInfofieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Care-Lbl Other Info" && p.sheet == "15"))
                        {
                            dic_twelve.Add(CareLblOtherInfofieldslisting.colpostion, CareLblOtherInfofieldslisting.jsonfieldName);
                            dic_twelveFieldtype.Add(CareLblOtherInfofieldslisting.colpostion, CareLblOtherInfofieldslisting.fieldtype);
                        }

                        foreach (var CareSymbolsfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Care-Symbols" && p.sheet == "16"))
                        {
                            dic_thirteen.Add(CareSymbolsfieldslisting.colpostion, CareSymbolsfieldslisting.jsonfieldName);
                            dic_thirteenFieldtype.Add(CareSymbolsfieldslisting.colpostion, CareSymbolsfieldslisting.fieldtype);
                        }

                        foreach (var CareInstructionsfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Care-Instructions" && p.sheet == "17"))
                        {
                            dic_fourteen.Add(CareInstructionsfieldslisting.colpostion, CareInstructionsfieldslisting.jsonfieldName);
                            dic_fourteenFieldtype.Add(CareInstructionsfieldslisting.colpostion, CareInstructionsfieldslisting.fieldtype);
                        }

                        foreach (var CareCompositionfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Care-Composition" && p.sheet == "18"))
                        {
                            dic_fifteen.Add(CareCompositionfieldslisting.colpostion, CareCompositionfieldslisting.jsonfieldName);
                            dic_fifteenFieldtype.Add(CareCompositionfieldslisting.colpostion, CareCompositionfieldslisting.fieldtype);
                        }

                        foreach (var CostingMainInfofieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Costing-Main Info" && p.sheet == "19"))
                        {
                            dic_sixteen.Add(CostingMainInfofieldslisting.colpostion, CostingMainInfofieldslisting.jsonfieldName);
                            dic_sixteenFieldtype.Add(CostingMainInfofieldslisting.colpostion, CostingMainInfofieldslisting.fieldtype);
                        }

                        foreach (var CostingSupplierfieldslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Costing-Supplier" && p.sheet == "20"))
                        {
                            dic_seventeen.Add(CostingSupplierfieldslisting.colpostion, CostingSupplierfieldslisting.jsonfieldName);
                            dic_seventeenFieldtype.Add(CostingSupplierfieldslisting.colpostion, CostingSupplierfieldslisting.fieldtype);
                        }
                        foreach (var SampleMaininfolisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Sample Main Info" && p.sheet == "10"))
                        {
                            dic_eightteen.Add(SampleMaininfolisting.colpostion, SampleMaininfolisting.jsonfieldName);
                            dic_eightteenFieldtype.Add(SampleMaininfolisting.colpostion, SampleMaininfolisting.fieldtype);
                        }
                        foreach (var SampleMeaslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Sample Meas" && p.sheet == "11"))
                        {
                            dic_nineteen.Add(SampleMeaslisting.colpostion, SampleMeaslisting.jsonfieldName);
                            dic_nineteenFieldtype.Add(SampleMeaslisting.colpostion, SampleMeaslisting.fieldtype);
                        }
                        foreach (var SampleCommentslisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Sample Comments" && p.sheet == "12"))
                        {
                            dic_twenty.Add(SampleCommentslisting.colpostion, SampleCommentslisting.jsonfieldName);
                            dic_twentyFieldtype.Add(SampleCommentslisting.colpostion, SampleCommentslisting.fieldtype);
                        }
                        foreach (var SampleReqMainlisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Sample Request Main Info" && p.sheet == "21"))
                        {
                            dic_twentyone.Add(SampleReqMainlisting.colpostion, SampleReqMainlisting.jsonfieldName);
                            dic_twentyoneFieldtype.Add(SampleReqMainlisting.colpostion, SampleReqMainlisting.fieldtype);
                        }
                        foreach (var SampleReqDetaillisting in fieldslisting.Style.fieldslist.Where(p => p.jsonsection == "Sample Request Detail" && p.sheet == "22"))
                        {
                            dic_twentytwo.Add(SampleReqDetaillisting.colpostion, SampleReqDetaillisting.jsonfieldName);
                            dic_twentytwoFieldtype.Add(SampleReqDetaillisting.colpostion, SampleReqDetaillisting.fieldtype);
                        }
                        #endregion 

                        int Excelfilerowno = 1;
                        int flagname = 0;
                        int logflag = 0;
                        int charexcel = 1;
                        int supplierexcel = 1;
                        int overview2 = 1;
                        int coloryexcel = 1;
                        int sizeexcelrow = 1;
                        string sizeRangeInMeasurement = "";
                        string sampleSizeInMeasurement = "";
                        string gradeRuleFormatnMeasurement = "";
                        string fractionDenominatorInMeasurement = "";
                        string measurementViewInMeasurement = "";
                        int bomexcelrow = 1;
                        int Stylebomexistflag = 0;
                        int costexcelrow = 0;

                        int Stylebomexist = 0;
                        int flagStopExecution = 0;
                        int flagStopSizeExecution = 0;
                        string ExcelColumnName;
                        string JsonFieldName;
                        string fieldtype;
                        string value;

                        using (var stream = File.Open(file, FileMode.Open, FileAccess.Read))
                        {
                            IExcelDataReader reader;
                            reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream);

                            var conf = new ExcelDataSetConfiguration
                            {
                                ConfigureDataTable = _ => new ExcelDataTableConfiguration
                                {
                                    UseHeaderRow = true
                                }
                            };
                            var dataSet = reader.AsDataSet(conf);

                            #region validation for in sheet seq (cannot change sheet seq)
                            // Now you can get data from each sheet by its index or its "name"

                            var overview = dataSet.Tables[0].ToString();
                            if (overview == "Overview")
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var characteristics = dataSet.Tables[1].ToString();
                            if (characteristics == "Characteristics" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var supplier = dataSet.Tables[2].ToString();
                            if (supplier == "Supplier" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var extended = dataSet.Tables[3].ToString();
                            if (extended == "Extended Fields" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var styleoverview2 = dataSet.Tables[4].ToString();
                            if (styleoverview2 == "Overview2" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var Colorway = dataSet.Tables[5].ToString();
                            if (Colorway == "Colorway" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var SizeRanges = dataSet.Tables[6].ToString();
                            if (SizeRanges == "SizeRanges" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var MeasurementMainInfo = dataSet.Tables[7].ToString();
                            if (MeasurementMainInfo == "Meas Main Info" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var MeasurementSummary = dataSet.Tables[8].ToString();
                            if (MeasurementSummary == "Meas Summary" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }
                            var SampleMainInfo = dataSet.Tables[09].ToString();
                            if (SampleMainInfo == "Sample Main Info" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }
                            var SampleMeasInfo = dataSet.Tables[10].ToString();
                            if (SampleMeasInfo == "Sample Meas" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }
                            var SampleCommentsInfo = dataSet.Tables[11].ToString();
                            if (SampleCommentsInfo == "Sample Comments" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }
                            var BOMMainInfo = dataSet.Tables[12].ToString();
                            if (BOMMainInfo == "BOM-Main Info" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var BOMLines = dataSet.Tables[13].ToString();
                            if (BOMLines == "BOM-Lines" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var CareLblOtherInfo = dataSet.Tables[14].ToString();
                            if (CareLblOtherInfo == "Care-Lbl Other Info" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var CareSymbols = dataSet.Tables[15].ToString();
                            if (CareSymbols == "Care-Symbols" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var CareInstructions = dataSet.Tables[16].ToString();
                            if (CareInstructions == "Care-Instructions" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var CareComposition = dataSet.Tables[17].ToString();
                            if (CareComposition == "Care-Composition" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var CostingMainInfo = dataSet.Tables[18].ToString();
                            if (CostingMainInfo == "Costing-Main Info" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var CostingSupplier = dataSet.Tables[19].ToString();
                            if (CostingSupplier == "Costing-Supplier" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var SampReqMain = dataSet.Tables[20].ToString();
                            if (SampReqMain == "Sample Request Main Info" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }

                            var SampReqDetails = dataSet.Tables[21].ToString();
                            if (SampReqDetails == "Sample Request Detail" && flagname == 0)
                            {
                                flagname = 0;
                            }
                            else
                            {
                                flagname = 1;
                            }
                            #endregion

                            #region Sheet data adding in DataTable 

                            //var sheets = dataSet.Tables.Cast<System.Data.DataTable>().ToDictionary(t => t.TableName, t => t);
                            ////var overview = sheets["Overview"];
                            ////DataTable characteristics = sheets["Characteristics"];
                            ////DataTable supplier = sheets["Supplier"];
                            ////DataTable extendedFields = sheets["Extended Fields"];
                            ////DataTable overview2 = sheets["Overview2"];
                            ////DataTable colorway = sheets["Colorway"];
                            ////DataTable sizeRanges = sheets["SizeRanges"];
                            ////DataTable sampleMainInfo = sheets["Sample Main Info"];
                            ////DataTable bomLines = sheets["BOM-Lines"];

                            var dataTable = dataSet.Tables[0];
                            var dataTable1 = dataSet.Tables[1];
                            var dataTable2 = dataSet.Tables[2];
                            var dataTable3 = dataSet.Tables[3];
                            var dataTable4 = dataSet.Tables[4];
                            var dataTable5 = dataSet.Tables[5];
                            var dataTable6 = dataSet.Tables[6];
                            var dataTable7 = dataSet.Tables[7];
                            var dataTable8 = dataSet.Tables[8];
                            var dataTable9 = dataSet.Tables[12];
                            var dataTable10 = dataSet.Tables[13];
                            var dataTable11 = dataSet.Tables[14];
                            var dataTable12 = dataSet.Tables[15];
                            var dataTable13 = dataSet.Tables[16];
                            var dataTable14 = dataSet.Tables[17];
                            var dataTable15 = dataSet.Tables[18];
                            var dataTable16 = dataSet.Tables[19];
                            var dataTable17 = dataSet.Tables[9];//SampleMain Info
                            var dataTable18 = dataSet.Tables[10];//SampleMeas
                            var dataTable19 = dataSet.Tables[11];//SampleComments
                            var dataTable20= dataSet.Tables[20];
                            var dataTable21= dataSet.Tables[21];

                            #endregion

                            int excelcloumnempty = 0;
                            int table1Excelfilerowno = 1;
                            int MeasExcelRowno = 0;
                            int Measmainfilerowno = 0;
                            int SampMeasmainfilerowno = 0;
                            int SampMeasfilerowno = 0;
                            int SampMeascommentsfilerowno = 0;
                            int careandcontentexist = 0;
                            int careandInstructionsexist = 0;
                            int careandStyleCareCompositionsexist = 0;
                            int sampreqmainfilerowno = 0;
                            int sampreqdetailsfilerowno = 0;

                            #region style number empty validation
                            table1Excelfilerowno = 1;

                            foreach (DataRow row in dataTable1.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber1 = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Characteristics sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable2.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber1 = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;
                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Supplier sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable3.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber1 = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;
                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Extended Fields sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable4.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber1 = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;
                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Overview2 sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable5.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber1 = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;
                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Colorway sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable6.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber1 = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;
                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in SizeRanges sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable7.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Measurement Main Info sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable8.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Measurement Summary sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable9.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in BOM-Main Info sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable10.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in BOM-Lines sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable11.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Care-Lbl Other Info sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable12.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Care-Symbols sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable13.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Care-Instructions sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable14.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Care-Composition sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable15.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Costing-Main Info sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable16.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Costing-Supplier sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable20.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Sample Request Main Info sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }

                            table1Excelfilerowno = 1;
                            foreach (DataRow row in dataTable21.Rows)
                            {
                                string StyleNumber = (Convert.ToString(row[0]));
                                var overviewStyleNumber = dataTable.AsEnumerable().Where(i => i.Field<object>(dataTable.Columns[0]) == StyleNumber).Select(i => i.ItemArray[0]).ToList();
                                table1Excelfilerowno = table1Excelfilerowno + 1;

                                if (string.IsNullOrEmpty(StyleNumber))
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Style Number is empty in Sample Request Detail sheet. " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                            }
                            #endregion style number empty validation

                            if (flagname == 1)
                            {
                                excelfilestatus = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: The file format is incorrect (The sheet sequence is not as per standard excel format). " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                if ((dataTable.Rows.Count > 0) && (dataTable.Columns.Count == 83) && (excelcloumnempty == 0))
                                {
                                    foreach (DataRow row in dataTable.Rows)
                                    {
                                        try
                                        {
                                            List<FieldValue> StyleOverviewFieldvalues = new List<FieldValue>();
                                            List<FieldValue> StyleExtendedFieldvalues = new List<FieldValue>();
                                            List<SubEntityInbound> StyleOverviewsubEntities = new List<SubEntityInbound>();
                                            List<SubEntityInbound> lstStyleOverView2subEntities = new List<SubEntityInbound>();
                                            List<StyleCharacteristics> lstStyleCharacteristics = new List<StyleCharacteristics>();
                                            List<StyleColorway> lststyleColorway = new List<StyleColorway>();
                                            List<StyleSizeRanges> lststyleStyleSizeRanges = new List<StyleSizeRanges>();
                                            //List<FieldValue> StyleSizesFieldvalues = new List<FieldValue>();
                                            List<StyleMeasurement> lstStyleMeasurement = new List<StyleMeasurement>();
                                            List<StyleMeasurementSamples> lstStyleMeasurementsamples = new List<StyleMeasurementSamples>();
                                            List<StyleBOM> lststyleStyleBOM = new List<StyleBOM>();
                                            List<StyleCareAndContent> lstStyleCareAndContent = new List<StyleCareAndContent>();
                                            StyleCosting lstStyleCosting = new StyleCosting();
                                            List<StyleSampleRequest> lstStyleSampReq= new List<StyleSampleRequest>();

                                            StyleInboundInfo StyleInfoPayload = new StyleInboundInfo();
                                            StyleInboundRoot requestPayload = new StyleInboundRoot();

                                            Excelfilerowno = Excelfilerowno + 1;
                                            logflag = 0;
                                            flagStopExecution = 0;
                                            int CharactersticsEmptyflag = 0;
                                            int SupplierEmptyflag = 0;
                                            int ExtendedfieldsEmptyflag = 0;
                                            int Overview2Emptyflag = 0;
                                            int colorcodeexist = 0;
                                            int sizerangeexist = 0;

                                            primarykey = Convert.ToString(row[0]);
                                            secondprimarykey = Convert.ToString(row[1]);

                                            #region StyleOverview
                                            var fieldTypeFlag = string.Empty;
                                            bool isnumovervview;
                                            Double num1overvview = 0;
                                            List<FieldValue> StyleOverviewSupplierO = new List<FieldValue>();
                                            for (int i = 0; i < dataTable.Columns.Count; i++)
                                            {
                                                ExcelColumnName = dataTable.Columns[i].ColumnName;

                                                if (dic_first.TryGetValue(i, out JsonFieldName))
                                                {
                                                    JsonFieldName = dic_first[i];
                                                }
                                                else
                                                {
                                                    JsonFieldName = ExcelColumnName;
                                                }

                                                if (dic_firstFieldtype.TryGetValue(i, out fieldtype))
                                                {
                                                    fieldTypeFlag = dic_firstFieldtype[i];
                                                }

                                                value = ReplaceSpecChar(Convert.ToString(row[i]));

                                                if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                {

                                                    logflag = 1;
                                                    flagStopExecution = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber is mandatory in Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    goto flagStop;
                                                }
                                                //commented by Vinay 06/02/2023
                                                //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                //{
                                                //    if (value.Length > 6)
                                                //    {
                                                //        logflag = 1;
                                                //        flagStopExecution = 1;
                                                //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                //        goto flagStop;
                                                //    }
                                                //}

                                                //if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                //{
                                                //    logflag = 1;
                                                //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Name is mandatory in Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                //    goto EndOfStyleOverview;
                                                //}

                                                if (i == 0)
                                                {
                                                    if (string.IsNullOrEmpty(value))
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }

                                                if (i == 67 || i == 68 || i == 70 || i == 71 || i == 72 || i == 73)
                                                {
                                                    if (string.IsNullOrEmpty(value) || value == "")
                                                    {

                                                    }
                                                    else
                                                    {
                                                        DateTime Date3 = Convert.ToDateTime(value);
                                                        string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                                        value = dt;

                                                    }
                                                }

                                                if (i <= 0 || i <= 37)
                                                {
                                                    if (i == 17)
                                                    {
                                                        FieldValue jsonfieldCode4 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = Convert.ToString(value)
                                                        };
                                                        StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                    }

                                                    else if (i == 5)
                                                    {
                                                        if (value.Length > 1024)
                                                        {
                                                            FieldValue jsonfieldCode4 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value.Substring(0, 1024)
                                                            };
                                                            StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                        }
                                                        else
                                                        {
                                                            FieldValue jsonfieldCode4 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                        }

                                                    }
                                                    else
                                                    {
                                                        FieldValue jsonfieldCode = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = Convert.ToString(value)
                                                        };
                                                        StyleOverviewFieldvalues.Add(jsonfieldCode);
                                                    }
                                                }
                                                else
                                                {
                                                    #region numeric field validation here
                                                    if (i == 46 || i == 47 || i == 49 || i == 50 || i == 53 || i == 54 || i == 69 || i == 76 || i == 78)
                                                    {
                                                        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)) || value == "")
                                                        {
                                                            FieldValue jsonfieldCode4 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = 0
                                                            };
                                                            StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                        }
                                                        else
                                                        {
                                                            isnumovervview = Double.TryParse(Convert.ToString(value), out num1overvview);
                                                            if (!isnumovervview)
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                if (Convert.ToDouble(value) < 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                else
                                                                {
                                                                    FieldValue jsonfieldCode4 = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                                }
                                                            }
                                                        }

                                                        if (i == 76 || i == 78)
                                                        {
                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)) || value == "")
                                                            {
                                                                FieldValue jsonfieldCode4 = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = 0
                                                                };
                                                                StyleOverviewSupplierO.Add(jsonfieldCode4);
                                                            }
                                                            else
                                                            {
                                                                FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleOverviewSupplierO.Add(jsonfieldStyleSupplierCode);
                                                            }
                                                        }
                                                    }
                                                    #endregion
                                                    else
                                                    {
                                                        if (i == 74 || i == 75 || i == 76 || i == 77 || i == 79)
                                                        {
                                                            if (i == 74 && value != "")
                                                            {
                                                                FieldValue IsSetAsMainSupplier = new FieldValue()
                                                                {
                                                                    FieldName = "IsSetAsMainSupplier",
                                                                    Value = true
                                                                };
                                                                StyleOverviewFieldvalues.Add(IsSetAsMainSupplier);
                                                            }
                                                            else
                                                            {
                                                                ////FieldValue IsSetAsMainSupplier = new FieldValue()
                                                                ////{
                                                                ////    FieldName = "IsSetAsMainSupplier",
                                                                ////    Value = false
                                                                ////};
                                                                ////StyleOverviewFieldvalues.Add(IsSetAsMainSupplier);
                                                            }


                                                            FieldValue jsonfieldCode4 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            StyleOverviewFieldvalues.Add(jsonfieldCode4);


                                                            if (i == 74)
                                                            {
                                                                FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                                {
                                                                    FieldName = "SupplierCode",
                                                                    Value = value
                                                                };
                                                                StyleOverviewSupplierO.Add(jsonfieldStyleSupplierCode);
                                                            }
                                                            else
                                                            {
                                                                FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleOverviewSupplierO.Add(jsonfieldStyleSupplierCode);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (i == 41)
                                                            {
                                                                if (value.Length > 1023)
                                                                {
                                                                    FieldValue jsonfieldCode4 = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value.Substring(0, 1024)
                                                                    };
                                                                    StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                                }
                                                                else
                                                                {
                                                                    FieldValue jsonfieldCode4 = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                                }
                                                            }
                                                            else
                                                            {

                                                                FieldValue jsonfieldCode4 = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleOverviewFieldvalues.Add(jsonfieldCode4);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            SubEntityInbound StyleSupplier = new SubEntityInbound()
                                            {
                                                subEntity = "StyleSuppliers",
                                                fieldValues = StyleOverviewSupplierO
                                            };
                                            StyleOverviewsubEntities.Add(StyleSupplier);
                                        flagStop:;
                                        EndOfStyleOverview:;
                                            #endregion

                                            #region Characteristics
                                            //var tst1 = dataTable1.Columns[0].DataType;
                                            expression1 = Convert.ToString(dataTable1.Columns[0]) + "=" + "'" + primarykey + "'";
                                            ////DataRow[] result3 = dataTable3.Select(expression3);
                                            var result1 = dataTable1.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (result1.Count > 0)
                                            {
                                                for (int j = 0; j < result1.Count; j++)
                                                {
                                                    StyleCharacteristics objStyleCharacteristics = new StyleCharacteristics();
                                                    for (int i = 1; i < dataTable1.Columns.Count; i++)
                                                    {
                                                        charexcel++;
                                                        ExcelColumnName = dataTable1.Columns[i].ColumnName;
                                                        if (dic_Second.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_Second[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_SecondFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_SecondFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result1[j][i]));
                                                        //commented by Vinay on 06/02/2023 (It goes on running when it executes)
                                                        //if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }
                                                        //}

                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}
                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        if (value == null || string.IsNullOrEmpty(value))
                                                        {
                                                            if (CharactersticsEmptyflag == 0)
                                                            {
                                                                //CharactersticsEmptyflag = 1;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            CharactersticsEmptyflag = 0;
                                                        }
                                                        if (i > 0 && i == 3)
                                                        {
                                                            objStyleCharacteristics.CharacteristicCode = value;

                                                        }
                                                        if (i == 2)
                                                        {
                                                            objStyleCharacteristics.SKUDriver = value;
                                                        }
                                                        if (i == 4)
                                                        {
                                                            objStyleCharacteristics.CharacteristicValueCode = value;
                                                        }
                                                    EndOfCharacteristic:;
                                                    }
                                                    lstStyleCharacteristics.Add(objStyleCharacteristics);
                                                }
                                            }
                                            //else
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as CharacteristicCode , CharacteristicValueCode is mandatory in Characteristics sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            #endregion

                                            #region Supplier
                                            expression2 = Convert.ToString(dataTable2.Columns[0]) + "=" + "'" + primarykey + "'";
                                            ////DataRow[] result1 = dataTable1.Select(expression1);
                                            var result2 = dataTable2.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (result2.Count > 0)
                                            {
                                                List<FieldValue> StyleOverviewSupplier = new List<FieldValue>();
                                                for (int j = 0; j < result2.Count; j++)
                                                {
                                                    for (int i = 0; i < dataTable2.Columns.Count; i++)
                                                    {
                                                        supplierexcel++;
                                                        ExcelColumnName = dataTable2.Columns[i].ColumnName;
                                                        if (dic_third.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_third[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_thirdFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_thirdFieldtype[i];
                                                        }
                                                        value = ReplaceSpecChar(Convert.ToString(result2[j][i]));
                                                        //commented by Vinay 06/02/2023 (Repeats)
                                                        //if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }
                                                        //}
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        if (i == 2 || i == 3 || i == 4 || i == 5 || i == 6 || i == 7)
                                                        {
                                                            if (value == null || string.IsNullOrEmpty(value))
                                                            {
                                                                if (SupplierEmptyflag == 0)
                                                                {
                                                                    SupplierEmptyflag = 1;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                SupplierEmptyflag = 0;
                                                            }

                                                            FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            StyleOverviewSupplier.Add(jsonfieldStyleSupplierCode);

                                                        }

                                                    EndOfSupplier:;
                                                    }
                                                }
                                                SubEntityInbound StyleSupplier1 = new SubEntityInbound()
                                                {
                                                    subEntity = "StyleSuppliers",
                                                    fieldValues = StyleOverviewSupplier
                                                };
                                                StyleOverviewsubEntities.Add(StyleSupplier1);
                                            }
                                            //else
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Supplier Code is mandatory in Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            if (SupplierEmptyflag == 1)
                                            {
                                                SubEntityInbound StyleSuppliers = new SubEntityInbound();
                                                StyleSuppliers.subEntity = "StyleExtendedFields";
                                                StyleSuppliers.fieldValues = new List<FieldValue>();
                                                StyleOverviewsubEntities.Add(StyleSuppliers);
                                            }
                                            //else
                                            //{
                                            //    SubEntityInbound StyleSupplier = new SubEntityInbound()
                                            //    {
                                            //        subEntity = "StyleSuppliers",
                                            //        fieldValues = StyleOverviewSupplier
                                            //    };
                                            //    StyleOverviewsubEntities.Add(StyleSupplier);
                                            //}
                                            #endregion

                                            #region Extended field
                                            expression3 = Convert.ToString(dataTable3.Columns[0]) + "=" + "'" + primarykey + "'";
                                            var result3 = dataTable3.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (result3.Count > 0)
                                            {
                                                #region old code
                                                //for (int j = 0; j < result3.Count(); j++)
                                                //{
                                                //    for (int i = 0; i < dataTable3.Columns.Count; i++)
                                                //    {
                                                //        for (int p = 0; p < dataTable3.Rows.Count; p++)
                                                //        {
                                                //            ExcelColumnName = dataTable3.Rows[p].Field<string>("Field Name");
                                                //        }
                                                //        ExcelColumnName = dataTable3.Columns[i].ColumnName;
                                                //        if (dic_third.TryGetValue(i, out JsonFieldName))
                                                //        {
                                                //            JsonFieldName = dic_third[i];
                                                //        }
                                                //        else
                                                //        {
                                                //            JsonFieldName = ExcelColumnName;
                                                //        }

                                                //        if (dic_thirdFieldtype.TryGetValue(i, out fieldtype))
                                                //        {
                                                //            fieldTypeFlag = dic_thirdFieldtype[i];
                                                //        }
                                                //        value = value = ReplaceSpecChar(Convert.ToString(result3[j][i]));

                                                //        //    if (i == 2 )
                                                //        //    {
                                                //        //        if (value == null || string.IsNullOrEmpty(value))
                                                //        //        {
                                                //        //            if (ExtendedfieldsEmptyflag == 0)
                                                //        //            {
                                                //        //                //ExtendedfieldsEmptyflag = 1;
                                                //        //            }
                                                //        //        }
                                                //        //        else
                                                //        //        {
                                                //        //            ExtendedfieldsEmptyflag = 0;
                                                //        //        }

                                                //        //        FieldValue Extendedjsonfield = new FieldValue()
                                                //        //        {
                                                //        //            FieldName = JsonFieldName,
                                                //        //            Value = value
                                                //        //        };
                                                //        //        //StyleExtendedFieldvalues.Add(Extendedjsonfield);

                                                //        //        if (Convert.ToString(Extendedjsonfield.Value) != null && Convert.ToString(Extendedjsonfield.Value) != "")
                                                //        //        {
                                                //        //            StyleExtendedFieldvalues.Add(Extendedjsonfield);
                                                //        //        }
                                                //        //    }

                                                //    }

                                                //    if (ExtendedfieldsEmptyflag == 1)
                                                //    {
                                                //        SubEntityInbound ExtendedFields = new SubEntityInbound();
                                                //        ExtendedFields.subEntity = "StyleExtendedFields";
                                                //        ExtendedFields.fieldValues = new List<FieldValue>();
                                                //        StyleOverviewsubEntities.Add(ExtendedFields);
                                                //    }
                                                //    else
                                                //    {
                                                //        SubEntityInbound ExtendedFields = new SubEntityInbound()
                                                //        {
                                                //            subEntity = "StyleExtendedFields",
                                                //            fieldValues = StyleExtendedFieldvalues
                                                //        };
                                                //        StyleOverviewsubEntities.Add(ExtendedFields);
                                                //    }
                                                //}
                                                #endregion
                                                //for (int j = 0; j < result3.Count(); j++)
                                                //{
                                                //System.Data.DataTable _myDataTable8 = new System.Data.DataTable();
                                                //_myDataTable8 = dataTable3.Select().Where(p => p.ItemArray[0].ToString() == primarykey && p.ItemArray[1].ToString() == secondprimarykey).CopyToDataTable();
                                                //DataRow[] result9 = _myDataTable8.Select();
                                                var dtPurchaseOrder = result3
                                                                      .AsEnumerable()
                                                                      .Distinct(DataRowComparer.Default)
                                                                      .CopyToDataTable<DataRow>();
                                                for (int p = 0; p < dtPurchaseOrder.Rows.Count; p++)
                                                {

                                                    object ExcelColumnName1 = dtPurchaseOrder.Rows[p].Field<object>((dtPurchaseOrder.Columns[2]));
                                                    object value1 = dtPurchaseOrder.Rows[p].Field<object>((dtPurchaseOrder.Columns[3]));
                                                    //if (ExcelColumnName == null || string.IsNullOrEmpty(value))
                                                    //{
                                                    //    if (ExtendedfieldsEmptyflag == 0)
                                                    //    {
                                                    //        //ExtendedfieldsEmptyflag = 1;
                                                    //    }
                                                    //}
                                                    //else
                                                    //{
                                                    //    ExtendedfieldsEmptyflag = 0;
                                                    //}

                                                    FieldValue Extendedjsonfield = new FieldValue()
                                                    {
                                                        FieldName = Convert.ToString(dtPurchaseOrder.Rows[p].Field<object>((dtPurchaseOrder.Columns[2]))),
                                                        Value = Convert.ToString(dtPurchaseOrder.Rows[p].Field<object>((dtPurchaseOrder.Columns[3])))
                                                    };
                                                    //StyleExtendedFieldvalues.Add(Extendedjsonfield);

                                                    if (Convert.ToString(Extendedjsonfield.Value) != null && Convert.ToString(Extendedjsonfield.Value) != "")
                                                    {
                                                        StyleExtendedFieldvalues.Add(Extendedjsonfield);
                                                    }
                                                }

                                                //}
                                                if (ExtendedfieldsEmptyflag == 1)
                                                {
                                                    SubEntityInbound ExtendedFields = new SubEntityInbound();
                                                    ExtendedFields.subEntity = "StyleExtendedFields";
                                                    ExtendedFields.fieldValues = new List<FieldValue>();
                                                    StyleOverviewsubEntities.Add(ExtendedFields);
                                                }
                                                else
                                                {
                                                    SubEntityInbound ExtendedFields = new SubEntityInbound()
                                                    {
                                                        subEntity = "StyleExtendedFields",
                                                        fieldValues = StyleExtendedFieldvalues
                                                    };
                                                    StyleOverviewsubEntities.Add(ExtendedFields);
                                                }

                                            }

                                            #endregion

                                            #region Overview2
                                            expression4 = Convert.ToString(dataTable4.Columns[0]) + " = " + "'" + primarykey + "'";
                                            var result4 = dataTable4.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (result4.Count > 0)
                                            {
                                                for (int j = 0; j < result4.Count; j++)
                                                {
                                                    List<FieldValue> lstStyleOverview2Fieldvalues = new List<FieldValue>();
                                                    for (int i = 0; i < dataTable4.Columns.Count; i++)
                                                    {
                                                        overview2++;
                                                        ExcelColumnName = dataTable4.Columns[i].ColumnName;
                                                        if (dic_five.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_five[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_fiveFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_fiveFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result4[j][i]));
                                                        //commented by Vinay on 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}
                                                        if (JsonFieldName == "Code" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as DictionaryCode is mandatory in Overview2 sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            goto EndOfStyleOverview2;
                                                        }

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        if (i > 0 && i <= 2)
                                                        {
                                                            if (i == 2)
                                                            {
                                                                if (value == null || string.IsNullOrEmpty(value))
                                                                {
                                                                    if (Overview2Emptyflag == 0)
                                                                    {
                                                                        Overview2Emptyflag = 1;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    Overview2Emptyflag = 0;
                                                                }

                                                                FieldValue jsonfieldStyleDictionaryCode = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstStyleOverview2Fieldvalues.Add(jsonfieldStyleDictionaryCode);
                                                            }
                                                        }
                                                    EndOfStyleOverview2:;
                                                    }
                                                    SubEntityInbound StyleOverview2Subentity = new SubEntityInbound()
                                                    {
                                                        subEntity = "StyleDictionary",
                                                        fieldValues = lstStyleOverview2Fieldvalues
                                                    };
                                                    lstStyleOverView2subEntities.Add(StyleOverview2Subentity);
                                                }
                                            }
                                            #endregion

                                            #region Colorway from library
                                            bool isnumcolor;
                                            Double num1color = 0;
                                            List<string> lstDuplicateColors = new List<string>();
                                            expression5 = Convert.ToString(Convert.ToString(dataTable5.Columns[0]) + "=" + "'" + primarykey + "'");
                                            var test = secondprimarykey;
                                            //var result5 = (dynamic)null;
                                            //if (test == "")
                                            //{
                                            //     result5 = dataTable5.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey)).ToList();
                                            //}
                                            //else
                                            //{
                                            var result5 = dataTable5.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            //}
                                            //var isEmpty = result5.All(x => x == null || (x != null && string.IsNullOrWhiteSpace(x.ToString())));
                                            if (result5.Count > 0)
                                            {
                                                for (int j = 0; j < result5.Count; j++)
                                                {
                                                    coloryexcel++;
                                                    StyleColorway styleColorway = new StyleColorway();
                                                    List<FieldValue> StyleColorwayFieldvalues = new List<FieldValue>();
                                                    styleColorway.colorContent = new List<object>();
                                                    for (int i = 0; i < dataTable5.Columns.Count; i++)
                                                    {
                                                        ExcelColumnName = dataTable5.Columns[i].ColumnName;
                                                        if (dic_six.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_six[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_sixFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_sixFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result5[j][i]));
                                                        //commented by Vinay on 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}

                                                        if (JsonFieldName == "Code")
                                                        {
                                                            if (lstDuplicateColors.Contains(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color code is duplicate in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                goto EndOfColorway;
                                                            }
                                                            else
                                                            {
                                                                lstDuplicateColors.Add(value);
                                                            }
                                                        }
                                                        if (JsonFieldName == "Code" && string.IsNullOrEmpty(value))
                                                        {

                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Code is mandatory in Colorway sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            goto EndOfColorway;
                                                        }
                                                        else if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Name is mandatory in Colorway sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            goto EndOfColorway;
                                                        }

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (i == 3)
                                                        {
                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                            {
                                                                colorcodeexist = 1;
                                                            }
                                                            else
                                                            {
                                                                colorcodeexist = 0;
                                                            }
                                                            styleColorway.Code = value;
                                                        }
                                                        if (i > 1)
                                                        {
                                                            if (i == 12)
                                                            {
                                                                if (value == null || value == "")
                                                                {
                                                                    FieldValue jsonColorwayfield = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = 0
                                                                    };

                                                                    //if (Convert.ToString(jsonColorwayfield.Value) != null && Convert.ToString(jsonColorwayfield.Value) != "")
                                                                    //{
                                                                    StyleColorwayFieldvalues.Add(jsonColorwayfield);
                                                                    //}
                                                                }
                                                                else
                                                                {
                                                                    isnumcolor = Double.TryParse(Convert.ToString(value), out num1color);
                                                                    if (!isnumcolor)
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                    else
                                                                    {
                                                                        if (Convert.ToDouble(value) < 0)
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                        else
                                                                        {
                                                                            FieldValue jsonColorwayfield = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };

                                                                            //if (Convert.ToString(jsonColorwayfield.Value) != null && Convert.ToString(jsonColorwayfield.Value) != "")
                                                                            //{
                                                                            StyleColorwayFieldvalues.Add(jsonColorwayfield);
                                                                            //}
                                                                        }
                                                                    }
                                                                }

                                                            }
                                                            else
                                                            {
                                                                FieldValue jsonColorwayfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };

                                                                //if (Convert.ToString(jsonColorwayfield.Value) != null && Convert.ToString(jsonColorwayfield.Value) != "")
                                                                //{
                                                                StyleColorwayFieldvalues.Add(jsonColorwayfield);
                                                                //}
                                                            }
                                                        }
                                                    EndOfColorway:;
                                                    }
                                                    styleColorway.FieldValues = StyleColorwayFieldvalues;
                                                    lststyleColorway.Add(styleColorway);
                                                }
                                            }
                                            //else
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Code , Color Name is mandatory in Colorway sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            #endregion

                                            #region SizeRanges
                                            List<string> StyleSizeRangeValues = new List<string>();
                                            expression6 = Convert.ToString(dataTable6.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result6 = dataTable6.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (result6.Count > 0)
                                            {
                                                for (int i = 0; i < result6.Count(); i++)
                                                {
                                                    sizeexcelrow++;
                                                    if (result6[i].ItemArray[2].ToString() == null || result6[i].ItemArray[2].ToString() == "")
                                                    {
                                                        logflag = 1;
                                                        flagStopSizeExecution = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Range is mandatory in SizeRanges sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }

                                                if (flagStopSizeExecution == 0)
                                                {
                                                    var distinctNames = (from Unique in result6.AsEnumerable()
                                                                             //where Unique.Field<string>("Size Range") !=null
                                                                         select Unique.Field<object>(dataTable6.Columns[2])).Distinct().ToList();
                                                    for (int k = 0; k < distinctNames.Count(); k++)
                                                    {
                                                        sizeexcelrow++;
                                                        object[] data = result6.AsEnumerable().Where(s => s.Field<object>(dataTable6.Columns[2]) == distinctNames[k]).Select(s => s.Field<object>(dataTable6.Columns[3])).ToArray();
                                                        var sizeresult = result6.AsEnumerable().Where(s => s.Field<object>(dataTable6.Columns[2]) == distinctNames[k]).ToList();
                                                        string bak = string.Empty;
                                                        int sizerangeflag = 0;
                                                        List<SubEntityInbound> lstStyleSizesSubentity = new List<SubEntityInbound>();
                                                        for (int j = 0; j < data.Length; j++)
                                                        {

                                                            List<FieldValue> stylesizerangesSubEntitiesFieldvalues = new List<FieldValue>();
                                                            List<object> sizeRangesList = new List<object>();
                                                            List<FieldValue> stylesizerangesFieldvalues = new List<FieldValue>();
                                                            //for (int i = 0; i < dataTable6.Columns.Count; i++)
                                                                for (int i = 0; i < 4; i++)
                                                                {
                                                                ExcelColumnName = dataTable6.Columns[i].ColumnName;
                                                                if (dic_seven.TryGetValue(i, out JsonFieldName))
                                                                {
                                                                    JsonFieldName = dic_seven[i];
                                                                }
                                                                else
                                                                {
                                                                    JsonFieldName = ExcelColumnName;
                                                                }

                                                                if (dic_sevenFieldtype.TryGetValue(i, out fieldtype))
                                                                {
                                                                    fieldTypeFlag = dic_sevenFieldtype[i];
                                                                }

                                                                value = ReplaceSpecChar(Convert.ToString(sizeresult[j][i]));
                                                                //commented by Vinay on 06/02/2023
                                                                //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                                //{
                                                                //    if (value.Length > 6)
                                                                //    {
                                                                //        logflag = 1;
                                                                //        flagStopExecution = 1;
                                                                //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                //        goto flagStop;
                                                                //    }

                                                                //}
                                                                if (value == null || value == "" && JsonFieldName == "Size Range")
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Range is mandatory in SizeRanges sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    goto End;
                                                                }
                                                                if (i == 0)
                                                                {
                                                                    if (string.IsNullOrEmpty(value))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                }
                                                                if (i == 2)
                                                                {
                                                                    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                    {
                                                                        sizerangeexist = 1;
                                                                    }
                                                                    else
                                                                    {
                                                                        sizerangeexist = 0;
                                                                    }
                                                                    if (bak == Convert.ToString(value))
                                                                    {
                                                                        sizerangeflag = 0;
                                                                        goto End;
                                                                    }
                                                                    else
                                                                    {
                                                                        //var sizerangecode = Code_Second_Hyphen_Name(Convert.ToString(distinctNames[k]));
                                                                        sizerangeflag = 1;
                                                                        FieldValue jsonsizerangefieldvalue = new FieldValue()
                                                                        {
                                                                            FieldName = JsonFieldName,
                                                                            Value = distinctNames[k]
                                                                            //Value = sizerangecode
                                                                        };
                                                                        stylesizerangesFieldvalues.Add(jsonsizerangefieldvalue);
                                                                        bak = value; sizerangeflag = 1;
                                                                    }
                                                                }
                                                                if (i == 3)
                                                                {
                                                                    //var sizecode = Code_Second_Hyphen_Name(Convert.ToString(data[j]));
                                                                    SubEntityInbound StyleSizesSubentity = new SubEntityInbound();
                                                                    FieldValue jsonsizerangefieldvalue = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = Convert.ToString(data[j])
                                                                        //Value = sizecode
                                                                    };
                                                                    stylesizerangesSubEntitiesFieldvalues.Add(jsonsizerangefieldvalue);
                                                                    StyleSizesSubentity.subEntity = "StyleSizes";
                                                                    StyleSizesSubentity.fieldValues = (stylesizerangesSubEntitiesFieldvalues);
                                                                    if (data[j].ToString().ToUpper() == "ALL")
                                                                    {
                                                                        lstStyleSizesSubentity.Clear();
                                                                        lstStyleSizesSubentity.Add(StyleSizesSubentity);
                                                                    }
                                                                    else
                                                                    {
                                                                        if (lstStyleSizesSubentity.Select(x => x.fieldValues.Select(y => y.Value.ToString().ToUpper()).FirstOrDefault()).FirstOrDefault() == "ALL")
                                                                        {

                                                                        }
                                                                        else
                                                                        {
                                                                            lstStyleSizesSubentity.Add(StyleSizesSubentity);
                                                                        }
                                                                    }

                                                                }
                                                                if (sizerangeflag == 1 && stylesizerangesSubEntitiesFieldvalues.Count != 0)
                                                                {
                                                                    StyleSizeRanges stylesizeranges = new StyleSizeRanges();
                                                                    stylesizeranges.FieldValues = (stylesizerangesFieldvalues);
                                                                    stylesizeranges.SubEntities = (lstStyleSizesSubentity);
                                                                    lststyleStyleSizeRanges.Add(stylesizeranges);
                                                                }
                                                            End:;
                                                            }
                                                            StyleSizeRangeValues.Add(Convert.ToString(sizeresult[j][2]) + ";" + Convert.ToString(sizeresult[j][3]));
                                                        }
                                                    }
                                                }
                                            }
                                            //else
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Range , Size Code is mandatory in SizeRanges sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            #endregion

                                            #region Measurement Main Info
                                            expression8 = Convert.ToString(Convert.ToString(dataTable7.Columns[0]) + "=" + "'" + primarykey + "'");
                                            //DataRow[] result7 = dataTable7.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Equals(secondprimarykey)).ToList();
                                            var result7 = dataTable7.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            expression9 = Convert.ToString(Convert.ToString(dataTable8.Columns[0]) + "=" + "'" + primarykey + "'");
                                            //DataRow[] result8 = dataTable8.Select(expression9);
                                            var result8 = dataTable8.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (result7.Count > 0)
                                            {
                                                for (int j = 0; j < result7.Count(); j++)
                                                {
                                                    coloryexcel++;
                                                    StyleMeasurement styleMeasObj = new StyleMeasurement();
                                                    List<FieldValue> StyleMeasFieldvalues = new List<FieldValue>();

                                                    Measmainfilerowno = Measmainfilerowno + 1;
                                                    for (int i = 0; i < dataTable7.Columns.Count; i++)
                                                    {
                                                        ExcelColumnName = dataTable7.Columns[i].ColumnName;
                                                        if (dic_eight.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_eight[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_eightFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_eightFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result7[j][i]));
                                                        //commented by Vinay on 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}
                                                        //if (JsonFieldName == "SampleSize" && string.IsNullOrEmpty(value))
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Sample Size is mandatory in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}

                                                        //if (JsonFieldName == "SizeRangeCode" && string.IsNullOrEmpty(value))
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Size Range is mandatory in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}
                                                        //New code by Roshan 23/06/2022
                                                        //if (JsonFieldName == "IsMain" && string.IsNullOrEmpty(value))//Edited by Roshan 23/06/2022
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as IsMain is mandatory in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}
                                                        //else
                                                        if (JsonFieldName == "IsMain")
                                                        {
                                                            if (value.ToUpper() == "YES")
                                                            {
                                                            }
                                                            else if (value.ToUpper() == "NO")
                                                            {

                                                            }
                                                            else if (value == "")
                                                            {

                                                            }
                                                            else
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as IsMain should be Yes in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        //if (JsonFieldName == "Tolerance Format" && string.IsNullOrEmpty(value))//Edited by Roshan 23/06/2022
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Tolerance Format is mandatory in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}
                                                        //if (JsonFieldName == "Measurement View" && string.IsNullOrEmpty(value))//Edited by Roshan 23/06/2022
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Measurement View is mandatory in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}
                                                        //if (JsonFieldName == "GradeRuleFormat" && string.IsNullOrEmpty(value))//Edited by Roshan 23/06/2022
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as GradeRule Format is mandatory in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}

                                                        if (JsonFieldName == "Fraction Denominator" && string.IsNullOrEmpty(value))//Edited by Roshan 23/06/2022
                                                        {
                                                            if (value == "Imperial Fraction")
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Fraction Denominator is mandatory for value Imperial Fraction in Measurement Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Measmainfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        if (JsonFieldName == "SizeRangeCode" && !string.IsNullOrEmpty(value))
                                                        {
                                                            sizeRangeInMeasurement = value;
                                                        }

                                                        if (JsonFieldName == "SampleSize" && !string.IsNullOrEmpty(value))
                                                        {
                                                            sampleSizeInMeasurement = value;
                                                        }

                                                        if (JsonFieldName == "GradeRuleFormat" && !string.IsNullOrEmpty(value))
                                                        {
                                                            gradeRuleFormatnMeasurement = value;
                                                        }

                                                        if (JsonFieldName == "Measurement View" && !string.IsNullOrEmpty(value))
                                                        {
                                                            measurementViewInMeasurement = value;
                                                        }
                                                        if (JsonFieldName == "Fraction Denominator" && !string.IsNullOrEmpty(value))
                                                        {
                                                            fractionDenominatorInMeasurement = value;
                                                        }

                                                        if (i >= 2)
                                                        {
                                                            FieldValue jsonMeasfield = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            StyleMeasFieldvalues.Add(jsonMeasfield);//edited by Vinay 16/12/2021
                                                                                                    //if (Convert.ToString(jsonMeasfield.Value) != null && Convert.ToString(jsonMeasfield.Value) != "")
                                                                                                    //{
                                                                                                    //    StyleMeasFieldvalues.Add(jsonMeasfield);
                                                                                                    //}
                                                                                                    //commented by Vinay 16/12/2021
                                                        }
                                                    }

                                                    styleMeasObj.FieldValues = StyleMeasFieldvalues;
                                                    if (styleMeasObj.FieldValues.Count == 0)
                                                    {
                                                        lstStyleMeasurement = new List<StyleMeasurement>();
                                                        goto styleMeasurementEnd;
                                                    }

                                                    List<NestedSubEntity> lstStyleMeasSubEntity = new List<NestedSubEntity>();

                                                    string currentPomCode = "";


                                                    for (int l = 0; l < result8.Count(); l++)
                                                    {
                                                        NestedSubEntity SubEntityObj = new NestedSubEntity();
                                                        SubEntityObj.subEntity = "StyleMeasurementPom";
                                                        List<FieldValue> lstMeasSummaryFields = new List<FieldValue>();
                                                        List<SubEntityInbound> lstNestedSubEntity = new List<SubEntityInbound>();

                                                        MeasExcelRowno = MeasExcelRowno + 1;
                                                        for (int i = 0; i < dataTable8.Columns.Count; i++)
                                                        {
                                                            ExcelColumnName = dataTable8.Columns[i].ColumnName;
                                                            //MeasExcelRowno = MeasExcelRowno + 1;
                                                            if (dic_nine.TryGetValue(i, out JsonFieldName))
                                                            {
                                                                JsonFieldName = dic_nine[i];
                                                            }
                                                            else
                                                            {
                                                                JsonFieldName = ExcelColumnName;
                                                            }

                                                            if (dic_nineFieldtype.TryGetValue(i, out fieldtype))
                                                            {
                                                                fieldTypeFlag = dic_nineFieldtype[i];
                                                            }


                                                            value = ReplaceSpecChar(Convert.ToString(result8[l][i]));
                                                            //commented by Vinay 06/02/2023
                                                            //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                            //{
                                                            //    if (value.Length > 6)
                                                            //    {
                                                            //        logflag = 1;
                                                            //        flagStopExecution = 1;
                                                            //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            //        goto flagStop;
                                                            //    }

                                                            //}

                                                            if (JsonFieldName == "PomCode" && string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + MeasExcelRowno + "] as Pom Code is mandatory in Measurement Summary sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }

                                                            if (JsonFieldName == "PomName" && string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + MeasExcelRowno + "] as Pom Name is mandatory in Measurement SummaryS sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }

                                                            if (JsonFieldName == "PomCode" && !string.IsNullOrEmpty(value))
                                                            {
                                                                currentPomCode = value;
                                                            }

                                                            if (JsonFieldName == "GradeRule" && string.IsNullOrEmpty(value))
                                                            {
                                                                //logflag = 1;
                                                                //System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + MeasExcelRowno + "] as Grade Rule is mandatory in Measurement SummaryS sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                //Commented because of New Development for GradeRule
                                                            }

                                                            if (i == 0)
                                                            {
                                                                if (string.IsNullOrEmpty(value))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + MeasExcelRowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }

                                                            if (i >= 2)
                                                            {
                                                                FieldValue jsonMeasSummaryfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstMeasSummaryFields.Add(jsonMeasSummaryfield);//edited by Vinay 16/12/2021
                                                                                                               //if (Convert.ToString(jsonMeasSummaryfield.Value) != null && Convert.ToString(jsonMeasSummaryfield.Value) != "")
                                                                                                               //{
                                                                                                               //    lstMeasSummaryFields.Add(jsonMeasSummaryfield);
                                                                                                               //}
                                                                                                               //commented by Vinay 16/12/2021
                                                            }
                                                        }
                                                        SubEntityObj.fieldValues = lstMeasSummaryFields;
                                                        SubEntityObj.subEntities = lstNestedSubEntity;
                                                        lstStyleMeasSubEntity.Add(SubEntityObj);
                                                    }
                                                    styleMeasObj.subEntities = lstStyleMeasSubEntity;
                                                    lstStyleMeasurement.Add(styleMeasObj);
                                                }
                                            }
                                        styleMeasurementEnd:;

                                            #endregion

                                            #region Sample Measurement

                                            expression17 = Convert.ToString(Convert.ToString(dataTable17.Columns[0]) + "=" + "'" + primarykey + "'");
                                            var result17 = dataTable17.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            List<string> IterationList = new List<string>();
                                            if (result17.Count > 0)
                                            {
                                                for (int j = 0; j < result17.Count(); j++)
                                                {
                                                    StyleMeasurementSamples styleMeasSampobj = new StyleMeasurementSamples();
                                                    List<FieldValue> StyleMeasSampFieldvalues = new List<FieldValue>();
                                                    string SampleCode = string.Empty;
                                                    SampMeasmainfilerowno = SampMeasmainfilerowno + 1;

                                                    //
                                                    //
                                                    var srange = "";
                                                    var samp = result17[j][4].ToString();
                                                    foreach (var sizerangeval in StyleSizeRangeValues)
                                                    {
                                                        var sizeranges = sizerangeval.Split(';');
                                                        if (sizeranges[1].ToString() == samp)
                                                        {
                                                            srange = sizeranges[0].ToString();
                                                        }
                                                    }

                                                    for (int i = 0; i < dataTable17.Columns.Count; i++)
                                                    {

                                                        ExcelColumnName = dataTable17.Columns[i].ColumnName;
                                                        if (dic_eightteen.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_eightteen[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }
                                                        if (dic_eightteenFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_eightteenFieldtype[i];
                                                        }
                                                        value = ReplaceSpecChar(Convert.ToString(result17[j][i]));
                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + SampMeasmainfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (i == 2 || i == 3)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + SampMeasmainfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                if (i == 3)
                                                                {
                                                                    IterationList.Add(ReplaceSpecChar(Convert.ToString(result17[j][3])) + "_" + ReplaceSpecChar(Convert.ToString(result17[j][6])));
                                                                    var query = IterationList.GroupBy(s => s).Select(g => new { Name = g.Key, Count = g.Count() });
                                                                    var iterationcount = query.Where(x => x.Name == (ReplaceSpecChar(Convert.ToString(result17[j][3])) + "_" + ReplaceSpecChar(Convert.ToString(result17[j][6])))).Select(x => x.Count).FirstOrDefault();
                                                                    FieldValue Iterationfield = new FieldValue()
                                                                    {
                                                                        FieldName = "Iteration",
                                                                        Value = iterationcount
                                                                    };
                                                                    StyleMeasSampFieldvalues.Add(Iterationfield);
                                                                }
                                                                if (JsonFieldName == "SampleCode")
                                                                {
                                                                    SampleCode = value;
                                                                }
                                                                FieldValue jsonMeasfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleMeasSampFieldvalues.Add(jsonMeasfield);
                                                            }
                                                        }
                                                        if (i > 3)
                                                        {
                                                            if (i == 10)
                                                            {
                                                                if (value != "")
                                                                {
                                                                    DateTime Date3 = Convert.ToDateTime(value);
                                                                    string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                                                    value = dt;
                                                                }
                                                            }
                                                            FieldValue jsonMeasfield = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            StyleMeasSampFieldvalues.Add(jsonMeasfield);

                                                        }
                                                    }
                                                    styleMeasSampobj.FieldValues = StyleMeasSampFieldvalues;
                                                    if (styleMeasSampobj.FieldValues.Count == 0)
                                                    {
                                                        lstStyleMeasurementsamples = new List<StyleMeasurementSamples>();
                                                        goto styleMeasurementSamplesEnd;
                                                    }

                                                    List<NestedSubEntity> lstStyleMeasSampSubEntity = new List<NestedSubEntity>();
                                                    expression18 = Convert.ToString(Convert.ToString(dataTable18.Columns[0]) + "=" + "'" + primarykey + "'");
                                                    var result18 = dataTable18.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[2].ToString().Equals(SampleCode)).ToList();
                                                    List<string> PomCodeList = new List<string>();
                                                    for (int l = 0; l < result18.Count(); l++)
                                                    {
                                                        var sss = StyleSizeRangeValues.Where(x => x.StartsWith(srange)).ToList();
                                                        //foreach(var sr in sss)
                                                        {
                                                            //var sizes = sr.Split(';');
                                                            if (samp == result18[l][9].ToString())
                                                            {
                                                                NestedSubEntity SubEntityObj = new NestedSubEntity();
                                                                SubEntityObj.subEntity = "StyleSamplePom";
                                                                List<FieldValue> lstMeasSampSummaryFields = new List<FieldValue>();
                                                                List<SubEntityInbound> lstNestedSampSubEntity = new List<SubEntityInbound>();
                                                                SampMeasfilerowno = SampMeasfilerowno + 1;
                                                                for (int i = 0; i < dataTable18.Columns.Count; i++)
                                                                {
                                                                    ExcelColumnName = dataTable18.Columns[i].ColumnName;
                                                                    if (dic_nineteen.TryGetValue(i, out JsonFieldName))
                                                                    {
                                                                        JsonFieldName = dic_nineteen[i];
                                                                    }
                                                                    else
                                                                    {
                                                                        JsonFieldName = ExcelColumnName;
                                                                    }
                                                                    if (dic_nineteenFieldtype.TryGetValue(i, out fieldtype))
                                                                    {
                                                                        fieldTypeFlag = dic_nineteenFieldtype[i];
                                                                    }
                                                                    value = ReplaceSpecChar(Convert.ToString(result18[l][i]));
                                                                    if (JsonFieldName == "POMCode" && string.IsNullOrEmpty(value))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + SampMeasfilerowno + "] as Pom Code is mandatory in Sample Measurement sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                    else if (JsonFieldName == "POMCode" && !string.IsNullOrEmpty(value))
                                                                    {
                                                                        if (!PomCodeList.Contains(value))
                                                                        {
                                                                            PomCodeList.Add(value);
                                                                        }
                                                                        else
                                                                        {
                                                                            //goto SamplepomEnd;
                                                                        }
                                                                    }

                                                                    if (JsonFieldName == "POMName" && string.IsNullOrEmpty(value))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + SampMeasfilerowno + "] as Pom Name is mandatory in Sample Measurement sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                    if (JsonFieldName == "SampleCode" && string.IsNullOrEmpty(value))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + SampMeasfilerowno + "] as Sample Code is mandatory in Sample Measurement sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                    if (i == 0)
                                                                    {
                                                                        if (string.IsNullOrEmpty(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + SampMeasfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i >= 2 && i <= 8 || i == 15)
                                                                    {
                                                                        FieldValue jsonMeasSummaryfield = new FieldValue()
                                                                        {
                                                                            FieldName = JsonFieldName,
                                                                            Value = value
                                                                        };
                                                                        lstMeasSampSummaryFields.Add(jsonMeasSummaryfield);
                                                                    }
                                                                    SubEntityObj.fieldValues = lstMeasSampSummaryFields;
                                                                    SubEntityObj.subEntities = lstNestedSampSubEntity;
                                                                }
                                                                if (SubEntityObj.fieldValues.Count > 0)
                                                                {
                                                                    lstStyleMeasSampSubEntity.Add(SubEntityObj);
                                                                }
                                                            SamplepomEnd:;
                                                            }
                                                        }
                                                    }
                                                    #region Sizes
                                                    for (int l = 0; l < result18.Count(); l++)
                                                    {
                                                        var sss = StyleSizeRangeValues.Where(x => x.StartsWith(srange)).ToList();
                                                        foreach (var sr in sss)
                                                        {
                                                            var sizes = sr.Split(';');
                                                            if (sizes.Last() == result18[l][9].ToString())
                                                            {
                                                                NestedSubEntity SubEntityObj = new NestedSubEntity();
                                                                SubEntityObj.subEntity = "StyleSamplePomSizes";
                                                                List<FieldValue> lstMeasSampSummaryFields = new List<FieldValue>();
                                                                List<SubEntityInbound> lstNestedSampSubEntity = new List<SubEntityInbound>();
                                                                SampMeasfilerowno = SampMeasfilerowno + 1;
                                                                for (int i = 0; i < dataTable18.Columns.Count; i++)
                                                                {
                                                                    ExcelColumnName = dataTable18.Columns[i].ColumnName;
                                                                    if (dic_nineteen.TryGetValue(i, out JsonFieldName))
                                                                    {
                                                                        JsonFieldName = dic_nineteen[i];
                                                                    }
                                                                    else
                                                                    {
                                                                        JsonFieldName = ExcelColumnName;
                                                                    }
                                                                    if (dic_nineteenFieldtype.TryGetValue(i, out fieldtype))
                                                                    {
                                                                        fieldTypeFlag = dic_nineteenFieldtype[i];
                                                                    }
                                                                    value = ReplaceSpecChar(Convert.ToString(result18[l][i]));

                                                                    if (i == 0)
                                                                    {
                                                                        if (string.IsNullOrEmpty(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + SampMeasfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i >= 2 && i <= 5 || i >= 9 && i <= 14)
                                                                    {
                                                                        FieldValue jsonMeasSummaryfield = new FieldValue()
                                                                        {
                                                                            FieldName = JsonFieldName,
                                                                            Value = value
                                                                        };
                                                                        lstMeasSampSummaryFields.Add(jsonMeasSummaryfield);
                                                                    }
                                                                    SubEntityObj.fieldValues = lstMeasSampSummaryFields;
                                                                    SubEntityObj.subEntities = lstNestedSampSubEntity;
                                                                }
                                                                if (SubEntityObj.fieldValues.Count > 0)
                                                                {
                                                                    lstStyleMeasSampSubEntity.Add(SubEntityObj);
                                                                }
                                                            }
                                                        }
                                                    }
                                                    #endregion Sizes
                                                    #region Color
                                                    List<string> Colors = new List<string>();
                                                    for (int l = 0; l < result18.Count(); l++)
                                                    {
                                                        var sss = StyleSizeRangeValues.Where(x => x.StartsWith(srange)).ToList();
                                                        foreach (var sr in sss)
                                                        {
                                                            var sizes = sr.Split(';');
                                                            if (sizes.Last() == result18[l][9].ToString())
                                                            {
                                                                var colorval = "";
                                                                var sizeval = "";
                                                                NestedSubEntity SubEntityObj = new NestedSubEntity();
                                                                SubEntityObj.subEntity = "StyleMeasurementSampleColors";
                                                                List<FieldValue> lstMeasSampSummaryFields = new List<FieldValue>();
                                                                List<SubEntityInbound> lstNestedSampSubEntity = new List<SubEntityInbound>();
                                                                for (int i = 0; i < dataTable18.Columns.Count; i++)
                                                                {
                                                                    ExcelColumnName = dataTable18.Columns[i].ColumnName;
                                                                    if (dic_nineteen.TryGetValue(i, out JsonFieldName))
                                                                    {
                                                                        JsonFieldName = dic_nineteen[i];
                                                                    }
                                                                    else
                                                                    {
                                                                        JsonFieldName = ExcelColumnName;
                                                                    }
                                                                    if (dic_nineteenFieldtype.TryGetValue(i, out fieldtype))
                                                                    {
                                                                        fieldTypeFlag = dic_nineteenFieldtype[i];
                                                                    }
                                                                    value = ReplaceSpecChar(Convert.ToString(result18[l][i]));
                                                                    if (JsonFieldName == "Size")
                                                                    {
                                                                        sizeval = value;
                                                                    }
                                                                    if (JsonFieldName == "Color")
                                                                    {
                                                                        colorval = value;
                                                                    }
                                                                    sizeval = ReplaceSpecChar(Convert.ToString(result18[l][9]));
                                                                    colorval = ReplaceSpecChar(Convert.ToString(result18[l][10]));
                                                                    if (i == 9 || i == 10)
                                                                    {
                                                                        if (Colors.Contains(sizeval + "," + colorval))
                                                                        {
                                                                            goto colorsize;
                                                                        }
                                                                        else
                                                                        {
                                                                            if (i == 10)
                                                                            {
                                                                                Colors.Add(sizeval + "," + colorval);
                                                                            }
                                                                        }
                                                                        FieldValue jsonMeasSummaryfield = new FieldValue()
                                                                        {
                                                                            FieldName = JsonFieldName,
                                                                            Value = value
                                                                        };
                                                                        lstMeasSampSummaryFields.Add(jsonMeasSummaryfield);
                                                                    }
                                                                    SubEntityObj.fieldValues = lstMeasSampSummaryFields;
                                                                    SubEntityObj.subEntities = lstNestedSampSubEntity;
                                                                }
                                                                if (SubEntityObj.fieldValues.Count > 0)
                                                                {
                                                                    lstStyleMeasSampSubEntity.Add(SubEntityObj);
                                                                }
                                                            colorsize:;
                                                            }
                                                        }
                                                    }

                                                    #endregion Color
                                                    expression19 = Convert.ToString(Convert.ToString(dataTable19.Columns[0]) + "=" + "'" + primarykey + "'");
                                                    var result19 = dataTable19.AsEnumerable().Where(i => i.ItemArray[0].ToString().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[2].ToString().Trim().Equals(SampleCode.Trim())).ToList();
                                                    for (int l = 0; l < result19.Count(); l++)
                                                    {
                                                        NestedSubEntity SubEntityObj = new NestedSubEntity();
                                                        SubEntityObj.subEntity = "StyleSampleComments";
                                                        List<FieldValue> lstMeasSampCommentsFields = new List<FieldValue>();
                                                        List<SubEntityInbound> lstNestedSampCommentsSubEntity = new List<SubEntityInbound>();
                                                        SampMeascommentsfilerowno = SampMeascommentsfilerowno + 1;
                                                        for (int i = 0; i < dataTable19.Columns.Count; i++)
                                                        {
                                                            ExcelColumnName = dataTable19.Columns[i].ColumnName;
                                                            if (dic_twenty.TryGetValue(i, out JsonFieldName))
                                                            {
                                                                JsonFieldName = dic_twenty[i];
                                                            }
                                                            else
                                                            {
                                                                JsonFieldName = ExcelColumnName;
                                                            }
                                                            if (dic_twentyFieldtype.TryGetValue(i, out fieldtype))
                                                            {
                                                                fieldTypeFlag = dic_twentyFieldtype[i];
                                                            }
                                                            value = ReplaceSpecChar(Convert.ToString(result19[l][i]));
                                                            if (JsonFieldName == "SampleCode" && string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + SampMeascommentsfilerowno + "] as Sample Code is mandatory in Sample Measurement sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            if (i == 0)
                                                            {
                                                                if (string.IsNullOrEmpty(value))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + SampMeascommentsfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            if (i >= 2 && i <= 5)
                                                            {
                                                                if (i == 4)
                                                                {
                                                                    if (value.TrimStart().StartsWith(@"{\rtf", StringComparison.Ordinal))
                                                                    {
                                                                        System.Windows.Forms.RichTextBox rtBox = new System.Windows.Forms.RichTextBox();
                                                                        string rtfText = value.ToString();
                                                                        rtBox.Rtf = rtfText;
                                                                        string plainText = rtBox.Text;
                                                                        value = plainText;
                                                                    }
                                                                }
                                                                FieldValue jsonMeasSummaryfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstMeasSampCommentsFields.Add(jsonMeasSummaryfield);
                                                            }
                                                            SubEntityObj.fieldValues = lstMeasSampCommentsFields;
                                                            SubEntityObj.subEntities = lstNestedSampCommentsSubEntity;
                                                        }
                                                        if (SubEntityObj.fieldValues.Count > 0)
                                                        {
                                                            lstStyleMeasSampSubEntity.Add(SubEntityObj);
                                                        }
                                                    }
                                                    styleMeasSampobj.subEntities = lstStyleMeasSampSubEntity;
                                                    lstStyleMeasurementsamples.Add(styleMeasSampobj);
                                                }
                                            }
                                        styleMeasurementSamplesEnd:;
                                            #endregion

                                            #region StyleBom
                                            bool isnumbom;
                                            Double num1bom = 0;
                                            expression10 = Convert.ToString(dataTable9.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result9 = dataTable9.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            #region bomline 
                                            expression11 = Convert.ToString(dataTable10.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result10 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            #endregion bomline 

                                            if (result9.Count > 0)
                                            {
                                                StyleBOM styleBOM1 = new StyleBOM();
                                                styleBOM1.FieldValues = new List<FieldValue>();
                                                styleBOM1.subEntities = new List<NestedSubEntity>();

                                                for (int j = 0; j < result9.Count; j++)
                                                {
                                                    List<FieldValue> StyleBOMFieldvalues1 = new List<FieldValue>();

                                                    #region Bom Main Infor insert
                                                    for (int i = 0; i < dataTable9.Columns.Count; i++)
                                                    {
                                                        bomexcelrow++;
                                                        ExcelColumnName = dataTable9.Columns[i].ColumnName;
                                                        if (dic_ten.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_ten[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_tenFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_tenFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result9[j][i]));
                                                        //commented by Vinay 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}
                                                        if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Number is mandatory in BOM sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            goto EndOfStyleBOM;
                                                        }

                                                        if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Name is mandatory in BOM sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            goto EndOfStyleBOM;
                                                        }

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }

                                                        if (Stylebomexist == 0)
                                                        {
                                                            if (i > 0 && i != 1)
                                                            {
                                                                if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                {
                                                                    if (Stylebomexistflag == 0)
                                                                    {
                                                                        //Stylebomexistflag = 1;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    Stylebomexistflag = 0;
                                                                }

                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleBOMFieldvalues1.Add(jsonbomfieldvalue);
                                                            }
                                                        }
                                                    EndOfStyleBOM:;
                                                    }
                                                    styleBOM1.FieldValues = StyleBOMFieldvalues1;
                                                    #endregion

                                                    if (result10.Count > 0)
                                                    {
                                                        #region tetsing code for uniq data
                                                        //////////////////var result = result10.AsEnumerable()
                                                        //////////////////   .Select(p => new
                                                        //////////////////   {
                                                        //////////////////       BomNo = p.Field<object>(dataTable10.Columns[4]),
                                                        //////////////////       BomNo1 = p.Field<object>(dataTable10.Columns[21]),
                                                        //////////////////       BomNo2 = p.Field<object>(dataTable10.Columns[22]),
                                                        //////////////////       BomNo3 = p.Field<object>(dataTable10.Columns[20]),
                                                        //////////////////       //BomNo4 = p.Field<object>(dataTable10.Columns[18])
                                                        //////////////////   }).Distinct().ToList();

                                                        //////////////////foreach (var t in result)
                                                        //////////////////{
                                                        //////////////////    var q = t.BomNo.ToString();
                                                        //////////////////    var a = t.BomNo1.ToString();
                                                        //////////////////    var a1 = t.BomNo2.ToString();
                                                        //////////////////    var a2 = t.BomNo3;
                                                        //////////////////    //var a3 = t.BomNo4;

                                                        //////////////////    var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) 
                                                        //////////////////                                                  && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) 
                                                        //////////////////                                                  && i.ItemArray[4].ToString().Trim().Equals(q)
                                                        //////////////////                                                  && i.ItemArray[21].ToString().Trim().Equals(a)
                                                        //////////////////                                                  && i.ItemArray[22].ToString().Trim().Equals(a1)
                                                        //////////////////                                                  && i.ItemArray[20].ToString().Trim().Equals(a2)
                                                        //////////////////                                                  ).ToList();

                                                        //////////////////    var dtPurchaseOrder1 = result10
                                                        //////////////////                     .AsEnumerable()
                                                        //////////////////                     .Distinct(DataRowComparer.Default)
                                                        //////////////////                     .CopyToDataTable<DataRow>();

                                                        //////////////////    var dtPurchaseOrder = result167
                                                        //////////////////                      .AsEnumerable()
                                                        //////////////////                      .Distinct(DataRowComparer.Default)
                                                        //////////////////                      .CopyToDataTable<DataRow>();
                                                        //////////////////}
                                                        #endregion


                                                        var dresult = result10.AsEnumerable()
                                                                   .Select(p => new
                                                                   {
                                                                       Address = p.Field<object>(dataTable10.Columns[4]),
                                                                       Address1 = p.Field<object>(dataTable10.Columns[20]),
                                                                       Address2 = p.Field<object>(dataTable10.Columns[21]),
                                                                       Address3 = p.Field<object>(dataTable10.Columns[22])
                                                                   }).Distinct().ToList();
                                                        foreach (var t in dresult.ToList())
                                                        {
                                                            var qq1 = "";
                                                            var stylec1 = "";
                                                            var bomc1 = "";
                                                            var q = "";
                                                            if (t.Address == null || t.Address == "")
                                                            {
                                                                logflag = 1;
                                                                flagStopExecution = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + primarykey + "  as Bomline has Blank BOM Number Time: -" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                q = t.Address.ToString();
                                                            }
                                                            if (t.Address1 == null)
                                                            {
                                                                //stylec1 = t.Address2.ToString();
                                                                //bomc1 = t.Address3.ToString();
                                                                stylec1 = t.Address2 == null || t.Address2.ToString() == "" ? "" : t.Address2.ToString();
                                                                bomc1 = t.Address3 == null || t.Address3.ToString() == "" ? "" : t.Address3.ToString();

                                                                var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[21].ToString().Trim().Equals(stylec1) && i.ItemArray[22].ToString().Trim().Equals(bomc1)).ToList();
                                                                //var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q)).ToList();
                                                                if (result167.Count > 0)
                                                                {
                                                                    if (result167.Count != 1)
                                                                    {
                                                                        logflag = 1;
                                                                        flagStopExecution = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + primarykey + "  as Bomline " + q + " is duplicated" + " Time: -" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                qq1 = t.Address1.ToString();
                                                                //stylec1 = t.Address2.ToString();
                                                                //bomc1 = t.Address3.ToString();
                                                                stylec1 = t.Address2 == null || t.Address2.ToString() == "" ? "" : t.Address2.ToString();
                                                                bomc1 = t.Address3 == null || t.Address3.ToString() == "" ? "" : t.Address3.ToString();

                                                                //#region if bomlinesizerange not empty

                                                                //var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[20].ToString().Trim().Equals(qq1)).ToList();
                                                                var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[20].ToString().Trim().Equals(qq1) && i.ItemArray[21].ToString().Trim().Equals(stylec1) && i.ItemArray[22].ToString().Trim().Equals(bomc1)).ToList();
                                                                if (result167.Count > 0)
                                                                {
                                                                    if (result167.Count != 1)
                                                                    {
                                                                        logflag = 1;
                                                                        flagStopExecution = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + primarykey + "  as Bomline " + q + " is duplicated" + " Time: -" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        if (logflag != 1)
                                                        {
                                                            var result = result10.AsEnumerable()
                                                                   .Select(p => new
                                                                   {
                                                                       Address = p.Field<object>(dataTable10.Columns[4]),
                                                                       Address1 = p.Field<object>(dataTable10.Columns[20]),
                                                                       Address2 = p.Field<object>(dataTable10.Columns[33])
                                                                   }).Distinct().ToList();


                                                            foreach (var t in result.ToList())
                                                            {
                                                                var qq1 = "";
                                                                var part = "";
                                                                var q = t.Address.ToString();

                                                                if (t.Address1 == null || t.Address1 == "")
                                                                {
                                                                    #region if bomline sizerange empty
                                                                    var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[20].Equals(t.Address1)).ToList();
                                                                    if (t.Address2 == null || t.Address2 == "")
                                                                    {
                                                                        part = null;
                                                                        result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q)).ToList();
                                                                    }
                                                                    else
                                                                    {
                                                                        part = t.Address2.ToString();
                                                                        result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[33].ToString().Trim().Equals(part)).ToList();
                                                                    }
                                                                    // changes done by Vinay
                                                                    int res12 = 0;
                                                                    foreach (var tt in result167)
                                                                    {
                                                                        var qq = tt.ItemArray[20].ToString();
                                                                        if (qq == "")
                                                                        {
                                                                            res12++;
                                                                        }
                                                                    }
                                                                    //
                                                                    if (result167.Count > 0)
                                                                    {
                                                                        //
                                                                        Dictionary<int, string> colst = new Dictionary<int, string>();                                     //
                                                                        int m = 0;
                                                                    Bomduplicatestart:
                                                                        //

                                                                        var dtPurchaseOrder = result167
                                                                                      .AsEnumerable()
                                                                                      .Distinct(DataRowComparer.Default)
                                                                                      .CopyToDataTable<DataRow>();

                                                                        List<NestedSubEntity> StyleBOMsubEntities = new List<NestedSubEntity>();
                                                                        NestedSubEntity bom = new NestedSubEntity();
                                                                        bom.subEntity = "BOMLine";
                                                                        bom.subEntities = new List<SubEntityInbound>();

                                                                        #region bomline insert
                                                                        //for (int l = 0; l < result.Count; l++)
                                                                        for (int l = 0; l < 1; l++)
                                                                        {
                                                                            //List<NestedSubEntity> StyleBOMsubEntities = new List<NestedSubEntity>();
                                                                            //NestedSubEntity bom = new NestedSubEntity();
                                                                            //bom.subEntity = "BOMLine";
                                                                            //bom.subEntities = new List<SubEntityInbound>();
                                                                            List<FieldValue> StyleBOMFieldvalues = new List<FieldValue>();
                                                                            for (int i = 0; i < dtPurchaseOrder.Columns.Count; i++)
                                                                            {
                                                                                bomexcelrow++;
                                                                                ExcelColumnName = dataTable10.Columns[i].ColumnName;
                                                                                if (dic_eleven.TryGetValue(i, out JsonFieldName))
                                                                                {
                                                                                    JsonFieldName = dic_eleven[i];
                                                                                }
                                                                                else
                                                                                {
                                                                                    JsonFieldName = ExcelColumnName;
                                                                                }

                                                                                if (dic_elevenFieldtype.TryGetValue(i, out fieldtype))
                                                                                {
                                                                                    fieldTypeFlag = dic_elevenFieldtype[i];
                                                                                }

                                                                                value = ReplaceSpecChar(Convert.ToString(result167[m][i]).Trim());
                                                                                if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value) && value.Length > 6)
                                                                                {
                                                                                    if (value.Length > 6)
                                                                                    {
                                                                                        logflag = 1;
                                                                                        flagStopExecution = 1;
                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                        goto flagStop;
                                                                                    }
                                                                                }

                                                                                if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                                                {
                                                                                    logflag = 1;
                                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Number is mandatory in BOM sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    goto EndOfStyleBOM;
                                                                                }

                                                                                if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                                                {
                                                                                    logflag = 1;
                                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Name is mandatory in BOM sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    goto EndOfStyleBOM;
                                                                                }

                                                                                if (i == 0)
                                                                                {
                                                                                    if (string.IsNullOrEmpty(value))
                                                                                    {
                                                                                        logflag = 1;
                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    }
                                                                                }

                                                                                if (Stylebomexist == 0)
                                                                                {

                                                                                    if (i > 1 && i < 18 || i > 22)
                                                                                    {
                                                                                        #region normal field adding
                                                                                        if (i == 26 || i == 28)
                                                                                        {
                                                                                            if (i == 28)
                                                                                            {
                                                                                                if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                {
                                                                                                    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                    {
                                                                                                        if (Stylebomexistflag == 0)
                                                                                                        {
                                                                                                            //Stylebomexistflag = 1;
                                                                                                        }
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        Stylebomexistflag = 0;
                                                                                                    }

                                                                                                    bom.subEntity = "BOMLine";
                                                                                                    bom.subEntities = new List<SubEntityInbound>();

                                                                                                    FieldValue jsonbomfieldvalue2 = new FieldValue()
                                                                                                    {
                                                                                                        FieldName = JsonFieldName,
                                                                                                        Value = value
                                                                                                    };
                                                                                                    //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                    //{
                                                                                                    StyleBOMFieldvalues.Add(jsonbomfieldvalue2);
                                                                                                    bom.fieldValues = StyleBOMFieldvalues;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    isnumbom = Double.TryParse(Convert.ToString(value), out num1bom);
                                                                                                    if (!isnumbom)
                                                                                                    {
                                                                                                        logflag = 1;
                                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in BOM-Lines sheet." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (Convert.ToDouble(value) < 0 || Convert.ToDouble(value) > 100)
                                                                                                        {
                                                                                                            logflag = 1;
                                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive OR more than 100% in BOM-Lines sheet." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                            {
                                                                                                                if (Stylebomexistflag == 0)
                                                                                                                {
                                                                                                                    //Stylebomexistflag = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                Stylebomexistflag = 0;
                                                                                                            }

                                                                                                            bom.subEntity = "BOMLine";
                                                                                                            bom.subEntities = new List<SubEntityInbound>();

                                                                                                            FieldValue jsonbomfieldvalue2 = new FieldValue()
                                                                                                            {
                                                                                                                FieldName = JsonFieldName,
                                                                                                                Value = value
                                                                                                            };
                                                                                                            //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                            //{
                                                                                                            StyleBOMFieldvalues.Add(jsonbomfieldvalue2);
                                                                                                            bom.fieldValues = StyleBOMFieldvalues;
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }

                                                                                            if (i == 26)
                                                                                            {
                                                                                                if (value == null | string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                {
                                                                                                    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                    {
                                                                                                        if (Stylebomexistflag == 0)
                                                                                                        {
                                                                                                            //Stylebomexistflag = 1;
                                                                                                        }
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        Stylebomexistflag = 0;
                                                                                                    }

                                                                                                    bom.subEntity = "BOMLine";
                                                                                                    bom.subEntities = new List<SubEntityInbound>();

                                                                                                    FieldValue jsonbomfieldvalue1 = new FieldValue()
                                                                                                    {
                                                                                                        FieldName = JsonFieldName,
                                                                                                        Value = value
                                                                                                    };
                                                                                                    //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                    //{
                                                                                                    StyleBOMFieldvalues.Add(jsonbomfieldvalue1);
                                                                                                    bom.fieldValues = StyleBOMFieldvalues;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    isnumbom = Double.TryParse(Convert.ToString(value), out num1bom);
                                                                                                    if (!isnumbom)
                                                                                                    {
                                                                                                        logflag = 1;
                                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in BOM-Lines sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (Convert.ToDouble(value) < 0)
                                                                                                        {
                                                                                                            logflag = 1;
                                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in BOM-Lines sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                            {
                                                                                                                if (Stylebomexistflag == 0)
                                                                                                                {
                                                                                                                    //Stylebomexistflag = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                Stylebomexistflag = 0;
                                                                                                            }

                                                                                                            bom.subEntity = "BOMLine";
                                                                                                            bom.subEntities = new List<SubEntityInbound>();

                                                                                                            FieldValue jsonbomfieldvalue1 = new FieldValue()
                                                                                                            {
                                                                                                                FieldName = JsonFieldName,
                                                                                                                Value = value
                                                                                                            };
                                                                                                            //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                            //{
                                                                                                            StyleBOMFieldvalues.Add(jsonbomfieldvalue1);
                                                                                                            bom.fieldValues = StyleBOMFieldvalues;
                                                                                                        }
                                                                                                    }
                                                                                                }

                                                                                            }
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                            {
                                                                                                if (Stylebomexistflag == 0)
                                                                                                {
                                                                                                    //Stylebomexistflag = 1;
                                                                                                }
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                Stylebomexistflag = 0;
                                                                                            }

                                                                                            bom.subEntity = "BOMLine";
                                                                                            bom.subEntities = new List<SubEntityInbound>();

                                                                                            FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                            {
                                                                                                FieldName = JsonFieldName,
                                                                                                Value = value
                                                                                            };
                                                                                            //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                            //{
                                                                                            StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                            bom.fieldValues = StyleBOMFieldvalues;
                                                                                        }

                                                                                        #endregion
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (value.ToUpper() != "MATERIAL")
                                                                                        {
                                                                                            //var qq = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q)).Select(p => p.ItemArray[18]).Distinct().ToList();
                                                                                            if (i == 19)
                                                                                            {
                                                                                                var resultsize = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q)).Select(p => p.ItemArray[19]).Distinct().ToList();

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Component Size Range",
                                                                                                    Value = string.Join(",", resultsize)
                                                                                                };
                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }
                                                                                            if (i == 20)
                                                                                            {
                                                                                                var resultsize = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1)).Select(p => p.ItemArray[20]).Distinct().ToList();

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Component Size Code",
                                                                                                    Value = string.Join(",", resultsize)
                                                                                                };

                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }
                                                                                            if (i == 18)
                                                                                            {
                                                                                                var resultsize = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1)).Select(p => p.ItemArray[18]).Distinct().ToList();

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Style Size Code",
                                                                                                    Value = string.Join(",", resultsize)
                                                                                                };

                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }

                                                                                            if (i == 21)
                                                                                            {
                                                                                                var result01 = (dynamic)null;
                                                                                                List<string> result01s = new List<string>();

                                                                                                if (part == null)
                                                                                                {
                                                                                                    result01 = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1)).Select(p => p.ItemArray[21] + "," + p.ItemArray[22]).Distinct().ToList();
                                                                                                    //Changes done by Vinay
                                                                                                    int z = 1;
                                                                                                    foreach (var res in result01)
                                                                                                    {
                                                                                                        var a = res.ToString().Split(',');
                                                                                                        if (colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            int resex = 0;
                                                                                                            foreach (var res123 in result01s)
                                                                                                            {
                                                                                                                var ressplit = res123.ToString().Split(',');
                                                                                                                if (ressplit[0] == a[0])
                                                                                                                {
                                                                                                                    resex = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            if (resex == 0)
                                                                                                            {
                                                                                                                colst.Add(z, a[0]);
                                                                                                                result01s.Add(res.ToString());
                                                                                                            }
                                                                                                            z++;
                                                                                                        }
                                                                                                        else if (!colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            colst.Add(z, a[0]);
                                                                                                            result01s.Add(res.ToString());
                                                                                                            z++;
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            z++;
                                                                                                        }
                                                                                                    }
                                                                                                    //
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    result01 = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1) && p.ItemArray[33].ToString().Trim().Equals(part)).Select(p => p.ItemArray[21] + "," + p.ItemArray[22]).Distinct().ToList();
                                                                                                    //Changes done by Vinay
                                                                                                    int z = 1;
                                                                                                    foreach (var res in result01)
                                                                                                    {
                                                                                                        var a = res.ToString().Split(',');
                                                                                                        if (colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            int resex = 0;
                                                                                                            foreach (var res123 in result01s)
                                                                                                            {
                                                                                                                var ressplit = res123.ToString().Split(',');
                                                                                                                if (ressplit[0] == a[0])
                                                                                                                {
                                                                                                                    resex = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            if (resex == 0)
                                                                                                            {
                                                                                                                colst.Add(z, a[0]);
                                                                                                                result01s.Add(res.ToString());
                                                                                                            }
                                                                                                            z++;
                                                                                                        }
                                                                                                        else if (!colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            colst.Add(z, a[0]);
                                                                                                            result01s.Add(res.ToString());
                                                                                                            z++;
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            z++;
                                                                                                        }
                                                                                                    }
                                                                                                    //
                                                                                                }
                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Style Color Code",
                                                                                                    //Value = string.Join(";", result01.Select(p => p.BomNo1))
                                                                                                    Value = string.Join(";", result01s)
                                                                                                };

                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            EndOfStyleBOM:;
                                                                            }
                                                                        }
                                                                        styleBOM1.subEntities.Add(bom);
                                                                        #endregion
                                                                        if (res12 != colst.Count)
                                                                        {
                                                                            m++;
                                                                            goto Bomduplicatestart;
                                                                        }
                                                                        #endregion
                                                                    }
                                                                    else
                                                                    {
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    qq1 = t.Address1.ToString();
                                                                    var result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[20].Equals(t.Address1)).ToList();
                                                                    if (t.Address2 == null || t.Address2 == "")
                                                                    {
                                                                        part = null;
                                                                        result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[20].ToString().Trim().Equals(qq1)).ToList();
                                                                    }
                                                                    else
                                                                    {
                                                                        part = t.Address2.ToString();
                                                                        result167 = dataTable10.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[4].ToString().Trim().Equals(q) && i.ItemArray[20].ToString().Trim().Equals(qq1) && i.ItemArray[33].ToString().Trim().Equals(part)).ToList();
                                                                    }
                                                                    #region if bomlinesizerange not empty

                                                                    int res12 = 0;
                                                                    foreach (var tt in result167)
                                                                    {
                                                                        var qq = tt.ItemArray[20].ToString();
                                                                        if (qq != "")
                                                                        {
                                                                            res12++;
                                                                        }
                                                                    }
                                                                    if (result167.Count > 0)
                                                                    {
                                                                        //
                                                                        Dictionary<int, string> colst = new Dictionary<int, string>();                                     //
                                                                        int m = 0;
                                                                    Bomduplicatestart:
                                                                        //
                                                                        var dtPurchaseOrder = result167
                                                                                 .AsEnumerable()
                                                                                 .Distinct(DataRowComparer.Default)
                                                                                 .CopyToDataTable<DataRow>();

                                                                        List<NestedSubEntity> StyleBOMsubEntities = new List<NestedSubEntity>();
                                                                        NestedSubEntity bom = new NestedSubEntity();
                                                                        bom.subEntity = "BOMLine";
                                                                        bom.subEntities = new List<SubEntityInbound>();

                                                                        #region bomline insert
                                                                        for (int l = 0; l < 1; l++)
                                                                        {
                                                                            //List<NestedSubEntity> StyleBOMsubEntities = new List<NestedSubEntity>();
                                                                            //NestedSubEntity bom = new NestedSubEntity();
                                                                            //bom.subEntity = "BOMLine";
                                                                            //bom.subEntities = new List<SubEntityInbound>();
                                                                            List<FieldValue> StyleBOMFieldvalues = new List<FieldValue>();
                                                                            for (int i = 0; i < dtPurchaseOrder.Columns.Count; i++)
                                                                            {
                                                                                bomexcelrow++;
                                                                                ExcelColumnName = dataTable10.Columns[i].ColumnName;
                                                                                if (dic_eleven.TryGetValue(i, out JsonFieldName))
                                                                                {
                                                                                    JsonFieldName = dic_eleven[i];
                                                                                }
                                                                                else
                                                                                {
                                                                                    JsonFieldName = ExcelColumnName;
                                                                                }

                                                                                if (dic_elevenFieldtype.TryGetValue(i, out fieldtype))
                                                                                {
                                                                                    fieldTypeFlag = dic_elevenFieldtype[i];
                                                                                }

                                                                                value = ReplaceSpecChar(Convert.ToString(result167[m][i]).Trim());
                                                                                if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value) && value.Length > 6)
                                                                                {
                                                                                    if (value.Length > 6)
                                                                                    {
                                                                                        logflag = 1;
                                                                                        flagStopExecution = 1;
                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                        goto flagStop;
                                                                                    }
                                                                                }

                                                                                if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                                                {
                                                                                    logflag = 1;
                                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Number is mandatory in BOM sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    goto EndOfStyleBOM;
                                                                                }

                                                                                if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                                                {
                                                                                    logflag = 1;
                                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Name is mandatory in BOM sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    goto EndOfStyleBOM;
                                                                                }

                                                                                if (i == 0)
                                                                                {
                                                                                    if (string.IsNullOrEmpty(value))
                                                                                    {
                                                                                        logflag = 1;
                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    }
                                                                                }

                                                                                if (Stylebomexist == 0)
                                                                                {
                                                                                    if (i > 1 && i < 18 || i > 22)
                                                                                    {
                                                                                        #region normal field adding
                                                                                        if (i == 26 || i == 28)
                                                                                        {
                                                                                            if (i == 28)
                                                                                            {
                                                                                                if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                {
                                                                                                    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                    {
                                                                                                        if (Stylebomexistflag == 0)
                                                                                                        {
                                                                                                            //Stylebomexistflag = 1;
                                                                                                        }
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        Stylebomexistflag = 0;
                                                                                                    }

                                                                                                    bom.subEntity = "BOMLine";
                                                                                                    bom.subEntities = new List<SubEntityInbound>();

                                                                                                    FieldValue jsonbomfieldvalue2 = new FieldValue()
                                                                                                    {
                                                                                                        FieldName = JsonFieldName,
                                                                                                        Value = value
                                                                                                    };
                                                                                                    //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                    //{
                                                                                                    StyleBOMFieldvalues.Add(jsonbomfieldvalue2);
                                                                                                    bom.fieldValues = StyleBOMFieldvalues;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    isnumbom = Double.TryParse(Convert.ToString(value), out num1bom);
                                                                                                    if (!isnumbom)
                                                                                                    {
                                                                                                        logflag = 1;
                                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in BOM-Lines sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (Convert.ToDouble(value) < 0 || Convert.ToDouble(value) > 100)
                                                                                                        {
                                                                                                            logflag = 1;
                                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive OR more than 100% in BOM-Lines sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                            {
                                                                                                                if (Stylebomexistflag == 0)
                                                                                                                {
                                                                                                                    //Stylebomexistflag = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                Stylebomexistflag = 0;
                                                                                                            }

                                                                                                            bom.subEntity = "BOMLine";
                                                                                                            bom.subEntities = new List<SubEntityInbound>();

                                                                                                            FieldValue jsonbomfieldvalue2 = new FieldValue()
                                                                                                            {
                                                                                                                FieldName = JsonFieldName,
                                                                                                                Value = value
                                                                                                            };
                                                                                                            //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                            //{
                                                                                                            StyleBOMFieldvalues.Add(jsonbomfieldvalue2);
                                                                                                            bom.fieldValues = StyleBOMFieldvalues;
                                                                                                        }
                                                                                                    }
                                                                                                }

                                                                                            }

                                                                                            if (i == 26)
                                                                                            {
                                                                                                if (value == null | string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                {
                                                                                                    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                    {
                                                                                                        if (Stylebomexistflag == 0)
                                                                                                        {
                                                                                                            //Stylebomexistflag = 1;
                                                                                                        }
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        Stylebomexistflag = 0;
                                                                                                    }

                                                                                                    bom.subEntity = "BOMLine";
                                                                                                    bom.subEntities = new List<SubEntityInbound>();

                                                                                                    FieldValue jsonbomfieldvalue1 = new FieldValue()
                                                                                                    {
                                                                                                        FieldName = JsonFieldName,
                                                                                                        Value = value
                                                                                                    };
                                                                                                    //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                    //{
                                                                                                    StyleBOMFieldvalues.Add(jsonbomfieldvalue1);
                                                                                                    bom.fieldValues = StyleBOMFieldvalues;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    isnumbom = Double.TryParse(Convert.ToString(value), out num1bom);
                                                                                                    if (!isnumbom)
                                                                                                    {
                                                                                                        logflag = 1;
                                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in BOM-Lines sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                    }
                                                                                                    else
                                                                                                    {
                                                                                                        if (Convert.ToDouble(value) < 0)
                                                                                                        {
                                                                                                            logflag = 1;
                                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in BOM-Lines sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                                            {
                                                                                                                if (Stylebomexistflag == 0)
                                                                                                                {
                                                                                                                    //Stylebomexistflag = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            else
                                                                                                            {
                                                                                                                Stylebomexistflag = 0;
                                                                                                            }

                                                                                                            bom.subEntity = "BOMLine";
                                                                                                            bom.subEntities = new List<SubEntityInbound>();

                                                                                                            FieldValue jsonbomfieldvalue1 = new FieldValue()
                                                                                                            {
                                                                                                                FieldName = JsonFieldName,
                                                                                                                Value = value
                                                                                                            };
                                                                                                            //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                                            //{
                                                                                                            StyleBOMFieldvalues.Add(jsonbomfieldvalue1);
                                                                                                            bom.fieldValues = StyleBOMFieldvalues;
                                                                                                        }
                                                                                                    }
                                                                                                }

                                                                                            }
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                            {
                                                                                                if (Stylebomexistflag == 0)
                                                                                                {
                                                                                                    //Stylebomexistflag = 1;
                                                                                                }
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                Stylebomexistflag = 0;
                                                                                            }

                                                                                            bom.subEntity = "BOMLine";
                                                                                            bom.subEntities = new List<SubEntityInbound>();

                                                                                            FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                            {
                                                                                                FieldName = JsonFieldName,
                                                                                                Value = value
                                                                                            };
                                                                                            //if (Convert.ToString(jsonbomfieldvalue.Value) != null)
                                                                                            //{
                                                                                            StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                            bom.fieldValues = StyleBOMFieldvalues;
                                                                                        }
                                                                                        #endregion
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (value.ToUpper() != "MATERIAL")
                                                                                        {
                                                                                            //var qq = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q)).Select(p => p.ItemArray[18]).Distinct().ToList();


                                                                                            if (i == 19)
                                                                                            {
                                                                                                var resultsize = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q)).Select(p => p.ItemArray[19]).Distinct().ToList();

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Component Size Range",
                                                                                                    Value = string.Join(",", resultsize)
                                                                                                };
                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }
                                                                                            if (i == 20)
                                                                                            {
                                                                                                var resultsize = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1)).Select(p => p.ItemArray[20]).Distinct().ToList();

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Component Size Code",
                                                                                                    Value = string.Join(",", resultsize)
                                                                                                };

                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }
                                                                                            if (i == 18)
                                                                                            {
                                                                                                var resultsize = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1)).Select(p => p.ItemArray[18]).Distinct().ToList();

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Style Size Code",
                                                                                                    Value = string.Join(",", resultsize)
                                                                                                };

                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }

                                                                                            if (i == 21)
                                                                                            {
                                                                                                //var result01 = dataTable10.AsEnumerable()
                                                                                                //.Select(p => new
                                                                                                //{
                                                                                                //    BomNo1 = p.Field<object>(dataTable10.Columns[21]) + "," + p.Field<object>(dataTable10.Columns[22]),
                                                                                                //}).Distinct().ToList();

                                                                                                var result01 = (dynamic)null;
                                                                                                List<string> result01s = new List<string>();

                                                                                                if (part == null)
                                                                                                {
                                                                                                    result01 = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1)).Select(p => p.ItemArray[21] + "," + p.ItemArray[22]).Distinct().ToList();

                                                                                                    //Changes done by Vinay
                                                                                                    int z = 1;
                                                                                                    foreach (var res in result01)
                                                                                                    {
                                                                                                        var a = res.ToString().Split(',');
                                                                                                        if (colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            int resex = 0;
                                                                                                            foreach (var res123 in result01s)
                                                                                                            {
                                                                                                                var ressplit = res123.ToString().Split(',');
                                                                                                                if (ressplit[0] == a[0])
                                                                                                                {
                                                                                                                    resex = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            if (resex == 0)
                                                                                                            {
                                                                                                                colst.Add(z, a[0]);
                                                                                                                result01s.Add(res.ToString());
                                                                                                            }
                                                                                                            z++;
                                                                                                        }
                                                                                                        else if (!colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            colst.Add(z, a[0]);
                                                                                                            result01s.Add(res.ToString());
                                                                                                            z++;
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            z++;
                                                                                                        }
                                                                                                    }
                                                                                                    //
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    result01 = dataTable10.AsEnumerable().Where(p => p.ItemArray[0].ToString().Trim().Equals(primarykey) && p.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && p.ItemArray[4].ToString().Trim().Equals(q) && p.ItemArray[20].ToString().Trim().Equals(qq1) && p.ItemArray[33].ToString().Trim().Equals(part)).Select(p => p.ItemArray[21] + "," + p.ItemArray[22]).Distinct().ToList();
                                                                                                    //Changes done by Vinay
                                                                                                    int z = 1;
                                                                                                    foreach (var res in result01)
                                                                                                    {
                                                                                                        var a = res.ToString().Split(',');
                                                                                                        if (colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            int resex = 0;
                                                                                                            foreach (var res123 in result01s)
                                                                                                            {
                                                                                                                var ressplit = res123.ToString().Split(',');
                                                                                                                if (ressplit[0] == a[0])
                                                                                                                {
                                                                                                                    resex = 1;
                                                                                                                }
                                                                                                            }
                                                                                                            if (resex == 0)
                                                                                                            {
                                                                                                                colst.Add(z, a[0]);
                                                                                                                result01s.Add(res.ToString());
                                                                                                            }
                                                                                                            z++;
                                                                                                        }
                                                                                                        else if (!colst.ContainsValue(a[0]) && !colst.ContainsKey(z))
                                                                                                        {
                                                                                                            colst.Add(z, a[0]);
                                                                                                            result01s.Add(res.ToString());
                                                                                                            z++;
                                                                                                        }
                                                                                                        else
                                                                                                        {
                                                                                                            z++;
                                                                                                        }
                                                                                                    }
                                                                                                    //
                                                                                                }

                                                                                                FieldValue jsonbomfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = "Style Color Code",
                                                                                                    //Value = string.Join(";", result01.Select(p => p.BomNo1))
                                                                                                    Value = string.Join(";", result01s)
                                                                                                };

                                                                                                StyleBOMFieldvalues.Add(jsonbomfieldvalue);
                                                                                                bom.fieldValues = StyleBOMFieldvalues;
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            EndOfStyleBOM:;
                                                                            }
                                                                        }
                                                                        styleBOM1.subEntities.Add(bom);


                                                                        if (res12 != colst.Count)
                                                                        {
                                                                            m++;
                                                                            goto Bomduplicatestart;
                                                                        }
                                                                        #endregion
                                                                    }
                                                                    else
                                                                    {
                                                                        //logflag = 1;
                                                                        //System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Component Size Code:[" + qq1 + "] is found in multiple BOMLine sheet." + " " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        //goto EndOfStyleBOM;
                                                                    }
                                                                    #endregion
                                                                }
                                                                //if (rescount != colst.Count)
                                                                //{
                                                                //    goto Bomduplicatestart;
                                                                //}
                                                            }
                                                        }

                                                    }
                                                    lststyleStyleBOM.Add(styleBOM1);
                                                }
                                            }

                                            #endregion

                                            #region StyleCareAndContent
                                            int careandcanexcelrow = 0;
                                            bool isnumcare;
                                            double num1care = 0;
                                            StyleCareAndContent lstStyleCareAndContentFieldvalues = new StyleCareAndContent();
                                            List<FieldValue> StyleCareAndContentFieldvaluesfirst = new List<FieldValue>();
                                            expression12 = Convert.ToString(dataTable11.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result11 = dataTable11.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            expression13 = Convert.ToString(dataTable12.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result12 = dataTable12.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            expression13 = Convert.ToString(dataTable13.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result13 = dataTable13.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            expression14 = Convert.ToString(dataTable14.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result14 = dataTable14.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            if (result11.Count > 0)
                                            {
                                                var distinctCareCode = (from Unique1 in result12.Where(i => i.ItemArray[1].ToString().Trim().Equals(secondprimarykey))
                                                                        select Unique1.Field<object>(dataTable12.Columns[2])).ToList();
                                                for (int j = 0; j < 1; j++)
                                                {
                                                    #region caremaininfo
                                                    for (int i = 0; i < dataTable11.Columns.Count; i++)
                                                    {
                                                        careandcanexcelrow++;

                                                        ExcelColumnName = dataTable11.Columns[i].ColumnName;
                                                        if (dic_twelve.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_twelve[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_twelveFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_twelveFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result11[j][i]));
                                                        //commented by Vinay 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}
                                                        if (JsonFieldName == "StyleNumber" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Care Code is mandatory in CareAndContent sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                        {
                                                            careandcontentexist = 1;
                                                        }
                                                        else
                                                        {
                                                            careandcontentexist = 0;
                                                        }

                                                        if (careandcontentexist == 0)
                                                        {
                                                            if (i > 1)
                                                            {
                                                                FieldValue jsoncaremaininfofieldvalue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleCareAndContentFieldvaluesfirst.Add(jsoncaremaininfofieldvalue);
                                                            }
                                                            lstStyleCareAndContentFieldvalues.FieldValues = (StyleCareAndContentFieldvaluesfirst);
                                                        }
                                                    }
                                                    #endregion

                                                    #region Care subentites
                                                    //for (int l = 0; l < result12.Count; l++)
                                                    //{
                                                    // List<SubEntityInbound> StyleCareAndContentsubEntities = new List<SubEntityInbound>();

                                                    #region care sysmbol
                                                    //for (int i = 0; i < dataTable12.Columns.Count; i++)
                                                    //{
                                                    //    ExcelColumnName = dataTable12.Columns[i].ColumnName;
                                                    //    //MeasExcelRowno = MeasExcelRowno + 1;
                                                    //    if (dic_thirteen.TryGetValue(i, out JsonFieldName))
                                                    //    {
                                                    //        JsonFieldName = dic_thirteen[i];
                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        JsonFieldName = ExcelColumnName;
                                                    //    }

                                                    //    if (dic_thirteenFieldtype.TryGetValue(i, out fieldtype))
                                                    //    {
                                                    //        fieldTypeFlag = dic_thirteenFieldtype[i];
                                                    //    }

                                                    //    value = ReplaceSpecChar(Convert.ToString(result12[l][i]));
                                                    //    if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                    //    {
                                                    //        if (value.Length > 6)
                                                    //        {
                                                    //            logflag = 1;
                                                    //            flagStopExecution = 1;
                                                    //            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //            goto flagStop;
                                                    //        }

                                                    //    }
                                                    //    //if (JsonFieldName == "Care Code" && string.IsNullOrEmpty(value))
                                                    //    //{
                                                    //    //    logflag = 1;
                                                    //    //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Care Code is mandatory in Care-Symbols sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //    //}

                                                    //    if (i == 0)
                                                    //    {
                                                    //        if (string.IsNullOrEmpty(value))
                                                    //        {
                                                    //            logflag = 1;
                                                    //            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //        }
                                                    //    }
                                                    //    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                    //    {
                                                    //        careandcontentexist = 1;
                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        careandcontentexist = 0;
                                                    //    }

                                                    //    if (careandcontentexist == 0)
                                                    //    {
                                                    //        if (i == 2)
                                                    //        {
                                                    //            for (int k = 0; k < distinctCareCode.Count(); k++)
                                                    //            {

                                                    //                SubEntityInbound StyleCareSymbols = new SubEntityInbound();
                                                    //                List<FieldValue> StyleCareAndContentFieldvalues = new List<FieldValue>();
                                                    //                FieldValue jsonColorwayfield = new FieldValue()
                                                    //                {
                                                    //                    FieldName = JsonFieldName,
                                                    //                    Value = Convert.ToString(distinctCareCode[k])
                                                    //                    //Value = carecode

                                                    //                };
                                                    //                //StyleCareAndContentFieldvalues.Add(jsonColorwayfield);
                                                    //                //StyleCareSymbols.subEntity = "StyleCareSymbols";
                                                    //                //StyleCareSymbols.fieldValues = (StyleCareAndContentFieldvalues);
                                                    //                //StyleCareAndContentsubEntities.Add(StyleCareSymbols);
                                                    //                if (string.IsNullOrEmpty(Convert.ToString(jsonColorwayfield.Value)))
                                                    //                {
                                                    //                    logflag = 1;
                                                    //                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Care Code is mandatory in Care-Symbols sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //                }
                                                    //                else
                                                    //                {
                                                    //                    StyleCareAndContentFieldvalues.Add(jsonColorwayfield);
                                                    //                    StyleCareSymbols.subEntity = "StyleCareSymbols";
                                                    //                    StyleCareSymbols.fieldValues = (StyleCareAndContentFieldvalues);
                                                    //                    StyleCareAndContentsubEntities.Add(StyleCareSymbols);
                                                    //                }
                                                    //            }
                                                    //            lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                                    //        }
                                                    //    }
                                                    //}
                                                    #endregion

                                                    #region care Instructions
                                                    ////for (int k = 0; k < result13.Count; k++)
                                                    ////{
                                                    ////    SubEntityInbound StyleCareInstruction = new SubEntityInbound();
                                                    ////    List<FieldValue> StyleCareInstructionFieldvalues = new List<FieldValue>();
                                                    ////    for (int a = 0; a < dataTable13.Columns.Count; a++)
                                                    ////    {
                                                    ////        ExcelColumnName = dataTable13.Columns[a].ColumnName;
                                                    ////        if (dic_fourteen.TryGetValue(a, out JsonFieldName))
                                                    ////        {
                                                    ////            JsonFieldName = dic_fourteen[a];
                                                    ////        }
                                                    ////        else
                                                    ////        {
                                                    ////            JsonFieldName = ExcelColumnName;
                                                    ////        }

                                                    ////        if (dic_fourteenFieldtype.TryGetValue(a, out fieldtype))
                                                    ////        {
                                                    ////            fieldTypeFlag = dic_fourteenFieldtype[a];
                                                    ////        }

                                                    ////        value = ReplaceSpecChar(Convert.ToString(result13[k][a]));
                                                    ////        if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                    ////        {
                                                    ////            if (value.Length > 6)
                                                    ////            {
                                                    ////                logflag = 1;
                                                    ////                flagStopExecution = 1;
                                                    ////                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    ////                goto flagStop;
                                                    ////            }

                                                    ////        }

                                                    ////        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                    ////        {
                                                    ////            careandInstructionsexist = 1;
                                                    ////        }
                                                    ////        else
                                                    ////        {
                                                    ////            careandInstructionsexist = 0;
                                                    ////        }
                                                    ////        if (careandInstructionsexist == 0)
                                                    ////        {
                                                    ////            if (a > 1)
                                                    ////            {
                                                    ////                FieldValue jsonColorwayfield = new FieldValue()
                                                    ////                {
                                                    ////                    FieldName = JsonFieldName,
                                                    ////                    Value = value
                                                    ////                };
                                                    ////                StyleCareInstructionFieldvalues.Add(jsonColorwayfield);
                                                    ////            }
                                                    ////        }
                                                    ////    }
                                                    ////    StyleCareInstruction.subEntity = "StyleCareInstruction";
                                                    ////    StyleCareInstruction.fieldValues = (StyleCareInstructionFieldvalues);
                                                    ////    StyleCareAndContentsubEntities.Add(StyleCareInstruction);
                                                    ////    lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                                    ////}
                                                    #endregion care Instructions

                                                    #region StyleCareComposition
                                                    ////for (int z = 0; z < result14.Count; z++)
                                                    ////{
                                                    ////    SubEntityInbound StyleCareComposition = new SubEntityInbound();
                                                    ////    List<FieldValue> StyleStyleCareCompositionFieldvalues = new List<FieldValue>();
                                                    ////    for (int a = 0; a < dataTable14.Columns.Count; a++)
                                                    ////    {
                                                    ////        ExcelColumnName = dataTable14.Columns[a].ColumnName;
                                                    ////        if (dic_fifteen.TryGetValue(a, out JsonFieldName))
                                                    ////        {
                                                    ////            JsonFieldName = dic_fifteen[a];
                                                    ////        }
                                                    ////        else
                                                    ////        {
                                                    ////            JsonFieldName = ExcelColumnName;
                                                    ////        }

                                                    ////        if (dic_fifteenFieldtype.TryGetValue(a, out fieldtype))
                                                    ////        {
                                                    ////            fieldTypeFlag = dic_fifteenFieldtype[a];
                                                    ////        }

                                                    ////        value = ReplaceSpecChar(Convert.ToString(result14[z][a]));
                                                    ////        if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                    ////        {
                                                    ////            if (value.Length > 6)
                                                    ////            {
                                                    ////                logflag = 1;
                                                    ////                flagStopExecution = 1;
                                                    ////                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    ////                goto flagStop;
                                                    ////            }

                                                    ////        }
                                                    ////        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                    ////        {
                                                    ////            careandStyleCareCompositionsexist = 1;
                                                    ////        }
                                                    ////        else
                                                    ////        {
                                                    ////            careandStyleCareCompositionsexist = 0;
                                                    ////        }
                                                    ////        if (careandStyleCareCompositionsexist == 0)
                                                    ////        {
                                                    ////            if (a > 1)
                                                    ////            {
                                                    ////                if (a == 5)
                                                    ////                {
                                                    ////                    isnumcare = Int32.TryParse(Convert.ToString(value), out num1care);
                                                    ////                    if (!isnumcare)
                                                    ////                    {
                                                    ////                        logflag = 1;
                                                    ////                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Care-Composition sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    ////                    }
                                                    ////                    else
                                                    ////                    {
                                                    ////                        if (Convert.ToDouble(value) < 0 || Convert.ToDouble(value) > 100)
                                                    ////                        {
                                                    ////                            logflag = 1;
                                                    ////                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive OR more than 100% in Care-Composition sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    ////                        }
                                                    ////                        else
                                                    ////                        {
                                                    ////                            FieldValue StyleCareCompositions = new FieldValue()
                                                    ////                            {
                                                    ////                                FieldName = JsonFieldName,
                                                    ////                                Value = value
                                                    ////                            };
                                                    ////                            StyleStyleCareCompositionFieldvalues.Add(StyleCareCompositions);
                                                    ////                        }
                                                    ////                    }
                                                    ////                }
                                                    ////                else
                                                    ////                {
                                                    ////                    FieldValue StyleCareCompositions = new FieldValue()
                                                    ////                    {
                                                    ////                        FieldName = JsonFieldName,
                                                    ////                        Value = value
                                                    ////                    };
                                                    ////                    StyleStyleCareCompositionFieldvalues.Add(StyleCareCompositions);
                                                    ////                }
                                                    ////            }
                                                    ////        }
                                                    ////    }
                                                    ////    StyleCareComposition.subEntity = "StyleCareComposition";
                                                    ////    StyleCareComposition.fieldValues = (StyleStyleCareCompositionFieldvalues);
                                                    ////    StyleCareAndContentsubEntities.Add(StyleCareComposition);
                                                    ////    lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                                    ////}
                                                    #endregion
                                                    //}
                                                    //lstStyleCareAndContent.Add(lstStyleCareAndContentFieldvalues);
                                                    #endregion
                                                }
                                            }
                                            else
                                            {
                                                lstStyleCareAndContentFieldvalues.FieldValues = new List<FieldValue>();
                                            }

                                            List<SubEntityInbound> StyleCareAndContentsubEntities = new List<SubEntityInbound>();

                                            if (result12.Count > 0)
                                            {
                                                #region care sysmbol
                                                var distinctCareCode = (from Unique1 in result12.Where(i => i.ItemArray[1].ToString().Trim().Equals(secondprimarykey))
                                                                        select Unique1.Field<object>(dataTable12.Columns[2])).ToList();

                                                for (int l = 0; l < 1; l++)
                                                {
                                                    for (int i = 0; i < dataTable12.Columns.Count; i++)
                                                    {
                                                        ExcelColumnName = dataTable12.Columns[i].ColumnName;
                                                        //MeasExcelRowno = MeasExcelRowno + 1;
                                                        if (dic_thirteen.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_thirteen[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_thirteenFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_thirteenFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result12[l][i]));
                                                        //commented by Vinay 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }

                                                        //}
                                                        //if (JsonFieldName == "Care Code" && string.IsNullOrEmpty(value))
                                                        //{
                                                        //    logflag = 1;
                                                        //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Care Code is mandatory in Care-Symbols sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //}

                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                        {
                                                            //careandcontentexist = 1;
                                                        }
                                                        else
                                                        {
                                                            careandcontentexist = 0;
                                                        }

                                                        if (careandcontentexist == 0)
                                                        {
                                                            if (i == 2)
                                                            {
                                                                for (int k = 0; k < distinctCareCode.Count(); k++)
                                                                {

                                                                    SubEntityInbound StyleCareSymbols = new SubEntityInbound();
                                                                    List<FieldValue> StyleCareAndContentFieldvalues = new List<FieldValue>();
                                                                    FieldValue jsonColorwayfield = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = Convert.ToString(distinctCareCode[k])
                                                                        //Value = carecode

                                                                    };
                                                                    //StyleCareAndContentFieldvalues.Add(jsonColorwayfield);
                                                                    //StyleCareSymbols.subEntity = "StyleCareSymbols";
                                                                    //StyleCareSymbols.fieldValues = (StyleCareAndContentFieldvalues);
                                                                    //StyleCareAndContentsubEntities.Add(StyleCareSymbols);
                                                                    if (string.IsNullOrEmpty(Convert.ToString(jsonColorwayfield.Value)))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Care Code is mandatory in Care-Symbols sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                    else
                                                                    {
                                                                        StyleCareAndContentFieldvalues.Add(jsonColorwayfield);
                                                                        StyleCareSymbols.subEntity = "StyleCareSymbols";
                                                                        StyleCareSymbols.fieldValues = (StyleCareAndContentFieldvalues);
                                                                        StyleCareAndContentsubEntities.Add(StyleCareSymbols);
                                                                    }
                                                                }
                                                                //lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                                            }
                                                        }
                                                    }
                                                }
                                                //lstStyleCareAndContent.Add(lstStyleCareAndContentFieldvalues);
                                                #endregion
                                            }

                                            if (result13.Count > 0)
                                            {
                                                #region care Instructions
                                                for (int k = 0; k < result13.Count; k++)
                                                {
                                                    SubEntityInbound StyleCareInstruction = new SubEntityInbound();
                                                    List<FieldValue> StyleCareInstructionFieldvalues = new List<FieldValue>();
                                                    for (int a = 0; a < dataTable13.Columns.Count; a++)
                                                    {
                                                        ExcelColumnName = dataTable13.Columns[a].ColumnName;
                                                        if (dic_fourteen.TryGetValue(a, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_fourteen[a];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_fourteenFieldtype.TryGetValue(a, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_fourteenFieldtype[a];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result13[k][a]));
                                                        //commented by Vinay 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }
                                                        //}

                                                        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                        {
                                                            //careandInstructionsexist = 1;
                                                        }
                                                        else
                                                        {
                                                            careandInstructionsexist = 0;
                                                        }
                                                        if (careandInstructionsexist == 0)
                                                        {
                                                            if (a > 1)
                                                            {
                                                                FieldValue jsonColorwayfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StyleCareInstructionFieldvalues.Add(jsonColorwayfield);
                                                            }
                                                        }
                                                    }
                                                    StyleCareInstruction.subEntity = "StyleCareInstruction";
                                                    StyleCareInstruction.fieldValues = (StyleCareInstructionFieldvalues);
                                                    StyleCareAndContentsubEntities.Add(StyleCareInstruction);
                                                    //lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                                }
                                                //lstStyleCareAndContent.Add(lstStyleCareAndContentFieldvalues);
                                                #endregion care Instructions
                                            }

                                            if (result14.Count > 0)
                                            {
                                                #region StyleCareComposition
                                                for (int z = 0; z < result14.Count; z++)
                                                {
                                                    //List<SubEntityInbound> StyleCareAndContentsubEntities = new List<SubEntityInbound>();
                                                    SubEntityInbound StyleCareComposition = new SubEntityInbound();
                                                    List<FieldValue> StyleStyleCareCompositionFieldvalues = new List<FieldValue>();
                                                    for (int a = 0; a < dataTable14.Columns.Count; a++)
                                                    {
                                                        ExcelColumnName = dataTable14.Columns[a].ColumnName;
                                                        if (dic_fifteen.TryGetValue(a, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_fifteen[a];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_fifteenFieldtype.TryGetValue(a, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_fifteenFieldtype[a];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result14[z][a]));
                                                        //commented by Vinay 06/02/2023
                                                        //if (JsonFieldName == "StyleNumber" && value.Length > 6)
                                                        //{
                                                        //    if (value.Length > 6)
                                                        //    {
                                                        //        logflag = 1;
                                                        //        flagStopExecution = 1;
                                                        //        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as StyleNumber Should be less than 6 characters" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        //        goto flagStop;
                                                        //    }
                                                        //}
                                                        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                        {
                                                            //careandStyleCareCompositionsexist = 1;
                                                        }
                                                        else
                                                        {
                                                            careandStyleCareCompositionsexist = 0;
                                                        }
                                                        if (careandStyleCareCompositionsexist == 0)
                                                        {
                                                            if (a > 1)
                                                            {
                                                                if (a == 5)
                                                                {
                                                                    if (value == "" || value == null)
                                                                    {
                                                                        FieldValue StyleCareCompositions = new FieldValue()
                                                                        {
                                                                            FieldName = JsonFieldName,
                                                                            Value = value
                                                                        };
                                                                        StyleStyleCareCompositionFieldvalues.Add(StyleCareCompositions);
                                                                    }
                                                                    else
                                                                    {
                                                                        isnumcare = double.TryParse(Convert.ToString(value), out num1care);
                                                                        if (!isnumcare)
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Care-Composition sheet." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                        else
                                                                        {

                                                                            if (Convert.ToDouble(value) > 100)
                                                                            {
                                                                                logflag = 1;
                                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive OR more than 100% in Care-Composition sheet." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                            }
                                                                            else
                                                                            {
                                                                                FieldValue StyleCareCompositions = new FieldValue()
                                                                                {
                                                                                    FieldName = JsonFieldName,
                                                                                    Value = value
                                                                                };
                                                                                StyleStyleCareCompositionFieldvalues.Add(StyleCareCompositions);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    FieldValue StyleCareCompositions = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    StyleStyleCareCompositionFieldvalues.Add(StyleCareCompositions);
                                                                }
                                                            }
                                                        }
                                                    }
                                                    StyleCareComposition.subEntity = "StyleCareComposition";
                                                    StyleCareComposition.fieldValues = (StyleStyleCareCompositionFieldvalues);
                                                    StyleCareAndContentsubEntities.Add(StyleCareComposition);
                                                    //lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                                }
                                                //lstStyleCareAndContent.Add(lstStyleCareAndContentFieldvalues);
                                                #endregion
                                            }
                                            lstStyleCareAndContentFieldvalues.SubEntities = StyleCareAndContentsubEntities;
                                            lstStyleCareAndContent.Add(lstStyleCareAndContentFieldvalues);



                                            #endregion

                                            #region StyleCosting
                                            int Stylecostxist = 0;
                                            bool isnum;
                                            Double num1 = 0;
                                            expression15 = Convert.ToString(dataTable15.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result15 = dataTable15.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            expression16 = Convert.ToString(dataTable16.Columns[0]) + " =" + "'" + primarykey + "'";
                                            var result16 = dataTable16.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();

                                            if (result15.Count > 0)
                                            {
                                                //var result = (from Unique in result16.AsEnumerable()
                                                //                         //where Unique.Field<string>("Size Range") !=null
                                                //                     select Unique.Field<object>(dataTable16.Columns[2])).Distinct().ToList();

                                                StyleCosting stylecosting = new StyleCosting();
                                                stylecosting.subEntities = new List<NestedSubEntity>();
                                                List<FieldValue> StylecostingFieldvalues = new List<FieldValue>();

                                                for (int j = 0; j < result15.Count; j++)
                                                {
                                                    costexcelrow++;
                                                    int checkonce = 0;
                                                    #region cost main infor
                                                    for (int i = 0; i < dataTable15.Columns.Count; i++)
                                                    {
                                                        ExcelColumnName = dataTable15.Columns[i].ColumnName;
                                                        if (dic_sixteen.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_sixteen[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_sixteenFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_sixteenFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(result15[j][i]));

                                                        if (JsonFieldName == "Cost Model" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Cost Model is mandatory in Costing sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            goto EndOfStyleCosting;
                                                        }
                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                        {
                                                            Stylecostxist = 1;
                                                        }
                                                        else
                                                        {
                                                            Stylecostxist = 0;
                                                        }
                                                        if (Stylecostxist == 0)
                                                        {
                                                            if (i > 1)
                                                            {
                                                                checkonce = 1;
                                                                FieldValue jsoncostfieldvalue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                StylecostingFieldvalues.Add(jsoncostfieldvalue);
                                                            }
                                                            stylecosting.FieldValues = (StylecostingFieldvalues);
                                                        }
                                                    EndOfStyleCosting:;
                                                    }
                                                    #endregion

                                                    #region costsupplierdata

                                                    if (result16.Count > 0)
                                                    {
                                                        var result = dataTable16.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList()
                                                            .Select(p => new
                                                            {
                                                                Address = p.Field<object>(dataTable16.Columns[2])
                                                            }).Distinct().ToList();


                                                        foreach (var t in result.ToList())
                                                        {
                                                            var q = t.Address.ToString();
                                                            var result167 = dataTable16.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[2].ToString().Trim().Equals(q)).ToList();
                                                            var dtPurchaseOrder = result167
                                                                              .AsEnumerable()
                                                                              .Distinct(DataRowComparer.Default)
                                                                              .CopyToDataTable<DataRow>();

                                                            NestedSubEntity StyleCostSuppliers = new NestedSubEntity();
                                                            StyleCostSuppliers.subEntity = "StyleCostSuppliers";
                                                            List<SubEntityInbound> lstSupplierCostElements = new List<SubEntityInbound>();
                                                            List<FieldValue> StylecostingsubFieldvaluesSupplier = new List<FieldValue>();

                                                            #region test1
                                                            for (int l = 0; l < result167.Count; l++)
                                                            {
                                                                SubEntityInbound objSupplierCostElements = new SubEntityInbound();
                                                                List<FieldValue> SupplierCostElementFielvalues = new List<FieldValue>();
                                                                objSupplierCostElements.subEntity = "StyleSupplierCostElements";

                                                                NestedSubEntity objSupplierCostElements1 = new NestedSubEntity();
                                                                List<FieldValue> SupplierCostElementFielvalues1 = new List<FieldValue>();

                                                                for (int i = 0; i < dtPurchaseOrder.Columns.Count; i++)
                                                                {

                                                                    objSupplierCostElements1.subEntity = "StyleCostElements";

                                                                    ExcelColumnName = dtPurchaseOrder.Columns[i].ColumnName;
                                                                    if (dic_seventeen.TryGetValue(i, out JsonFieldName))
                                                                    {
                                                                        JsonFieldName = dic_seventeen[i];
                                                                    }
                                                                    else
                                                                    {
                                                                        JsonFieldName = ExcelColumnName;
                                                                    }

                                                                    if (dic_seventeenFieldtype.TryGetValue(i, out fieldtype))
                                                                    {
                                                                        fieldTypeFlag = dic_seventeenFieldtype[i];
                                                                    }

                                                                    value = ReplaceSpecChar(Convert.ToString(result167[l][i]));
                                                                    if (i == 0)
                                                                    {
                                                                        if (string.IsNullOrEmpty(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }

                                                                    if (l == 0)
                                                                    {
                                                                        #region main supplier info
                                                                        if (i > 1 && i < 18)
                                                                        {
                                                                            if (value == "")
                                                                            {
                                                                                FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                {
                                                                                    FieldName = JsonFieldName,
                                                                                    Value = value
                                                                                };
                                                                                StylecostingsubFieldvaluesSupplier.Add(jsoncostfieldvalue);
                                                                                StyleCostSuppliers.fieldValues = (StylecostingsubFieldvaluesSupplier);
                                                                            }
                                                                            else
                                                                            {
                                                                                if (i == 5 || i == 7)//|| i == 16)
                                                                                {
                                                                                    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                    {
                                                                                        FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                        {
                                                                                            FieldName = JsonFieldName,
                                                                                            Value = 0
                                                                                        };
                                                                                        StylecostingsubFieldvaluesSupplier.Add(jsoncostfieldvalue);
                                                                                        StyleCostSuppliers.fieldValues = (StylecostingsubFieldvaluesSupplier);
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        isnum = Double.TryParse(Convert.ToString(value), out num1);
                                                                                        if (!isnum)
                                                                                        {
                                                                                            logflag = 1;
                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Costing-Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (Convert.ToDouble(value) < 0)
                                                                                            {
                                                                                                logflag = 1;
                                                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in Costing-Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                                {
                                                                                                    FieldName = JsonFieldName,
                                                                                                    Value = value
                                                                                                };
                                                                                                StylecostingsubFieldvaluesSupplier.Add(jsoncostfieldvalue);
                                                                                                StyleCostSuppliers.fieldValues = (StylecostingsubFieldvaluesSupplier);
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                    {
                                                                                        FieldName = JsonFieldName,
                                                                                        Value = value
                                                                                    };
                                                                                    StylecostingsubFieldvaluesSupplier.Add(jsoncostfieldvalue);
                                                                                    StyleCostSuppliers.fieldValues = (StylecostingsubFieldvaluesSupplier);
                                                                                }
                                                                            }
                                                                        }
                                                                        #endregion
                                                                    }

                                                                    #region For StyleSupplierCostelement
                                                                    if (i > 17 && i < 25)
                                                                    {
                                                                        if (JsonFieldName.ToUpper() == "TYPE" && value.ToUpper() == "CA")
                                                                        {
                                                                            goto stopforloop;
                                                                        }
                                                                        else if (JsonFieldName.ToUpper() == "TYPE" && value.ToUpper() == "UX")
                                                                        {
                                                                            goto stopforloop;
                                                                        }
                                                                        else if (JsonFieldName.ToUpper() == "TYPE" && value.ToUpper() == "CO")
                                                                        {
                                                                            goto stopforloop;
                                                                        }
                                                                        else
                                                                        {
                                                                            if (i == 24)
                                                                            {
                                                                                if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                {
                                                                                    FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                    {
                                                                                        FieldName = JsonFieldName,
                                                                                        Value = 0
                                                                                    };
                                                                                    SupplierCostElementFielvalues.Add(jsoncostfieldvalue);
                                                                                    objSupplierCostElements.fieldValues = (SupplierCostElementFielvalues);
                                                                                }
                                                                                else
                                                                                {
                                                                                    isnum = Double.TryParse(Convert.ToString(value), out num1);
                                                                                    if (!isnum)
                                                                                    {
                                                                                        logflag = 1;
                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Costing-Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (Convert.ToDouble(value) < 0)
                                                                                        {
                                                                                            logflag = 1;
                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in Costing-Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                            {
                                                                                                FieldName = JsonFieldName,
                                                                                                Value = value
                                                                                            };
                                                                                            SupplierCostElementFielvalues.Add(jsoncostfieldvalue);
                                                                                            objSupplierCostElements.fieldValues = (SupplierCostElementFielvalues);
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                {
                                                                                    FieldName = JsonFieldName,
                                                                                    Value = value
                                                                                };
                                                                                SupplierCostElementFielvalues.Add(jsoncostfieldvalue);
                                                                                objSupplierCostElements.fieldValues = (SupplierCostElementFielvalues);
                                                                            }
                                                                        }
                                                                    }
                                                                    #endregion

                                                                    #region StyleCostElement
                                                                    if (i > 17 && i != 24)
                                                                    {
                                                                        //StyleCostSuppliers.subEntity = "StyleCostElements";

                                                                        if (JsonFieldName.ToUpper() == "TYPE" && value.ToUpper() == "CA")
                                                                        {
                                                                            goto stopforloop;
                                                                        }
                                                                        else if (JsonFieldName.ToUpper() == "TYPE" && value.ToUpper() == "UX")
                                                                        {
                                                                            goto stopforloop;
                                                                        }
                                                                        else if (JsonFieldName.ToUpper() == "TYPE" && value.ToUpper() == "CO")
                                                                        {
                                                                            goto stopforloop;
                                                                        }
                                                                        else
                                                                        {

                                                                            if (i == 25)
                                                                            {
                                                                                if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                                {
                                                                                    FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                    {
                                                                                        FieldName = JsonFieldName,
                                                                                        Value = 0
                                                                                    };
                                                                                    SupplierCostElementFielvalues1.Add(jsoncostfieldvalue);
                                                                                    objSupplierCostElements1.fieldValues = (SupplierCostElementFielvalues1);
                                                                                }
                                                                                else
                                                                                {
                                                                                    isnum = Double.TryParse(Convert.ToString(value), out num1);
                                                                                    if (!isnum)
                                                                                    {
                                                                                        logflag = 1;
                                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value should be numeric in Costing-Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (Convert.ToDouble(value) < 0)
                                                                                        {
                                                                                            logflag = 1;
                                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] as for Row Number [" + Excelfilerowno + "] and Column:[" + ExcelColumnName + "],the value connot be nagetive in Costing-Supplier sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                            {
                                                                                                FieldName = JsonFieldName,
                                                                                                Value = value
                                                                                            };
                                                                                            SupplierCostElementFielvalues1.Add(jsoncostfieldvalue);
                                                                                            objSupplierCostElements1.fieldValues = (SupplierCostElementFielvalues1);
                                                                                            //stylecosting.subEntities.Add(objSupplierCostElements1);
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                FieldValue jsoncostfieldvalue = new FieldValue()
                                                                                {
                                                                                    FieldName = JsonFieldName,
                                                                                    Value = value
                                                                                };
                                                                                SupplierCostElementFielvalues1.Add(jsoncostfieldvalue);
                                                                                objSupplierCostElements1.fieldValues = (SupplierCostElementFielvalues1);
                                                                                //stylecosting.subEntities.Add(objSupplierCostElements1);
                                                                            }
                                                                        }
                                                                    }
                                                                    #endregion
                                                                }
                                                                lstSupplierCostElements.Add(objSupplierCostElements);
                                                                stylecosting.subEntities.Add(objSupplierCostElements1);
                                                            stopforloop:;
                                                            }
                                                            StyleCostSuppliers.subEntities = (lstSupplierCostElements);
                                                            stylecosting.subEntities.Add(StyleCostSuppliers);
                                                            #endregion
                                                        }
                                                    }
                                                    #endregion
                                                    stylecosting.FieldValues = (StylecostingFieldvalues);
                                                    lstStyleCosting = stylecosting;
                                                }
                                            }
                                            //else
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Cost Model is mandatory in Costing sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            #endregion

                                            #region StyleSampleRequest
                                            var sampreqmain = dataTable20.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey)).ToList();
                                            if (sampreqmain.Count > 0)
                                            {
                                                for (int j = 0; j < sampreqmain.Count(); j++)
                                                {
                                                    StyleSampleRequest stylesampreqobj = new StyleSampleRequest();
                                                    List<FieldValue> StyleSampreqFieldvalues = new List<FieldValue>();
                                                    string RequestID=string.Empty;
                                                    sampreqmainfilerowno = sampreqmainfilerowno + 1;
                                                    for (int i = 0; i < dataTable20.Columns.Count; i++)
                                                    {
                                                        ExcelColumnName = dataTable20.Columns[i].ColumnName;
                                                        if (dic_twentyone.TryGetValue(i, out JsonFieldName))
                                                        {
                                                            JsonFieldName = dic_twentyone[i];
                                                        }
                                                        else
                                                        {
                                                            JsonFieldName = ExcelColumnName;
                                                        }

                                                        if (dic_twentyoneFieldtype.TryGetValue(i, out fieldtype))
                                                        {
                                                            fieldTypeFlag = dic_twentyoneFieldtype[i];
                                                        }

                                                        value = ReplaceSpecChar(Convert.ToString(sampreqmain[j][i]));
                                                        if (i == 0)
                                                        {
                                                            if (string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Measmainfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (JsonFieldName == "Request ID" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Request ID is mandatory in Sample Request Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        if (JsonFieldName == "Request ID" && !string.IsNullOrEmpty(value))
                                                        {
                                                            RequestID = value;
                                                        }
                                                        if (JsonFieldName == "Request For" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Request For is mandatory in Sample Request Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        if (JsonFieldName == "Request Type" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Request Type is mandatory in Sample Request Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        if (JsonFieldName == "Request Sub Type" && string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + Measmainfilerowno + "] as Request Sub Type is mandatory in Sample Request Main Info sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        if(i==9 || i == 10)
                                                        {
                                                            if (string.IsNullOrEmpty(value) || value == "")
                                                            {

                                                            }
                                                            else
                                                            {
                                                                DateTime Date3 = Convert.ToDateTime(value);
                                                                string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                                                value = dt;

                                                            }
                                                        }
                                                        if (i >= 2)
                                                        {
                                                            FieldValue jsonMeasfield = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            StyleSampreqFieldvalues.Add(jsonMeasfield);
                                                        }
                                                    }
                                                    stylesampreqobj.FieldValues = StyleSampreqFieldvalues;
                                                    if (stylesampreqobj.FieldValues.Count == 0)
                                                    {
                                                        lstStyleSampReq = new List<StyleSampleRequest>();
                                                        goto styleSampleRequestEnd;
                                                    }
                                                    List<NestedSubEntity> lstStyleSampReqSubEntity = new List<NestedSubEntity>();

                                                    var sampreqdetails = dataTable21.AsEnumerable().Where(i => i.ItemArray[0].ToString().Trim().Equals(primarykey) && i.ItemArray[1].ToString().Trim().Equals(secondprimarykey) && i.ItemArray[2].ToString().Trim().Equals(RequestID.Trim())).ToList();
                                                    for (int l = 0; l < sampreqdetails.Count(); l++) 
                                                    {
                                                        NestedSubEntity SubEntityObj=new NestedSubEntity();
                                                        SubEntityObj.subEntity = "RequestVal";
                                                        List<FieldValue> lstsampreqsummaryFields = new List<FieldValue>();
                                                        List<SubEntityInbound> lstNestedSubEntity = new List<SubEntityInbound>();
                                                        sampreqdetailsfilerowno = sampreqdetailsfilerowno + 1;
                                                        for (int i = 0; i < dataTable21.Columns.Count; i++)
                                                        {
                                                            ExcelColumnName = dataTable21.Columns[i].ColumnName;
                                                            if (dic_twentytwo.TryGetValue(i, out JsonFieldName))
                                                            {
                                                                JsonFieldName = dic_twentytwo[i];
                                                            }
                                                            else
                                                            {
                                                                JsonFieldName = ExcelColumnName;
                                                            }

                                                            if (dic_twentytwoFieldtype.TryGetValue(i, out fieldtype))
                                                            {
                                                                fieldTypeFlag = dic_twentytwoFieldtype[i];
                                                            }
                                                            value = ReplaceSpecChar(Convert.ToString(sampreqdetails[l][i]));
                                                            if (i == 0)
                                                            {
                                                                if (string.IsNullOrEmpty(value))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + sampreqdetailsfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            if (JsonFieldName == "Request ID" && string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Style Number [" + primarykey + "] and Row Number:[" + sampreqdetailsfilerowno + "] as Request ID is mandatory in Sample Request Detail sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            if (i >= 2)
                                                            {
                                                                FieldValue jsonMeasSummaryfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstsampreqsummaryFields.Add(jsonMeasSummaryfield);
                                                            }
                                                        }
                                                        SubEntityObj.fieldValues = lstsampreqsummaryFields;
                                                        SubEntityObj.subEntities = lstNestedSubEntity;
                                                        lstStyleSampReqSubEntity.Add(SubEntityObj);
                                                    }
                                                    stylesampreqobj.subEntities= lstStyleSampReqSubEntity;
                                                    lstStyleSampReq.Add(stylesampreqobj);
                                                }
                                            }
                                        styleSampleRequestEnd:;



                                            #endregion

                                            #region create json file here
                                            if (logflag != 1)
                                            {

                                                StyleInfoPayload.fieldValues = StyleOverviewFieldvalues;
                                                StyleInfoPayload.subEntities = StyleOverviewsubEntities;
                                                requestPayload.StyleInboundInfo = StyleInfoPayload;
                                                if (result4.Count > 0 && Overview2Emptyflag == 0)
                                                {
                                                    StyleInboundClasses.StyleOverview2 styleOverview2 = new StyleInboundClasses.StyleOverview2();
                                                    styleOverview2.subEntities = lstStyleOverView2subEntities;
                                                    requestPayload.StyleOverview2 = styleOverview2;
                                                }
                                                else
                                                {
                                                    StyleOverview2 styleOverview2 = new StyleOverview2();
                                                    requestPayload.StyleOverview2 = new StyleOverview2();
                                                    requestPayload.StyleOverview2.subEntities = new List<SubEntityInbound>();
                                                }

                                                if (CharactersticsEmptyflag == 1)
                                                {
                                                    requestPayload.StyleCharacteristics = new List<StyleCharacteristics>();
                                                }
                                                else
                                                {
                                                    requestPayload.StyleCharacteristics = lstStyleCharacteristics;
                                                }

                                                if (colorcodeexist == 1)
                                                {
                                                    List<StyleColorway> lststyleColorwayempty = new List<StyleColorway>();
                                                    requestPayload.StyleColorway = lststyleColorwayempty;
                                                }
                                                else
                                                {
                                                    requestPayload.StyleColorway = lststyleColorway;
                                                }

                                                if (sizerangeexist == 1)
                                                {
                                                    List<StyleSizeRanges> lststyleStyleSizeRangesempty = new List<StyleSizeRanges>();
                                                    requestPayload.StyleSizeRanges = lststyleStyleSizeRangesempty;
                                                }
                                                else
                                                {
                                                    requestPayload.StyleSizeRanges = lststyleStyleSizeRanges;
                                                }

                                                if (result7.Count > 0)
                                                {
                                                    requestPayload.StyleMeasurement = lstStyleMeasurement;
                                                }
                                                else
                                                {
                                                    List<StyleMeasurement> lstStyleMeasurementempty = new List<StyleMeasurement>();
                                                    requestPayload.StyleMeasurement = lstStyleMeasurementempty;
                                                }
                                                if (result17.Count > 0)
                                                {
                                                    requestPayload.StyleMeasurementSamples = lstStyleMeasurementsamples;
                                                }
                                                else
                                                {
                                                    List<StyleMeasurementSamples> lstStyleMeasurementsamplesempty = new List<StyleMeasurementSamples>();
                                                    requestPayload.StyleMeasurementSamples = lstStyleMeasurementsamplesempty;
                                                }
                                                if (Stylebomexistflag == 1)
                                                {
                                                    List<StyleBOM> lststyleStyleBOMempty = new List<StyleBOM>();
                                                    requestPayload.StyleBOM = lststyleStyleBOMempty;
                                                }
                                                else
                                                {
                                                    requestPayload.StyleBOM = lststyleStyleBOM;
                                                }

                                                if (result11.Count > 0 || result12.Count > 0 || result13.Count > 0 || result14.Count > 0)
                                                {
                                                    requestPayload.StyleCareAndContent = lstStyleCareAndContent;
                                                }
                                                else
                                                {
                                                    List<StyleCareAndContent> lstStyleCareAndContentempty = new List<StyleCareAndContent>();
                                                    requestPayload.StyleCareAndContent = lstStyleCareAndContentempty;
                                                }



                                                if (result15.Count > 0)
                                                {
                                                    requestPayload.StyleCosting = lstStyleCosting;
                                                }
                                                else
                                                {
                                                    StyleCosting lstSStyleCostingFieldvaluesempty = new StyleCosting();
                                                    requestPayload.StyleCosting = new StyleCosting();
                                                    requestPayload.StyleCosting.FieldValues = new List<FieldValue>();
                                                    requestPayload.StyleCosting.subEntities = new List<NestedSubEntity>();
                                                }
                                                if (sampreqmain.Count > 0)
                                                {
                                                    requestPayload.StyleSampleRequests = lstStyleSampReq;
                                                }
                                                else
                                                {
                                                    List<StyleSampleRequest> lstStylesampreqempty = new List<StyleSampleRequest>();
                                                    requestPayload.StyleSampleRequests = lstStylesampreqempty;
                                                }


                                                string outboundJson = JsonConvert.SerializeObject(requestPayload, Newtonsoft.Json.Formatting.Indented);
                                                string uniquekey = (Convert.ToString(row[0]));
                                                string specialChar = @"""\|/:<>*?";
                                                foreach (var item in specialChar)
                                                {
                                                    if (uniquekey.Contains(item))
                                                    {
                                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : <" + sheetName + ">  Error Row Number :" + Excelfilerowno + " and FileName : " + uniquekey + ". A Filename Can't Contain any of the following Characters.(\"/:*?<>|\\)" + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        excelfilestatus = 1;
                                                        goto excelend;
                                                    }
                                                }
                                                //string uniquekey = string.Join("", (Convert.ToString(row[0])).Split(Path.GetInvalidFileNameChars()));
                                                FileStream fileStream = new FileStream(outputFile + "StyleImport_" + excelworkbookname + "_" + ext + "_" + Excelfilerowno + "_" + uniquekey + "_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + ".json", FileMode.OpenOrCreate, FileAccess.Write);
                                                StreamWriter outStream = new StreamWriter(fileStream);
                                                outStream.Write(outboundJson);
                                                outStream.Close();
                                            excelend:;
                                            }
                                            else
                                            {
                                                if (excelfilestatus != 1)
                                                { excelfilestatus = 1; }
                                            }
                                            #endregion
                                        }
                                        catch(Exception ex)
                                        {
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : <" + sheetName + ">  Error: " + ex.Message + " File has failed. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        
                                    }
                                }
                                else
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name : <" + sheetName + "> Error: File has failed due to incorrect file format " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    if (excelfilestatus != 1)
                                    { excelfilestatus = 1; }
                                }
                                reader.Close();
                            }
                        }
                    }
                    else
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name : <" + sheetName + "> Error: File has failed as this file type is not supported. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        excelfilestatus = 1;
                    }

                    if (excelfilestatus == 1)
                    {
                        if (!System.IO.Directory.Exists(LocalUnsuccessfulFolder))
                        {
                            System.IO.Directory.CreateDirectory(LocalUnsuccessfulFolder);
                            fileName = System.IO.Path.GetFileName(file);
                            destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                            System.IO.File.Copy(file, destUnsuccessfulFile, true);
                            File.Delete(file);
                        }
                        else
                        {
                            fileName = System.IO.Path.GetFileName(file);
                            destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                            System.IO.File.Copy(file, destUnsuccessfulFile, true);
                            File.Delete(file);
                        }
                    }
                    else
                    {
                        if (!System.IO.Directory.Exists(LocalSuccessfulFolder))
                        {
                            System.IO.Directory.CreateDirectory(LocalSuccessfulFolder);
                            fileName = System.IO.Path.GetFileName(file);
                            destSuccessfulFile = System.IO.Path.Combine(LocalSuccessfulFolder, fileName);
                            System.IO.File.Copy(file, destSuccessfulFile, true);
                            File.Delete(file);
                        }
                        else
                        {
                            fileName = System.IO.Path.GetFileName(file);
                            destSuccessfulFile = System.IO.Path.Combine(LocalSuccessfulFolder, fileName);
                            System.IO.File.Copy(file, destSuccessfulFile, true);
                            File.Delete(file);
                        }
                    }

                }
                catch (Exception ex)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : <" + sheetName + ">  Error: " + ex.Message + " File has failed. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    if (!System.IO.Directory.Exists(LocalUnsuccessfulFolder))
                    {
                        System.IO.Directory.CreateDirectory(LocalUnsuccessfulFolder);
                        fileName = System.IO.Path.GetFileName(file);
                        destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                        System.IO.File.Copy(file, destUnsuccessfulFile, true);
                        File.Delete(file);
                    }
                    else
                    {
                        fileName = System.IO.Path.GetFileName(file);
                        destUnsuccessfulFile = System.IO.Path.Combine(LocalUnsuccessfulFolder, fileName);
                        System.IO.File.Copy(file, destUnsuccessfulFile, true);
                        File.Delete(file);
                    }
                }
            }
            return null;
        }
    }
}
