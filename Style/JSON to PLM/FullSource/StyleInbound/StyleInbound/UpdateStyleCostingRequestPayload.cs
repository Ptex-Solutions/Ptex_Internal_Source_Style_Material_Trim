using CommonCL;
using ExecuteAPICL;
using LibraryMapperCL;
using Newtonsoft.Json;
using ProductDevelopmentCL.StyleCosting.Save.Request;
using ProductDevelopmentCL.StyleCosting.Save.Response;
using StyleInbound.StyleInboundClasses;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StyleInbound.EnumCollections;

namespace StyleInbound
{
    public class UpdateStyleCostingRequestPayload
    {
        List<string> List_StleCostElements = new List<string>();

        List<string> List_Supplier = new List<string>();
        public string styleCosting(string filename, string filecontents, int msgcheck, int style_id)
        {
            string schema = System.Configuration.ConfigurationManager.AppSettings["schema"];
            int userId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["userId"]);
            string LogFolder = System.Configuration.ConfigurationManager.AppSettings["LogFile"].ToString();
            string LMonth = DateTime.Now.ToString("dd-MM-yyyy");
            string LogFile = String.Concat(LogFolder, "StyleUpdateLog_" + LMonth, ".txt");
            string fileName = string.Empty;
            string destSuccessfulFile = string.Empty;
            string destUnsuccessfulFile = string.Empty;
            string fileNameCheck = string.Empty;
            //string successErrorMsgCosting = "Warning: Style imported sucessfully.";
            string successErrorMsgCosting = "Error: Style cannot be imported.";
            //string WarningErrorMsg = "Warning : Style Imported successfully.";
            bool isNum;
            var Supplier_count_delete = 0;
            int costScnDetailIdValue = 0;
            try
            {
                StyleInboundClasses.StyleInboundRoot Inbound = JsonConvert.DeserializeObject<StyleInboundClasses.StyleInboundRoot>(filecontents);
                if (Inbound.Stylecosting == null)
                {
                    return "Blank_or_Empty";
                }
                else if (Inbound.Stylecosting.fieldValues.Count() == 0)
                {
                    return "Blank_or_Empty";
                }
                else if (Inbound.Stylecosting == null || string.IsNullOrEmpty(Convert.ToString(Inbound.Stylecosting)))
                {
                    return "Blank_or_Empty";
                }

                if (msgcheck == 1)
                {
                    return "unsuccess";
                }

                Program nsgcheck = new Program();
                GenericLookupMapper glMapper = new GenericLookupMapper();
                CurrencyMapper currencyMapper = new CurrencyMapper();
                StyleInfo styleOverviewInfo = new StyleInfo();
                StyleBomsMapper Boms = new StyleBomsMapper();
                //PartnerMapper supplierMapper = new PartnerMapper();
                StyleCostingSaveRequestRoot requestPayload = new StyleCostingSaveRequestRoot();
                CostingElementsMapper styleCostingMapper = new CostingElementsMapper();
                StyleCostModelMapper stylecostmodelmapper = new StyleCostModelMapper();
                ExchangeRateMapper exchangeReatemapper = new ExchangeRateMapper();
                StyleCostModelObMapper stylecostingmapper = new StyleCostModelObMapper();
                Helper stylecosthelper = new Helper();
                StyleSupplierDetailListMapper styleSuppliermapper = new StyleSupplierDetailListMapper();
                PartnerMapper partnerMapper = new PartnerMapper();

                string styleCode = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "StyleNumber").Value);
                string styleName = Convert.ToString(Inbound.StyleInboundInfo.fieldValues.Find(p => p.FieldName == "Name").Value);

                int logflag = 0;
                int logflag_Notcreate = 0;
                int Key = 0;
                //int? styleId = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)) == null ? null : (int?)styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId;
                int? styleId = style_id;
                if (styleId == 0 || string.IsNullOrEmpty(Convert.ToString(styleId)))
                {
                    logflag_Notcreate = 1;
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Style code value is invalid) Costing." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }

                Stylecosting lstCostIB = Inbound.Stylecosting;
                int costidcount = 0;
            startCost:;
                var stylecostelementsdetails = stylecostingmapper.GetStyleCostmodelOutInfoById(Convert.ToInt32(styleId)); //4/12/2024

