using ExcelDataReader;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TrimExcelToJsonConvertor.TrimInboundClasses;

namespace TrimExcelToJsonConvertor
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string inFilePath = System.Configuration.ConfigurationManager.AppSettings["LocalSourceFolder"].ToString();
            string outFilePath = System.Configuration.ConfigurationManager.AppSettings["JsonFolder"].ToString();
            string LocalSuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalSuccessfulFolder"].ToString();
            string LocalUnsuccessfulFolder = System.Configuration.ConfigurationManager.AppSettings["LocalUnsuccessfulFolder"].ToString();
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "TrimLog_" + LMonth, ".txt");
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
        public static DataTable ConvertCSVtoDataTable(string strFilePath)
        {
            DataTable dt = new DataTable();
            using (StreamReader sr = new StreamReader(strFilePath))
            {
                string[] headers = sr.ReadLine().Split('~');
                foreach (string header in headers)
                {
                    dt.Columns.Add(header);
                }
                while (!sr.EndOfStream)
                {
                    string[] rows = sr.ReadLine().Split('~');
                    DataRow dr = dt.NewRow();
                    for (int i = 0; i < headers.Length; i++)
                    {
                        dr[i] = ((rows[i]));
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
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
            string expression6;
            string specialCharacters = "'\"\\";
            string errorMsg = "Error: Json file not created for Trim Number";
            string workingDirectory = Environment.CurrentDirectory;
            string ExcelToJsonFieldslistfile = Path.Combine((workingDirectory), @"Scripts\ExcelToJsonFieldslist.json");
            string contents = File.ReadAllText(ExcelToJsonFieldslistfile);
            ScriptClasses.Trimworkbook fieldslisting = JsonConvert.DeserializeObject<ScriptClasses.Trimworkbook>(contents);
            bool isNum;
            decimal num;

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
                        Dictionary<int, string> dic_Zero = new Dictionary<int, string>();
                        Dictionary<int, string> dic_first = new Dictionary<int, string>();
                        Dictionary<int, string> dic_Second = new Dictionary<int, string>();
                        Dictionary<int, string> dic_third = new Dictionary<int, string>();
                        Dictionary<int, string> dic_four = new Dictionary<int, string>();
                        Dictionary<int, string> dic_five = new Dictionary<int, string>();
                        Dictionary<int, string> dic_six = new Dictionary<int, string>();
                        //Dictionary<int, string> dic_seven = new Dictionary<int, string>();
                        Dictionary<int, string> dic_ZeroFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_firstFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_SecondFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_thirdFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fourFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_fiveFieldtype = new Dictionary<int, string>();
                        Dictionary<int, string> dic_sixFieldtype = new Dictionary<int, string>();
                        //Dictionary<int, string> dic_sevenFieldtype = new Dictionary<int, string>();

                        foreach (var overviewfieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "Overview" && p.sheet == "1"))
                        {
                            dic_Zero.Add(overviewfieldslisting.colpostion, overviewfieldslisting.jsonfieldName);
                            dic_ZeroFieldtype.Add(overviewfieldslisting.colpostion, overviewfieldslisting.fieldtype);
                        }

                        foreach (var supplierfieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "Supplier" && p.sheet == "2"))
                        {
                            dic_first.Add(supplierfieldslisting.colpostion, supplierfieldslisting.jsonfieldName);
                            dic_firstFieldtype.Add(supplierfieldslisting.colpostion, supplierfieldslisting.fieldtype);
                        }

                        foreach (var extendedfieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "Extended Fields" && p.sheet == "3"))
                        {
                            dic_Second.Add(extendedfieldslisting.colpostion, extendedfieldslisting.jsonfieldName);
                            dic_SecondFieldtype.Add(extendedfieldslisting.colpostion, extendedfieldslisting.fieldtype);
                        }

                        foreach (var extradetailsfieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "ExtraDetails" && p.sheet == "4"))
                        {
                            dic_third.Add(extradetailsfieldslisting.colpostion, extradetailsfieldslisting.jsonfieldName);
                            dic_thirdFieldtype.Add(extradetailsfieldslisting.colpostion, extradetailsfieldslisting.fieldtype);
                        }

                        foreach (var colorwaysfieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "Colorways" && p.sheet == "5"))
                        {
                            dic_four.Add(colorwaysfieldslisting.colpostion, colorwaysfieldslisting.jsonfieldName);
                            dic_fourFieldtype.Add(colorwaysfieldslisting.colpostion, colorwaysfieldslisting.fieldtype);
                        }

                        foreach (var sizesfieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "Sizes" && p.sheet == "6"))
                        {
                            dic_five.Add(sizesfieldslisting.colpostion, sizesfieldslisting.jsonfieldName);
                            dic_fiveFieldtype.Add(sizesfieldslisting.colpostion, sizesfieldslisting.fieldtype);
                        }

                        foreach (var carefieldslisting in fieldslisting.trim.fieldslist.Where(p => p.jsonsection == "Care" && p.sheet == "7"))
                        {
                            dic_six.Add(carefieldslisting.colpostion, carefieldslisting.jsonfieldName);
                            dic_sixFieldtype.Add(carefieldslisting.colpostion, carefieldslisting.fieldtype);
                        }

                        int Excelfilerowno = 1;
                        int sizeexcelrow = 1;
                        int flagname = 0;
                        int logflag = 0;
                        int flagStopExecution = 0;
                        int flagStopSizeExecution = 0;
                        string ExcelColumnName;
                        string JsonFieldName;
                        string fieldtype;
                        string value;

                        #region for CSV file only Trim Overview

                        if (Path.GetExtension(file) == ".csv" || Path.GetExtension(file) == ".CSV")
                        {
                            var dataSet = new DataSet();
                            dataSet.Tables.Add(ConvertCSVtoDataTable(file));
                            var dataTable = dataSet.Tables[0];
                            int excelcloumnempty = 0;

                            if ((dataTable.Rows.Count > 0) && (dataTable.Columns.Count == 91) && (excelcloumnempty == 0))
                            {
                                foreach (DataRow row in dataTable.Rows)
                                {
                                    TrimInboundClasses.TrimInboundRoot requestPayload = new TrimInboundClasses.TrimInboundRoot();
                                    TrimInboundClasses.TrimOverview objTrimOverview = new TrimInboundClasses.TrimOverview();
                                    List<FieldValue> TrimOverViewFieldList = new List<FieldValue>();
                                    List<SubEntity> lstSubEntitiesTrimOverview = new List<SubEntity>();
                                    List<FieldValue> lstSupplierFieldValues = new List<FieldValue>();
                                    List<FieldValue> lstTrimConstFieldValues = new List<FieldValue>();
                                    List<FieldValue> lstTrimConstContFieldValues = new List<FieldValue>();
                                    List<SubEntity> lstSubEntitiesTrimConstCont = new List<SubEntity>();

                                    Excelfilerowno = Excelfilerowno + 1;
                                    logflag = 0;
                                    flagStopExecution = 0;
                                    flagStopSizeExecution = 0;
                                    int OverviewSupplierEmptyflag = 0;

                                    #region over-view

                                    primarykey = Convert.ToString(row[0]);
                                    var fieldTypeFlag = string.Empty;
                                    for (int i = 0; i < dataTable.Columns.Count; i++)
                                    {
                                        ExcelColumnName = dataTable.Columns[i].ColumnName;
                                        if (dic_Zero.TryGetValue(i, out JsonFieldName))
                                        {
                                            JsonFieldName = dic_Zero[i];
                                        }
                                        else
                                        {
                                            JsonFieldName = ExcelColumnName;
                                        }

                                        if (dic_ZeroFieldtype.TryGetValue(i, out fieldtype))
                                        {
                                            fieldTypeFlag = dic_ZeroFieldtype[i];
                                        }

                                        value = ReplaceSpecChar(Convert.ToString(row[i]));
                                        if (JsonFieldName == "Number" && string.IsNullOrEmpty(value))
                                        {
                                            logflag = 1;
                                            flagStopExecution = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Trim Number is mandatory in Trim-Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            goto flagStop;
                                        }

                                        if (i == 0)
                                        {
                                            char[] specialCharactersArray = specialCharacters.ToCharArray();
                                            int index = (Convert.ToString(value)).IndexOfAny(specialCharactersArray);
                                            if (index != -1)
                                            {
                                                logflag = 1;
                                                flagStopExecution = 1;
                                                excelfilestatus = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] contain special characters which are not allowed such as:-" + specialCharacters.ToString() + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                goto flagStop;
                                            }
                                            if (string.IsNullOrEmpty(value))
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                        }

                                        if (i == 48 || i == 49 || i == 60 || i == 61)    //Date Field 
                                        {
                                            if (i == 48 || i == 49)
                                            {
                                                DateTime Date3 = Convert.ToDateTime(value);
                                                string dt = (Date3.ToString("MM\\/dd\\/yyyy"));
                                                value = dt;
                                                FieldValue jsonfield49 = new FieldValue()
                                                {
                                                    FieldName = JsonFieldName,
                                                    Value = value
                                                };
                                                TrimOverViewFieldList.Add(jsonfield49);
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
                                                    TrimOverViewFieldList.Add(jsonfield49);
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
                                                    TrimOverViewFieldList.Add(jsonfield49);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (i == 32 || i == 33 || i == 34)   //check-box
                                            {
                                                var varcheckbox = false;

                                                if (value.ToUpper() == "YES")
                                                {
                                                    varcheckbox = true;
                                                    {
                                                        FieldValue jsonfieldCode1 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = varcheckbox
                                                        };
                                                        TrimOverViewFieldList.Add(jsonfieldCode1);
                                                    }
                                                }
                                                else if (value.ToUpper() == "NO")
                                                {
                                                    varcheckbox = false;
                                                    {
                                                        FieldValue jsonfieldCode2 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = varcheckbox
                                                        };
                                                        TrimOverViewFieldList.Add(jsonfieldCode2);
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
                                                        TrimOverViewFieldList.Add(jsonfieldCode3);
                                                    }
                                                }
                                            }


                                            else if (i == 35 || i == 53)  //numeric validation
                                            {
                                                value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                if (value == null || value == "")
                                                {
                                                    FieldValue fvNumericValue = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    TrimOverViewFieldList.Add(fvNumericValue);
                                                }
                                                else
                                                {
                                                    isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                    if (isNum == false)
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file4 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                    else
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        TrimOverViewFieldList.Add(fvNumericValue);
                                                    }
                                                }
                                            }
                                            else if (i > 74 || i > 85) //supplier
                                            {
                                                if (i == 77 || i == 79 || i == 81 || i == 83)
                                                {
                                                    value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                    if (value == null || value == "")
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        lstSupplierFieldValues.Add(fvNumericValue);
                                                    }
                                                    else
                                                    {
                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                        if (isNum == false)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file5 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            lstSupplierFieldValues.Add(fvNumericValue);
                                                        }
                                                    }
                                                }
                                                else if (i == 74)
                                                {
                                                    if (value == null || string.IsNullOrEmpty(value))
                                                    {
                                                        if (OverviewSupplierEmptyflag == 0)
                                                        {
                                                            OverviewSupplierEmptyflag = 1;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        OverviewSupplierEmptyflag = 0;
                                                    }

                                                    FieldValue jsonfield_mainsupplier = new FieldValue()
                                                    {
                                                        FieldName = "IsSetAsMainSupplier",
                                                        Value = true
                                                    };
                                                    TrimOverViewFieldList.Add(jsonfield_mainsupplier);

                                                    FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);

                                                    FieldValue jsonfieldCode6 = new FieldValue()
                                                    {
                                                        FieldName = "Code",
                                                        Value = value
                                                    };
                                                    lstSupplierFieldValues.Add(jsonfieldCode6);

                                                }
                                                else
                                                {
                                                    FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    lstSupplierFieldValues.Add(jsonfield_1to13_39_52to59);
                                                }

                                            }
                                            else if (i >= 36 && i <= 45)//construction
                                            {
                                                if (i == 38 || i == 40 || i == 42 || i == 44)
                                                {
                                                    value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                    if (value == null || value == "")
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        lstTrimConstFieldValues.Add(fvNumericValue);
                                                    }
                                                    else
                                                    {
                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                        if (isNum == false)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file6 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            lstTrimConstFieldValues.Add(fvNumericValue);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    FieldValue OverviewConstjsonfield_28to37 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    lstTrimConstFieldValues.Add(OverviewConstjsonfield_28to37);
                                                }
                                            }
                                            else if (i >= 62 && i <= 73)  //composition
                                            {
                                                if (i == 62 || i == 64 || i == 66 || i == 68 || i == 70 || i == 72)
                                                {
                                                    value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                    if (value == null || value == "")
                                                    {
                                                        FieldValue fvNumericValue = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        lstTrimConstContFieldValues.Add(fvNumericValue);
                                                    }
                                                    else
                                                    {
                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                        if (isNum == false)
                                                        {
                                                            logflag = 1;
                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file7 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        }
                                                        else
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            lstTrimConstContFieldValues.Add(fvNumericValue);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    FieldValue OverviewConstjsonfield_28to37 = new FieldValue()
                                                    {
                                                        FieldName = JsonFieldName,
                                                        Value = value
                                                    };
                                                    lstTrimConstContFieldValues.Add(OverviewConstjsonfield_28to37);
                                                }
                                            }
                                            else
                                            {
                                                FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                {
                                                    FieldName = JsonFieldName,
                                                    Value = value
                                                };
                                                TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);
                                            }

                                        EndOfStyleOverview:;
                                        }

                                        if (OverviewSupplierEmptyflag == 1)
                                        {
                                            SubEntity objSubEntitytrimSupplier = new SubEntity();
                                            objSubEntitytrimSupplier.subEntity = "TrimSupplier";
                                            objSubEntitytrimSupplier.FieldValues = new List<FieldValue>();
                                            lstSubEntitiesTrimOverview.Add(objSubEntitytrimSupplier);
                                        }
                                        else
                                        {
                                            SubEntity objSubEntitytrimSupplier = new SubEntity()
                                            {
                                                subEntity = "TrimSupplier",
                                                FieldValues = lstSupplierFieldValues
                                            };
                                            lstSubEntitiesTrimOverview.Add(objSubEntitytrimSupplier);
                                        }

                                        SubEntity objSubEntityTrimConst = new SubEntity()
                                        {
                                            subEntity = "TrimConst",
                                            FieldValues = lstTrimConstFieldValues
                                        };

                                        SubEntity objSubEntityTrimConstCont = new SubEntity()
                                        {
                                            subEntity = "TrimConstCont",
                                            FieldValues = lstTrimConstContFieldValues
                                        };

                                        #endregion over-view

                                        objSubEntityTrimConst.SubEntities = new List<SubEntity>();
                                        objSubEntityTrimConst.SubEntities.Add(objSubEntityTrimConstCont);
                                        lstSubEntitiesTrimOverview.Add(objSubEntityTrimConst);
                                    flagStop:;

                                        if (flagStopExecution == 0)
                                        {
                                            if (logflag != 1)
                                            {
                                                objTrimOverview.FieldValues = TrimOverViewFieldList;

                                                objTrimOverview.SubEntities = lstSubEntitiesTrimOverview;

                                                requestPayload.TrimOverview = objTrimOverview;

                                                string outboundJson = JsonConvert.SerializeObject(requestPayload, Newtonsoft.Json.Formatting.Indented);
                                                string uniquekey = string.Join("", (Convert.ToString(row[0])).Split(Path.GetInvalidFileNameChars()));
                                                FileStream fileStream = new FileStream(outputFile + "TrimImport_" + excelworkbookname + "_" + ext + "_" + Excelfilerowno + "_" + uniquekey + ".json", FileMode.OpenOrCreate, FileAccess.Write);
                                                StreamWriter outStream = new StreamWriter(fileStream);
                                                outStream.Write(outboundJson);
                                                outStream.Close();
                                            }
                                            else
                                            {
                                                if (excelfilestatus != 1)
                                                {
                                                    excelfilestatus = 1;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name : <" + sheetName + "> Error: File has failed due to incorrect file format " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                if (excelfilestatus != 1)
                                {
                                    excelfilestatus = 1;
                                }
                            }
                        }

                        #endregion for CSV file only Trim Overview

                        #region for .xls and .xlsx file

                        else
                        {
                            using (var stream = File.Open(file, FileMode.Open, FileAccess.Read))
                            {
                                var dataSet = new DataSet();
                                IExcelDataReader reader;
                                reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream);
                                var conf = new ExcelDataSetConfiguration
                                {
                                    ConfigureDataTable = _ => new ExcelDataTableConfiguration
                                    {
                                        UseHeaderRow = true
                                    }
                                };
                                dataSet = reader.AsDataSet(conf);

                                var overview = dataSet.Tables[0].ToString();
                                if (overview == "Overview")
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var supplier = dataSet.Tables[1].ToString();
                                if (supplier == "Supplier" && flagname == 0)
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var extended_Fields = dataSet.Tables[2].ToString();
                                if (extended_Fields == "Extended Fields" && flagname == 0)
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var ExtraDetails = dataSet.Tables[3].ToString();
                                if (ExtraDetails == "ExtraDetails" && flagname == 0)
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var colorways = dataSet.Tables[4].ToString();
                                if (colorways == "Colorways" && flagname == 0)
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var sizes = dataSet.Tables[5].ToString();
                                if (sizes == "Sizes" && flagname == 0)
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var care = dataSet.Tables[6].ToString();
                                if (care == "Care" && flagname == 0)
                                {
                                    flagname = 0;
                                }
                                else
                                {
                                    flagname = 1;
                                }

                                var dataTable = dataSet.Tables[0];  //overview
                                var dataTable1 = dataSet.Tables[1]; //supplier
                                var dataTable2 = dataSet.Tables[2];  //extended fields
                                var dataTable3 = dataSet.Tables[3];  //extra details
                                var dataTable4 = dataSet.Tables[4];   //colorways
                                var dataTable5 = dataSet.Tables[5];   //sizes
                                var dataTable6 = dataSet.Tables[6];  //care
                                int excelcloumnempty = 0;

                                int table1Excelfilerowno = 1;
                                foreach (DataRow row in dataTable1.Rows)
                                {
                                    string TrimNumber = (Convert.ToString(row[0]));
                                    table1Excelfilerowno = table1Excelfilerowno + 1;
                                    if (string.IsNullOrEmpty(TrimNumber))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Trim Number is empty in Supplier sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                table1Excelfilerowno = 1;
                                foreach (DataRow row in dataTable2.Rows)
                                {
                                    string TrimNumber = (Convert.ToString(row[0]));
                                    table1Excelfilerowno = table1Excelfilerowno + 1;
                                    if (string.IsNullOrEmpty(TrimNumber))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Trim Number is empty in Extended Fields sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                table1Excelfilerowno = 1;
                                foreach (DataRow row in dataTable3.Rows)
                                {
                                    string TrimNumber = (Convert.ToString(row[0]));
                                    table1Excelfilerowno = table1Excelfilerowno + 1;
                                    if (string.IsNullOrEmpty(TrimNumber))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Trim Number is empty in  ExtraDetails sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                table1Excelfilerowno = 1;
                                foreach (DataRow row in dataTable4.Rows)
                                {
                                    string TrimNumber = (Convert.ToString(row[0]));
                                    table1Excelfilerowno = table1Excelfilerowno + 1;
                                    if (string.IsNullOrEmpty(TrimNumber))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Trim Number is empty in Colorways sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                table1Excelfilerowno = 1;
                                foreach (DataRow row in dataTable5.Rows)
                                {
                                    string TrimNumber = (Convert.ToString(row[0]));
                                    table1Excelfilerowno = table1Excelfilerowno + 1;
                                    if (string.IsNullOrEmpty(TrimNumber))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Trim Number is empty in Sizes sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                table1Excelfilerowno = 1;
                                foreach (DataRow row in dataTable6.Rows)
                                {
                                    string TrimNumber = (Convert.ToString(row[0]));
                                    table1Excelfilerowno = table1Excelfilerowno + 1;
                                    if (string.IsNullOrEmpty(TrimNumber))
                                    {
                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + table1Excelfilerowno + "] as Trim Number is empty in Care sheet " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                }

                                if (flagname == 1)
                                {
                                    excelfilestatus = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: The file format is incorrect (The sheet sequence is not as per standard excel format). " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if ((dataTable.Rows.Count > 0) && (dataTable.Columns.Count == 92) && (excelcloumnempty == 0))
                                    {
                                        foreach (DataRow row in dataTable.Rows)
                                        {
                                            TrimInboundClasses.TrimInboundRoot requestPayload = new TrimInboundClasses.TrimInboundRoot();
                                            TrimInboundClasses.TrimOverview objTrimOverview = new TrimInboundClasses.TrimOverview();
                                            List<FieldValue> TrimOverViewFieldList = new List<FieldValue>();
                                            List<SubEntity> lstSubEntitiesTrimOverview = new List<SubEntity>();
                                            List<FieldValue> lstSupplierFieldValues = new List<FieldValue>();
                                            List<FieldValue> lstTrimConstFieldValues = new List<FieldValue>();
                                            List<FieldValue> lstTrimConstContFieldValues = new List<FieldValue>();
                                            List<SubEntity> lstSubEntitiesTrimConstCont = new List<SubEntity>();
                                            List<TrimColorway> lsttrimColorway = new List<TrimColorway>();
                                            List<Trimextradetails> lsttrimextradetails = new List<Trimextradetails>();
                                            List<TrimSizeRange> lstTrimSizeRanges = new List<TrimSizeRange>();
                                            List<Trimcare> lsttrimCare = new List<Trimcare>();
                                            Excelfilerowno = Excelfilerowno + 1;
                                            logflag = 0;
                                            flagStopExecution = 0;
                                            flagStopSizeExecution = 0;
                                            int OverviewSupplierEmptyflag = 0;
                                            int colorcodeexist = 0;
                                            int extradetailsexist = 0;
                                            int sizerangeexist = 0;
                                            int careexist = 0;
                                            List<decimal> CompSum = new List<decimal>();
                                            int comp1 = 0, comp2 = 0, comp3 = 0, comp4 = 0, comp5 = 0, comp6 = 0;
                                            #region over-view

                                            primarykey = Convert.ToString(row[0]);
                                            var fieldTypeFlag = string.Empty;
                                            for (int i = 0; i < dataTable.Columns.Count; i++)
                                            {
                                                bool isnum;
                                                decimal numc;
                                                ExcelColumnName = dataTable.Columns[i].ColumnName;
                                                if (dic_Zero.TryGetValue(i, out JsonFieldName))
                                                {
                                                    JsonFieldName = dic_Zero[i];
                                                }
                                                else
                                                {
                                                    JsonFieldName = ExcelColumnName;
                                                }

                                                if (dic_ZeroFieldtype.TryGetValue(i, out fieldtype))
                                                {
                                                    fieldTypeFlag = dic_ZeroFieldtype[i];
                                                }

                                                value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                if (JsonFieldName == "Number" && string.IsNullOrEmpty(value))
                                                {
                                                    logflag = 1;
                                                    excelfilestatus = 1;
                                                    flagStopExecution = 1;
                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Trim Number is mandatory in Trim-Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    goto flagStop;
                                                }
                                                if (JsonFieldName == "Supplier" && string.IsNullOrEmpty(value))
                                                {
                                                    //logflag = 1;
                                                    //flagStopExecution = 1;
                                                    //excelfilestatus = 1;
                                                    //System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as MainSupplier is mandatory in Trim-Overview sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    //goto flagStop;
                                                }

                                                if (i == 0)
                                                {
                                                    char[] specialCharactersArray = specialCharacters.ToCharArray();
                                                    int index = (Convert.ToString(value)).IndexOfAny(specialCharactersArray);
                                                    if (index != -1)
                                                    {
                                                        logflag = 1;
                                                        flagStopExecution = 1;
                                                        excelfilestatus = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] contain special characters which are not allowed such as:-" + specialCharacters.ToString() + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                        goto flagStop;
                                                    }
                                                    if (string.IsNullOrEmpty(value))
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }

                                                if (i == 48 || i == 49 || i == 60 || i == 61)    //Date Field
                                                {
                                                    if (i == 48 || i == 49)
                                                    {
                                                        if (string.IsNullOrEmpty(value))
                                                        {
                                                            FieldValue jsonfield49 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            TrimOverViewFieldList.Add(jsonfield49);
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
                                                            TrimOverViewFieldList.Add(jsonfield49);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        string formattedDate;

                                                        // Try to parse non-empty string; fallback to UTC Now if empty or unparseable
                                                        if (!string.IsNullOrEmpty(value) && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                                                        {
                                                            formattedDate = parsedDate.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                                                        }
                                                        else
                                                        {
                                                            // Fallback if value is null, empty, or an unparseable date string
                                                            formattedDate = DateTime.UtcNow.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                                                        }

                                                        FieldValue jsonfield49 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = formattedDate
                                                        };

                                                        TrimOverViewFieldList.Add(jsonfield49);
                                                    }
                                                }
                                                else
                                                {
                                                    if (i == 32 || i == 33 || i == 34)   //check-box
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
                                                                TrimOverViewFieldList.Add(jsonfieldCode1);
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
                                                                TrimOverViewFieldList.Add(jsonfieldCode2);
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
                                                                TrimOverViewFieldList.Add(jsonfieldCode3);
                                                            }
                                                        }
                                                    }
                                                    else if (i == 35 || i == 53)  //numeric validation
                                                    {
                                                        value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                        if (value == null || value == "")
                                                        {
                                                            FieldValue fvNumericValue = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            TrimOverViewFieldList.Add(fvNumericValue);
                                                        }
                                                        else
                                                        {
                                                            isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                            if (isNum == false)
                                                            {
                                                                logflag = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file8 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                            else
                                                            {
                                                                FieldValue fvNumericValue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                TrimOverViewFieldList.Add(fvNumericValue);
                                                            }
                                                        }
                                                    }
                                                    else if (i > 73 || i > 89)// else if (i > 73 || i > 85) //supplier
                                                    {
                                                        if (i == 77 || i == 79 || i == 81 || i == 83 || i == 88)
                                                        {
                                                            value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                            if (value == null || value == "")
                                                            {
                                                                FieldValue fvNumericValue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstSupplierFieldValues.Add(fvNumericValue);
                                                            }
                                                            else
                                                            {
                                                                isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                                if (isNum == false)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file9 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                else
                                                                {
                                                                    FieldValue fvNumericValue = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    lstSupplierFieldValues.Add(fvNumericValue);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 74)
                                                        {
                                                            if (value == null || string.IsNullOrEmpty(value))
                                                            {
                                                                if (OverviewSupplierEmptyflag == 0)
                                                                {
                                                                    OverviewSupplierEmptyflag = 1;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                OverviewSupplierEmptyflag = 0;
                                                            }

                                                            if (value == null || string.IsNullOrEmpty(value))
                                                            {
                                                                FieldValue jsonfield_mainsupplier = new FieldValue()
                                                                {
                                                                    FieldName = "IsSetAsMainSupplier",
                                                                    Value = false
                                                                };
                                                                TrimOverViewFieldList.Add(jsonfield_mainsupplier);
                                                            }
                                                            else
                                                            {
                                                                FieldValue jsonfield_mainsupplier = new FieldValue()
                                                                {
                                                                    FieldName = "IsSetAsMainSupplier",
                                                                    Value = true
                                                                };
                                                                TrimOverViewFieldList.Add(jsonfield_mainsupplier);
                                                            }


                                                            FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);

                                                            FieldValue jsonfieldCode6 = new FieldValue()
                                                            {
                                                                FieldName = "SupplierCode",
                                                                Value = value
                                                            };
                                                            lstSupplierFieldValues.Add(jsonfieldCode6);

                                                        }
                                                        else if (i == 91)
                                                        {
                                                            string Jsonvalue = Convert.ToString(value).Trim().ToLower();
                                                            int? convertedValue = null;

                                                            if (Jsonvalue == "active")
                                                            {
                                                                convertedValue = 1;
                                                            }
                                                            else if (Jsonvalue == "inactive")
                                                            {
                                                                convertedValue = 2;
                                                            }

                                                            FieldValue operationalJsonfield = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = convertedValue
                                                            };
                                                            TrimOverViewFieldList.Add(operationalJsonfield);
                                                        }
                                                        else if (i == 75)
                                                        {
                                                            FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);
                                                        }
                                                        else
                                                        {
                                                            FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            lstSupplierFieldValues.Add(jsonfield_1to13_39_52to59);
                                                        }

                                                    }
                                                    else if (i >= 36 && i <= 45)//construction
                                                    {
                                                        if (i == 38 || i == 40 || i == 42 || i == 44)
                                                        {
                                                            value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                            if (value == null || value == "")
                                                            {
                                                                FieldValue fvNumericValue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstTrimConstFieldValues.Add(fvNumericValue);
                                                            }
                                                            else
                                                            {
                                                                isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                                if (isNum == false)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file1 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                else
                                                                {
                                                                    FieldValue fvNumericValue = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    lstTrimConstFieldValues.Add(fvNumericValue);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            FieldValue OverviewConstjsonfield_28to37 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            lstTrimConstFieldValues.Add(OverviewConstjsonfield_28to37);
                                                        }
                                                    }
                                                    else if (i == 51)
                                                    {
                                                        FieldValue OverviewConstjsonfield_28to37 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        lstTrimConstFieldValues.Add(OverviewConstjsonfield_28to37);
                                                    }
                                                    else if (i >= 62 && i <= 73)  //composition
                                                    {
                                                        if (i == 62 || i == 64 || i == 66 || i == 68 || i == 70 || i == 72)
                                                        {
                                                            value = ReplaceSpecChar(Convert.ToString(row[i]));
                                                            if (value == null || value == "")
                                                            {
                                                                FieldValue fvNumericValue = new FieldValue()
                                                                {
                                                                    FieldName = JsonFieldName,
                                                                    Value = value
                                                                };
                                                                lstTrimConstContFieldValues.Add(fvNumericValue);
                                                            }
                                                            else
                                                            {
                                                                isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                                if (isNum == false)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file2 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                else
                                                                {
                                                                    FieldValue fvNumericValue = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    lstTrimConstContFieldValues.Add(fvNumericValue);
                                                                    CompSum.Add(Convert.ToDecimal(value));
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            FieldValue OverviewConstjsonfield_28to37 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            lstTrimConstContFieldValues.Add(OverviewConstjsonfield_28to37);
                                                        }

                                                        if (i == 62)
                                                        {
                                                            if (string.IsNullOrEmpty(value)) { comp1 = 1; }
                                                            if (comp1 == 0)
                                                            {
                                                                isnum = Decimal.TryParse(value, out numc);
                                                                if (!isnum)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                var cod = CountDecimalPlaces(Convert.ToDecimal(value));
                                                                if (cod > 2)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1% Decimal Value is more than 2 digits  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 63)
                                                        {
                                                            if (!string.IsNullOrEmpty(value))
                                                            {
                                                                if (comp1 == 1)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (comp1 == 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component1 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 64)
                                                        {
                                                            if (string.IsNullOrEmpty(value)) { comp2 = 1; }
                                                            if (comp2 == 0)
                                                            {
                                                                isnum = Decimal.TryParse(value, out numc);
                                                                if (!isnum)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                var cod = CountDecimalPlaces(Convert.ToDecimal(value));
                                                                if (cod > 2)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2% Decimal Value is more than 2 digits  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 65)
                                                        {
                                                            if (!string.IsNullOrEmpty(value))
                                                            {
                                                                if (comp2 == 1)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (comp2 == 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component2 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 66)
                                                        {
                                                            if (string.IsNullOrEmpty(value)) { comp3 = 1; }
                                                            if (comp3 == 0)
                                                            {
                                                                isnum = Decimal.TryParse(value, out numc);
                                                                if (!isnum)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                var cod = CountDecimalPlaces(Convert.ToDecimal(value));
                                                                if (cod > 2)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3% Decimal Value is more than 2 digits  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 67)
                                                        {
                                                            if (!string.IsNullOrEmpty(value))
                                                            {
                                                                if (comp3 == 1)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (comp3 == 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component3 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 68)
                                                        {
                                                            if (string.IsNullOrEmpty(value)) { comp4 = 1; }
                                                            if (comp4 == 0)
                                                            {
                                                                isnum = Decimal.TryParse(value, out numc);
                                                                if (!isnum)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                var cod = CountDecimalPlaces(Convert.ToDecimal(value));
                                                                if (cod > 2)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4% Decimal Value is more than 2 digits  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 69)
                                                        {
                                                            if (!string.IsNullOrEmpty(value))
                                                            {
                                                                if (comp4 == 1)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (comp4 == 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component4 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 70)
                                                        {
                                                            if (string.IsNullOrEmpty(value)) { comp5 = 1; }
                                                            if (comp5 == 0)
                                                            {
                                                                isnum = Decimal.TryParse(value, out numc);
                                                                if (!isnum)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                var cod = CountDecimalPlaces(Convert.ToDecimal(value));
                                                                if (cod > 2)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5% Decimal Value is more than 2 digits  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 71)
                                                        {
                                                            if (!string.IsNullOrEmpty(value))
                                                            {
                                                                if (comp5 == 1)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (comp5 == 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component5 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 72)
                                                        {
                                                            if (string.IsNullOrEmpty(value)) { comp6 = 1; }
                                                            if (comp6 == 0)
                                                            {
                                                                isnum = Decimal.TryParse(value, out numc);
                                                                if (!isnum)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6% is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                                var cod = CountDecimalPlaces(Convert.ToDecimal(value));
                                                                if (cod > 2)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6% Decimal Value is more than 2 digits  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }
                                                        else if (i == 73)
                                                        {
                                                            if (!string.IsNullOrEmpty(value))
                                                            {
                                                                if (comp6 == 1)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6% is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (comp6 == 0)
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Component6 Type is blank  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                        }

                                                    }
                                                    else if (i == 2 || i == 4)
                                                    {
                                                        if (Convert.ToString(value).Length > 1024)
                                                        {
                                                            value = value.Substring(0, 1024);
                                                            FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);
                                                        }
                                                        else
                                                        {
                                                            FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                            {
                                                                FieldName = JsonFieldName,
                                                                Value = value
                                                            };
                                                            TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        FieldValue jsonfield_1to13_39_52to59 = new FieldValue()
                                                        {
                                                            FieldName = JsonFieldName,
                                                            Value = value
                                                        };
                                                        TrimOverViewFieldList.Add(jsonfield_1to13_39_52to59);
                                                    }

                                                EndOfStyleOverview:;
                                                }
                                            }
                                            decimal sum = CompSum.AsQueryable().Sum();
                                            if (sum % 100 != 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created .because Total component percentage should be in multiples of 100  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            if (OverviewSupplierEmptyflag == 1)
                                            {
                                                SubEntity objSubEntitytrimSupplier = new SubEntity();
                                                objSubEntitytrimSupplier.subEntity = "TrimSupplier";
                                                objSubEntitytrimSupplier.FieldValues = new List<FieldValue>();
                                                lstSubEntitiesTrimOverview.Add(objSubEntitytrimSupplier);
                                            }
                                            else
                                            {
                                                SubEntity objSubEntitytrimSupplier = new SubEntity()
                                                {
                                                    subEntity = "TrimSupplier",
                                                    FieldValues = lstSupplierFieldValues
                                                };
                                                lstSubEntitiesTrimOverview.Add(objSubEntitytrimSupplier);
                                            }

                                            SubEntity objSubEntityTrimConst = new SubEntity()
                                            {
                                                subEntity = "TrimConst",
                                                FieldValues = lstTrimConstFieldValues
                                            };


                                            SubEntity objSubEntityTrimConstCont = new SubEntity()
                                            {
                                                subEntity = "TrimConstCont",
                                                FieldValues = lstTrimConstContFieldValues
                                            };

                                            objSubEntityTrimConst.SubEntities = new List<SubEntity>();
                                            objSubEntityTrimConst.SubEntities.Add(objSubEntityTrimConstCont);
                                            lstSubEntitiesTrimOverview.Add(objSubEntityTrimConst);

                                        flagStop:;

                                            #endregion over-view

                                            if (flagStopExecution == 0)
                                            {
                                                expression5 = Convert.ToString(dataTable2.Columns[0]) + "=" + "'" + primarykey + "'";
                                                DataRow[] result5 = dataTable2.Select(expression5);
                                                foreach (var k in result5)
                                                {
                                                    var s = k.ItemArray;
                                                    FieldValue Extendedjsonfield = new FieldValue()
                                                    {
                                                        FieldName = s[1].ToString(),
                                                        Value = s[2]
                                                    };
                                                    TrimOverViewFieldList.Add(Extendedjsonfield);
                                                }
                                                #region Supplier

                                                expression1 = Convert.ToString(dataTable1.Columns[0]) + "=" + "'" + primarykey + "'";
                                                DataRow[] result1 = dataTable1.Select(expression1);

                                                if (result1.Length > 0)
                                                {
                                                    for (int j = 0; j < result1.Length; j++)
                                                    {
                                                        List<FieldValue> TrimSupplier = new List<FieldValue>();

                                                        for (int i = 0; i < dataTable1.Columns.Count; i++)
                                                        {

                                                            ExcelColumnName = dataTable1.Columns[i].ColumnName;
                                                            if (dic_first.TryGetValue(i, out JsonFieldName))
                                                            {
                                                                JsonFieldName = dic_first[i];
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
                                                                char[] specialCharactersArray = specialCharacters.ToCharArray();
                                                                int index = (Convert.ToString(value)).IndexOfAny(specialCharactersArray);
                                                                if (index != -1)
                                                                {
                                                                    logflag = 1;
                                                                    flagStopExecution = 1;
                                                                    excelfilestatus = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] contain special characters which are not allowed such as:-" + specialCharacters.ToString() + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    goto flagStop;
                                                                }
                                                                if (string.IsNullOrEmpty(value))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                }
                                                            }
                                                            if (i == 1)
                                                            {

                                                                var overviewsupplier = lstSupplierFieldValues[0].Value.ToString();
                                                                var asupplierdata = value.ToString();
                                                                if (overviewsupplier == asupplierdata)
                                                                {

                                                                }
                                                                else
                                                                {
                                                                    FieldValue jsonfieldStyleSupplierCode = new FieldValue()//jsonfieldStyleSupplierCode
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    TrimSupplier.Add(jsonfieldStyleSupplierCode);//jsonfieldStyleSupplierCode
                                                                }
                                                            }
                                                            if (i > 1 && i < 17)
                                                            {
                                                                if (i == 2 || i == 4 || i == 8 || i == 10 || i == 12 || i == 14)
                                                                {
                                                                    if (value == null || value == "")
                                                                    {
                                                                        FieldValue fvNumericValue = new FieldValue()
                                                                        {
                                                                            FieldName = JsonFieldName,
                                                                            Value = value
                                                                        };
                                                                        TrimSupplier.Add(fvNumericValue);
                                                                    }
                                                                    else
                                                                    {
                                                                        isNum = Decimal.TryParse(Convert.ToString(value), out num);
                                                                        if (isNum == false)
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file3 not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value should be Numeric  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                        else
                                                                        {
                                                                            FieldValue fvNumericValue = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimSupplier.Add(fvNumericValue);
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
                                                                    TrimSupplier.Add(jsonfieldStyleSupplierCode);
                                                                }

                                                                //FieldValue jsonfieldStyleSupplierCode = new FieldValue()
                                                                //    {
                                                                //        FieldName = JsonFieldName,
                                                                //        Value = value
                                                                //    };
                                                                //    TrimSupplier.Add(jsonfieldStyleSupplierCode);
                                                            }
                                                        EndOfSupplier:;
                                                        }
                                                        SubEntity StyleSupplier = new SubEntity()
                                                        {
                                                            subEntity = "TrimSupplier",
                                                            FieldValues = TrimSupplier
                                                        };
                                                        lstSubEntitiesTrimOverview.Add(StyleSupplier);
                                                    }
                                                }

                                                #endregion Supplier

                                                #region extra-details

                                                expression6 = Convert.ToString(dataTable3.Columns[0]) + "=" + "'" + primarykey + "'";
                                                DataRow[] result6 = dataTable3.Select(expression6);
                                                decimal numc1;
                                                bool isnum1;
                                                List<string> RepeatType = new List<string>();
                                                List<string> RepeatHeight = new List<string>();
                                                List<string> RepeatHeightUOM = new List<string>();
                                                List<string> RepeatWidth = new List<string>();
                                                List<string> RepeatWidthUOM = new List<string>();
                                                List<string> Emb = new List<string>();
                                                List<string> Numcolors = new List<string>();
                                                List<string> PrintMethod = new List<string>();
                                                List<string> PrintType = new List<string>();
                                                int rt = 0, rh = 0, rhu = 0, rw = 0, rwu = 0, emb = 0, nc = 0, pm = 0, pt = 0;
                                                if (result6.Length > 0)
                                                {
                                                    Trimextradetails trimextradeatils = new Trimextradetails();
                                                    List<FieldValue> TrimextradetailsFieldvalues = new List<FieldValue>();
                                                    List<SubEntity> TrimextraSubentities = new List<SubEntity>();
                                                    for (int j = 0; j < result6.Length; j++)
                                                    {
                                                        List<FieldValue> extrasubdetail = new List<FieldValue>();
                                                        SubEntity subextra = new SubEntity();
                                                        List<FieldValue> extrasubstitchdetail = new List<FieldValue>();
                                                        SubEntity substitchextra = new SubEntity();
                                                        for (int i = 0; i < dataTable3.Columns.Count; i++)
                                                        {

                                                            ExcelColumnName = dataTable3.Columns[i].ColumnName;
                                                            if (dic_third.TryGetValue(i, out JsonFieldName))
                                                            {
                                                                JsonFieldName = dic_third[i];
                                                            }
                                                            else
                                                            {
                                                                JsonFieldName = ExcelColumnName;
                                                            }

                                                            value = ReplaceSpecChar(Convert.ToString(result6[j][i]));
                                                            if (JsonFieldName == "Number" && string.IsNullOrEmpty(value))
                                                            {
                                                                logflag = 1;
                                                                flagStopExecution = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Trim Number is mandatory in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                goto EndOfextradetails;
                                                            }

                                                            if (i > 0 && i < 19)
                                                            {

                                                                if ((i >= 1 && i <= 7) || i == 17 || i == 18)
                                                                {
                                                                    if (i == 1)
                                                                    {
                                                                        if (rt == 0)
                                                                        {
                                                                            RepeatType.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            rt++;
                                                                        }
                                                                        else if (!RepeatType.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Repeat Type should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 2)
                                                                    {
                                                                        if (rh == 0)
                                                                        {
                                                                            RepeatHeight.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            rh++;
                                                                        }
                                                                        else if (!RepeatHeight.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Repeat Height should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 3)
                                                                    {
                                                                        if (rhu == 0)
                                                                        {
                                                                            RepeatHeightUOM.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            rhu++;
                                                                        }
                                                                        else if (!RepeatHeightUOM.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Repeat Height UOM should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 4)
                                                                    {
                                                                        if (rw == 0)
                                                                        {
                                                                            RepeatWidth.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            rw++;
                                                                        }
                                                                        else if (!RepeatWidth.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Repeat Width should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 5)
                                                                    {
                                                                        if (rwu == 0)
                                                                        {
                                                                            RepeatWidthUOM.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            rwu++;
                                                                        }
                                                                        else if (!RepeatWidthUOM.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Repeat Width UOM should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 6)
                                                                    {
                                                                        if (emb == 0)
                                                                        {
                                                                            Emb.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            emb++;
                                                                        }
                                                                        else if (!Emb.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Embroidery should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 7)
                                                                    {
                                                                        if (nc == 0)
                                                                        {
                                                                            Numcolors.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            nc++;
                                                                        }
                                                                        else if (!Numcolors.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Num Colors should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 17)
                                                                    {
                                                                        if (pm == 0)
                                                                        {
                                                                            PrintMethod.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            pm++;
                                                                        }
                                                                        else if (!PrintMethod.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Print Method should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                    if (i == 18)
                                                                    {
                                                                        if (pt == 0)
                                                                        {
                                                                            PrintType.Add(value);
                                                                            FieldValue jsonColorwayfield1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimextradetailsFieldvalues.Add(jsonColorwayfield1);
                                                                            pt++;
                                                                        }
                                                                        else if (!PrintType.Contains(value))
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> " + errorMsg + " " + "Error: Json file not created as Print Type should be same in Trim-Extradetails sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        }
                                                                    }
                                                                }
                                                                else if (i >= 8 && i <= 12)
                                                                {
                                                                    FieldValue jsonColorwayfield = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    extrasubdetail.Add(jsonColorwayfield);
                                                                }
                                                                else if (i >= 13 && i <= 16)
                                                                {
                                                                    FieldValue jsonColorwayfield = new FieldValue()
                                                                    {
                                                                        FieldName = JsonFieldName,
                                                                        Value = value
                                                                    };
                                                                    extrasubstitchdetail.Add(jsonColorwayfield);
                                                                }
                                                                if (i == 2 || i == 4 || i == 7 || i == 9 || i == 15)
                                                                {

                                                                    isnum1 = Decimal.TryParse(value, out numc1);
                                                                    if (!isnum1)
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error/Warning: Json file not created for Trim Number:[" + primarykey + "] and Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because Value is not valid  " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                }
                                                            }
                                                        EndOfextradetails:;
                                                        }
                                                        subextra.subEntity = "TrimConstEmbYarn";
                                                        subextra.FieldValues = extrasubdetail;
                                                        substitchextra.subEntity = "TrimConstEmbStitch";
                                                        substitchextra.FieldValues = extrasubstitchdetail;
                                                        TrimextraSubentities.Add(subextra);
                                                        TrimextraSubentities.Add(substitchextra);
                                                    }
                                                    trimextradeatils.Subentity = "TrimConstEmb";
                                                    trimextradeatils.FieldValues = TrimextradetailsFieldvalues;
                                                    trimextradeatils.SubEntities = TrimextraSubentities;
                                                    lsttrimextradetails.Add(trimextradeatils);
                                                }

                                                #endregion extra-details

                                                #region Colorways

                                                expression2 = Convert.ToString(dataTable4.Columns[0]) + "=" + "'" + primarykey + "'";
                                                DataRow[] result2 = dataTable4.Select(expression2);
                                                List<string> lstDuplicateColors = new List<string>();//changed by Vinay
                                                var isEmpty = result2.All(x => x == null || (x != null && string.IsNullOrWhiteSpace(x.ToString())));
                                                if (isEmpty == false)
                                                {
                                                    if (result2.Length > 0)
                                                    {
                                                        for (int j = 0; j < result2.Length; j++)
                                                        {
                                                            TrimColorway trimColorway = new TrimColorway();
                                                            List<FieldValue> TrimColorwayFieldvalues = new List<FieldValue>();
                                                            for (int i = 0; i < dataTable4.Columns.Count; i++)
                                                            {
                                                                ExcelColumnName = dataTable4.Columns[i].ColumnName;
                                                                if (dic_four.TryGetValue(i, out JsonFieldName))
                                                                {
                                                                    JsonFieldName = dic_four[i];
                                                                }
                                                                else
                                                                {
                                                                    JsonFieldName = ExcelColumnName;
                                                                }

                                                                if (dic_fourFieldtype.TryGetValue(i, out fieldtype))
                                                                {
                                                                    fieldTypeFlag = dic_fourFieldtype[i];
                                                                }
                                                                value = ReplaceSpecChar(Convert.ToString(result2[j][i]));

                                                                if (JsonFieldName == "Code" && string.IsNullOrEmpty(value))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Code is mandatory in Colorways sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    goto EndOfColorway;
                                                                }
                                                                else if (JsonFieldName == "Name" && string.IsNullOrEmpty(value))
                                                                {
                                                                    logflag = 1;
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Name is mandatory in Colorways sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    goto EndOfColorway;
                                                                }
                                                                //Code added by vinay 03-08-2022
                                                                if (JsonFieldName == "Code")
                                                                {
                                                                    if (lstDuplicateColors.Contains(value))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color code is duplicate in Color sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        goto EndOfColorway;
                                                                    }
                                                                    else
                                                                    {
                                                                        lstDuplicateColors.Add(value);
                                                                    }
                                                                }
                                                                //end by vinay
                                                                if (i == 0)
                                                                {
                                                                    char[] specialCharactersArray = specialCharacters.ToCharArray();
                                                                    int index = (Convert.ToString(value)).IndexOfAny(specialCharactersArray);
                                                                    if (index != -1)
                                                                    {
                                                                        logflag = 1;
                                                                        flagStopExecution = 1;
                                                                        excelfilestatus = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] contain special characters which are not allowed such as:-" + specialCharacters.ToString() + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                        goto flagStop;
                                                                    }
                                                                    if (string.IsNullOrEmpty(value))
                                                                    {
                                                                        logflag = 1;
                                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number [" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                    }
                                                                }
                                                                //if (i == 1)
                                                                //{
                                                                //    if (value == null || string.IsNullOrEmpty(Convert.ToString(value)))
                                                                //    {
                                                                //        colorcodeexist = 1;
                                                                //    }
                                                                //    else
                                                                //    {
                                                                //        colorcodeexist = 0;
                                                                //    }
                                                                //    trimColorway.Code = value;
                                                                //}
                                                                //if (i == 2)
                                                                //{
                                                                //    FieldValue jsonColorwayfield = new FieldValue()
                                                                //    {
                                                                //        FieldName = JsonFieldName,
                                                                //        Value = value
                                                                //    };

                                                                //    if (Convert.ToString(jsonColorwayfield.Value) != null && Convert.ToString(jsonColorwayfield.Value) != "")
                                                                //    {
                                                                //        TrimColorwayFieldvalues.Add(jsonColorwayfield);
                                                                //    }
                                                                //}
                                                                if (i == 1) //main
                                                                {
                                                                    //var varmain = false;

                                                                    if (value.ToUpper() == "YES")
                                                                    {
                                                                        //varmain = true;
                                                                        {
                                                                            FieldValue jsonfieldCode1 = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = value
                                                                            };
                                                                            TrimColorwayFieldvalues.Add(jsonfieldCode1);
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
                                                                            TrimColorwayFieldvalues.Add(jsonfieldCode2);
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
                                                                            TrimColorwayFieldvalues.Add(jsonfieldCode3);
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
                                                                    TrimColorwayFieldvalues.Add(jsonColorwayfield);

                                                                    //if (Convert.ToString(jsonColorwayfield.Value) != null && Convert.ToString(jsonColorwayfield.Value) != "")
                                                                    //{
                                                                    //    TrimColorwayFieldvalues.Add(jsonColorwayfield);
                                                                    //}
                                                                }

                                                            EndOfColorway:;
                                                            }
                                                            trimColorway.FieldValues = TrimColorwayFieldvalues;
                                                            lsttrimColorway.Add(trimColorway);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Color Code , Color Name is mandatory in Colorways sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }

                                                #endregion Colorways

                                                #region StyleSizeRange

                                                expression3 = Convert.ToString(dataTable5.Columns[0]) + " =" + "'" + primarykey + "'";
                                                DataRow[] result3 = dataTable5.Select(expression3);

                                                var isEmptySizeSheet = result3.All(x => x == null || (x != null && string.IsNullOrWhiteSpace(x.ToString())));
                                                if (isEmptySizeSheet == false)
                                                {
                                                    if (result3.Length > 0)
                                                    {
                                                        for (int i = 0; i < result3.Count(); i++)
                                                        {
                                                            sizeexcelrow++;
                                                            if (result3[i].ItemArray[1].ToString() == null || result3[i].ItemArray[1].ToString() == "")
                                                            {
                                                                logflag = 1;
                                                                flagStopSizeExecution = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Range Code is mandatory in Trim-Sizes sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }

                                                            if (result3[i].ItemArray[2].ToString() == null || result3[i].ItemArray[2].ToString() == "")
                                                            {
                                                                logflag = 1;
                                                                flagStopSizeExecution = 1;
                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Code is mandatory in Sizes sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                            }
                                                        }
                                                        if (flagStopSizeExecution == 0)
                                                        {
                                                            var distinctNames = (from Unique in result3.AsEnumerable()
                                                                                 select Unique.Field<object>(dataTable5.Columns[1])).Distinct().ToList();
                                                            for (int k = 0; k < distinctNames.Count(); k++)
                                                            {
                                                                sizeexcelrow++;
                                                                object[] data = result3.AsEnumerable().Where(s => s.Field<object>(dataTable5.Columns[1]) == distinctNames[k]).Select(s => s.Field<object>(dataTable5.Columns[2])).ToArray();
                                                                string bak = string.Empty;
                                                                int sizerangeflag = 0;
                                                                List<SubEntity> lstTrimSizesSubentity = new List<SubEntity>();
                                                                for (int j = 0; j < data.Length; j++)
                                                                {
                                                                    List<FieldValue> stylesizerangesSubEntitiesFieldvalues = new List<FieldValue>();
                                                                    List<object> sizeRangesList = new List<object>();
                                                                    List<FieldValue> TrimSizeRangesFieldvalues = new List<FieldValue>();
                                                                    for (int i = 0; i < dataTable5.Columns.Count; i++)
                                                                    {
                                                                        ExcelColumnName = dataTable5.Columns[i].ColumnName;
                                                                        if (dic_five.TryGetValue(i, out JsonFieldName))
                                                                        {
                                                                            JsonFieldName = dic_five[i];
                                                                        }
                                                                        else
                                                                        {
                                                                            JsonFieldName = ExcelColumnName;
                                                                        }

                                                                        if (dic_thirdFieldtype.TryGetValue(i, out fieldtype))
                                                                        {
                                                                            fieldTypeFlag = dic_fiveFieldtype[i];
                                                                        }
                                                                        value = ReplaceSpecChar(Convert.ToString(result3[j][i]));
                                                                        if (value == null || value == "" && JsonFieldName == "Size Range Code")
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Range Code is mandatory in Sizes sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                            goto End;
                                                                        }
                                                                        else if (value == null || value == "" && JsonFieldName == "Size Code")
                                                                        {
                                                                            logflag = 1;
                                                                            System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error : Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Code is mandatory in Sizes sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                            goto End;
                                                                        }

                                                                        if (i == 0)
                                                                        {
                                                                            char[] specialCharactersArray = specialCharacters.ToCharArray();
                                                                            int index = (Convert.ToString(value)).IndexOfAny(specialCharactersArray);
                                                                            if (index != -1)
                                                                            {
                                                                                logflag = 1;
                                                                                flagStopExecution = 1;
                                                                                excelfilestatus = 1;
                                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] contain special characters which are not allowed such as:-" + specialCharacters.ToString() + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                                goto flagStop;
                                                                            }
                                                                            if (string.IsNullOrEmpty(value))
                                                                            {
                                                                                logflag = 1;
                                                                                System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                                            }
                                                                        }
                                                                        if (i == 1)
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
                                                                                var sizerangecode = (Convert.ToString(distinctNames[k]));

                                                                                sizerangeflag = 1;
                                                                                FieldValue jsonsizerangefieldvalue = new FieldValue()
                                                                                {
                                                                                    FieldName = JsonFieldName,
                                                                                    Value = sizerangecode
                                                                                };
                                                                                TrimSizeRangesFieldvalues.Add(jsonsizerangefieldvalue);
                                                                                bak = value; sizerangeflag = 1;
                                                                            }
                                                                        }
                                                                        if (i == 2)
                                                                        {
                                                                            var sizecode = (Convert.ToString(data[j]));

                                                                            SubEntity TrimSizesSubentity = new SubEntity();
                                                                            FieldValue jsonsizerangefieldvalue = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = sizecode
                                                                            };
                                                                            stylesizerangesSubEntitiesFieldvalues.Add(jsonsizerangefieldvalue);
                                                                            TrimSizesSubentity.subEntity = "TrimSizes";
                                                                            TrimSizesSubentity.FieldValues = (stylesizerangesSubEntitiesFieldvalues);
                                                                            lstTrimSizesSubentity.Add(TrimSizesSubentity);
                                                                        }
                                                                        if (sizerangeflag == 1 && stylesizerangesSubEntitiesFieldvalues.Count != 0)
                                                                        {
                                                                            TrimSizeRange trimsizeranges = new TrimSizeRange();
                                                                            trimsizeranges.FieldValues = (TrimSizeRangesFieldvalues);
                                                                            trimsizeranges.SubEntities = (lstTrimSizesSubentity);
                                                                            lstTrimSizeRanges.Add(trimsizeranges);
                                                                        }
                                                                    End:;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        logflag = 1;
                                                        System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Trim Number [" + primarykey + "] and Row Number:[" + Excelfilerowno + "] as Size Range code, Size Code is mandatory in Trim-Sizes sheet" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                                                    }
                                                }

                                                #endregion StyleSizeRange

                                                #region care

                                                int careexcelrow = 0;
                                                int carecheckrow = 0;
                                                Trimcare lstmaterialCareFieldvalues = new Trimcare();
                                                List<FieldValue> materialCareFieldvaluesfirst = new List<FieldValue>();

                                                expression4 = Convert.ToString(dataTable6.Columns[0]) + "=" + "'" + primarykey + "'";
                                                DataRow[] result4 = dataTable6.Select(expression4);

                                                if (result4.Length > 0)
                                                {
                                                    var distinctCareCode = (from Unique1 in result4.AsEnumerable()
                                                                            select Unique1.Field<object>(dataTable6.Columns[1])).Distinct().ToList();
                                                    for (int j = 0; j < 1; j++)
                                                    {
                                                        for (int i = 0; i < dataTable6.Columns.Count; i++)
                                                        {
                                                            careexcelrow++;
                                                            ExcelColumnName = dataTable6.Columns[i].ColumnName;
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
                                                                    System.IO.File.AppendAllText(LogFile, "\n" + " File Name:<" + sheetName + "> Error: Json file not created for Row Number:[" + Excelfilerowno + "] and Column [" + ExcelColumnName + "] because value is blank or empty " + " Time:-" + System.DateTime.Now + Environment.NewLine);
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
                                                                            SubEntityInbound trimCareSymbols = new SubEntityInbound();
                                                                            List<FieldValue> materialCareFieldvalues = new List<FieldValue>();
                                                                            FieldValue jsonColorwayfield = new FieldValue()
                                                                            {
                                                                                FieldName = JsonFieldName,
                                                                                Value = distinctCareCode[k]
                                                                            };

                                                                            materialCareFieldvalues.Add(jsonColorwayfield);
                                                                            trimCareSymbols.subEntity = "TrimCareSymbols";
                                                                            trimCareSymbols.fieldValues = (materialCareFieldvalues);
                                                                            materialCaresubEntities.Add(trimCareSymbols);
                                                                        }
                                                                    }
                                                                    lstmaterialCareFieldvalues.SubEntities = materialCaresubEntities;
                                                                }
                                                                lstmaterialCareFieldvalues.FieldValues = (materialCareFieldvaluesfirst);
                                                            }
                                                        }
                                                        lsttrimCare.Add(lstmaterialCareFieldvalues);
                                                    }
                                                }

                                                #endregion Care

                                                if (logflag != 1)
                                                {
                                                    objTrimOverview.FieldValues = TrimOverViewFieldList;
                                                    objTrimOverview.SubEntities = lstSubEntitiesTrimOverview;
                                                    requestPayload.TrimOverview = objTrimOverview;

                                                    if (extradetailsexist == 1)
                                                    {
                                                        List<Trimextradetails> lsttrimextradetailsempty = new List<Trimextradetails>();
                                                        requestPayload.ExtraDetails = lsttrimextradetailsempty;
                                                    }
                                                    else
                                                    {
                                                        requestPayload.ExtraDetails = lsttrimextradetails;
                                                    }

                                                    if (colorcodeexist == 1)
                                                    {
                                                        List<TrimColorway> lsttrimColorwayempty = new List<TrimColorway>();
                                                        requestPayload.TrimColorway = lsttrimColorwayempty;
                                                    }
                                                    else
                                                    {
                                                        requestPayload.TrimColorway = lsttrimColorway;
                                                    }

                                                    if (sizerangeexist == 1)
                                                    {
                                                        List<TrimSizeRange> lststyleStyleSizeRangesempty = new List<TrimSizeRange>();
                                                        requestPayload.TrimSizeRange = lststyleStyleSizeRangesempty;
                                                    }
                                                    else
                                                    {
                                                        requestPayload.TrimSizeRange = lstTrimSizeRanges;
                                                    }

                                                    if (result4.Length > 0)
                                                    {
                                                        requestPayload.TrimWashCare = lsttrimCare;
                                                    }
                                                    else
                                                    {
                                                        List<Trimcare> lsttrimCareempty = new List<Trimcare>();
                                                        requestPayload.TrimWashCare = lsttrimCareempty;
                                                    }

                                                    string outboundJson = JsonConvert.SerializeObject(requestPayload, Newtonsoft.Json.Formatting.Indented);
                                                    string uniquekey = string.Join("", (Convert.ToString(row[0])).Split(Path.GetInvalidFileNameChars()));

                                                    FileStream fileStream = new FileStream(outputFile + "TrimImport_" + excelworkbookname + "_" + ext + "_" + Excelfilerowno + "_" + uniquekey + "_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + ".json", FileMode.OpenOrCreate, FileAccess.Write);
                                                    StreamWriter outStream = new StreamWriter(fileStream);

                                                    //string outboundJson = JsonConvert.SerializeObject(requestPayload, Newtonsoft.Json.Formatting.Indented);
                                                    //string uniquekey = string.Join("", (Convert.ToString(row[0])).Split(Path.GetInvalidFileNameChars()));
                                                    //string safeWorkbookName = string.Join("", excelworkbookname.Split(Path.GetInvalidFileNameChars()));
                                                    //string safeExt = string.Join("", ext.Split(Path.GetInvalidFileNameChars()));
                                                    //string fileNames = "TrimImport_" + safeWorkbookName + "_" + safeExt + "_" + Excelfilerowno + "_" + uniquekey + "_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + ".json";
                                                    //string fullPath = Path.Combine(outputFile, fileNames);
                                                    //FileStream fileStream = new FileStream(fullPath, FileMode.OpenOrCreate, FileAccess.Write);
                                                    //StreamWriter outStream = new StreamWriter(fileStream);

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

                        #endregion for .xls and.xlsx file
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
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : <" + sheetName + ">  Error: " + ex.Message + " File has failed" + "Time:-" + System.DateTime.Now + Environment.NewLine);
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

        public static decimal CountDecimalPlaces(decimal dec)
        {
            //Console.Write("{0}: ", dec);
            int[] bits = Decimal.GetBits(dec);
            ulong lowInt = (uint)bits[0];
            ulong midInt = (uint)bits[1];
            int exponent = (bits[3] & 0x00FF0000) >> 16;
            int result = exponent;
            ulong lowDecimal = lowInt | (midInt << 32);
            while (result > 0 && (lowDecimal % 10) == 0)
            {
                result--;
                lowDecimal /= 10;
            }

            return result;
        }
    }
}
