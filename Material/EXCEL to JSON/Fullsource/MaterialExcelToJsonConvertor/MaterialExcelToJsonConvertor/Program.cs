using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using ExcelDataReader;
using Newtonsoft.Json;
using System.Configuration;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Reflection;
using MaterialExcelToJsonConvertor.ScriptClasses;
using MaterialExcelToJsonConvertor.MaterialInboundClasses;
using System.Data.OleDb;

namespace MaterialExcelToJsonConvertor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string inFilePath = System.Configuration.ConfigurationManager.AppSettings["LocalSourceFolder"].ToString();
            string outFilePath = System.Configuration.ConfigurationManager.AppSettings["JsonFolder"].ToString();
            string LocalSuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalSuccessfulFolder"].ToString();
            string LocalUnsuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnsuccessfulFolder"].ToString();
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "MaterialLog_" + LMonth, ".txt");
            List<string> fileextension = System.Configuration.ConfigurationManager.AppSettings["FileExtension"].Split(',').ToList();
            createjsonfile(inFilePath, outFilePath, LogFile, fileextension, LocalSuccessfulFolder, LocalUnsuccessfulFolder);
        }

        public IEnumerable<string> ReadAllLines(string filename, Encoding encoding)
        {
            using (var reader = new StreamReader(filename, encoding))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    yield return line;
                }
            }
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
            string expression1;
            string expression2;
            string expression3;
            string expression4;
            string expression5;
            int colorcodeexist = 0;
            int carecodeexist = 0;
            //int DeserializeFlag = 1;
            string workingDirectory = Environment.CurrentDirectory;
            string ExcelToJsonFieldslistfile = Path.Combine((workingDirectory), @"Scripts\ExcelToJsonFieldslist.json");
            string contents = File.ReadAllText(ExcelToJsonFieldslistfile);
            Materialworkbook fieldslisting = JsonConvert.DeserializeObject<Materialworkbook>(contents);
            bool isNum;
            decimal num;

            foreach (string file in Directory.EnumerateFiles(inputFile, "*.*"))
            {
                int excelfilestatus = 0;
                var sheetName = System.IO.Path.GetFileName(file);
                try
                {
                    //DeserializeFlag = 2;
                    var lstExtension = fileextension.Distinct().ToList();
                    var str = sheetName.Split('.');
                    string excelworkbookname = str[0];
                    string ext = str[1];
                    string extName = "*." + str[1];

                    if (lstExtension.Contains(extName))
                    {
                        Dictionary<int, string> dic_first = new Dictionary<int, string>();
                        Dictionary<int, string> dic_second = new Dictionary<int, string>();
                        Dictionary<int, string> dic_third = new Dictionary<int, string>();
                        Dictionary<int, string> dic_four = new Dictionary<int, string>();
                        Dictionary<int, string> dic_five = new Dictionary<int, string>();
                        Dictionary<int, string> dic_six = new Dictionary<int, string>();
                        Dictionary<int, string> dic_seven = new Dictionary<int, string>();

                        foreach (var overviewfieldslisting in fieldslisting.material.fieldslist.Where(p => p.jsonsection == "overview" && p.sheet == "1"))
                        {
                            dic_first.Add(overviewfieldslisting.colpostion, overviewfieldslisting.jsonfieldName);
                        }

                        foreach (var supplierfieldslisting in fieldslisting.material.fieldslist.Where(p => p.jsonsection == "supplier" && p.sheet == "2"))
                        {
                            dic_second.Add(supplierfieldslisting.colpostion, supplierfieldslisting.jsonfieldName);
                        }

                        foreach (var extendedfieldslisting in fieldslisting.material.fieldslist.Where(p => p.jsonsection == "Extended Fields" && p.sheet == "3"))
                        {
                            dic_third.Add(extendedfieldslisting.colpostion, extendedfieldslisting.jsonfieldName);
                        }

                        foreach (var constructionfieldslisting in fieldslisting.material.fieldslist.Where(p => p.jsonsection == "Construction" && p.sheet == "4"))
                        {
                            dic_four.Add(constructionfieldslisting.colpostion, constructionfieldslisting.jsonfieldName);
                        }

                        foreach (var colorfieldslisting in fieldslisting.material.fieldslist.Where(p => p.jsonsection == "Color" && p.sheet == "5"))
                        {
                            dic_five.Add(colorfieldslisting.colpostion, colorfieldslisting.jsonfieldName);
                        }

                        foreach (var carefieldslisting in fieldslisting.material.fieldslist.Where(p => p.jsonsection == "Care" && p.sheet == "6"))
                        {
                            dic_six.Add(carefieldslisting.colpostion, carefieldslisting.jsonfieldName);
                        }

                        int Excelfilerowno = 1;
                        int logflag = 0;
                        int flagname = 0;
                        string ExcelColumnName;
                        string JsonFieldName;
                        string value;
                        string value1;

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
                            var dataTable = dataSet.Tables[0];  //over-view
                            var dataTable1 = dataSet.Tables[1]; //supplier
                            var dataTable2 = dataSet.Tables[2]; //extended fields
                            var dataTable3 = dataSet.Tables[3];  //construction
                            var dataTable4 = dataSet.Tables[4];  //color
                            var dataTable5 = dataSet.Tables[5];  //care
                            int excelcloumnempty = 0;

                            foreach (DataColumn column in dataTable.Columns)
                            {
                                if (column.Ordinal == 0)
                                {
                                    if (dataTable.Rows.OfType<DataRow>().All(r => r.IsNull(column)))
                                    {
                                        excelcloumnempty = 1;
                                    }
                                }
                            }

                            dataTable3.Columns.Add("Placement");
                            dataTable3.AcceptChanges();

                            for (int i = 0; i < dataTable.Rows.Count; i++)
                            {
                                if (dataTable3.Rows.Count > i)
                                {
                                    dataTable3.Rows[i]["Placement"] = dataTable.Rows[i]["Placement"];
                                }
                            }

                            if ((dataTable.Rows.Count > 0) && (dataTable.Columns.Count == 95) && (excelcloumnempty == 0))
                            {
                                foreach (DataRow row in dataTable.Rows)
                                {
                                    MaterialInboundRoot requestPayload = new MaterialInboundRoot();
                                    MaterialInfo MaterialInfoPayload = new MaterialInfo();
                                    List<FieldValue> MaterialExtendedFieldvalues = new List<FieldValue>();
                                    List<materialColors> materialColorsPayload = new List<materialColors>();
                                    List<materialSuppliers> materialsupplierpayload = new List<materialSuppliers>();
                                    List<MaterialCare> materialCarePayload = new List<MaterialCare>();
                                    List<MaterialCare> lstmaterialCare = new List<MaterialCare>();
                                    List<MaterialExtendedfield> lstmaterialExtendedfield = new List<MaterialExtendedfield>();
                                    List<FieldValue> overviewfieldvalue = new List<FieldValue>();
                                    List<FieldValue> overviewsupply = new List<FieldValue>();
                                    List<materialColors> lstmaterialColorway = new List<materialColors>();
                                    List<FieldValue> overviewscomposition = new List<FieldValue>();
                                    List<FieldValue> AddinfoFieldValue = new List<FieldValue>();
                                    List<SubEntityInbound> overviewsubEntities = new List<SubEntityInbound>();

                                    MaterialConstruction MaterialConstructionPayload = new MaterialConstruction();
                                    MaterialYarn MaterialYarnPayload = new MaterialYarn();
                                    List<SubEntityInbound> constructionsubEntities = new List<SubEntityInbound>();
                                    List<FieldValue> constructionfieldvalue = new List<FieldValue>();
                                    List<SubEntityInbound> materialYarnsubEntities = new List<SubEntityInbound>();
                                    List<FieldValue> yarnfieldvalue = new List<FieldValue>();
                                    Excelfilerowno = Excelfilerowno + 1;
                                    logflag = 0;
                                    int careexist = 0;
                                    int extendedfieldexist = 0;
                                    int ExtendedfieldsEmptyflag = 0;
                                    int comp1 = 0, comp2 = 0, comp3 = 0, comp4 = 0, comp5 = 0, comp6 = 0, comp7 = 0;
                                    decimal comp1value = 0, comp2value = 0, comp3value = 0, comp4value = 0, comp5value = 0, comp6value = 0, comp7value = 0;
                                    List<Comp> CompList = new List<Comp>();
                                    Comp compc1 = new Comp();
                                    Comp compc2 = new Comp();
                                    Comp compc3 = new Comp();
                                    Comp compc4 = new Comp();
                                    Comp compc5 = new Comp();
                                    Comp compc6 = new Comp();
                                    Comp compc7 = new Comp();
                                    #region Overview

                                    primarykey = Convert.ToString(row[0]);

                                    for (int i = 0; i < dataTable.Columns.Count; i++)
                                    {
                                        bool isnum;
                                        decimal numc;
                                        ExcelColumnName = dataTable.Columns[i].ColumnName;
                                        if (dic_first.TryGetValue(i, out JsonFieldName))
                                        {
                                            JsonFieldName = dic_first[i];
                                        }
                                        else
                                        {
                                            JsonFieldName = ExcelColumnName;
                                        }

                                        value = ReplaceSpecChar(Convert.ToString(row[i]));
                                        if (i == 0)
                                        {
                                            if (string.IsNullOrEmpty(value))
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else if (Convert.ToString(value).Length > 50)
                                            {
                                                value = value.Substring(0, 50);
                                            }
                                        }

                                        if (i == 43 || i == 44 || i == 54 || i == 55) //date validation
                                        {
                                            if (i == 43 || i == 44)
                                            {
                                                if (string.IsNullOrEmpty(value))
                                                {
                                                    FieldValue jsonfield49 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    overviewfieldvalue.Add(jsonfield49);
                                                }
                                                else
                                                {
                                                    DateTime Date3 = Convert.ToDateTime(value);
                                                    string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                                    value = dt;
                                                    FieldValue jsonfield49 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    overviewfieldvalue.Add(jsonfield49);
                                                }
                                            }
                                            else
                                            {
                                                if (string.IsNullOrEmpty(value))
                                                {
                                                    string DT = DateTime.UtcNow.ToString("MM\\/dd\\/yyyy");
                                                    value = DT;
                                                    FieldValue jsonfield49 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    overviewfieldvalue.Add(jsonfield49);
                                                }
                                                else
                                                {
                                                    DateTime Date3 = Convert.ToDateTime(value);
                                                    string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                                    value = dt;
                                                    FieldValue jsonfield49 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    overviewfieldvalue.Add(jsonfield49);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (i > 55 && i < 77) //composition
                                            {

                                                if (i == 56)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp1 = 1; }
                                                    if (comp1 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp1value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 57)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp1 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp1 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 58)
                                                {
                                                    if (comp1 == 0)
                                                    {
                                                        compc1.Compval = comp1value;
                                                        compc1.Layer = value;
                                                        CompList.Add(compc1);
                                                    }
                                                }

                                                if (i == 59)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp2 = 1; }
                                                    if (comp2 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp2value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 60)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp2 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp2 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 61)
                                                {
                                                    if (comp2 == 0)
                                                    {
                                                        compc2.Compval = comp2value;
                                                        compc2.Layer = value;
                                                        CompList.Add(compc2);
                                                    }
                                                }
                                                if (i == 62)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp3 = 1; }
                                                    if (comp3 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp3value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 63)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp3 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp3 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 64)
                                                {
                                                    if (comp3 == 0)
                                                    {
                                                        compc3.Compval = comp3value;
                                                        compc3.Layer = value;
                                                        CompList.Add(compc3);
                                                    }
                                                }
                                                if (i == 65)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp4 = 1; }
                                                    if (comp4 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp4value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 66)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp4 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp4 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 67)
                                                {
                                                    if (comp4 == 0)
                                                    {
                                                        compc4.Compval = comp4value;
                                                        compc4.Layer = value;
                                                        CompList.Add(compc4);
                                                    }
                                                }
                                                if (i == 68)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp5 = 1; }
                                                    if (comp5 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp5value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 69)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp5 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp5 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 70)
                                                {
                                                    if (comp5 == 0)
                                                    {
                                                        compc5.Compval = comp5value;
                                                        compc5.Layer = value;
                                                        CompList.Add(compc5);
                                                    }
                                                }
                                                if (i == 71)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp6 = 1; }
                                                    if (comp6 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp6value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 72)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp6 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp6 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 73)
                                                {
                                                    if (comp6 == 0)
                                                    {
                                                        compc6.Compval = comp6value;
                                                        compc6.Layer = value;
                                                        CompList.Add(compc6);
                                                    }
                                                }
                                                if (i == 74)
                                                {
                                                    if (string.IsNullOrEmpty(value)) { comp7 = 1; }
                                                    if (comp7 == 0)
                                                    {
                                                        isnum = Decimal.TryParse(value, out numc);
                                                        if (!isnum)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component7% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            comp7value = Convert.ToDecimal(value);
                                                        }
                                                    }
                                                }
                                                if (i == 75)
                                                {
                                                    if (!string.IsNullOrEmpty(value))
                                                    {
                                                        if (comp7 == 1)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component7% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (comp7 == 0)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component7 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }
                                                }
                                                if (i == 76)
                                                {
                                                    if (comp7 == 0)
                                                    {
                                                        compc7.Compval = comp7value;
                                                        compc7.Layer = value;
                                                        CompList.Add(compc7);
                                                    }
                                                }
                                                {
                                                    FieldValue jsonfieldCode_64_86 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    overviewscomposition.Add(jsonfieldCode_64_86);
                                                }
                                            }
                                            else
                                            {
                                                if (i > 76 || i > 89)
                                                {
                                                    if (i == 77)
                                                    {
                                                        FieldValue jsonfield_mainsupplier = new FieldValue()
                                                        {
                                                            FieldName = "IsSetAsMainSupplier",
                                                            Value = true
                                                        };
                                                        overviewfieldvalue.Add(jsonfield_mainsupplier);

                                                        FieldValue jsonfieldCode5 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewfieldvalue.Add(jsonfieldCode5);

                                                        FieldValue jsonfieldCode6 = new FieldValue()
                                                        {
                                                            FieldName = "Code",
                                                            Value = value
                                                        };
                                                        overviewsupply.Add(jsonfieldCode6);
                                                    }
                                                    else
                                                    {
                                                        FieldValue jsonfieldCode_64_86 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewsupply.Add(jsonfieldCode_64_86);
                                                    }
                                                }
                                                else if (i == 47 || i == 36 || i == 56 || i == 59 || i == 62 || i == 65 || i == 68 || i == 71 || i == 91)  //numeric validation
                                                {
                                                    value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                    if (value == null || value == "")
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewfieldvalue.Add(fvNumericValue);
                                                    }
                                                    else
                                                    {
                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                        if (isNum == false)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            overviewfieldvalue.Add(fvNumericValue);
                                                        }
                                                    }
                                                }
                                                else if (i == 81 || i == 83 || i == 86 || i == 88 || i==92) //numeric validation
                                                {
                                                    value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                    if (value == null || value == "")
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewsupply.Add(fvNumericValue);
                                                    }
                                                    else
                                                    {
                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                        if (isNum == false)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            overviewsupply.Add(fvNumericValue);
                                                        }
                                                    }
                                                }
                                                else if (i == 39 || i == 40 || i == 41 || i == 46)   //check-box
                                                {
                                                    //var varcheckbox = false;

                                                    if (value.ToUpper() == "YES")
                                                    {
                                                        //varcheckbox = true;
                                                        {
                                                            FieldValue jsonfieldCode1 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            overviewfieldvalue.Add(jsonfieldCode1);
                                                        }
                                                    }
                                                    else if (value.ToUpper() == "NO")
                                                    {
                                                        //varcheckbox = false;
                                                        {
                                                            FieldValue jsonfieldCode2 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            overviewfieldvalue.Add(jsonfieldCode2);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        FieldValue jsonfieldCode3 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewfieldvalue.Add(jsonfieldCode3);
                                                    }
                                                }
                                                else if (i == 2 || i == 4)
                                                {
                                                    if (Convert.ToString(value).Length > 1024)
                                                    {
                                                        value = value.Substring(0, 1024);
                                                        FieldValue jsonfield_1to13_39_52to59_92_94to95 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewfieldvalue.Add(jsonfield_1to13_39_52to59_92_94to95);
                                                    }
                                                    else
                                                    {
                                                        FieldValue jsonfield_1to13_39_52to59_92_94to95 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewfieldvalue.Add(jsonfield_1to13_39_52to59_92_94to95);
                                                    }
                                                }
                                                else
                                                {
                                                    FieldValue jsonfield_1to13_39_52to59_92_94to95 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    overviewfieldvalue.Add(jsonfield_1to13_39_52to59_92_94to95);
                                                }
                                            }
                                        }
                                    }
                                    var groupedCustomerList = CompList.GroupBy(u => u.Layer).Select(grp => grp.ToList()).ToList();
                                    int checkcount = 0;
                                    int layercount = groupedCustomerList.Count();
                                    foreach (var layer in groupedCustomerList)
                                    {
                                        var layerc = layer.Select(x => x.Layer).FirstOrDefault().ToString();
                                        if (string.IsNullOrEmpty(layerc))
                                        {
                                            //checkcount = checkcount++;
                                        }
                                        else
                                        {
                                            checkcount++;
                                        }
                                    }
                                    if ((checkcount == layercount) || (checkcount == 0))
                                    {
                                        foreach (var compgroup in groupedCustomerList)
                                        {
                                            decimal sum = 0;
                                            foreach (var complayer in compgroup)
                                            {
                                                sum = sum + complayer.Compval;
                                            }
                                            if (sum != 100)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] Component's value is not equal to 100 for Layer " + compgroup.Select(x => x.Layer).ToString() + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] Please Select a layer for Each component. Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    {
                                        SubEntityInbound compositionsubEntities = new SubEntityInbound()
                                        {
                                            subEntity = "composition",
                                            fieldValues = overviewscomposition
                                        };
                                        overviewsubEntities.Add(compositionsubEntities);
                                    }

                                    {
                                        SubEntityInbound suppllersubEntities = new SubEntityInbound()
                                        {

                                            subEntity = "supplierInformation",
                                            fieldValues = overviewsupply

                                        };
                                        overviewsubEntities.Add(suppllersubEntities);
                                    }

                                    //{
                                    //    SubEntityInbound addInfosubEntities = new SubEntityInbound()
                                    //    {
                                    //        subEntity = "additionalInfo",
                                    //        fieldValues = AddinfoFieldValue
                                    //    };
                                    //    overviewsubEntities.Add(addInfosubEntities);
                                    //}

                                    #endregion Overview

                                    #region Extended field

                                    expression5 = Convert.ToString(dataTable2.Columns[0]) + "=" + "'" + primarykey + "'";
                                    var result5 = dataTable2.Select(expression5).ToList();
                                    foreach (var k in result5)
                                    {
                                        var s = k.ItemArray;
                                        FieldValue Extendedjsonfield = new FieldValue()
                                        {
                                            FieldName = s[1].ToString(),
                                            Value = s[2]
                                        };
                                        overviewfieldvalue.Add(Extendedjsonfield);
                                    }

                                    #endregion Extended field

                                    #region Supplier

                                    expression1 = Convert.ToString(dataTable1.Columns[0]) + "=" + "'" + primarykey + "'";
                                    DataRow[] result1 = dataTable1.Select(expression1);
                                    if (result1.Length > 0)
                                    {
                                        for (int j = 0; j < result1.Length; j++)
                                        {
                                            List<FieldValue> MaterialSupplier = new List<FieldValue>();
                                            for (int i = 1; i < dataTable1.Columns.Count; i++)
                                            {
                                                ExcelColumnName = dataTable1.Columns[i].ColumnName;
                                                if (dic_second.TryGetValue(i, out JsonFieldName))
                                                {
                                                    JsonFieldName = dic_second[i];
                                                }
                                                else
                                                {
                                                    JsonFieldName = ExcelColumnName;
                                                }
                                                value = ReplaceSpecChar(Convert.ToString(result1[j][i]));
                                                if (JsonFieldName == "SupplierCode" && string.IsNullOrEmpty(value))
                                                {
                                                    goto EndOfSupplier;
                                                }
                                                if (i == 0)
                                                {
                                                    if (string.IsNullOrEmpty(value))
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }
                                                if (JsonFieldName == "Code" && string.IsNullOrEmpty(value))
                                                {
                                                    goto EndOfSupplier;
                                                }

                                                if (i == 1)
                                                {
                                                    var overviewsupplier = overviewsupply[0].Value.ToString();
                                                    var asupplierdata = value.ToString();
                                                    if (overviewsupplier == asupplierdata)
                                                    {

                                                    }
                                                    else
                                                    {
                                                        //List<FieldValue> MaterialSupplier = new List<FieldValue>();
                                                        FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        MaterialSupplier.Add(jsonfieldStyleSupplierCode);

                                                        SubEntityInbound StyleSupplier = new SubEntityInbound()
                                                        {
                                                            subEntity = "supplierInformation",
                                                            fieldValues = MaterialSupplier
                                                        };
                                                        overviewsubEntities.Add(StyleSupplier);
                                                    }
                                                }
                                                if (i > 1 && i < 20)
                                                {
                                                    if (i == 3 || i == 5 || i == 9 || i == 11 || i == 13 || i == 15) 
                                                   {
                                                        if (value == null || value == "")
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            MaterialSupplier.Add(fvNumericValue);
                                                        }
                                                        else
                                                        {
                                                            isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                            if (isNum == false)
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                FieldValue fvNumericValue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                MaterialSupplier.Add(fvNumericValue);
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        MaterialSupplier.Add(jsonfieldStyleSupplierCode);
                                                    }
                                                }

                                            EndOfSupplier:;
                                            }
                                            //SubEntityInbound StyleSupplier = new SubEntityInbound()
                                            //{
                                            //    subEntity = "supplierInformation",
                                            //    fieldValues = MaterialSupplier
                                            //};
                                            //overviewsubEntities.Add(StyleSupplier);
                                        }
                                    }
                                    #endregion Supplier

                                    #region Construction

                                    expression2 = "Number =" + "'" + primarykey + "'";
                                    DataRow[] result2 = dataTable3.Select(expression2);

                                    for (int j = 0; j < result2.Length; j++)
                                    {
                                        for (int i = 1; i < dataTable3.Columns.Count; i++)
                                        {
                                            ExcelColumnName = dataTable3.Columns[i].ColumnName;
                                            if (dic_four.TryGetValue(i, out JsonFieldName))
                                            {
                                                JsonFieldName = dic_four[i];
                                            }
                                            else
                                            {
                                                JsonFieldName = ExcelColumnName;
                                            }

                                            value = ReplaceSpecChar(Convert.ToString(result2[j][i]));

                                            if (i == 0)
                                            {
                                                if (string.IsNullOrEmpty(value))
                                                {
                                                    logflag = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                }
                                            }

                                            if (i > 0 && i < 25)
                                            {
                                                if (i == 4 || i == 5 || i == 6 || i == 8 || i == 10 || i == 12 || i == 14 || i == 16 || i == 18 || i == 20 || i == 22)  //numeric validation
                                                {
                                                    value = ReplaceSpecChar(Convert.ToString(result2[j][i]));
                                                    if (value == null || value == "")
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        constructionfieldvalue.Add(fvNumericValue);
                                                    }
                                                    else
                                                    {
                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                        if (isNum == false)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Material Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            constructionfieldvalue.Add(fvNumericValue);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    FieldValue jsonfieldCode8 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    constructionfieldvalue.Add(jsonfieldCode8);
                                                }
                                            }
                                            else if (i == 25)
                                            {
                                                string[] finish = value.Split(',');
                                                foreach (string finishvalue in finish)
                                                {
                                                    List<FieldValue> constfinishtypefieldvalue = new List<FieldValue>();
                                                    {
                                                        FieldValue jsonfieldCode8 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = finishvalue
                                                        };
                                                        constfinishtypefieldvalue.Add(jsonfieldCode8);
                                                    }

                                                    {
                                                        SubEntityInbound finishtypesubEntities = new SubEntityInbound()
                                                        {
                                                            subEntity = "MaterialFinish",
                                                            fieldValues = constfinishtypefieldvalue
                                                        };
                                                        constructionsubEntities.Add(finishtypesubEntities);
                                                    }
                                                }
                                            }
                                            else if (i > 24 && i < 31)
                                            {
                                                if (i == 30)
                                                {
                                                    FieldValue jsonfieldCode8 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    constructionfieldvalue.Add(jsonfieldCode8);
                                                }
                                                else
                                                {
                                                    FieldValue jsonfieldCode9 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    yarnfieldvalue.Add(jsonfieldCode9);
                                                }
                                            }
                                        }
                                    }

                                    #endregion

                                    #region Color

                                    expression3 = "Number =" + "'" + primarykey + "'";
                                    DataRow[] result3 = dataTable4.Select(expression3);
                                    List<string> lstDuplicateColors = new List<string>();//changed by Vinay
                                    var isEmpty = result3.All(x => x == null || (x != null && string.IsNullOrWhiteSpace(x.ToString())));
                                    if (isEmpty == false)
                                    {
                                        if (result3.Length > 0)
                                        {
                                            for (int j = 0; j < result3.Length; j++)
                                            {
                                                materialColors matColorway = new materialColors();
                                                List<FieldValue> overviewcolor = new List<FieldValue>();

                                                for (int i = 0; i < dataTable4.Columns.Count; i++)
                                                {
                                                    ExcelColumnName = dataTable4.Columns[i].ColumnName;
                                                    if (dic_five.TryGetValue(i, out JsonFieldName))
                                                    {
                                                        JsonFieldName = dic_five[i];
                                                    }
                                                    else
                                                    {
                                                        JsonFieldName = ExcelColumnName;
                                                    }

                                                    value = ReplaceSpecChar(Convert.ToString(result3[j][i]));

                                                    if (JsonFieldName == "Code" && string.IsNullOrEmpty(value))
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Code is mandatory in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        goto EndOfColorway;
                                                    }
                                                    else if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Name is mandatory in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        goto EndOfColorway;
                                                    }
                                                    //Code added by vinay 29-06-2022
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
                                                    //end by vinay
                                                    if (i == 0) //number
                                                    {
                                                        if (string.IsNullOrEmpty(value))
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for  Material Number [" + primarykey + "] and Row Number [" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                    }

                                                    if (i == 1) //main
                                                    {
                                                        var varmain = false;

                                                        if (value.ToUpper() == "YES")
                                                        {
                                                            //varmain = true;
                                                            {
                                                                FieldValue jsonfieldCode1 = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                overviewcolor.Add(jsonfieldCode1);
                                                            }
                                                        }
                                                        else if (value.ToUpper() == "NO")
                                                        {
                                                            //varmain = false;
                                                            {
                                                                FieldValue jsonfieldCode2 = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                overviewcolor.Add(jsonfieldCode2);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            {
                                                                FieldValue jsonfieldCode3 = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                overviewcolor.Add(jsonfieldCode3);
                                                            }
                                                        }
                                                    }

                                                    if (i > 1 && i < 15)
                                                    {
                                                        FieldValue jsonColorwayfield = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        overviewcolor.Add(jsonColorwayfield);
                                                        //if (Convert.ToString(jsonColorwayfield.Value) != null && Convert.ToString(jsonColorwayfield.Value) != "")
                                                        //{
                                                        //    overviewcolor.Add(jsonColorwayfield);
                                                        //}//commented by Vinay02-08-2022(We want all data in json if value is null except code and name)
                                                    }
                                                EndOfColorway:;
                                                }
                                                matColorway.FieldValues = overviewcolor;
                                                materialColorsPayload.Add(matColorway);
                                            }
                                        }
                                        else
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Code , Color Name is mandatory in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                    }

                                    #endregion

                                    #region care

                                    int careexcelrow = 0;
                                    int carecheckrow = 0;
                                    MaterialCare lstmaterialCareFieldvalues = new MaterialCare();
                                    List<FieldValue> materialCareFieldvaluesfirst = new List<FieldValue>();

                                    expression4 = Convert.ToString(dataTable5.Columns[0]) + "=" + "'" + primarykey + "'";
                                    DataRow[] result4 = dataTable5.Select(expression4);

                                    if (result4.Length > 0)
                                    {
                                        var distinctCareCode = (from Unique1 in result4.AsEnumerable()
                                                                select Unique1.Field<object>(dataTable5.Columns[1])).Distinct().ToList();
                                        for (int j = 0; j < 1; j++)
                                        {
                                            for (int i = 0; i < dataTable5.Columns.Count; i++)
                                            {
                                                careexcelrow++;
                                                ExcelColumnName = dataTable5.Columns[i].ColumnName;
                                                if (dic_six.TryGetValue(i, out JsonFieldName))
                                                {
                                                    JsonFieldName = dic_six[i];
                                                }
                                                else
                                                {
                                                    JsonFieldName = ExcelColumnName;
                                                }

                                                value = ReplaceSpecChar(Convert.ToString(result4[j][i]));

                                                if (i == 0)
                                                {
                                                    if (string.IsNullOrEmpty(value))
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Material Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }
                                                if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                {
                                                    careexist = 1;
                                                }
                                                else
                                                {
                                                    careexist = 0;
                                                }
                                                if (careexist == 0)
                                                {
                                                    if (i > 0)
                                                    {
                                                        List<SubEntityInbound> materialCaresubEntities = new List<SubEntityInbound>();
                                                        {
                                                            for (int k = 0; k < distinctCareCode.Count(); k++)
                                                            {
                                                                SubEntityInbound materialCareSymbols = new SubEntityInbound();
                                                                List<FieldValue> materialCareFieldvalues = new List<FieldValue>();
                                                                FieldValue jsonColorwayfield = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = distinctCareCode[k]
                                                                };

                                                                materialCareFieldvalues.Add(jsonColorwayfield);
                                                                materialCareSymbols.subEntity = "MaterialCareSymbols";
                                                                materialCareSymbols.fieldValues = (materialCareFieldvalues);
                                                                materialCaresubEntities.Add(materialCareSymbols);
                                                            }
                                                        }
                                                        lstmaterialCareFieldvalues.SubEntities = materialCaresubEntities;
                                                    }
                                                    lstmaterialCareFieldvalues.FieldValues = (materialCareFieldvaluesfirst);
                                                }
                                            }
                                            lstmaterialCare.Add(lstmaterialCareFieldvalues);
                                        }
                                    }

                                    #endregion care

                                    if (logflag != 1)
                                    {
                                        MaterialInfoPayload.fieldValues = overviewfieldvalue;
                                        MaterialInfoPayload.subEntities = overviewsubEntities;
                                        requestPayload.materialInfo = MaterialInfoPayload;
                                        requestPayload.materialConstruction = MaterialConstructionPayload;
                                        MaterialConstructionPayload.fieldValues = constructionfieldvalue;
                                        MaterialConstructionPayload.subEntities = constructionsubEntities;
                                        requestPayload.materialYarn = MaterialYarnPayload;
                                        MaterialYarnPayload.subEntities = materialYarnsubEntities;
                                        MaterialYarnPayload.fieldValues = yarnfieldvalue;
                                        //requestPayload.materialcare = materialCarePayload;

                                        if (colorcodeexist == 1)
                                        {
                                            requestPayload.materialColors = new List<materialColors>();
                                        }
                                        else
                                        {
                                            requestPayload.materialColors = materialColorsPayload;
                                        }

                                        if (result4.Length > 0)
                                        {
                                            requestPayload.materialcare = lstmaterialCare;
                                        }
                                        else
                                        {
                                            List<MaterialCare> lstmaterialCareempty = new List<MaterialCare>();
                                            requestPayload.materialcare = lstmaterialCareempty;
                                        }

                                        string outboundJson = JsonConvert.SerializeObject(requestPayload, Newtonsoft.Json.Formatting.Indented);
                                        string uniquekey = string.Join("", (Convert.ToString(row[0])).Split(Path.GetInvalidFileNameChars()));
                                        FileStream fileStream = new FileStream(outputFile + "MaterialImport_" + excelworkbookname + "_" + ext + "_" + Excelfilerowno + "_" + uniquekey + "_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + ".json", FileMode.OpenOrCreate, FileAccess.Write);
                                        StreamWriter outStream = new StreamWriter(fileStream);
                                        outStream.Write(outboundJson);
                                        outStream.Close();
                                    }
                                    else
                                    {
                                        if (excelfilestatus != 1)
                                        { excelfilestatus = 1; }
                                    }
                                }
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name : <" + sheetName + "> Error/Warning: File has failed due to incorrect file format " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                if (excelfilestatus != 1)
                                { excelfilestatus = 1; }
                            }
                            reader.Close();
                        }
                    }
                    else
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name : <" + sheetName + "> Error/Warning: File has failed as this file type is not supported. " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        excelfilestatus = 1;
                    }
                }
                catch (Exception ex)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : <" + sheetName + ">  Error/Warning: " + ex.Message + " File has failed" + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    //if (DeserializeFlag == 1)
                    //{
                    //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + sheetName + " " + "Error: Material cannot be imported." + " Incorrect Json file format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    //    return "unsuccess";
                    //}
                    //else
                    //{
                    //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + sheetName + " " + "Error: Material cannot be imported." + ex.Message + " incorrect json format." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    //    return "unprocess";
                    //}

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
            return null;
        }
    }
}