                if (stylecostelementsdetails != null && stylecostelementsdetails.column != null && stylecostelementsdetails.column.RowVersionText != "" && stylecostelementsdetails.column.RowVersionText != null)
                {
                    //requestPayload.key = Convert.ToInt32(styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleId);
                    requestPayload.key = Convert.ToInt32(styleId);
                    requestPayload.rowVersionText = stylecostelementsdetails.column.RowVersionText;
                }
                else
                {
                    if (costidcount < 3)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + " (Costing page: RowVersionText not found)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        costidcount++;
                        goto startCost;
                    }
                }

                #region StyleCostingFieldvalues

                List<FieldValue> StyleCostingFieldValue = new List<FieldValue>();
                List<SubEntity> styleCostingSubEntity = new List<SubEntity>();
                
                string CostModelid = "";
                FieldValueInbound StyleCostModelIb = lstCostIB.fieldValues.Find(p => p.FieldName == "Cost Model");
                var CostModelData = (StyleCostModelIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostModelIb.Value)) ? null : (stylecostmodelmapper.GetStyleCostmodelId(Convert.ToString(StyleCostModelIb.Value))));
                if (CostModelData != null)
                {
                    CostModelid = CostModelData.column.Id;
                    if (stylecostelementsdetails.column.CostModelId != 0)
                    {
                        if (stylecostelementsdetails.column.CostModelId != Convert.ToInt32(CostModelid))
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Cost model value is not matched)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            return "unsuccess";
                        }
                    }
                    FieldValue styleCostModelIb = new FieldValue()
                    {
                        FieldName = "CostModelId",
                        Value = CostModelid
                    };
                    StyleCostingFieldValue.Add(styleCostModelIb);
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Cost model value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                    goto End;
                }

                var exchangeRateDate = exchangeReatemapper.GetAllExchangeRate();

                FieldValueInbound StyleCostCurrencyIb = Inbound.Stylecosting.fieldValues.Find(p => p.FieldName == "Currency");
                FieldValueInbound StyleBaseCostCurrencyIb = Inbound.Stylecosting.fieldValues.Find(p => p.FieldName == "Base Currency");
                #region RBI Currency code
                /*start-RBI code*/
                //////var currencyval = StyleCostCurrencyIb;
                //////if ((StyleCostCurrencyIb != null) && (Convert.ToString(currencyval.Value) != ""))
                //////{
                //////    if (Convert.ToString(StyleCostCurrencyIb.Value) == "USD")
                //////    {
                //////        FieldValue stylecostcurrency = new FieldValue()
                //////        {
                //////            FieldName = "CurrencyId",
                //////            Value = StyleCostCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostCurrencyIb.Value)) ? null : (int?)(currencyMapper.GetByCode(Convert.ToString(StyleCostCurrencyIb.Value)).ID)

                //////        };
                //////        StyleCostingFieldValue.Add(stylecostcurrency);
                //////    }
                //////    else
                //////    {
                //////        string CostModelCurrencyData = "USD";
                //////        var CostModelCurrencyIB = (currencyMapper.GetByCode(Convert.ToString(CostModelCurrencyData)).ID);
                //////        FieldValue stylecostcurrency = new FieldValue()
                //////        {
                //////            FieldName = "CurrencyId",
                //////            Value = CostModelCurrencyIB

                //////        };
                //////        StyleCostingFieldValue.Add(stylecostcurrency);

                //////        logflag = 1;
                //////        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Currency value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                //////        //  return "unsuccess";
                //////    }
                //////}
                //////else
                //////{
                //////    string CostModelCurrencyData = "USD";
                //////    var CostModelCurrencyIB = (currencyMapper.GetByCode(Convert.ToString(CostModelCurrencyData)).ID);
                //////    FieldValue stylecostcurrency = new FieldValue()
                //////    {
                //////        FieldName = "CurrencyId",
                //////        Value = CostModelCurrencyIB

                //////    };
                //////    StyleCostingFieldValue.Add(stylecostcurrency);
                //////}
                /*end-RBI code*/
                #endregion RBI Currency code

                var varStyleCostCurrencyIb = StyleCostCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostCurrencyIb)) ? null : (int?)(currencyMapper.GetByName(Convert.ToString(StyleCostCurrencyIb.Value)).ID);
                if (varStyleCostCurrencyIb == -99999999 || varStyleCostCurrencyIb == null)
                {
                    var costModelData = stylecostmodelmapper.GetStyleCostmodelInfo(Convert.ToString(CostModelid));
                    if (costModelData != null)
                    {
                        int costModelCurrencyId = costModelData.column.CurrencyId;
                        FieldValue stylecostcurrency = new FieldValue()
                        {
                            FieldName = "CurrencyId",
                            Value = costModelCurrencyId

                        };
                        StyleCostingFieldValue.Add(stylecostcurrency);

                        /*start - condition to check exchange rate present or not for selected currency*/
                        var currency = currencyMapper.GetByID(costModelCurrencyId);
                        if (currency != null)
                        {
                            string currCode = currency.Code;
                            if (exchangeRateDate != null)
                            {
                                var checkExchangeRatePresent = exchangeRateDate.Where(i => i.curr.ToString().ToUpper() == currCode.ToUpper()).FirstOrDefault();
                                if (checkExchangeRatePresent == null)
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Exchange Rate is not present for this currency)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    goto End;
                                }
                            }
                        }
                        /*end - condition to check exchange rate present or not for selected currency*/
                    }
                }
                else
                {
                    FieldValue stylecostcurrency = new FieldValue()
                    {
                        FieldName = "CurrencyId",
                        Value = varStyleCostCurrencyIb

                    };
                    StyleCostingFieldValue.Add(stylecostcurrency);

                    /*start - condition to check exchange rate present or not for selected currency*/
                    if (exchangeRateDate != null)
                    {
                        if (StyleCostCurrencyIb == StyleBaseCostCurrencyIb)
                        {

                        }
                        else
                        {
                            var checkExchangeRatePresent = exchangeRateDate.Where(i => i.curr.ToString().ToUpper() == Convert.ToString(StyleCostCurrencyIb.Value).ToUpper()).FirstOrDefault();
                            if (checkExchangeRatePresent == null)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Exchange Rate is not present for this currency)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                goto End;
                            }
                        }

                    }
                    /*end - condition to check exchange rate present or not for selected currency*/
                }

                FieldValueInbound StyleCostingStatus = Inbound.Stylecosting.fieldValues.Find(p => p.FieldName == "Costing Status");
                var CostModelStatusData = (StyleCostCurrencyIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostingStatus.Value)) ? null : (stylecostmodelmapper.GetStyleCostmodelId(Convert.ToString(StyleCostModelIb.Value))));
                if ((StyleCostingStatus != null) && (Convert.ToString(CostModelStatusData) != ""))
                {
                    if (Convert.ToString(StyleCostingStatus.Value) == "Active")
                    {
                        FieldValue styleCostingStatus = new FieldValue()
                        {
                            FieldName = "CostingStatus",
                            Value = CostingCostingStatus.Active
                        };
                        StyleCostingFieldValue.Add(styleCostingStatus);
                    }
                    else if (Convert.ToString(StyleCostingStatus.Value) == "Inactive")
                    {
                        FieldValue styleCostingStatus = new FieldValue()
                        {
                            FieldName = "CostingStatus",
                            Value = CostingCostingStatus.Inactive
                        };
                        StyleCostingFieldValue.Add(styleCostingStatus);
                    }
                    else if (Convert.ToString(StyleCostingStatus.Value) == "In Concept(Status)")
                    {
                        FieldValue styleCostingStatus = new FieldValue()
                        {
                            FieldName = "CostingStatus",
                            Value = CostingCostingStatus.InConceptStatus
                        };
                        StyleCostingFieldValue.Add(styleCostingStatus);
                    }
                    else if (Convert.ToString(StyleCostingStatus.Value) == "Approved (Status)")
                    {
                        FieldValue styleCostingStatus = new FieldValue()
                        {
                            FieldName = "CostingStatus",
                            Value = CostingCostingStatus.Approved
                        };
                        StyleCostingFieldValue.Add(styleCostingStatus);
                    }
                    else
                    {
                        ////logflag = 1;
                        ////System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Costing status value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        FieldValue styleCostingStatus = new FieldValue()
                        {
                            FieldName = "CostingStatus",
                            Value = CostingCostingStatus.Active
                        };
                        StyleCostingFieldValue.Add(styleCostingStatus);
                    }
                }
                else
                {
                    FieldValue styleCostingStatus = new FieldValue()
                    {
                        FieldName = "CostingStatus",
                        Value = CostingCostingStatus.Active
                    };
                    StyleCostingFieldValue.Add(styleCostingStatus);
                }

                FieldValueInbound StyleCostdisplay = Inbound.Stylecosting.fieldValues.Find(p => p.FieldName == "Display");
                var CostModeldisplayData = StyleCostdisplay;
                if ((StyleCostdisplay != null) && (Convert.ToString(CostModeldisplayData.Value) != ""))
                {
                    if (Convert.ToString(StyleCostdisplay.Value).ToUpper() == "ALL SUPPLIERS".ToUpper())
                    {
                        FieldValue stylecostDisplay = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = CostingDisplay.AllSuppliers
                        };
                        StyleCostingFieldValue.Add(stylecostDisplay);

                    }
                    else if (Convert.ToString(StyleCostdisplay.Value).ToUpper() == "ACTIVE SUPPLIERS".ToUpper())
                    {
                        FieldValue stylecostDisplay = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = CostingDisplay.ActiveSuppliers
                        };
                        StyleCostingFieldValue.Add(stylecostDisplay);
                    }
                    else if (Convert.ToString(StyleCostdisplay.Value).ToUpper() == "INACTIVE SUPPLIERS".ToUpper())
                    {
                        FieldValue stylecostDisplay = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = CostingDisplay.InactiveSuppliers
                        };
                        StyleCostingFieldValue.Add(stylecostDisplay);
                    }
                    else
                    {
                        FieldValue stylecostDisplay = new FieldValue()
                        {
                            FieldName = "Status",
                            Value = CostingDisplay.AllSuppliers
                        };
                        StyleCostingFieldValue.Add(stylecostDisplay);
                    }
                }
                else
                {
                    FieldValue stylecostDisplay = new FieldValue()
                    {
                        FieldName = "Status",
                        Value = CostingDisplay.AllSuppliers
                    };
                    StyleCostingFieldValue.Add(stylecostDisplay);
                }


                FieldValueInbound StyleCostNotes = Inbound.Stylecosting.fieldValues.Find(p => p.FieldName == "Notes");
                var CostModelNoteData = StyleCostNotes;
                if ((StyleCostNotes != null) && (Convert.ToString(CostModelNoteData) != ""))
                {
                    if (Convert.ToString(StyleCostNotes.Value).Length > 1024)
                    {
                        var Cost_note = (Convert.ToString(StyleCostNotes.Value).Substring(0, 1024));
                        FieldValue stylecostnote = new FieldValue()
                        {
                            FieldName = "Note",
                            Value = Cost_note == null || string.IsNullOrEmpty(Convert.ToString(Cost_note)) ? null : Cost_note
                        };
                        StyleCostingFieldValue.Add(stylecostnote);
                    }
                    else
                    {
                        FieldValue stylecostnote = new FieldValue()
                        {
                            FieldName = "Note",
                            Value = StyleCostNotes == null || string.IsNullOrEmpty(Convert.ToString(StyleCostNotes.Value)) ? null : StyleCostNotes.Value
                        };
                        StyleCostingFieldValue.Add(stylecostnote);
                    }
                }
                else
                {
                    FieldValue stylecostnote = new FieldValue()
                    {
                        FieldName = "Note",
                        Value = CostModelData.column.Description
                    };
                    StyleCostingFieldValue.Add(stylecostnote);

                }

                //FieldValueInbound StyleCostBomVersionIb = Inbound.Stylecosting.fieldValues.Find(p => p.FieldName == "BomVersion");
                //FieldValue styleCostBomVersion = new FieldValue()
                //{
                //    FieldName = "BomVersionId",
                //    Value = StyleCostBomVersionIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostBomVersionIb.Value)) ? null : (int?)(Boms.GetStyleBomversionId(requestPayload.key, Convert.ToString(StyleCostBomVersionIb.Value)).column.Id)

                //};
                // StyleCostingFieldValue.Add(styleCostBomVersion);
                #endregion

                #region StyleCostSuppliers
                foreach (var StylecostSub in Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostSuppliers"))
                {
                    int Supplier_Is_Main = 0;
                    FieldValueInbound styleCostCountryIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Country");
                    FieldValueInbound styleSupplierIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Supplier");
                    FieldValueInbound StyleCostIsActiveIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Active");
                    FieldValueInbound StyleCostIsMainVersionIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Preferred");
                    FieldValueInbound StyleCostIsLockIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Locked");
                    FieldValueInbound styleCostDeliveryMethodIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Delivery Method");
                    FieldValueInbound styleCostDeliveryTermIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Delivery Term");
                    var supplier_info = styleSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierIb.Value)) ? null : (styleSuppliermapper.GetSupplierDetailListUpdateByName(Convert.ToString(requestPayload.key), Convert.ToString(styleSupplierIb.Value))); //CODE AND NAME
                    if (supplier_info == null)
                    {

                    }
                    else
                    {
                        var supplierCountryID = supplier_info.column.Supplier.CountryId;
                        var supplierDeliveryMethodID = supplier_info.column.Supplier.DeliveryMethodId;
                        var supplierDeliveryTermID = supplier_info.column.Supplier.DeliveryTermsId;
                        var varStyleCostIsActiveIb = StyleCostIsActiveIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostIsActiveIb.Value)) ? null : StyleCostIsActiveIb.Value;
                        if (varStyleCostIsActiveIb.ToString().ToUpper() == "YES")
                        {
                            varStyleCostIsActiveIb = 1;
                        }
                        else
                        {
                            varStyleCostIsActiveIb = 0;
                        }

                        var varStyleCostIsMainVersionIb = StyleCostIsMainVersionIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostIsMainVersionIb.Value)) ? null : StyleCostIsMainVersionIb.Value;
                        if (varStyleCostIsMainVersionIb.ToString().ToUpper() == "YES")
                        {
                            varStyleCostIsMainVersionIb = 1;
                        }
                        else
                        {
                            varStyleCostIsMainVersionIb = 0;
                        }
                        var varStyleCostIsLockIb = StyleCostIsLockIb == null || string.IsNullOrEmpty(Convert.ToString(StyleCostIsLockIb.Value)) ? null : StyleCostIsLockIb.Value;
                        if (varStyleCostIsLockIb == null)
                        {
                            varStyleCostIsLockIb = 0;
                        }
                        else if (varStyleCostIsLockIb.ToString().ToUpper() == "YES")
                        {
                            varStyleCostIsLockIb = 1;
                        }
                        else
                        {
                            varStyleCostIsLockIb = 0;
                        }

                        var varsupplierCountry = styleCostCountryIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostCountryIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCostCountryIb.Value), 3).ID);
                        var varDeliveryMethod = styleCostDeliveryMethodIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostDeliveryMethodIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCostDeliveryMethodIb.Value), 92).ID);
                        var varDeliveryTerm = styleCostDeliveryTermIb == null || string.IsNullOrEmpty(Convert.ToString(styleCostDeliveryTermIb.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(styleCostDeliveryTermIb.Value), 93).ID);
                        var varSupplierId = styleSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierIb.Value)) ? null : (int?)(partnerMapper.GetByName(Convert.ToString(styleSupplierIb.Value))).ID;  //CODE AND NAME


                        if (List_Supplier.Count == 0)
                        {
                            List_Supplier.Add(varSupplierId.ToString());
                            Supplier_Is_Main = 1;

                        }
                        else if (List_Supplier.Contains(Convert.ToString(varSupplierId)))
                        {
                            Supplier_Is_Main = 0;
                        }
                        else
                        {
                            List_Supplier.Add(varSupplierId.ToString());
                            Supplier_Is_Main = 1;
                        }
                        if (supplier_info == null || string.IsNullOrEmpty(Convert.ToString(supplier_info)))
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Supplier code(" + styleSupplierIb.Value + ") value is invalid )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            goto End;

                        }
                        else
                        {
                            List<FieldValue> styleCostSubentitiesFieldvalues_Suppliers = new List<FieldValue>();
                            Key--;
                            SubEntity objstyleSubEntityIB_Suppliers = new SubEntity();
                            objstyleSubEntityIB_Suppliers.subEntity = "StyleCostSuppliers";
                            objstyleSubEntityIB_Suppliers.key = Key;

                            var styleCostCountryIbval = styleCostCountryIb;
                            if (styleCostCountryIb != null && (Convert.ToString(styleCostCountryIbval) != ""))
                            {
                                if (varsupplierCountry == -99999999)
                                {
                                    FieldValue fvstyleCostCountry = new FieldValue()
                                    {
                                        FieldName = "CountryId",
                                        Value = supplier_info.column.Supplier.CountryId
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostCountry);
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Country value is invalid). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else if (styleCostCountryIb.Value == null || styleCostCountryIb.Value == "")
                                {
                                    FieldValue fvstyleCostCountry = new FieldValue()
                                    {
                                        FieldName = "CountryId",
                                        Value = supplier_info.column.Supplier.CountryId
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostCountry);
                                }
                                else
                                {
                                    FieldValue fvstyleCostCountry = new FieldValue()
                                    {
                                        FieldName = "CountryId",
                                        Value = varsupplierCountry
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostCountry);
                                }
                            }
                            else
                            {
                                if (supplierCountryID == 0)
                                {
                                    FieldValue fvstyleCostCountry = new FieldValue()
                                    {
                                        FieldName = "CountryId",
                                        Value = null
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostCountry);
                                }
                                else
                                {
                                    FieldValue fvstyleCostCountry = new FieldValue()
                                    {
                                        FieldName = "CountryId",
                                        Value = supplier_info.column.Supplier.CountryId
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostCountry);
                                }
                            }


                            if (styleCostDeliveryMethodIb != null && (Convert.ToString(styleCostDeliveryMethodIb) != ""))
                            {
                                if (varDeliveryMethod == -99999999)
                                {
                                    FieldValue fvstyleCostDeliveryMethod = new FieldValue()
                                    {
                                        FieldName = "DeliveryMethodId",
                                        Value = supplier_info.column.Supplier.DeliveryMethodId
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryMethod);
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Delivery method  value is invalid). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else if (styleCostDeliveryMethodIb.Value == null || styleCostDeliveryMethodIb.Value == "")
                                {
                                    FieldValue fvstyleCostDeliveryMethod = new FieldValue()
                                    {
                                        FieldName = "DeliveryMethodId",
                                        Value = supplier_info.column.Supplier.DeliveryMethodId
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryMethod);
                                }
                                else
                                {
                                    FieldValue fvstyleCostDeliveryMethod = new FieldValue()
                                    {
                                        FieldName = "DeliveryMethodId",
                                        Value = varDeliveryMethod
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryMethod);
                                }
                            }
                            else
                            {
                                if (supplierDeliveryMethodID == 0)
                                {
                                    FieldValue fvstyleCostDeliveryMethod = new FieldValue()
                                    {
                                        FieldName = "DeliveryMethodId",
                                        Value = null
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryMethod);
                                }
                                else
                                {
                                    FieldValue fvstyleCostDeliveryMethod = new FieldValue()
                                    {
                                        FieldName = "DeliveryMethodId",
                                        Value = supplier_info.column.Supplier.DeliveryMethodId
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryMethod);
                                }
                            }

                            var styleCostDeliveryTermIbval = styleCostDeliveryTermIb;
                            if (styleCostDeliveryTermIb != null && (Convert.ToString(styleCostDeliveryTermIbval) != ""))
                            {
                                if (varDeliveryTerm == -99999999)
                                {
                                    FieldValue fvstyleCostDeliveryTerm = new FieldValue()
                                    {
                                        FieldName = "DeliveryTermId",
                                        Value = supplier_info.column.Supplier.DeliveryTermsId
                                    };

                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryTerm);
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Delivery term value is invalid). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else if (styleCostDeliveryTermIb.Value == null || styleCostDeliveryTermIb.Value == "")
                                {
                                    FieldValue fvstyleCostDeliveryTerm = new FieldValue()
                                    {
                                        FieldName = "DeliveryTermId",
                                        Value = supplier_info.column.Supplier.DeliveryTermsId
                                    };

                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryTerm);
                                }
                                else
                                {
                                    FieldValue fvstyleCostDeliveryTerm = new FieldValue()
                                    {
                                        FieldName = "DeliveryTermId",
                                        Value = varDeliveryTerm
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryTerm);
                                }
                            }
                            else
                            {
                                if (supplierDeliveryTermID == 0)
                                {
                                    FieldValue fvstyleCostDeliveryTerm = new FieldValue()
                                    {
                                        FieldName = "DeliveryTermId",
                                        Value = null
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryTerm);
                                }
                                else
                                {
                                    FieldValue fvstyleCostDeliveryTerm = new FieldValue()
                                    {
                                        FieldName = "DeliveryTermId",
                                        Value = supplier_info.column.Supplier.DeliveryTermsId
                                    };

                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostDeliveryTerm);
                                }
                            }

                            var StyleCostIsActiveIbval = StyleCostIsActiveIb;
                            if (StyleCostIsActiveIb != null && (Convert.ToString(StyleCostIsActiveIbval) != ""))
                            {

                                if ((Convert.ToString(varStyleCostIsActiveIb) != "1") && (Convert.ToString(varStyleCostIsActiveIb) != "0"))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (In supplier details, IsActive value should be 0 or 1). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (Convert.ToString(varStyleCostIsActiveIb) == "1")
                                    {
                                        FieldValue StyleCostIsActives = new FieldValue()
                                        {
                                            FieldName = "IsActive",
                                            Value = StyleCostIsActive.True
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsActives);
                                    }
                                    else
                                    {
                                        FieldValue StyleCostIsActives = new FieldValue()
                                        {
                                            FieldName = "IsActive",
                                            Value = StyleCostIsActive.False
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsActives);
                                    }
                                }
                            }
                            else
                            {
                                FieldValue StyleCostIsActives = new FieldValue()
                                {
                                    FieldName = "IsActive",
                                    Value = supplier_info.column.Supplier.Parent
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsActives);

                            }

                            var StyleCostIsMainVersionIbval = StyleCostIsMainVersionIb;
                            if (StyleCostIsMainVersionIb != null && (Convert.ToString(StyleCostIsMainVersionIbval) != ""))
                            {
                                if ((Convert.ToString(varStyleCostIsMainVersionIb) != "1") && (Convert.ToString(varStyleCostIsMainVersionIb) != "0"))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (In supplier details, Preferred value should be 0 or 1). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (Convert.ToString(Supplier_Is_Main) == "1")
                                    {
                                        FieldValue StyleCostIsMainVersion = new FieldValue()
                                        {
                                            FieldName = "IsMainVersion",
                                            Value = CostIsMainVersion.True
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsMainVersion);
                                    }
                                    else
                                    {
                                        FieldValue StyleCostIsMainVersion = new FieldValue()
                                        {
                                            FieldName = "IsMainVersion",
                                            Value = CostIsMainVersion.False
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsMainVersion);
                                    }
                                }
                            }
                            else
                            {
                                FieldValue StyleCostIsMainVersion = new FieldValue()
                                {
                                    FieldName = "IsMainVersion",
                                    Value = Supplier_Is_Main
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsMainVersion);
                            }

                            var StyleCostIsLockIbval = StyleCostIsLockIb;
                            if (StyleCostIsLockIb != null && (Convert.ToString(StyleCostIsLockIbval) != ""))
                            {

                                if ((Convert.ToString(varStyleCostIsLockIb) != "1") && (Convert.ToString(varStyleCostIsLockIb) != "0"))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (In supplier details, IsLock value should be 0 or 1). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    if (Convert.ToString(varStyleCostIsLockIb) == "1")
                                    {
                                        FieldValue StyleCostIsActives = new FieldValue()
                                        {
                                            FieldName = "IsLock",
                                            Value = StyleCostIsLock.True
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsActives);
                                    }
                                    else
                                    {
                                        FieldValue StyleCostIsActives = new FieldValue()
                                        {
                                            FieldName = "IsLock",
                                            Value = StyleCostIsLock.False
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsActives);
                                    }
                                }
                            }
                            else
                            {
                                FieldValue StyleCostIsActives = new FieldValue()
                                {
                                    FieldName = "IsLock",
                                    Value = supplier_info.column.Supplier.IsDeleted
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(StyleCostIsActives);
                            }

                            FieldValue fvStyleCostingId = new FieldValue()
                            {
                                FieldName = "StyleCostingId",
                                Value = 0
                            };
                            styleCostSubentitiesFieldvalues_Suppliers.Add(fvStyleCostingId);

                            var varStyleSupplierId = styleSupplierIb == null || string.IsNullOrEmpty(Convert.ToString(styleSupplierIb.Value)) ? null : (int?)(styleSuppliermapper.GetSupplierDetailListUpdateByName(Convert.ToString(requestPayload.key), Convert.ToString(styleSupplierIb.Value)).column.Id);
                            FieldValue fvstyleCostStyleSupplierId = new FieldValue()
                            {
                                FieldName = "StyleSupplierId",
                                Value = varStyleSupplierId
                            };
                            styleCostSubentitiesFieldvalues_Suppliers.Add(fvstyleCostStyleSupplierId);


                            FieldValue fvSupplierId = new FieldValue()
                            {
                                FieldName = "SupplierId",
                                Value = varSupplierId
                            };
                            styleCostSubentitiesFieldvalues_Suppliers.Add(fvSupplierId);

                            var LeadTimeIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Lead Time");
                            FieldValue fvLeadTimeId = new FieldValue()
                            {
                                FieldName = "LeadTime",
                                Value = LeadTimeIb.Value
                            };
                            styleCostSubentitiesFieldvalues_Suppliers.Add(fvLeadTimeId);

                            var LeadTimeUOMIb = StylecostSub.FieldValues.Find(p => p.FieldName == "Lead Time UOM");
                            if (LeadTimeUOMIb.Value.ToString().ToUpper() == "HOURS")
                            {
                                FieldValue fvLeadTimeUOMId = new FieldValue()
                                {
                                    FieldName = "LeadTimeUOM",
                                    Value = 1
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvLeadTimeUOMId);
                            }
                            else if (LeadTimeUOMIb.Value.ToString().ToUpper() == "DAYS")
                            {
                                FieldValue fvLeadTimeUOMId = new FieldValue()
                                {
                                    FieldName = "LeadTimeUOM",
                                    Value = 2
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvLeadTimeUOMId);
                            }
                            else if (LeadTimeUOMIb.Value.ToString().ToUpper() == "WEEKS")
                            {
                                FieldValue fvLeadTimeUOMId = new FieldValue()
                                {
                                    FieldName = "LeadTimeUOM",
                                    Value = 3
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvLeadTimeUOMId);
                            }


                            double num;
                            var MinQty = StylecostSub.FieldValues.Find(p => p.FieldName == "Minimum Quantity");
                            if (MinQty == null || string.IsNullOrEmpty(Convert.ToString(MinQty.Value)))
                            {
                                FieldValue fvMinQtyId = new FieldValue()
                                {
                                    FieldName = "MinQty",
                                    Value = null
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvMinQtyId);
                            }
                            else
                            {
                                isNum = Double.TryParse(Convert.ToString(MinQty.Value), out num);
                                if (!isNum || (Convert.ToDouble(MinQty.Value) < 0))
                                {
                                    logflag = 1;
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing Supplier information (Minimum Quantity should be numeric)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                }
                                else
                                {
                                    FieldValue fvMinQtyId = new FieldValue()
                                    {
                                        FieldName = "MinQty",
                                        Value = MinQty.Value
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvMinQtyId);
                                }
                            }

                            var QuantityUOM = StylecostSub.FieldValues.Find(p => p.FieldName == "Quantity UOM");
                            var varQuantityUOM = QuantityUOM == null || string.IsNullOrEmpty(Convert.ToString(QuantityUOM.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(QuantityUOM.Value), 17).ID);
                            if (varQuantityUOM == -99999999)
                            {
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing Supplier information (Quantity UOM value is invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvvarQuantityUOMId = new FieldValue()
                                {
                                    FieldName = "MinQtyUOM",
                                    Value = varQuantityUOM
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvvarQuantityUOMId);
                            }

                            var BOMVersion = StylecostSub.FieldValues.Find(p => p.FieldName == "BOM Version");
                            if (BOMVersion == null || string.IsNullOrEmpty(Convert.ToString(BOMVersion.Value)))
                            {
                                var ExchRateTypes = StylecostSub.FieldValues.Find(p => p.FieldName == "Exch. Rate Type");
                                if (ExchRateTypes.Value.ToString().ToUpper() == "ACTUAL")
                                {
                                    FieldValue fvExchRateTypeId = new FieldValue()
                                    {
                                        FieldName = "ExchangeRateType",
                                        Value = 1
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvExchRateTypeId);
                                }
                                else if (ExchRateTypes.Value.ToString().ToUpper() == "BUDGET")
                                {
                                    FieldValue fvExchRateTypeId = new FieldValue()
                                    {
                                        FieldName = "ExchangeRateType",
                                        Value = 2
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvExchRateTypeId);
                                }
                                else if (ExchRateTypes.Value.ToString().ToUpper() == "SIMULATED")
                                {
                                    FieldValue fvExchRateTypeId = new FieldValue()
                                    {
                                        FieldName = "ExchangeRateType",
                                        Value = 3
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvExchRateTypeId);
                                }
                                else
                                {
                                    FieldValue fvExchRateTypeId = new FieldValue()
                                    {
                                        FieldName = "ExchangeRateType",
                                        Value = null
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(fvExchRateTypeId);
                                }

                                DateTimeFormatInfo dateFormat = new DateTimeFormatInfo();
                                DateTime date1 = DateTime.MinValue;
                                FieldValueInbound ExchRateDate = StylecostSub.FieldValues.Find(p => p.FieldName == "Exch. Rate Date");
                                if (ExchRateDate == null || string.IsNullOrEmpty(Convert.ToString(ExchRateDate.Value)) || Convert.ToString(ExchRateDate.Value) == "0")
                                {
                                    FieldValue ExchRateDate1 = new FieldValue()
                                    {
                                        FieldName = "ExchangeRateDate",
                                        Value = null
                                    };
                                    styleCostSubentitiesFieldvalues_Suppliers.Add(ExchRateDate1);
                                }
                                else
                                {
                                    if (DateTime.TryParseExact(Convert.ToString(ExchRateDate.Value), "MM/dd/yyyy", dateFormat, DateTimeStyles.AllowWhiteSpaces, out date1))
                                    {
                                        FieldValue ExchRateDate1 = new FieldValue()
                                        {
                                            FieldName = "ExchangeRateDate",
                                            Value = ExchRateDate.Value
                                        };
                                        styleCostSubentitiesFieldvalues_Suppliers.Add(ExchRateDate1);
                                    }
                                }
                            }
                            else
                            {
                                //var StyleBom = styleOverviewInfo.StyleOverviewGetByCode(Convert.ToString(styleCode)).column.StyleBOM.ToList();
                                var StyleBom = styleOverviewInfo.GetAllStyleInfoBom(style_id).column.StyleBOM.ToList();
                                if (StyleBom.Count > 0)
                                {
                                    foreach (var bomdata in StyleBom)
                                    {
                                        var ismain = bomdata.IsMain;
                                        if (ismain == 1)
                                        {
                                            FieldValue fvBomVersionId = new FieldValue()
                                            {
                                                FieldName = "BOMVersionId",
                                                Value = bomdata.Id
                                            };
                                            styleCostSubentitiesFieldvalues_Suppliers.Add(fvBomVersionId);

                                            FieldValue fvExchRateTypeId = new FieldValue()
                                            {
                                                FieldName = "ExchangeRateType",
                                                Value = bomdata.ExchangeRateType
                                            };
                                            styleCostSubentitiesFieldvalues_Suppliers.Add(fvExchRateTypeId);

                                            FieldValue ExchRateDate1 = new FieldValue()
                                            {
                                                FieldName = "ExchangeRateDate",
                                                Value = bomdata.ExchangeRateDate
                                            };
                                            styleCostSubentitiesFieldvalues_Suppliers.Add(ExchRateDate1);
                                        }
                                    }
                                }
                            }

                            FieldValueInbound EvaStatus = StylecostSub.FieldValues.Find(p => p.FieldName == "Evaluation Status");
                            var evstatus = EvaStatus == null || string.IsNullOrEmpty(Convert.ToString(EvaStatus.Value)) ? null : (int?)(glMapper.GetByName(Convert.ToString(EvaStatus.Value), 52).ID);
                            if (evstatus == -99999999)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing Supplier information (Evaluation Status Dropdown value is incorrect)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue fvevstatusId = new FieldValue()
                                {
                                    FieldName = "Status",
                                    Value = evstatus
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvevstatusId);
                            }

                            FieldValueInbound IterationNo = StylecostSub.FieldValues.Find(p => p.FieldName == "Iteration # / Request ID");
                            if (IterationNo == null || string.IsNullOrEmpty(Convert.ToString(IterationNo.Value)))
                            {

                            }
                            else
                            {
                                FieldValue fvIterationNoId = new FieldValue()
                                {
                                    FieldName = "IterationNo",
                                    Value = IterationNo.Value
                                };
                                styleCostSubentitiesFieldvalues_Suppliers.Add(fvIterationNoId);
                            }

                            objstyleSubEntityIB_Suppliers.fieldValues = (styleCostSubentitiesFieldvalues_Suppliers);
                            styleCostingSubEntity.Add(objstyleSubEntityIB_Suppliers);
                            //styleCostingSubEntity = lstSubenties_Suppliers;
                        }
                    }
                }
                #endregion

                #region StyleCostingSubFieldvalues

                int seq = 0;
                int KeyValue_Spplier = -(Key);
                List<SubEntityInbound> StyleCostsuppliersSubEntity = Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostSuppliers");
                Supplier_count_delete = Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostSuppliers").Count;
                var varTotalCostElementcount = stylecostmodelmapper.GetStyleCostmodelInfo(Convert.ToString(CostModelid)).column.CostModelElements.Count;
                var TotalCostElemetCount_Json = Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostElements").Count;
                List<SubEntityInbound> ListforSubEntity = Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostElements");
                //  var lst2  = Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostElements");
                var lst_CostMapper = stylecostmodelmapper.GetStyleCostmodelInfo(Convert.ToString(CostModelid)).column.CostModelElements.ToList();
                //  check supplier exists or not in style(start here)
                //StartPoint:;
                Supplier_count_delete = StyleCostsuppliersSubEntity.Count();
                try
                {
                    for (int val_count = 0; val_count < Supplier_count_delete; val_count++)
                    {
                        var supplier_Code1 = Convert.ToString(StyleCostsuppliersSubEntity[val_count].FieldValues.Find(k => k.FieldName == "Supplier").Value);
                        var supplier_info1 = supplier_Code1 == null || string.IsNullOrEmpty(Convert.ToString(supplier_Code1)) ? null : (styleSuppliermapper.GetSupplierDetailListUpdateByName(Convert.ToString(requestPayload.key), Convert.ToString(supplier_Code1)));
                        if (supplier_info1 == null || string.IsNullOrEmpty(Convert.ToString(supplier_info1)))
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving Costing information (Supplier Code is incorrect or invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            StyleCostsuppliersSubEntity.RemoveAt(val_count);
                            goto End;
                        }
                    }
                }
                catch
                {
                }
                #region BomVersion

                
                var stylecostelemdata = stylecostelementsdetails.column.StyleCostElements.ToList();
                if (stylecostelemdata != null && stylecostelemdata.Count!=0)
                {
                    List<SubEntityInbound> ListforSubEntitys = Inbound.Stylecosting.subEntities.FindAll(p => p.SubEntity == "StyleCostElements").Distinct().ToList();
                    List<KeyValuePair<object, object>> costelemcodeversionlist = new List<KeyValuePair<object, object>>();
                    var ce = ListforSubEntity;
                    foreach(var subentity in ce)
                    {
                        Double num;
                        var subentcode = subentity.FieldValues.Where(x=>x.FieldName== "Code").Select(x=>x.Value).FirstOrDefault();
                        var versionval = subentity.FieldValues.Where(x => x.FieldName == "BOM Version").Select(x => x.Value).FirstOrDefault();
                        
                        if (subentcode==null || subentcode == "")
                        {
                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Costing Code is Invalid)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        }
                        else
                        {
                            if(costelemcodeversionlist.Select(x => x.Key).Contains(subentcode))
                            {
                               if(costelemcodeversionlist.Select(x => x.Value).Contains(versionval))
                                {
                                    goto CostElementflag;
                                }
                               else
                                {
                                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Costing Code is same but Version Values are different)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    goto CostElementflag;
                                }
                            }
                            costelemcodeversionlist.Add(new KeyValuePair<object, object>(subentcode, versionval));
                            var keyid = stylecostelemdata.Where(x => x.Code == subentcode.ToString()).Select(x => x.Id).FirstOrDefault();
                            if (keyid == 0)
                            {
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Costing Code doesn't match with PLM )." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                logflag_Notcreate = 1;
                                goto CostElementflag;
                            }
                            SubEntity objstyleSubEntityIB = new SubEntity();
                            objstyleSubEntityIB.subEntity = "StyleCostElements";
                            objstyleSubEntityIB.key = keyid;
                            List<FieldValue> styleCostSubentitiesFieldvalues = new List<FieldValue>();
                            var fieldsup = StyleCostsuppliersSubEntity.Select(x => x.SubEntities).ToList();
                            int count_SpplierID = 1;
                            string Json_Code_Value = null;
                            if (subentity.FieldValues.Exists(p => p.FieldName == "BOM Version"))
                            {
                                Json_Code_Value = Convert.ToString(subentity.FieldValues.Find(p => p.FieldName == "BOM Version").Value);
                            }
                            else
                            {
                                Json_Code_Value = "0";
                            }
                            isNum = Double.TryParse(Convert.ToString(Json_Code_Value), out num);
                            if (!isNum)
                            {
                                FieldValue styleCostValue1 = new FieldValue()
                                {
                                    FieldName = "Value",
                                    Value = 0
                                };
                                styleCostSubentitiesFieldvalues.Add(styleCostValue1);
                                logflag = 1;
                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Code value should be integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                            }
                            else
                            {
                                FieldValue styleCostValue1 = new FieldValue()
                                {
                                    FieldName = "Value",
                                    Value = Math.Round(((Convert.ToDouble(Json_Code_Value))), 3)
                                };

                                styleCostSubentitiesFieldvalues.Add(styleCostValue1);
                            }
                            for (int i = 0; i < KeyValue_Spplier; i++)
                            {
                                int CodeMatch_Suppliercount = 0;
                                var suppliers_Key = "StyleCostSuppliers_" + "-" + count_SpplierID;
                                try
                                {
                                    var supplierjsoncount = (StyleCostsuppliersSubEntity[i].SubEntities.Count);

                                    for (int j = 0; j < supplierjsoncount; j++)
                                    {
                                        string Json_Code_Value2 = null;
                                        var supplierjsonCode = Convert.ToString(StyleCostsuppliersSubEntity[i].SubEntities[j].FieldValues.Find(k => k.FieldName == "Code").Value);
                                        if (supplierjsonCode == subentcode.ToString() && CodeMatch_Suppliercount == 0)
                                        {
                                            if (StyleCostsuppliersSubEntity[i].SubEntities[j].FieldValues.Exists(p => p.FieldName == "Supplier Cost"))
                                            {

                                                Json_Code_Value2 = Convert.ToString(StyleCostsuppliersSubEntity[i].SubEntities[j].FieldValues.Find(k => k.FieldName == "Supplier Cost").Value);
                                            }
                                            else
                                            {
                                                Json_Code_Value2 = "0";
                                            }
                                            isNum = Double.TryParse(Convert.ToString(Json_Code_Value2), out num);
                                            if (!isNum)
                                            {
                                                FieldValue styleCostValue2 = new FieldValue()
                                                {
                                                    FieldName = suppliers_Key,
                                                    Value = 0
                                                };

                                                styleCostSubentitiesFieldvalues.Add(styleCostValue2);
                                                CodeMatch_Suppliercount = 1;
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Code value should be integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue StyleCostSuppliers = new FieldValue()
                                                {
                                                    FieldName = suppliers_Key,
                                                    Value = Math.Round(((Convert.ToDouble(Json_Code_Value2))), 3)
                                                };
                                                styleCostSubentitiesFieldvalues.Add(StyleCostSuppliers);
                                                CodeMatch_Suppliercount = 1;
                                            }
                                        }
                                    }
                                }
                                catch
                                {
                                    
                                }
                                count_SpplierID++;
                            }
                            objstyleSubEntityIB.fieldValues = styleCostSubentitiesFieldvalues;
                            styleCostingSubEntity.Add(objstyleSubEntityIB);
                            CostElementflag:;
                        }
                    }
                }
                else
                {
                    foreach (var CostElemsfromMappers in lst_CostMapper)
                    {
                        List<string> lstCostCodeError = new List<string>();
                        string CostElementCode = Convert.ToString(CostElemsfromMappers.Code);
                        List<FieldValue> styleCostSubentitiesFieldvalues = new List<FieldValue>();

                        seq = seq + 10;
                        Double num;
                        Key--;
                        SubEntity objstyleSubEntityIB = new SubEntity();
                        objstyleSubEntityIB.subEntity = "StyleCostElements";
                        objstyleSubEntityIB.key = Key;
                        string QI_Value;
                        FieldValue StyleCostSeq = new FieldValue()
                        {
                            FieldName = "Seq",
                            Value = Convert.ToString(CostElemsfromMappers.Seq) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Seq)) ? null : (int?)(CostElemsfromMappers.Seq)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostSeq);

                        FieldValue stylecosttype = new FieldValue()
                        {
                            FieldName = "Type",
                            Value = Convert.ToString(CostElemsfromMappers.Type) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Type)) ? null : (int?)(CostElemsfromMappers.Type)

                        };
                        styleCostSubentitiesFieldvalues.Add(stylecosttype);
                        FieldValue fvstylecostlevel = new FieldValue()
                        {
                            FieldName = "CostLevelId",
                            Value = Convert.ToString(CostElemsfromMappers.CostLevelId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.CostLevelId)) ? null : (int?)(CostElemsfromMappers.CostLevelId)
                        };
                        styleCostSubentitiesFieldvalues.Add(fvstylecostlevel);

                        FieldValue styleCostModelcodeIb = new FieldValue()
                        {
                            FieldName = "Code",
                            Value = Convert.ToString(CostElemsfromMappers.Code) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Code)) ? null : (Convert.ToString(CostElemsfromMappers.Code))
                        };
                        styleCostSubentitiesFieldvalues.Add(styleCostModelcodeIb);

                        FieldValue styleCostModelname = new FieldValue()
                        {
                            FieldName = "Name",
                            Value = Convert.ToString(CostElemsfromMappers.Name) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Name)) ? null : (CostElemsfromMappers.Name)
                        };
                        styleCostSubentitiesFieldvalues.Add(styleCostModelname);

                        FieldValue styleCostModelDescription = new FieldValue()
                        {
                            FieldName = "Description",
                            Value = Convert.ToString(CostElemsfromMappers.Description) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Description)) ? null : (CostElemsfromMappers.Description)
                        };
                        styleCostSubentitiesFieldvalues.Add(styleCostModelDescription);

                        FieldValue StyleCostBOMMapping = new FieldValue()
                        {
                            FieldName = "BOMMappingId",
                            Value = Convert.ToString(CostElemsfromMappers.BOMMappingId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.BOMMappingId)) ? null : (int?)(CostElemsfromMappers.BOMMappingId)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostBOMMapping);

                        string Codeval = Convert.ToString(stylecosttype.Value);
                        string code = CostElemsfromMappers.Code;
                        int CodeMatch_count = 0;

                        string jsonCode;

                        if (Codeval == "1" && Convert.ToString(StyleCostBOMMapping.Value) == "0")
                        {
                            foreach (var fieldval in ListforSubEntity)
                            {
                                string Json_Code_Value = null;
                                jsonCode = Convert.ToString(fieldval.FieldValues.Find(p => p.FieldName == "Code").Value);

                                if (jsonCode == code && CodeMatch_count == 0)
                                {
                                    if (fieldval.FieldValues.Exists(p => p.FieldName == "QI"))
                                    {
                                        QI_Value = Convert.ToString(fieldval.FieldValues.Find(p => p.FieldName == "QI").Value);
                                        if (QI_Value.ToUpper() == "YES")
                                        {
                                            QI_Value = "1";
                                        }
                                        else
                                        {
                                            QI_Value = "0";
                                        }

                                        if ((QI_Value != "1") && (QI_Value != "0") && (QI_Value != "") && (QI_Value != null))
                                        {
                                            logflag = 1;
                                            System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (IsForQuotation value should be 0 or 1). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            lstCostCodeError.Add("\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (IsForQuotation value should be 0 or 1). " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                        }
                                        else
                                        {
                                            if (QI_Value == "1")
                                            {
                                                FieldValue StyleCostqI = new FieldValue()
                                                {
                                                    FieldName = "IsForQuotation",
                                                    Value = CostingIsForQuotation.True
                                                };
                                                styleCostSubentitiesFieldvalues.Add(StyleCostqI);
                                            }
                                            else if (QI_Value == "" || QI_Value == null)
                                            {
                                                FieldValue StyleCostqI = new FieldValue()
                                                {
                                                    FieldName = "IsForQuotation",
                                                    Value = CostingIsForQuotation.False
                                                };
                                                styleCostSubentitiesFieldvalues.Add(StyleCostqI);
                                            }
                                            else
                                            {
                                                FieldValue StyleCostqI = new FieldValue()
                                                {
                                                    FieldName = "IsForQuotation",
                                                    Value = CostingIsForQuotation.False
                                                };
                                                styleCostSubentitiesFieldvalues.Add(StyleCostqI);
                                            }
                                        }
                                    }

                                    if (fieldval.FieldValues.Exists(p => p.FieldName == "BOM Version"))
                                    {
                                        Json_Code_Value = Convert.ToString(fieldval.FieldValues.Find(p => p.FieldName == "BOM Version").Value);
                                    }
                                    else
                                    {
                                        Json_Code_Value = "0";
                                    }
                                    isNum = Double.TryParse(Convert.ToString(Json_Code_Value), out num);
                                    if (!isNum)
                                    {
                                        FieldValue styleCostValue1 = new FieldValue()
                                        {
                                            FieldName = "Value",
                                            Value = 0
                                        };

                                        styleCostSubentitiesFieldvalues.Add(styleCostValue1);
                                        CodeMatch_count = 1;
                                        logflag = 1;
                                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Code value should be integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                    }
                                    else
                                    {
                                        FieldValue styleCostValue1 = new FieldValue()
                                        {
                                            FieldName = "Value",
                                            Value = Math.Round(((Convert.ToDouble(Json_Code_Value))), 3)
                                        };

                                        styleCostSubentitiesFieldvalues.Add(styleCostValue1);
                                        CodeMatch_count = 1;
                                    }
                                }
                            }

                            int count_SpplierID = 1;

                            for (int i = 0; i < KeyValue_Spplier; i++)
                            {
                                int CodeMatch_Suppliercount = 0;
                                var suppliers_Key = "StyleCostSuppliers_" + "-" + count_SpplierID;
                                try
                                {
                                    var supplierjsoncount = (StyleCostsuppliersSubEntity[i].SubEntities.Count);

                                    for (int j = 0; j < supplierjsoncount; j++)
                                    {
                                        string Json_Code_Value2 = null;
                                        var supplierjsonCode = Convert.ToString(StyleCostsuppliersSubEntity[i].SubEntities[j].FieldValues.Find(k => k.FieldName == "Code").Value);
                                        if (supplierjsonCode == code && CodeMatch_Suppliercount == 0)
                                        {
                                            if (StyleCostsuppliersSubEntity[i].SubEntities[j].FieldValues.Exists(p => p.FieldName == "Supplier Cost"))
                                            {

                                                Json_Code_Value2 = Convert.ToString(StyleCostsuppliersSubEntity[i].SubEntities[j].FieldValues.Find(k => k.FieldName == "Supplier Cost").Value);
                                            }
                                            else
                                            {
                                                Json_Code_Value2 = "0";
                                            }
                                            isNum = Double.TryParse(Convert.ToString(Json_Code_Value2), out num);
                                            if (!isNum)
                                            {
                                                FieldValue styleCostValue2 = new FieldValue()
                                                {
                                                    FieldName = suppliers_Key,
                                                    Value = 0
                                                };

                                                styleCostSubentitiesFieldvalues.Add(styleCostValue2);
                                                CodeMatch_Suppliercount = 1;
                                                logflag = 1;
                                                System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + successErrorMsgCosting + "Error while saving costing information (Code value should be integer)." + " " + "Time:-" + System.DateTime.Now + Environment.NewLine);
                                            }
                                            else
                                            {
                                                FieldValue StyleCostSuppliers = new FieldValue()
                                                {
                                                    FieldName = suppliers_Key,
                                                    Value = Math.Round(((Convert.ToDouble(Json_Code_Value2))), 3)
                                                };
                                                styleCostSubentitiesFieldvalues.Add(StyleCostSuppliers);
                                                CodeMatch_Suppliercount = 1;
                                            }
                                        }
                                    }
                                }
                                catch
                                {
                                    FieldValue StyleCostSuppliers = new FieldValue()
                                    {
                                        FieldName = suppliers_Key,
                                        Value = Convert.ToString(CostElemsfromMappers.Seq) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Seq)) ? null : (int?)(CostElemsfromMappers.Value)
                                    };
                                    styleCostSubentitiesFieldvalues.Add(StyleCostSuppliers);
                                }
                                count_SpplierID++;
                            }
                        }
                        else
                        {
                            FieldValue StyleCostqI = new FieldValue()
                            {
                                FieldName = "IsForQuotation",
                                Value = Convert.ToString(CostElemsfromMappers.IsForQuotation) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.IsForQuotation))
                            };
                            styleCostSubentitiesFieldvalues.Add(StyleCostqI);

                            FieldValue styleCostValue = new FieldValue()
                            {
                                FieldName = "Value",
                                Value = Convert.ToString(CostElemsfromMappers.Value) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Value)) ? null : (int?)(CostElemsfromMappers.Value)
                            };
                            styleCostSubentitiesFieldvalues.Add(styleCostValue);
                        }

                        FieldValue StyleCostUseBoldText = new FieldValue()
                        {
                            FieldName = "UseBoldText",
                            Value = Convert.ToString(CostElemsfromMappers.UseBoldText) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.UseBoldText)) ? null : (int?)(CostElemsfromMappers.UseBoldText)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostUseBoldText);


                        FieldValue StyleCostUseBackground = new FieldValue()
                        {
                            FieldName = "UseBackground",
                            Value = Convert.ToString(CostElemsfromMappers.UseBackground) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.UseBackground)) ? null : (int?)(CostElemsfromMappers.UseBackground)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostUseBackground);


                        FieldValue StyleCostMapping = new FieldValue()
                        {
                            FieldName = "CostMapping",
                            Value = Convert.ToString(CostElemsfromMappers.CostMappingId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.CostMappingId)) ? null : (int?)(CostElemsfromMappers.CostMappingId)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostMapping);

                        FieldValue StyleCostFormula = new FieldValue()
                        {
                            FieldName = "Formula",
                            Value = Convert.ToString(CostElemsfromMappers.Formula) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.Formula)) ? null : (CostElemsfromMappers.Formula)
                        };

                        FieldValue StyleCostUserExit = new FieldValue()
                        {
                            FieldName = "UserExitId",
                            Value = Convert.ToString(CostElemsfromMappers.UserExitId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.UserExitId)) ? null : (CostElemsfromMappers.UserExitId)
                        };

                        styleCostSubentitiesFieldvalues.Add(StyleCostFormula);

                        FieldValue StyleCostDetailMapping = new FieldValue()
                        {
                            FieldName = "DetailMappingId",
                            Value = Convert.ToString(CostElemsfromMappers.DetailMappingId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.DetailMappingId)) ? null : (int?)(CostElemsfromMappers.DetailMappingId)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostDetailMapping);

                        FieldValue StyleCostPrice = new FieldValue()
                        {
                            FieldName = "PriceId",
                            Value = Convert.ToString(CostElemsfromMappers.PriceId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.PriceId)) ? null : (int?)(CostElemsfromMappers.PriceId)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostMapping);

                        FieldValue StyleCostField = new FieldValue()
                        {
                            FieldName = "FieldId",
                            Value = Convert.ToString(CostElemsfromMappers.FieldId) == null || string.IsNullOrEmpty(Convert.ToString(CostElemsfromMappers.FieldId)) ? null : (CostElemsfromMappers.FieldId)
                        };
                        styleCostSubentitiesFieldvalues.Add(StyleCostField);


                        objstyleSubEntityIB.fieldValues = (styleCostSubentitiesFieldvalues);
                        styleCostingSubEntity.Add(objstyleSubEntityIB);
                    }
                }
                #endregion

                #endregion

                requestPayload.fieldValues = (StyleCostingFieldValue);
                requestPayload.subEntities = (styleCostingSubEntity);
                //requestPayload.subEntities = new List<SubEntity>();
                //requestPayload.subEntities = (lstSubenties_Suppliers);
                requestPayload.modifyId = userId;
                requestPayload.userId = userId;
                requestPayload.notificationMessageKey = "UPDATED_STYLE_COSTING";
                requestPayload.schema = schema;

                if (logflag_Notcreate == 1)
                {
                    return "unsuccess";
                }
                else
                {
                    ExecuteAPI<StyleCostingSaveRequestRoot> request = new ExecuteAPI<StyleCostingSaveRequestRoot>
                    (
                    APIList.STYLE_COST_SAVE,
                    requestPayload,
                    AppConfigValues.headers);

                    string response = request.GetResponseJson();

                    StyleCostingSaveResponseRoot responseJSON = JsonConvert.DeserializeObject<StyleCostingSaveResponseRoot>(response);
                    if (responseJSON.exception != null)
                    {
                        System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Warning : " + "Error in Costing section because Costing API has given error message :" + responseJSON.exception.Message + "Time:-" + System.DateTime.Now + Environment.NewLine);
                        return "unsuccess";
                    }
                    List_StleCostElements.Add(response);

                    if (logflag == 1)
                    {
                        return "unsuccess";
                    }
                    else
                    {
                        return "success";
                    }
                }

                End:;
                return "success";
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains(" Error converting value") || ex.Message.Contains("After parsing a value an unexpected character was encountered"))
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + "Incorrect Json file format" + " in Style Costing." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unsuccess";
                }
                else
                {
                    System.IO.File.AppendAllText(LogFile, "\n" + "File Name : " + filename + " " + "Error: Style cannot be imported." + ex.Message + " in Style costing." + " Time:-" + System.DateTime.Now + Environment.NewLine);
                    return "unprocess";
                }
            }
        }
    }
}
