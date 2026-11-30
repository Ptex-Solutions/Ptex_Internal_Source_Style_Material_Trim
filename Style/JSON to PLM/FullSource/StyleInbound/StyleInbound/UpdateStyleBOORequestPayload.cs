using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.Boo.Save.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewCL.Layout.DataGet.Response.StyleBoo;

namespace StyleInbound
{
    public class UpdateStyleBOORequestPayload
    {
        StyleInfo styleOverviewInfo = new StyleInfo();

        TempIDGeneration tempIDGeneration = new TempIDGeneration();
        StyleBOOGetInfoMapper styleboomapper = new StyleBOOGetInfoMapper();
        public string StyleBOO(string filename, string filecontents, int msgcheck,int style_id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string StyleStatus = System.Configuration.ConfigurationManager.AppSettings["StyleStatus"].ToString();
            string Code = System.Configuration.ConfigurationManager.AppSettings["Code"].ToString();
            string Sam = System.Configuration.ConfigurationManager.AppSettings["Sam"].ToString();
            string SetupTime = System.Configuration.ConfigurationManager.AppSettings["SetupTime"].ToString();
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            // string fileNameCheck = string.Empty;
            int DeserializeFlag = 1;

            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);

                //if (Inbound.StyleBom == null || Inbound.StyleBom.Count == 0 || string.IsNullOrEmpty(Convert.ToString(Inbound.StyleBom)))
                //{
                //    return "Blank_or_Empty";
                //}
                DeserializeFlag = 2;

                if (msgcheck == 1)
                {
                    return "unsuccess";
                }

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);

