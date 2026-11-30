using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.CareAndContent.Save.Request;

//using ProductDevelopmentCL.CareAndContent.Save.Request;
using ProductDevelopmentCL.CareAndContent.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class StyleCareRequestPayload
    {
        StyleInfo styleOverviewInfo = new StyleInfo();
        StyleCareAndContentMapper styleCareAndContentMapper = new StyleCareAndContentMapper();
        StyleSupplierRequestPayload styleSupplierRequestPayload = new StyleSupplierRequestPayload();
        GenericLookupMapper glMapper = new GenericLookupMapper();
        CareMapper careMapper = new CareMapper();
        DataDictionaryClass dataDictinory = new DataDictionaryClass();

        double num;
        bool isNum;
        int compPercent;
        int validationflag = 1;

        int SectionCareLabelAttributErrorflag = 0;
        int SectionCompositionErrorflag = 0;
        int SectionCareInstructionErrorflag = 0;
        int SectionCareSymbolErrorflag = 0;

        public string StylecareAndContent(string filename, string filecontents,int msgcheck,int id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleLog_" + LMonth, ".txt");
            string LabelAttributeErrorMsg = "Error: Style cannot be imported.Error while saving Label Attribute information of care section ";
            string CareCompositionErrorMsg = "Error: Style cannot be imported.Error while saving Composition information of care section ";
            string CareInstructionErrorMsg = "Error: Style cannot be imported.Error while saving Care Instruction information of care section ";
            string CareSymbolErrorMsg = "Error: Style cannot be imported.Error while saving Care Symbol information of care section ";

            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;


            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);
                if (Inbound.StylecareAndContent == null || Inbound.StylecareAndContent.Count == 0)
                {
                    return "Blank_or_Empty";
                }

                int logflag = 0;

                if (msgcheck == 1)
                {
                    return "unsuccess";
                }

                int? styleId = id;//styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)))
                {
                    logflag = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + "Error: Style cannot be imported. Error while saving hierarchy data on the overview page.(Hierarchy not available for (Brand /Division/Product Category) CARE." + " " + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                StyleCareAndContentSaveRequestRoot requestPayload = new StyleCareAndContentSaveRequestRoot();
                requestPayload.styleId = Convert.ToInt32(styleId);
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.schema = schema;
                requestPayload.notificationMessageKey = "UPDATED_STYLE_CARECONTENT";
                requestPayload.moduleCode = Convert.ToString(styleCode);
                requestPayload.moduleName = Convert.ToString(styleName);
                requestPayload.moduleId = Convert.ToInt32(styleId);
                requestPayload.pageType = "details";

                List<StyleCareAndContent> careAndContentLst = new List<StyleCareAndContent>();
                foreach (StyleInboundClasses.StylecareAndContent styleCareAndContent in Inbound.StylecareAndContent)
                {
                    List<object> strLstComposition = new List<object>();
                    List<SubEntityInbound> styleCareCompositionLst = styleCareAndContent.SubEntities.FindAll(i => i.SubEntity == "StyleCareComposition");

                    #region CareAndContentFieldvalues
                    StyleCareAndContent careAndContentObj = new StyleCareAndContent();
                    int careidcount = 0;
                startCare:;
                    var careData = styleCareAndContentMapper.GetCareAndContentRowversionText(Convert.ToInt32(styleId)).Select(p => p.column).FirstOrDefault();

                    FieldValueInbound pageCount = styleCareAndContent.FieldValues.Find(i => i.FieldName == "Page");
                    var varpageCount = pageCount == null || string.IsNullOrEmpty(Convert.ToString(pageCount.Value)) ? null : pageCount.Value;

                    bool careNotFound = careData == null || careData.Id == 0 || string.IsNullOrEmpty(careData.RowVersionText);

                    if (varpageCount == null || Convert.ToInt32(pageCount.Value) == 1)
                    {
                        if (careNotFound)
                        {
                            if (careidcount < 3)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + " (Care and content page: Id and RowVersionText not found)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                careidcount++;
                                goto startCare;
                            }
                        }
                        else
                        {
                            careAndContentObj.Key = careData.Id;
                            careAndContentObj.RowVersionText = careData.RowVersionText;
                        }
                    }
                    else
                    {
                        careAndContentObj.Key = 0;
                        //careAndContentObj.RowVersionText = careData.column.RowVersionText;
                    }

                    List<FieldValue> FieldValuesIb = new List<FieldValue>();
                    if (styleCareAndContent.FieldValues.Count > 0 || styleCareAndContent.FieldValues != null)
                    {
                        FieldValueInbound codeIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Number");
                        var varCode = codeIb == null || string.IsNullOrEmpty(Convert.ToString(codeIb.Value)) ? null : codeIb.Value;
                        //if (varCode == null)
                        //{
                        //    logflag = 1;
                        //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Care code is mandatory)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //}
                        //else
                        //{
                        FieldValue CodeIb = new FieldValue()
                        {
                            FieldName = "Code",
                            Value = varCode
                        };
                        FieldValuesIb.Add(CodeIb);
                        //}
                        FieldValueInbound nameIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Name");
                        var varname = nameIb == null || string.IsNullOrEmpty(Convert.ToString(nameIb.Value)) ? null : nameIb.Value;
                        //if (varname == null)
                        //{
                        //    logflag = 1;
                        //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Care name is missing or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //}
                        //else
                        //{
                        FieldValue NameIb = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = varname
                        };
                        FieldValuesIb.Add(NameIb);
                        //}
                        FieldValueInbound foldIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Fold");
                        FieldValue FoldIb = new FieldValue()
                        {
                            FieldName = "Fold",
                            Value = foldIb == null || string.IsNullOrEmpty(Convert.ToString(foldIb.Value)) ? null : foldIb.Value
                        };
                        FieldValuesIb.Add(FoldIb);


                        FieldValueInbound materialIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Material");
                        FieldValue MaterialIb = new FieldValue()
                        {
                            FieldName = "Material",
                            Value = materialIb == null || string.IsNullOrEmpty(Convert.ToString(materialIb.Value)) ? null : materialIb.Value
                        };
                        FieldValuesIb.Add(MaterialIb);

                        //FieldValueInbound grdRedIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Ground Red");
                        //if (grdRedIb == null || string.IsNullOrEmpty(Convert.ToString(grdRedIb.Value)))
                        //{
                        //    FieldValue GrdRed = new FieldValue()
                        //    {
                        //        FieldName = "GrdRed",
                        //        Value = null
                        //    };
                        //    FieldValuesIb.Add(GrdRed);
                        //}
                        //else
                        //{
                        //    isNum = Double.TryParse(Convert.ToString(grdRedIb.Value), out num);
                        //    if (!isNum)
                        //    {
                        //        logflag = 1;
                        //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Ground Red value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //        SectionCareLabelAttributErrorflag = 1;
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(grdRedIb.Value) >= 0 && Convert.ToInt32(grdRedIb.Value) <= 255)
                        //        {
                        //            FieldValue GrdRed = new FieldValue()
                        //            {
                        //                FieldName = "GrdRed",
                        //                Value = Math.Round(Convert.ToDouble(grdRedIb.Value))
                        //            };
                        //            FieldValuesIb.Add(GrdRed);
                        //        }
                        //        else
                        //        {
                        //            logflag = 1;
                        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Ground Red value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //            SectionCareLabelAttributErrorflag = 1;
                        //        }

                        //    }
                        //}

                        //FieldValueInbound grdGreenIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Ground Green");
                        //if (grdGreenIb == null || string.IsNullOrEmpty(Convert.ToString(grdGreenIb.Value)))
                        //{
                        //    FieldValue GrdGreen = new FieldValue()
                        //    {
                        //        FieldName = "GrdGreen",
                        //        Value = null
                        //    };
                        //    FieldValuesIb.Add(GrdGreen);
                        //}
                        //else
                        //{
                        //    isNum = Double.TryParse(Convert.ToString(grdGreenIb.Value), out num);
                        //    if (!isNum)
                        //    {
                        //        logflag = 1;
                        //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Ground Green value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //        SectionCareLabelAttributErrorflag = 1;
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(grdGreenIb.Value) >= 0 && Convert.ToInt32(grdGreenIb.Value) <= 255)
                        //        {
                        //            FieldValue GrdGreen = new FieldValue()
                        //            {
                        //                FieldName = "GrdGreen",
                        //                Value = Math.Round(Convert.ToDouble(grdGreenIb.Value))
                        //            };
                        //            FieldValuesIb.Add(GrdGreen);
                        //        }
                        //        else
                        //        {
                        //            logflag = 1;
                        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Ground Green value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //            SectionCareLabelAttributErrorflag = 1;
                        //        }
                        //    }
                        //}

                        //FieldValueInbound grdBlueIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Ground Blue");
                        //if (grdBlueIb == null || string.IsNullOrEmpty(Convert.ToString(grdBlueIb.Value)))
                        //{
                        //    FieldValue GrdBlue = new FieldValue()
                        //    {
                        //        FieldName = "GrdBlue",
                        //        Value = null
                        //    };
                        //    FieldValuesIb.Add(GrdBlue);
                        //}
                        //else
                        //{
                        //    isNum = Double.TryParse(Convert.ToString(grdBlueIb.Value), out num);
                        //    if (!isNum)
                        //    {
                        //        logflag = 1;
                        //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Ground Blue value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //        SectionCareLabelAttributErrorflag = 1;
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(grdBlueIb.Value) >= 0 && Convert.ToInt32(grdBlueIb.Value) <= 255)
                        //        {
                        //            FieldValue GrdBlue = new FieldValue()
                        //            {
                        //                FieldName = "GrdBlue",
                        //                Value = Math.Round(Convert.ToDouble(grdBlueIb.Value))
                        //            };
                        //            FieldValuesIb.Add(GrdBlue);
                        //        }
                        //        else
                        //        {
                        //            logflag = 1;
                        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Ground Blue value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //            SectionCareLabelAttributErrorflag = 1;
                        //        }
                        //    }
                        //}

                        //FieldValueInbound textRedIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Text Red");
                        //if (textRedIb == null || string.IsNullOrEmpty(Convert.ToString(textRedIb.Value)))
                        //{
                        //    FieldValue TextRed = new FieldValue()
                        //    {
                        //        FieldName = "TextRed",
                        //        Value = null
                        //    };
                        //    FieldValuesIb.Add(TextRed);
                        //}
                        //else
                        //{
                        //    isNum = Double.TryParse(Convert.ToString(textRedIb.Value), out num);
                        //    if (!isNum)
                        //    {
                        //        logflag = 1;
                        //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Text Red value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //        SectionCareLabelAttributErrorflag = 1;
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(textRedIb.Value) >= 0 && Convert.ToInt32(textRedIb.Value) <= 255)
                        //        {
                        //            FieldValue TextRed = new FieldValue()
                        //            {
                        //                FieldName = "TextRed",
                        //                Value = Math.Round(Convert.ToDouble(textRedIb.Value))
                        //            };
                        //            FieldValuesIb.Add(TextRed);
                        //        }
                        //        else
                        //        {
                        //            logflag = 1;
                        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Text Red value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //            SectionCareLabelAttributErrorflag = 1;
                        //        }
                        //    }
                        //}

                        //FieldValueInbound textGreenIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Text Green");
                        //if (textGreenIb == null || string.IsNullOrEmpty(Convert.ToString(textGreenIb.Value)))
                        //{
                        //    FieldValue TextGreen = new FieldValue()
                        //    {
                        //        FieldName = "TextGreen",
                        //        Value = null
                        //    };
                        //    FieldValuesIb.Add(TextGreen);
                        //}
                        //else
                        //{
                        //    isNum = Double.TryParse(Convert.ToString(textGreenIb.Value), out num);
                        //    if (!isNum)
                        //    {
                        //        logflag = 1;
                        //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + " (Text Green value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //        SectionCareLabelAttributErrorflag = 1;
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(textGreenIb.Value) >= 0 && Convert.ToInt32(textGreenIb.Value) <= 255)
                        //        {
                        //            FieldValue TextGreen = new FieldValue()
                        //            {
                        //                FieldName = "TextGreen",
                        //                Value = Math.Round(Convert.ToDouble(textGreenIb.Value))
                        //            };
                        //            FieldValuesIb.Add(TextGreen);
                        //        }
                        //        else
                        //        {
                        //            logflag = 1;
                        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + " (Text Green value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //            SectionCareLabelAttributErrorflag = 1;
                        //        }
                        //    }
                        //}

                        //FieldValueInbound textBlueIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Text Blue");
                        //if (textBlueIb == null || string.IsNullOrEmpty(Convert.ToString(textBlueIb.Value)))
                        //{
                        //    FieldValue TextBlue = new FieldValue()
                        //    {
                        //        FieldName = "TextBlue",
                        //        Value = null
                        //    };
                        //    FieldValuesIb.Add(TextBlue);
                        //}
                        //else
                        //{
                        //    isNum = Double.TryParse(Convert.ToString(textBlueIb.Value), out num);
                        //    if (!isNum)
                        //    {
                        //        logflag = 1;
                        //        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Text Blue value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //        SectionCareLabelAttributErrorflag = 1;
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(textBlueIb.Value) >= 0 && Convert.ToInt32(textBlueIb.Value) <= 255)
                        //        {
                        //            FieldValue TextBlue = new FieldValue()
                        //            {
                        //                FieldName = "TextBlue",
                        //                Value = Math.Round(Convert.ToDouble(textBlueIb.Value))
                        //            };
                        //            FieldValuesIb.Add(TextBlue);
                        //        }
                        //        else
                        //        {
                        //            logflag = 1;
                        //            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Text Blue value should be between 0 and 255)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        //            SectionCareLabelAttributErrorflag = 1;
                        //        }
                        //    }
                        //}


                        FieldValueInbound sizeIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Size");
                        FieldValue SizeIb = new FieldValue()
                        {
                            FieldName = "Size",
                            Value = sizeIb == null || string.IsNullOrEmpty(Convert.ToString(sizeIb.Value)) ? null : sizeIb.Value
                        };
                        FieldValuesIb.Add(SizeIb);

                        FieldValueInbound sizeUomIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "UOM");
                        var varsizeUomIb = sizeUomIb == null || string.IsNullOrEmpty(Convert.ToString(sizeUomIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(sizeUomIb.Value), 17).ID;//Unit Of Measurement Ref Id=17
                        if (varsizeUomIb == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(SizeUom Down lookup value is not matching or Invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            SectionCareLabelAttributErrorflag = 1;
                        }
                        else
                        {
                            FieldValue SizeUomIb = new FieldValue()
                            {
                                FieldName = "SizeUom",
                                Value = varsizeUomIb
                            };
                            FieldValuesIb.Add(SizeUomIb);
                        }


                        FieldValueInbound countryIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Country of Origin");
                        var varcountryIb = countryIb == null || string.IsNullOrEmpty(Convert.ToString(countryIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(countryIb.Value), 3).ID;//Country Ref Id=3
                        if (varcountryIb == -99999999)
                        {
                            logflag = 1;
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Country Drop Down lookup value is not matching or Invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            SectionCareLabelAttributErrorflag = 1;
                        }
                        else
                        {
                            FieldValue CountryIb = new FieldValue()
                            {
                                FieldName = "Country",
                                Value = varcountryIb
                            };
                            FieldValuesIb.Add(CountryIb);
                        }


                        FieldValueInbound otherInformationIb = styleCareAndContent.FieldValues.Find(p => p.FieldName == "Other Info");
                        FieldValue OtherInformationIb = new FieldValue()
                        {
                            FieldName = "OtherInformation",
                            Value = otherInformationIb == null || string.IsNullOrEmpty(Convert.ToString(otherInformationIb.Value)) ? null : otherInformationIb.Value
                        };
                        FieldValuesIb.Add(OtherInformationIb);


                        int FieldExistFlag_LabelAttribute = 0;
                        if (varname == null || varCode == null)
                        {
                            foreach (var check in FieldValuesIb)
                            {
                                if (check.Value != null)
                                {

                                    FieldExistFlag_LabelAttribute = 1;
                                    if (FieldExistFlag_LabelAttribute == 1)
                                    {
                                        break;
                                    }
                                }
                            }

                            if (FieldExistFlag_LabelAttribute == 1 || varpageCount != null)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + LabelAttributeErrorMsg + "(Care code and name are missing or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                SectionCareLabelAttributErrorflag = 1;
                            }
                        }

                        FieldValue PageIb = new FieldValue()
                        {
                            FieldName = "Page",
                            Value = 1
                        };
                        FieldValuesIb.Add(PageIb);

                    }
                    else
                    {
                        FieldValue PageIb = new FieldValue()
                        {
                            FieldName = "Page",
                            Value = 1
                        };
                        FieldValuesIb.Add(PageIb);

                    }
                    careAndContentObj.FieldValues = FieldValuesIb;


                    if (SectionCareLabelAttributErrorflag == 1)
                    {
                        // careAndContentObj=new StyleCareAndContent();
                        careAndContentObj.FieldValues.Clear();
                        FieldValue PageIb = new FieldValue()
                        {
                            FieldName = "Page",
                            Value = 1
                        };
                        FieldValuesIb.Add(PageIb);
                        careAndContentObj.FieldValues = FieldValuesIb;
                    }

                    #endregion CareAndContentFieldvalues

                    #region CareAndContentSubEntities
                    List<SubEntity> lstCareAndContentSubEntities = new List<SubEntity>();

                    int Key = 0;
                    int tempKey = 0;
                    int LableId = 0;
                    int LayerFlag = 0;
                    int CodeFlag = 0;
                    int PartNameFlag = 0;

                    if (styleCareAndContent.SubEntities.Exists(p => p.SubEntity == "StyleCareComposition"))
                    {
                        #region StyleCareComposition
                        foreach (var careAndContentSub in styleCareAndContent.SubEntities.FindAll(p => p.SubEntity == "StyleCareComposition"))
                        {
                            if (careAndContentSub.FieldValues.Count > 0)
                            {
                                List<FieldValue> styleSubentitiesFieldvalues = new List<FieldValue>();
                                SubEntity objstyleSubEntityIb = new SubEntity();
                                objstyleSubEntityIb.key = Convert.ToInt32(Key);
                                objstyleSubEntityIb.tempKey = Convert.ToString(tempKey);
                                objstyleSubEntityIb.subEntity = "StyleCareComposition";

                                FieldValueInbound compositionIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Composition");
                                var varcompositionIb = compositionIb == null || string.IsNullOrEmpty(Convert.ToString(compositionIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(compositionIb.Value), 11).ID;//Component Type Ref Id=11
                                if (varcompositionIb == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Composition Drop Down lookup value is not matching or Invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCompositionErrorflag = 1;
                                }
                                else
                                {
                                    FieldValue CompositionIb = new FieldValue()
                                    {
                                        FieldName = "Composition",
                                        Value = varcompositionIb
                                    };
                                    styleSubentitiesFieldvalues.Add(CompositionIb);
                                }


                                FieldValue LableIdIb = new FieldValue()
                                {
                                    FieldName = "LableId",
                                    Value = LableId
                                };
                                styleSubentitiesFieldvalues.Add(LableIdIb);

                                FieldValueInbound languageIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Language");
                                var varlanguageIb = languageIb == null || string.IsNullOrEmpty(Convert.ToString(languageIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(languageIb.Value), 115).ID;//Language Ref ID=115
                                if (varlanguageIb == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + " (Language Drop Down lookup value is not matching or Invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCompositionErrorflag = 1;
                                }
                                else
                                {
                                    FieldValue LanguageIb = new FieldValue()
                                    {
                                        FieldName = "Lang",
                                        Value = varlanguageIb
                                    };
                                    styleSubentitiesFieldvalues.Add(LanguageIb);
                                }


                                FieldValueInbound layerIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Layer");
                                var varlayerIb = layerIb == null || string.IsNullOrEmpty(Convert.ToString(layerIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(layerIb.Value), 130).ID;//Layer Ref Id=130
                                if (varlayerIb == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + " (Layer Drop Down lookup value is not matching or Invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCompositionErrorflag = 1;
                                }
                                else if (varlayerIb == null)
                                {
                                    FieldValue LayerIb = new FieldValue()
                                    {
                                        FieldName = "Layer",
                                        Value = null
                                    };
                                    styleSubentitiesFieldvalues.Add(LayerIb);
                                }
                                else
                                {
                                    FieldValue LayerIb = new FieldValue()
                                    {
                                        FieldName = "Layer",
                                        Value = varlayerIb
                                    };
                                    styleSubentitiesFieldvalues.Add(LayerIb);
                                    LayerFlag = 1;
                                }

                                FieldValueInbound partNameIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Part");
                                var varpartNameIb = partNameIb == null || string.IsNullOrEmpty(Convert.ToString(partNameIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(partNameIb.Value), 111).ID;//Part Ref Id=111
                                if (varpartNameIb == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Part Name drop down cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCompositionErrorflag = 1;
                                }
                                else if (varpartNameIb == null)
                                {
                                    FieldValue PartNameIb = new FieldValue()
                                    {
                                        FieldName = "PartName",
                                        Value = null
                                    };
                                    styleSubentitiesFieldvalues.Add(PartNameIb);
                                }
                                else
                                {
                                    FieldValue PartNameIb = new FieldValue()
                                    {
                                        FieldName = "PartName",
                                        Value = varpartNameIb
                                    };
                                    styleSubentitiesFieldvalues.Add(PartNameIb);
                                    PartNameFlag = 1;

                                }


                                //FieldValueInbound percentIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Percent");
                                //if (Convert.ToInt32(percentIb.Value) < 100 && Convert.ToInt32(percentIb.Value) > 0)
                                //{
                                //    logflag = 1;
                                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview+" " + "(Please set the total of all components to 100% for each type of label). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //}
                                //else if (Convert.ToInt32(percentIb.Value) == 0)
                                //{
                                //    logflag = 1;
                                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview+ " " + "(Please supply the composition percentage for specified part). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                //}
                                //else
                                //{
                                //    FieldValue PercentIb = new FieldValue()
                                //    {
                                //        FieldName = "Percent",
                                //        Value = percentIb == null || string.IsNullOrEmpty(Convert.ToString(percentIb.Value)) ? null : (int?)(100)
                                //    };
                                //    styleSubentitiesFieldvalues.Add(PercentIb);
                                //}


                                FieldValueInbound percentIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Percent (%)");
                                var varpercent = percentIb == null || string.IsNullOrEmpty(Convert.ToString(percentIb.Value)) ? null : percentIb.Value;
                                if (percentIb == null || string.IsNullOrEmpty(Convert.ToString(percentIb.Value)))
                                {
                                    FieldValue percent = new FieldValue()
                                    {
                                        FieldName = "Percent",
                                        Value = null
                                    };
                                    styleSubentitiesFieldvalues.Add(percent);
                                }
                                else
                                {
                                    var perval = "";
                                    if (varpercent.ToString().Contains(','))
                                    {
                                        perval = varpercent.ToString().Replace(',','.');
                                        percentIb.Value = varpercent.ToString();//perval;
                                    }
                                    //isNum = Int32.TryParse(Convert.ToString(percentIb.Value), out compPercent);
                                    isNum = Double.TryParse(Convert.ToString(percentIb.Value), out num);
                                    if (!isNum)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(1Percentage value should be between 1 to 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        SectionCompositionErrorflag = 1;
                                    }
                                    else
                                    {
                                        //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Value)." + Convert.ToDouble(Convert.ToString(percentIb.Value)) + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        if (Convert.ToDouble(Convert.ToString(percentIb.Value)) > 0 && Convert.ToDouble(Convert.ToString(percentIb.Value)) <= 100)
                                        {
                                            //percentIb.Value = percentIb.Value.ToString().Split(',', '.');
                                            FieldValue percent = new FieldValue()
                                            {
                                                FieldName = "Percent",
                                                Value = (Convert.ToDecimal(percentIb.Value))
                                            };
                                            styleSubentitiesFieldvalues.Add(percent);
                                            //keyValuePairs.Add(Convert.ToInt32(percentIb.Value),Convert.ToString(layerIb.Value));
                                        }
                                        else
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(2Percentage value should be between 1 to 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            SectionCompositionErrorflag = 1;
                                        }
                                    }
                                }


                                FieldValueInbound textIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Text");
                                FieldValue TextIb = new FieldValue()
                                {
                                    FieldName = "Text",
                                    Value = textIb == null || string.IsNullOrEmpty(Convert.ToString(textIb.Value)) ? null : textIb.Value
                                };
                                styleSubentitiesFieldvalues.Add(TextIb);

                                FieldValueInbound labelNameIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Label Name");
                                var varlabelNameIb = labelNameIb == null || string.IsNullOrEmpty(Convert.ToString(labelNameIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(labelNameIb.Value), 132).ID;//Label Name Ref Id=132
                                if (varlabelNameIb == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Label Name Drop Down lookup value is not matching or Invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCompositionErrorflag = 1;
                                }
                                //else if (varlabelNameIb == null)
                                //{
                                //    logflag = 1;
                                //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Label Name Drop Down lookup value is not matching or Invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);

                                //}
                                else
                                {
                                    FieldValue LabelNameIb = new FieldValue()
                                    {
                                        FieldName = "LabelNameId",
                                        Value = varlabelNameIb
                                    };
                                    styleSubentitiesFieldvalues.Add(LabelNameIb);
                                }


                                FieldValueInbound compositionCodeIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Code");
                                var varcompositionCodeIb = compositionCodeIb == null || string.IsNullOrEmpty(Convert.ToString(compositionCodeIb.Value)) ? null : compositionCodeIb.Value;
                                if (varcompositionCodeIb == null)
                                {
                                    FieldValue CompositionCodeIb = new FieldValue()
                                    {
                                        FieldName = "Code",
                                        Value = null
                                    };
                                    styleSubentitiesFieldvalues.Add(CompositionCodeIb);
                                }
                                else
                                {
                                    FieldValue CompositionCodeIb = new FieldValue()
                                    {
                                        FieldName = "Code",
                                        Value = varcompositionCodeIb
                                    };
                                    styleSubentitiesFieldvalues.Add(CompositionCodeIb);
                                    CodeFlag = 1;
                                }


                                objstyleSubEntityIb.fieldValues = styleSubentitiesFieldvalues;
                                lstCareAndContentSubEntities.Add(objstyleSubEntityIb);

                                if (varcompositionIb == null && varlanguageIb == null && varlayerIb == null && varpartNameIb == null && varpercent == null && (TextIb.Value) == null && varcompositionIb == null)
                                {
                                    lstCareAndContentSubEntities.Remove(objstyleSubEntityIb);
                                    validationflag = 0;
                                }



                                if (validationflag == 1)
                                {
                                    object varContPercent1value = 0;

                                    #region CompositionValidation

                                    if ((lstCareAndContentSubEntities.Find(p => p.subEntity == "StyleCareComposition").fieldValues.Exists(j => j.FieldName == "Percent")) == true)
                                    {
                                        varContPercent1value = lstCareAndContentSubEntities.Find(p => p.subEntity == "StyleCareComposition").fieldValues.Find(j => j.FieldName == "Percent").Value;

                                        bool varGLContentTypeId1exist = lstCareAndContentSubEntities.Find(p => p.subEntity == "StyleCareComposition").fieldValues.Exists(j => j.FieldName == "Composition");
                                        if (varGLContentTypeId1exist == true)
                                        {
                                            var varGLContentTypeId1value = lstCareAndContentSubEntities.Find(p => p.subEntity == "StyleCareComposition").fieldValues.Find(j => j.FieldName == "Composition").Value;
                                            if (varGLContentTypeId1value != null && varContPercent1value == null)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(3Percentage value should be between 1 to 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCompositionErrorflag = 1;
                                            }
                                            else if (varGLContentTypeId1value != null && Convert.ToDouble(varContPercent1value) < 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(4Percentage value should be between 1 to 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCompositionErrorflag = 1;
                                            }
                                            else if (varGLContentTypeId1value == null && Convert.ToDouble(varContPercent1value) > 0 && varContPercent1value != null)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Composition or Pecentage cannot be blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCompositionErrorflag = 1;
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToDouble(varContPercent1value) <= 0)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Percentage value should be between 1 to 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCompositionErrorflag = 1;
                                            }
                                            else if (varContPercent1value == null)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Percentage value should be between 1 to 100)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCompositionErrorflag = 1;
                                            }
                                        }

                                    }

                                    #endregion CompositionValidation

                                    if (varpercent == null || varcompositionIb == null)
                                    {
                                        styleSubentitiesFieldvalues.Remove(LableIdIb);
                                        foreach (var Checkfield in styleSubentitiesFieldvalues)
                                        {
                                            if (Checkfield.Value != null)
                                            {
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Composition or Pecentage cannot be blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                                SectionCompositionErrorflag = 1;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        #endregion StyleCareComposition
                    }

                    if (styleCareAndContent.SubEntities.Exists(p => p.SubEntity == "StyleCareInstruction"))
                    {

                        #region StyleCareInstruction
                        //int SectionErrorlogFlag = 0;
                        foreach (var careAndContentSub in styleCareAndContent.SubEntities.FindAll(p => p.SubEntity == "StyleCareInstruction"))
                        {
                            if (careAndContentSub.FieldValues.Count > 0)
                            {

                                List<FieldValue> StyleCareInstructionFieldvalues = new List<FieldValue>();
                                SubEntity StyleCareInstructionSubEntityIb = new SubEntity();

                                StyleCareInstructionSubEntityIb.key = Convert.ToInt32(Key);
                                StyleCareInstructionSubEntityIb.tempKey = Convert.ToString(tempKey);
                                StyleCareInstructionSubEntityIb.subEntity = "StyleCareInstruction";

                                FieldValueInbound careGroupIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Care Group");
                                var varcareGroupIb = careGroupIb == null || string.IsNullOrEmpty(Convert.ToString(careGroupIb.Value)) ? null : (int?)glMapper.GetByName(Convert.ToString(careGroupIb.Value), 61).ID;//Care Group Ref Id=61
                                if (varcareGroupIb == -99999999)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareInstructionErrorMsg + "(Care Group Drop Down lookup value is not matching or Invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCareInstructionErrorflag = 1;
                                }
                                else
                                {
                                    FieldValue CareInstIb = new FieldValue()
                                    {
                                        FieldName = "CareInst",
                                        Value = varcareGroupIb
                                    };
                                    StyleCareInstructionFieldvalues.Add(CareInstIb);
                                }

                                FieldValueInbound descriptionIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Description");
                                FieldValue DescriptionIb = new FieldValue()
                                {
                                    FieldName = "Description",
                                    Value = descriptionIb == null || string.IsNullOrEmpty(Convert.ToString(descriptionIb.Value)) ? null : descriptionIb.Value
                                };
                                StyleCareInstructionFieldvalues.Add(DescriptionIb);

                                FieldValueInbound detailsIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Details");
                                FieldValue DetailsIb = new FieldValue()
                                {
                                    FieldName = "Details",
                                    Value = detailsIb == null || string.IsNullOrEmpty(Convert.ToString(detailsIb.Value)) ? null : detailsIb.Value
                                };
                                StyleCareInstructionFieldvalues.Add(DetailsIb);

                                StyleCareInstructionSubEntityIb.fieldValues = StyleCareInstructionFieldvalues;
                                lstCareAndContentSubEntities.Add(StyleCareInstructionSubEntityIb);


                                #region CareInstructionMandatoryFieldCheck
                                if (varcareGroupIb == null)
                                {
                                    foreach (var Checkfield in StyleCareInstructionFieldvalues)
                                    {
                                        if (Checkfield.Value != null)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareInstructionErrorMsg + "(Care Group Drop Down lookup value is not matching or Invalid or blank)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            SectionCareInstructionErrorflag = 1;
                                            break;
                                        }
                                    }
                                }
                                #endregion CareInstructionMandatoryFieldCheck

                                //if (SectionErrorlogFlag != 1)
                                //{
                                //    lstCareAndContentSubEntities.Add(StyleCareInstructionSubEntityIb);
                                //}
                            }
                        }
                        #endregion StyleCareInstruction
                    }

                    if (styleCareAndContent.SubEntities.Exists(p => p.SubEntity == "StyleCareSymbols"))
                    {
                        #region StyleCareSymbol

                        List<int> StyleCareSymbolGroupCheck = new List<int>();
                        foreach (var careAndContentSub in styleCareAndContent.SubEntities.FindAll(p => p.SubEntity == "StyleCareSymbols"))
                        {
                            if (careAndContentSub.FieldValues.Count > 0)
                            {
                                List<FieldValue> StyleCareSymbolFieldvalues = new List<FieldValue>();
                                SubEntity StyleCareCareSymbolSubEntityIb = new SubEntity();
                                StyleCareCareSymbolSubEntityIb.key = Convert.ToInt32(Key);
                                StyleCareCareSymbolSubEntityIb.tempKey = Convert.ToString(tempKey);
                                StyleCareCareSymbolSubEntityIb.subEntity = "StyleCareSymbols";
                                FieldValueInbound Code = careAndContentSub.FieldValues.Find(p => p.FieldName == "Care Code");
                                // FieldValueInbound careGroupIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Care Group");
                                var varCodeCheck = Code == null || string.IsNullOrEmpty(Convert.ToString(Code.Value)) ? null : Code.Value;
                                //var varcareGroupCheck = careGroupIb == null || string.IsNullOrEmpty(Convert.ToString(careGroupIb.Value)) ? null : careGroupIb.Value;

                                if (varCodeCheck == null)
                                {
                                    goto StyleCareSymbolEnd;
                                }
                                else
                                {
                                    var careInfo = Code == null || string.IsNullOrEmpty(Convert.ToString(Code.Value)) ? null : careMapper.GetCareIDByCode(Convert.ToString(Code.Value));
                                    if (careInfo == null || careInfo.column.Code == null)
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareSymbolErrorMsg + "(Care symbol code is missing or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        SectionCareSymbolErrorflag = 1;
                                        goto StyleCareSymbolEnd;
                                    }
                                    else
                                    {
                                        var care = careMapper.GetAllCare().Where(i => i.column.Code == careInfo.column.Code).FirstOrDefault();
                                        var attachment = care.column.Attachments.FirstOrDefault();

                                        FieldValue CareInstIb = new FieldValue()
                                        {
                                            FieldName = "CareInst",
                                            Value = care.column.GlCareInstructionId
                                        };
                                        StyleCareSymbolFieldvalues.Add(CareInstIb);
                                        //StyleCareSymbolGroupCheck.Add(Convert.ToInt32(CareInstIb.Value));

                                        if (StyleCareSymbolGroupCheck.Contains(Convert.ToInt32(CareInstIb.Value)))
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareSymbolErrorMsg + " (Only one symbol per care group type is allowed)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            SectionCareSymbolErrorflag = 1;
                                            goto StyleCareSymbolEnd;
                                        }
                                        else
                                        {
                                            StyleCareSymbolGroupCheck.Add(Convert.ToInt32(CareInstIb.Value));
                                        }


                                        //if (care.column.GlCareInstructionId == varcareGroupIb.Value)
                                        //{
                                        #region styleSymbolFieldValues

                                        FieldValueInbound symbolCode = careAndContentSub.FieldValues.Find(p => p.FieldName == "Care Code");
                                        FieldValue symbolCodeIb = new FieldValue()
                                        {
                                            FieldName = "Code",
                                            Value = symbolCode == null || string.IsNullOrEmpty(Convert.ToString(symbolCode.Value)) ? null : symbolCode.Value
                                        };
                                        StyleCareSymbolFieldvalues.Add(symbolCodeIb);

                                        // FieldValueInbound descriptionIb = careAndContentSub.FieldValues.Find(p => p.FieldName == "Description");
                                        FieldValue DescriptionIb = new FieldValue()
                                        {
                                            FieldName = "Description",
                                            Value = care.column.Description
                                        };
                                        StyleCareSymbolFieldvalues.Add(DescriptionIb);

                                        FieldValue symbolNameIb = new FieldValue()
                                        {
                                            FieldName = "Name",
                                            Value = care.column.Name
                                        };
                                        StyleCareSymbolFieldvalues.Add(symbolNameIb);

                                        FieldValue SeqIb = new FieldValue()
                                        {
                                            FieldName = "Seq",
                                            Value = care.column.Seq
                                        };
                                        StyleCareSymbolFieldvalues.Add(SeqIb);

                                        var status = care.column.Status;
                                        if (status == 1)
                                        {
                                            FieldValue StatusIb = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = "Active"
                                            };
                                            StyleCareSymbolFieldvalues.Add(StatusIb);
                                        }
                                        else
                                        {
                                            FieldValue StatusIb = new FieldValue()
                                            {
                                                FieldName = "Status",
                                                Value = care.column.Status
                                            };
                                            StyleCareSymbolFieldvalues.Add(StatusIb);
                                        }


                                        StyleCareCareSymbolSubEntityIb.fieldValues = StyleCareSymbolFieldvalues;
                                        //lstCareAndContentSubEntities.Add(StyleCareCareSymbolSubEntityIb);
                                        #endregion styleSymbolFieldValues


                                        #region styleSymbolSubEntity
                                        List<SubEntity> styleSymbolSubEntityList = new List<SubEntity>();
                                        List<FieldValue> styleSymbolSubEntityFieldValues = new List<FieldValue>();
                                        SubEntity subEntityObj = new SubEntity();

                                        if (attachment != null)
                                        {
                                            subEntityObj.key = 0;
                                            subEntityObj.tempKey = Convert.ToString(0);
                                            subEntityObj.subEntity = "Attachments";

                                            var varModifyDateIb = careInfo.column.ModifyDate == null || string.IsNullOrEmpty(careInfo.column.ModifyDate) ? null : careInfo.column.ModifyDate;

                                            FieldValue ModifyDateIb = new FieldValue()
                                            {
                                                FieldName = "ModifyDate",
                                                Value = varModifyDateIb
                                            };
                                            styleSymbolSubEntityFieldValues.Add(ModifyDateIb);


                                            var varCFilenameIb = attachment.CFilename == null || string.IsNullOrEmpty(attachment.CFilename) ? null : attachment.CFilename;
                                            //if (varCFilenameIb == null)
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (CFilename can not be null)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            //else
                                            //{
                                            FieldValue CFilenameIb = new FieldValue()
                                            {
                                                FieldName = "CFilename",
                                                Value = varCFilenameIb
                                            };
                                            styleSymbolSubEntityFieldValues.Add(CFilenameIb);
                                            //}

                                            var varImageCustomIb = attachment.ImageCustom == null || string.IsNullOrEmpty(attachment.ImageCustom) ? null : attachment.ImageCustom;
                                            //if (varImageCustomIb == null)
                                            //{
                                            //    logflag = 1;
                                            //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (ImageCustom can not be null)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            //}
                                            //else
                                            //{
                                            FieldValue ImageCustomIb = new FieldValue()
                                            {
                                                FieldName = "ImageCustom",
                                                Value = varImageCustomIb//care.column.ImageCustom
                                            };
                                            styleSymbolSubEntityFieldValues.Add(ImageCustomIb);
                                            //}


                                            FieldValue subCodeIb = new FieldValue()
                                            {
                                                FieldName = "Code",
                                                Value = dataDictinory.DicAttachmentCode["StyleCareSymbol"]
                                            };
                                            styleSymbolSubEntityFieldValues.Add(subCodeIb);

                                            FieldValue IsDeletedIb = new FieldValue()
                                            {
                                                FieldName = "IsDeleted",
                                                Value = careInfo.column.IsDeleted//care.column.IsDeleted
                                            };
                                            styleSymbolSubEntityFieldValues.Add(IsDeletedIb);

                                            FieldValueInbound AttaDetailIb = new FieldValueInbound()
                                            {
                                                FieldName = "AttaDetail",
                                                attValues = new CommonCL.AttaDetail()
                                                {
                                                    AttaDetailsId = attachment.AttaDetail.AttaDetailsId,
                                                    AttaFileListId = attachment.AttaDetail.AttaFileListId,
                                                    DtlType = attachment.AttaDetail.DtlType,
                                                    IsModified = attachment.AttaDetail.IsModified,
                                                    ModifyId = attachment.AttaDetail.ModifyId,
                                                    ModifyDate = Convert.ToDateTime(attachment.AttaDetail.ModifyDate),
                                                    IsDeleted = attachment.AttaDetail.IsDeleted
                                                }
                                            };
                                            FieldValue AttaDetailfv = new FieldValue();
                                            AttaDetailfv.FieldName = AttaDetailIb.FieldName;
                                            AttaDetailfv.Value = AttaDetailIb.Value;
                                            styleSymbolSubEntityFieldValues.Add(AttaDetailfv);

                                            FieldValue IsModifiedIb = new FieldValue()
                                            {
                                                FieldName = "IsModified",
                                                Value = 0
                                            };
                                            styleSymbolSubEntityFieldValues.Add(IsModifiedIb);

                                            FieldValue ModifyIdIb = new FieldValue()
                                            {
                                                FieldName = "ModifyId",
                                                Value = careInfo.column.ModifyId//care.column.ModifyId
                                            };
                                            styleSymbolSubEntityFieldValues.Add(ModifyIdIb);

                                            FieldValue OFilenameIb = new FieldValue()
                                            {
                                                FieldName = "OFilename",
                                                Value = attachment.OFilename
                                            };
                                            styleSymbolSubEntityFieldValues.Add(OFilenameIb);

                                            FieldValue IsDefaultIb = new FieldValue()
                                            {
                                                FieldName = "IsDefault",
                                                Value = attachment.IsDefault
                                            };
                                            styleSymbolSubEntityFieldValues.Add(IsDefaultIb);

                                            FieldValue ImageIb = new FieldValue()
                                            {
                                                FieldName = "Image",
                                                Value = attachment.Image
                                            };
                                            styleSymbolSubEntityFieldValues.Add(ImageIb);

                                            FieldValue ImageThumbIb = new FieldValue()
                                            {
                                                FieldName = "ImageThumb",
                                                Value = attachment.ImageThumb
                                            };
                                            styleSymbolSubEntityFieldValues.Add(ImageThumbIb);

                                            FieldValue subSeqIb = new FieldValue()
                                            {
                                                FieldName = "Seq",
                                                Value = attachment.Seq
                                            };
                                            styleSymbolSubEntityFieldValues.Add(subSeqIb);



                                            subEntityObj.fieldValues = styleSymbolSubEntityFieldValues;
                                            styleSymbolSubEntityList.Add(subEntityObj);
                                            StyleCareCareSymbolSubEntityIb.subEntities = styleSymbolSubEntityList;
                                        }
                                        else
                                        {
                                            List<SubEntity> styleSymbolSubEntitylst = new List<SubEntity>();
                                            StyleCareCareSymbolSubEntityIb.subEntities = styleSymbolSubEntitylst;
                                        }
                                        lstCareAndContentSubEntities.Add(StyleCareCareSymbolSubEntityIb);
                                        #endregion styleSymbolSubEntity

                                        //}
                                        //else
                                        //{
                                        //    logflag = 1;
                                        //    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + " (Care Symbol code does not matches to the care group)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        //}
                                    }
                                }
                                StyleCareSymbolEnd:;

                                #region CareSymbolMandatoryFieldCheck
                                /*
                                if (varCodeCheck == null|| varcareGroupCheck==null)
                                {
                                    foreach (var Checkfield in StyleCareSymbolFieldvalues)
                                    {
                                        if (Checkfield.Value != null)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgOverview + "(Care symbol group and code are missing or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            break;
                                        }
                                    }
                                }
                                */
                                #endregion CareSymbolMandatoryFieldCheck

                            }
                        }
                        #endregion StyleCareSymbol
                    }

                    #endregion CareAndContentSubEntities
                    careAndContentObj.SubEntities = lstCareAndContentSubEntities;
                    careAndContentObj.TempKey = "0";


                    if (SectionCompositionErrorflag != 1)
                    {
                        #region Total ComponentPercentage,PartNameExist and LayerPercentage validation
                        if (careAndContentObj.SubEntities.Exists(p => p.subEntity == "StyleCareComposition"))
                        {
                            List<CommonCL.SubEntity> compositions = careAndContentObj.SubEntities.FindAll(p => p.subEntity == "StyleCareComposition").ToList();

                            #region PartNameExistForAllComponent validation
                            if (PartNameFlag == 1)
                            {
                                foreach (var objcomp in compositions)
                                {
                                    var PartName = objcomp.fieldValues.Find(t => t.FieldName == "PartName");
                                    if (PartName == null || string.IsNullOrEmpty(Convert.ToString(PartName.Value)))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Part Name drop down cannot be blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        SectionCompositionErrorflag = 1;
                                        break;
                                    }
                                }
                            }
                            #endregion PartNameExistForAllComponent validation

                            if (CodeFlag == 1)
                            {
                                DataTable dt = new DataTable();
                                dt.Columns.Add("Code");
                                dt.Columns.Add("Percent");
                                DataRow dr = null;

                                foreach (var var in compositions)
                                {
                                    var compCode = var.fieldValues.Find(t => t.FieldName == "Code");
                                    if (compCode == null || string.IsNullOrEmpty(Convert.ToString(compCode.Value)))
                                    {
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Code is blank or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        SectionCompositionErrorflag = 1;
                                    }
                                    else
                                    {
                                        var perce = var.fieldValues.Find(t => t.FieldName == "Percent");
                                        dr = dt.NewRow(); // have new row on each iteration
                                        dr["Code"] = Convert.ToString(compCode.Value);
                                        dr["Percent"] = Convert.ToString(perce.Value);
                                        dt.Rows.Add(dr);
                                    }
                                }
                                var grouped = from table in dt.AsEnumerable()
                                              group table by new { placeCol = table["Code"] } into groupby
                                              select new
                                              {
                                                  Value = groupby.Key,
                                                  ColumnValues = groupby
                                              };

                                //List<object> lstLayerobj = new List<object>();
                                int Sumof_CodePerc_Incorrect_Flag = 0;
                                foreach (var var in grouped)
                                {
                                    var comp = var.Value.placeCol;
                                    decimal Sum_Code_Perc = 0;
                                    foreach (var var2 in var.ColumnValues)
                                    {
                                        var CodePerc = (var2["Percent"]);
                                        if (CodePerc != null)
                                        {
                                            //isNum = Int32.TryParse(Convert.ToString(CodePerc), out compPercent);
                                            isNum = Double.TryParse(Convert.ToString(CodePerc), out num);
                                            if (isNum)
                                            {
                                                Sum_Code_Perc = (Sum_Code_Perc) + Convert.ToDecimal(CodePerc);
                                            }
                                        }

                                    }
                                    if (Sum_Code_Perc != 100)
                                    {
                                        Sumof_CodePerc_Incorrect_Flag = 1;
                                    }
                                }

                                if (Sumof_CodePerc_Incorrect_Flag == 1)
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Please set the total percentage of all components to 100% for each type of Code)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    SectionCompositionErrorflag = 1;
                                }
                            }
                            else
                            {
                                if (LayerFlag == 0)
                                {
                                    List<decimal> lstcomponent = new List<decimal>();
                                    decimal Sum_of_CompPerc = 0;
                                    foreach (var var in compositions)
                                    {
                                        var perce = var.fieldValues.Find(t => t.FieldName == "Percent");
                                        if (perce.Value != null)
                                        {
                                            //isNum = Int32.TryParse(Convert.ToString(perce.Value), out compPercent);
                                            isNum = Double.TryParse(Convert.ToString(perce.Value), out num);
                                            if (isNum)
                                            {
                                                lstcomponent.Add(Convert.ToDecimal(perce.Value));
                                            }
                                            //System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + " (Value is )."+ perce.Value + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                    }
                                    if (lstcomponent.Count > 0)
                                    {
                                        Sum_of_CompPerc = lstcomponent.AsQueryable().Sum();
                                        if (Sum_of_CompPerc != 100)
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + " (Percentage value should be integer between 1 to 100 for composition)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            SectionCompositionErrorflag = 1;
                                        }
                                    }

                                }
                                else if (LayerFlag == 1)
                                {
                                    DataTable dt = new DataTable();
                                    dt.Columns.Add("Layer");
                                    dt.Columns.Add("Percent");
                                    DataRow dr = null;

                                    foreach (var var in compositions)
                                    {
                                        var comp = var.fieldValues.Find(t => t.FieldName == "Layer");
                                        if (comp == null || string.IsNullOrEmpty(Convert.ToString(comp.Value)))
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + " (Incomplete layer.)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            SectionCompositionErrorflag = 1;
                                        }
                                        else
                                        {
                                            var perce = var.fieldValues.Find(t => t.FieldName == "Percent");
                                            dr = dt.NewRow(); // have new row on each iteration
                                            dr["Layer"] = Convert.ToString(comp.Value);
                                            dr["Percent"] = Convert.ToString(perce.Value);
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(L Please set the total percentage of " + Convert.ToString(perce.Value) + "" + " " + "Time: -" + System.DateTime.Now + Environment.NewLine);

                                            dt.Rows.Add(dr);
                                        }
                                    }
                                    var grouped = from table in dt.AsEnumerable()
                                                  group table by new { placeCol = table["Layer"] } into groupby
                                                  select new
                                                  {
                                                      Value = groupby.Key,
                                                      ColumnValues = groupby
                                                  };

                                    //List<object> lstLayerobj = new List<object>();
                                    int Sumof_layer_Incorrect_Flag = 0;
                                    foreach (var var in grouped)
                                    {
                                        var comp = var.Value.placeCol;
                                        decimal Sum_Layer_Perc = 0;
                                        foreach (var var2 in var.ColumnValues)
                                        {
                                            var LayerPerc = (var2["Percent"]);
                                            if (LayerPerc != null)
                                            {
                                                isNum = Double.TryParse(Convert.ToString(LayerPerc), out num);
                                                if (isNum)
                                                {
                                                    Sum_Layer_Perc = (Sum_Layer_Perc) + Convert.ToDecimal(LayerPerc);
                                                }
                                            }
                                        }
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(L Please set the total percentage of " + Sum_Layer_Perc + "" + " " + "Time: -" + System.DateTime.Now + Environment.NewLine);
                                        if (Sum_Layer_Perc != 100)
                                        {
                                            Sumof_layer_Incorrect_Flag = 1;
                                        }
                                    }

                                    if (Sumof_layer_Incorrect_Flag == 1)
                                    {
                                       
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + CareCompositionErrorMsg + "(Please set the total percentage of all components to 100% for each type of layer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        SectionCompositionErrorflag = 1;
                                    }
                                }
                            }
                        }
                        #endregion Total ComponentPercentage,PartNameExist and LayerPercentage validation
                    }


                    if (SectionCompositionErrorflag == 1)
                    {
                        careAndContentObj.SubEntities.RemoveAll(p => p.subEntity == "StyleCareComposition");
                    }
                    if (SectionCareInstructionErrorflag == 1)
                    {
                        careAndContentObj.SubEntities.RemoveAll(p => p.subEntity == "StyleCareInstruction");
                    }
                    if (SectionCareSymbolErrorflag == 1)
                    {
                        careAndContentObj.SubEntities.RemoveAll(p => p.subEntity == "StyleCareSymbols");
                    }

                    careAndContentLst.Add(careAndContentObj);
                    requestPayload.styleCareAndContent = careAndContentLst;

                    if (logflag == 1)
                    {
                        ExecuteAPI<StyleCareAndContentSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleCareAndContentSaveRequestRoot>(
                                APIList.STYLE_CAREANDCONTENT_SAVE,
                                requestPayload,
                                AppConfigValues.headers
                            );
                        string response = request.GetResponseJson();

                        StyleCareAndContentSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleCareAndContentSaveResponseRoot>(response);
                        if (responseJSON.exception != null)
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported.Error in Care & Content section because Care & Content API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                        return "unsuccess";
                    }
                    else
                    {
                        ExecuteAPI<StyleCareAndContentSaveRequestRoot> request = new ExecuteAPICL.ExecuteAPI<StyleCareAndContentSaveRequestRoot>(
                                APIList.STYLE_CAREANDCONTENT_SAVE,
                                requestPayload,
                                AppConfigValues.headers
                            );
                        string response = request.GetResponseJson();

                        StyleCareAndContentSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleCareAndContentSaveResponseRoot>(response);
                        if (responseJSON.exception != null)
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported.Error in Care & Content section because Care & Content API has given error message :" + responseJSON.exception.Message + " Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }

                        return "success";
                    }
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in StyleCareAndContent." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                return "unprocess";
            }
            return "";
        }

    }
}