                int logflag = 0;
                //int? styleId = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                int? styleId = style_id;
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)) || styleId == null)
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) Overview2." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                StyleBOOSaveRequestRoot requestPayload = new StyleBOOSaveRequestRoot();



                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.moduleName = Convert.ToString(styleName);
                requestPayload.moduleCode = Convert.ToString(styleCode);
                requestPayload.moduleId = Convert.ToInt32(styleId);
                int key = 0;

                List<StyleBOOs> StyleBoo = new List<StyleBOOs>();
                StyleBOOs StyleBooObj = new StyleBOOs();
                List<FieldValue> styleBoofieldValuesIb = new List<FieldValue>();

                List<SubEntity> lsttrimSubEntityOp = new List<SubEntity>();
                SubEntity objbooSubEntityOp = new SubEntity();

                //var getdata = styleboomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));

                //requestPayload.styleId = Convert.ToInt32(styleId);
                //StyleBooObj.rowVersionText = getdata.column.RowVersionText;
                //StyleBooObj.VersionName = getdata.column.Name;
                //StyleBooObj.StyleBOOId = getdata.column.Id;
                //StyleBooObj.Key = getdata.column.Id;
                //StyleBooObj.deletedOperations = new List<int>();
                //StyleBooObj.deletedImages = new List<int>();


                int booidcount = 0;
            start:;
                var getdata = styleboomapper.GetAllStyleBOOInfoByStyleId(Convert.ToInt32(styleId));

                if (getdata != null && getdata.column != null && getdata.column.Id != 0 && getdata.column.RowVersionText != "" && getdata.column.RowVersionText != null)
                {
                    requestPayload.styleId = Convert.ToInt32(styleId);
                    StyleBooObj.rowVersionText = getdata.column.RowVersionText;
                    StyleBooObj.VersionName = getdata.column.Name;
                    StyleBooObj.StyleBOOId = getdata.column.Id;
                    StyleBooObj.Key = getdata.column.Id;
                    StyleBooObj.deletedOperations = new List<int>();
                    StyleBooObj.deletedImages = new List<int>();
                }
                else
                {
                    if (booidcount < 3)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " +"ErrormsgStyleFailed: (Boo page getdata Id and RowVersionText not found)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        booidcount++;
                        goto start;
                    }
                }

                #region field value

                if (getdata != null)
                {
                    var ismain = getdata.column.IsMain;
                    FieldValue IsMain2 = new FieldValue()
                    {
                        FieldName = "IsMain",
                        Value = ismain
                    };
                    styleBoofieldValuesIb.Add(IsMain2);


                    FieldValue RowVersionText = new FieldValue()
                    {
                        FieldName = "RowVersionText",
                        Value = getdata.column.RowVersionText
                    };
                    styleBoofieldValuesIb.Add(RowVersionText);

                    FieldValue Name = new FieldValue()
                    {
                        FieldName = "Name",
                        Value = getdata.column.Name
                    };
                    styleBoofieldValuesIb.Add(Name);

                    FieldValue StyleIds = new FieldValue()
                    {
                        FieldName = "StyleId",
                        Value = Convert.ToInt32(styleId)
                    };
                    styleBoofieldValuesIb.Add(StyleIds);


                    FieldValue StatusId = new FieldValue()
                    {
                        FieldName = "StatusId",
                        Value = 1
                    };
                    styleBoofieldValuesIb.Add(StatusId);

                    FieldValue StyleName = new FieldValue()
                    {
                        FieldName = "StyleName",
                        Value = getdata.column.StyleName
                    };
                    styleBoofieldValuesIb.Add(StyleName);

                    FieldValue ModifyId = new FieldValue()
                    {
                        FieldName = "ModifyId",
                        Value = userId
                    };
                    styleBoofieldValuesIb.Add(ModifyId);

                    StyleBooObj.fieldValues = styleBoofieldValuesIb;

                }
                #endregion
                #region BOO subentity
                var booperation = getdata.column.StyleBOLOperation;
                var count = booperation.Count;
                foreach(var boos in booperation)
                {
                    if (boos.Code.ToUpper() == Code.ToUpper())
                    {
                        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style Boo cannot be updated. because Code is already exist in Operations" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                        goto Booserrorflag;
                    }
                }
                var seq = 0;
                if (count > 0)
                {
                    seq = (count+1) * 10;
                }
                else
                {
                    seq = 10;
                }
                List<FieldValue> styleSubentitiesFieldvalues = new List<FieldValue>();
                objbooSubEntityOp.key = key;
                objbooSubEntityOp.tempKey = tempIDGeneration.GetTempID();
                objbooSubEntityOp.subEntity = "StyleBOLOperation";

                FieldValue fvSubSequence = new FieldValue()
                {
                    FieldName = "SubSequence",
                    Value = "10"
                };
                styleSubentitiesFieldvalues.Add(fvSubSequence);

                FieldValue fvSequence = new FieldValue()
                {
                    FieldName = "Sequence",
                    Value = seq
                };
                styleSubentitiesFieldvalues.Add(fvSequence);

                FieldValue fvNumber = new FieldValue()
                {
                    FieldName = "Number",
                    Value = "1"
                };
                styleSubentitiesFieldvalues.Add(fvNumber);


                FieldValue IsSelected = new FieldValue()
                {
                    FieldName = "IsSelected",
                    Value = true
                };
                styleSubentitiesFieldvalues.Add(IsSelected);

                FieldValue fvparent = new FieldValue()
                {
                    FieldName = "parent",
                    Value = "StyleBol"
                };
                styleSubentitiesFieldvalues.Add(fvparent);


                FieldValue fvSetupTime = new FieldValue()
                {
                    FieldName = "SetupTime",
                    Value = SetupTime
                };
                styleSubentitiesFieldvalues.Add(fvSetupTime);

                FieldValue fvCode = new FieldValue()
                {
                    FieldName = "Code",
                    Value = Code
                };
                styleSubentitiesFieldvalues.Add(fvCode);

                FieldValue fvSam = new FieldValue()
                {
                    FieldName = "Sam",
                    Value = Sam
                };
                styleSubentitiesFieldvalues.Add(fvSam);

                FieldValue fvStatus = new FieldValue()
                {
                    FieldName = "Status",
                    Value = 1
                };
                styleSubentitiesFieldvalues.Add(fvStatus);


                objbooSubEntityOp.fieldValues = styleSubentitiesFieldvalues;

                lsttrimSubEntityOp.Add(objbooSubEntityOp);
                StyleBooObj.subEntities = (lsttrimSubEntityOp);
                Booserrorflag:;
                #endregion

                StyleBoo.Add(StyleBooObj);
                requestPayload.StyleBOOs = StyleBoo;
                requestPayload.schema = schema;

                ExecuteAPI<StyleBOOSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleBOOSaveRequestRoot>(
                       APIList.STYLE_BOO_Save,
                       requestPayload,
                       AppConfigValues.headers
                   );

                string response = request.GetResponseJson();

                BooGetAllResponseRoot responseJSON = JsonConvert.DeserializeObject<BooGetAllResponseRoot>(response);

            }
            catch (Exception ex)
            {
                if (DeserializeFlag == 1)
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format" + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in style BOO." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
            return "success";

        }
    }
}
