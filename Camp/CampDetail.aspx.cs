using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.Components;
using Service.Components;
using DataHelper.Framework;
using System.Net.Http;
using System.Net.Http.Headers;
using BarcodeLib;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using PhyeGanCore;
using System.Data;

public partial class Camp_CampDetail : System.Web.UI.Page
{
    CAMP_DETAIL CDetailEnt = new CAMP_DETAIL();
    CAMP_DETAILService CDetailSer = new CAMP_DETAILService();

    CAMP_MASTER CMEnt = new CAMP_MASTER();
    CAMP_MASTERService CMSer = new CAMP_MASTERService();


    CAMP_DOCTOR CDOCEnt = new CAMP_DOCTOR();
    CAMP_DOCTORService CDOCSer = new CAMP_DOCTORService();

    PATIENT_INFO PEnt = new PATIENT_INFO();
    PATIENT_INFOService PSer = new PATIENT_INFOService();

    DISTRICT DisEnt = new DISTRICT();
    DISTRICTService DisSer = new DISTRICTService();

    DEPARTMENT DEnt = new DEPARTMENT();
    DEPARTMENTService DSer = new DEPARTMENTService();

    doctor DocEnt = new doctor();
    doctorService DocSer = new doctorService();

    INVOICE_MASTER IMEnt = new INVOICE_MASTER();
    INVOICE_MASTERService IMSer = new INVOICE_MASTERService();

    INVOICE_DETAIL IDEnt = new INVOICE_DETAIL();
    INVOICE_DETAILService IDSer = new INVOICE_DETAILService();

    MODE_OF_PAYMENT MOPEnt = new MODE_OF_PAYMENT();
    MODE_OF_PAYMENTService MOPSer = new MODE_OF_PAYMENTService();

    DistributedTransaction DT = new DistributedTransaction();

    UserProfileEntity userProfileEnt = new UserProfileEntity();

    HelperFunction hf = new HelperFunction();

    bool flag = false;

    VOUCHER_MASTER VMEnt = new VOUCHER_MASTER();
    VOUCHER_MASTERService VMSer = new VOUCHER_MASTERService();

    VOUCHER_CHILD VCEnt = new VOUCHER_CHILD();
    VOUCHER_CHILDService VCSer = new VOUCHER_CHILDService();

    BANK_ACCOUNT BKEnt = new BANK_ACCOUNT();
    BANK_ACCOUNTService BKSer = new BANK_ACCOUNTService();

    PhyeGan PG = new PhyeGan();

    PhyeGanDate PGD = new PhyeGanDate();
    Boolean IsPageRefresh;

    static string tkregno;
    static string latestopdno = "";
    static string patient_id = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblDate.Text = hf.GetTodayDate();
            userProfileEnt = (UserProfileEntity)HttpContext.Current.Session["UserProfile"];
            lblunique_token.Text = userProfileEnt.UserName + hf.getmaxcampid();
            LoadCamp();
            LoadDepartment();
            LoadDistrict();
            LoadModeOfPayment();
        }
    }

    protected void LoadCamp()
    {
        CMEnt = new CAMP_MASTER();
        CMEnt.CAMP_DATE = PGD.GetTodayDate("dd/mm/yyyy");
        CMEnt = (CAMP_MASTER)CMSer.GetSingle(CMEnt);

        if (CMEnt != null)
        {
            lblCampname.Text = CMEnt.CAMP_NAME;
            ticket_form.Visible = true;
            lblNoCamp.Visible = false;
        }
        else
        {
            ticket_form.Visible = false;
            lblNoCamp.Visible = true;
        }
    }



    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtPatientId.Text != "")
        {
            LoadPatient(txtPatientId.Text);
        }
        else
        {
            HelperFunction.MsgBox(this, this.GetType(), "Cannot Search with empty field");

        }


    }
    protected void MakeReadOnly()
    {
        txtFName.ReadOnly = true;
        txtMName.ReadOnly = true;
        txtLName.ReadOnly = true;
        txtDOBDay.ReadOnly = true;
        txtDOBMonth.ReadOnly = true;
        txtDOBYear.ReadOnly = true;
        txtAge.ReadOnly = true;
        txtAddress.ReadOnly = true;
        txtMobileNo.ReadOnly = true;
        txtEmailId.ReadOnly = true;
        ddlDistrict.Enabled = false;
        ddlAgeType.Enabled = false;
        ddlGender.Enabled = false;
    }

    protected void calculateAge()
    {
        if (txtDOBDay.Text != "" && txtDOBMonth.Text != "" && txtDOBYear.Text != "")
        {

            if ((Convert.ToDouble(txtDOBYear.Text) <= Convert.ToDouble(hf.NepaliYear())))
            {
                if (Convert.ToDouble(txtDOBMonth.Text) > (Convert.ToDouble(hf.NepaliMonth())))
                {
                    txtAge.Text = (Convert.ToDouble(hf.NepaliYear()) - Convert.ToDouble(txtDOBYear.Text) - 1).ToString();
                    ddlAgeType.SelectedValue = "Years";
                }
                else
                {
                    txtAge.Text = (Convert.ToDouble(hf.NepaliYear()) - Convert.ToDouble(txtDOBYear.Text)).ToString();
                    if (Convert.ToDecimal(txtAge.Text) == 0)
                    {
                        ddlAgeType.Enabled = true;
                        string mth = txtDOBMonth.Text;
                        string[] cMth = hf.GetTodayNepaliDate().Split('/');
                        string Amth = (Convert.ToDecimal(cMth[1]) - Convert.ToDecimal(mth)).ToString();

                        //txtAge.Text = Convert.ToDecimal(Amth) > 0 ? Amth + "Months" : (Convert.ToDecimal(cMth[0]) - Convert.ToDecimal(mth[0])).ToString() + "days";
                        if (Convert.ToDecimal(Amth) > 0)
                        {
                            txtAge.Text = Amth;

                            ddlAgeType.SelectedValue = "Months";
                        }
                        else
                        {
                            txtAge.Text = (Convert.ToDecimal(cMth[0]) - Convert.ToDecimal(txtDOBDay.Text)).ToString();
                            ddlAgeType.SelectedValue = "Days";
                        }
                    }

                }
            }
            else
            {
                HelperFunction.MsgBox(this, this.GetType(), "Birth year cannot be greater than current year");
            }
        }
    }

    protected void LoadPatient(string patient_id)
    {
        if (txtPatientId.Text != "")
        {
            PEnt = new PATIENT_INFO();
            PEnt.PK_ID = patient_id;
            PEnt = (PATIENT_INFO)PSer.GetSingle(PEnt);
            if (PEnt != null)
            {

                MakeReadOnly();
                patient_id = txtPatientId.Text;


                txtFName.Text = PEnt.FIRST_NAME;
                txtMName.Text = PEnt.MIDDLE_NAME;
                txtLName.Text = PEnt.LAST_NAME;
                ddlGender.SelectedValue = PEnt.GENDER;
                txtDOBDay.Text = PEnt.DOB_DAY;
                txtDOBMonth.Text = PEnt.DOB_MONTH;
                txtDOBYear.Text = PEnt.DOB_YEAR;
                calculateAge();

                txtAddress.Text = PEnt.ADDRESS;
                LoadDistrict();
                ddlDistrict.SelectedValue = PEnt.DISTRICT_ID;
                txtMobileNo.Text = PEnt.MOBILE_NO;

                ddlAgeType.SelectedIndex = 0;
                lblMsg.Text = "Ticket Not Generated for Patient Id: " + txtPatientId.Text + " for today.";
            }
            else
            {
                HelperFunction.MsgBox(this, this.GetType(), "Sorry Patient Not Found");
                //clearFields();
            }
        }
        else
        {
            HelperFunction.MsgBox(this, this.GetType(), "Cannot Search with empty field");
            //clearFields();
        }
    }

    protected void LoadDistrict()
    {
        DisEnt = new DISTRICT();
        ddlDistrict.DataSource = DisSer.GetAll(DisEnt);
        ddlDistrict.DataTextField = "DISTRICTNAME";
        ddlDistrict.DataValueField = "PK_ID";
        ddlDistrict.DataBind();
        ddlDistrict.Items.Insert(0, "Select");

    }

    protected void LoadDepartment()
    {

        ddlDepartment.DataSource = hf.GETTODAYCAMPDETAIL(hf.GetTodayDate(), null, null);
        ddlDepartment.DataTextField = "DEP_NAME";
        ddlDepartment.DataValueField = "DEP_ID";
        ddlDepartment.DataBind();
        ddlDepartment.Items.Insert(0, "Select");

    }

    protected void LoadDoctor()
    {
        ddlDoctor.DataSource = hf.GETTODAYCAMPDETAIL(hf.GetTodayDate(), ddlDepartment.SelectedValue, null);
        ddlDoctor.DataTextField = "FULLNAME";
        ddlDoctor.DataValueField = "DOC_ID";
        ddlDoctor.DataBind();
        ddlDoctor.Items.Insert(0, "Select");
    }
    protected void LoadModeOfPayment()
    {
        MOPEnt = new MODE_OF_PAYMENT();
        MOPEnt.STATUS = "1";
        ddlPaymentMode.DataSource = MOPSer.GetAll(MOPEnt);
        ddlPaymentMode.DataTextField = "PAYMENT_MODE";
        ddlPaymentMode.DataValueField = "PAYMENT_MODE";
        ddlPaymentMode.DataBind();
    }
    protected void ddlGender_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtDOBDay.Focus();
    }

    protected void txtAddress_TextChanged(object sender, EventArgs e)
    {
        ddlDistrict.Focus();
    }

    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMobileNo.Focus();
    }

    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDoctor.Focus();
        LoadDoctor();
    }

    protected void txtFName_TextChanged(object sender, EventArgs e)
    {
        txtFName.Text = txtFName.Text.ToUpper();
        txtMName.Focus();
    }

    protected void txtMName_TextChanged(object sender, EventArgs e)
    {
        txtMName.Text = txtMName.Text.ToUpper();
        txtLName.Focus();
    }
    protected void txtLName_TextChanged(object sender, EventArgs e)
    {
        txtLName.Text = txtLName.Text.ToUpper();
        ddlGender.Focus();
    }

    protected void btnCalulateToAge_Click(object sender, EventArgs e)
    {
        CalculateAge();
    }

    protected void CalculateAge()
    {
        if (txtDOBDay.Text != "" && txtDOBMonth.Text != "" && txtDOBYear.Text != "")
        {

            if ((Convert.ToDouble(txtDOBYear.Text) <= Convert.ToDouble(hf.NepaliYear())))
            {
                if (Convert.ToDouble(txtDOBMonth.Text) > (Convert.ToDouble(hf.NepaliMonth())))
                {
                    txtAge.Text = (Convert.ToDouble(hf.NepaliYear()) - Convert.ToDouble(txtDOBYear.Text) - 1).ToString();
                    ddlAgeType.SelectedValue = "Years";
                }
                else
                {
                    txtAge.Text = (Convert.ToDouble(hf.NepaliYear()) - Convert.ToDouble(txtDOBYear.Text)).ToString();
                    if (Convert.ToDecimal(txtAge.Text) == 0)
                    {
                        ddlAgeType.Enabled = true;
                        string mth = txtDOBMonth.Text;
                        string[] cMth = hf.GetTodayNepaliDate().Split('/');
                        string Amth = (Convert.ToDecimal(cMth[1]) - Convert.ToDecimal(mth)).ToString();

                        if (Convert.ToDecimal(Amth) > 0)
                        {
                            txtAge.Text = Amth;

                            ddlAgeType.SelectedValue = "Months";
                        }
                        else
                        {
                            txtAge.Text = (Convert.ToDecimal(cMth[0]) - Convert.ToDecimal(txtDOBDay.Text)).ToString();
                            ddlAgeType.SelectedValue = "Days";
                        }
                    }

                }
            }
            else
            {
                HelperFunction.MsgBox(this, this.GetType(), "Birth year cannot be greater than current year");
            }
        }
    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        string unique_token = "";
        IMEnt = new INVOICE_MASTER();
        IMEnt.UNIQUE_TOKEN = lblunique_token.Text;
        IMEnt = (INVOICE_MASTER)IMSer.GetSingle(IMEnt);
        if (IMEnt != null)
            unique_token = IMEnt.UNIQUE_TOKEN;

        if (!IsPageRefresh && unique_token == "")
        {
            if (ddlDoctor.SelectedValue != "")
            {
                DistributedTransaction DT = new DistributedTransaction();
                userProfileEnt = (UserProfileEntity)HttpContext.Current.Session["UserProfile"];
                double PayAmount = Convert.ToDouble(txtamount.Text);
                double PayAmountAfterDiscount = 0;
                double Discount = 0;
                double tax = 0;
                string dr_tds = "0";
                string voucher_pk_id = "";
                string[] nepalidate = hf.ConvertEnglishToNepali(hf.GetTodayDate());
                try
                {
                    #region to calculate doctor fee,TDS and tax after discount
                    CDOCEnt = new CAMP_DOCTOR();
                    CDOCEnt.DOCTOR_ID = ddlDoctor.SelectedValue;
                    CDOCEnt = (CAMP_DOCTOR)CDOCSer.GetSingle(CDOCEnt, DT);
                    if (CDOCEnt != null)
                    {
                        PayAmount = Convert.ToDouble(CDOCEnt.AMOUNT);
                        PayAmountAfterDiscount = PayAmount - Discount;

                    }
                    #endregion
                    if (patient_id == "") //patient_id is patient PK_ID which is obtain on patient search
                    {
                        //if patient PK_ID is null create new patient
                        #region to create new patient 
                        if (txtFName.Text != "")
                        {
                            #region to insert in to patient table
                            PEnt = new PATIENT_INFO();
                            PEnt.FIRST_NAME = txtFName.Text;
                            PEnt.MIDDLE_NAME = txtMName.Text;
                            PEnt.LAST_NAME = txtLName.Text;
                            PEnt.GENDER = ddlGender.SelectedValue;
                            PEnt.DOB_DAY = txtDOBDay.Text;
                            PEnt.DOB_MONTH = txtDOBMonth.Text;
                            PEnt.DOB_YEAR = txtDOBYear.Text;
                            PEnt.DOB = hf.ConvertNepaliTOEnglish(txtDOBDay.Text, txtDOBMonth.Text, txtDOBYear.Text);
                            PEnt.EMAIL = txtEmailId.Text;
                            PEnt.ADDRESS = txtAddress.Text;
                            PEnt.DISTRICT_ID = ddlDistrict.SelectedValue;
                            PEnt.MOBILE_NO = txtMobileNo.Text;
                            patient_id = PSer.Insert(PEnt, DT).ToString();
                            #endregion
                            #endregion
                            #region to generate barcode of patient ID  
                            #endregion
                            CDetailEnt = new CAMP_DETAIL();
                            CDetailEnt.UNIQUE_TOKEN = lblunique_token.Text;
                            CDetailEnt = (CAMP_DETAIL)CDetailSer.GetSingle(CDetailEnt);
                            if (CDetailEnt != null)
                            {
                                unique_token = CDetailEnt.UNIQUE_TOKEN;
                            }
                            if (unique_token == "")
                            {
                                #region to insert in to ticket table
                                CDetailEnt = new CAMP_DETAIL();
                                CDetailEnt.PATIENT_ID = patient_id;
                                CDetailEnt.AGE = txtAge.Text;
                                CDetailEnt.AGE_TYPE = ddlAgeType.SelectedValue;
                                CDetailEnt.DOCTOR_ID = ddlDoctor.SelectedValue;
                                //CDetailEnt. = hf.GetTodayDate();
                                //CDetailEnt.T_DAY = nepalidate[0];
                                //CDetailEnt.T_MONTH = nepalidate[1];
                                //CDetailEnt.T_YEAR = nepalidate[2];
                                //CDetailEnt.T_TIME = DateTime.Now.ToString("HH:mm:ss tt");
                                //CDetailEnt.VISIT_COUNT = hf.getTotalVisit(lblOldOPDNo.Text, ddlDoctor.SelectedValue);
                                //CDetailEnt.FISCAL_YEAR = hf.checkFiscalYear(nepalidate[1], nepalidate[2]);
                                CDetailEnt.USER_ID = userProfileEnt.UserName;
                                CDetailEnt.CANCEL_STATUS = "N";
                                //CDetailEnt.OPD_TYPE = ddlOPDType.SelectedValue;
                                //CDetailEnt.IS_FOLLOWUP = lblPatientType.Text;
                                CDetailEnt.TOKEN_NUMBER = hf.getCampTokenNumber(hf.GetTodayDate(), ddlDoctor.SelectedValue);
                                //CDetailEnt.REMARKS = txtRemarks.Text;
                                //if (ddlScheme.SelectedValue != "Select")
                                //    TKEnt.SCHEME = ddlScheme.SelectedValue;
                                CDetailEnt.PAY_AMOUNT = PayAmountAfterDiscount.ToString();
                                //CDetailEnt.HOSPITAL_SERVICE_TAX = tax.ToString("#0.00");
                                //CDetailEnt.CANCEL_DATE = "";
                                //CDetailEnt.CANCEL_DAY = "";
                                //CDetailEnt.CANCEL_MONTH = "";
                                //CDetailEnt.CANCEL_YEAR = "";
                                //CDetailEnt.CANCEL_BY = "";
                                CDetailEnt.UNIQUE_TOKEN = lblunique_token.Text;
                                tkregno = CDetailSer.Insert(CDetailEnt, DT).ToString();
                                #endregion
                            }
                            //Free Follow Up bhaye paisa lagdaina

                            #region to insert in invoice master table and invoice detail
                            IMEnt = new INVOICE_MASTER();
                            IMEnt.INVOICE_DATE = hf.GetTodayDate();
                            IMEnt.PATIENT_ID = patient_id;
                            IMEnt.OPD_NO = latestopdno;
                            IMEnt.INVOICE_DAY = nepalidate[0];
                            IMEnt.INVOICE_MONTH = nepalidate[1];
                            IMEnt.INVOICE_YEAR = nepalidate[2];
                            IMEnt.INVOICE_FISCALYEAR = hf.checkFiscalYear(nepalidate[1], nepalidate[2]);
                            IMEnt.CANCEL_STATUS = "N";



                            PEnt = new PATIENT_INFO();
                            PEnt.PK_ID = patient_id;
                            PEnt = (PATIENT_INFO)PSer.GetSingle(PEnt, DT);
                            if (PEnt != null)
                            {
                                IMEnt.CUSTOMER_PAN = PEnt.CUSTOMER_PANNO;
                                IMEnt.PATIENT_ID = PEnt.PK_ID;
                                IMEnt.PATIENT_NAME = PEnt.FULL_NAME;
                                IMEnt.PATIENT_ADDRESS = PEnt.ADDRESS;
                            }
                            else
                            {
                                IMEnt.PATIENT_NAME = txtFName.Text + " " + txtMName.Text + " " + txtLName.Text;
                                IMEnt.PATIENT_ADDRESS = txtAddress.Text;
                            }

                            IMEnt.SUB_TOTAL = PayAmount.ToString("#0.00");
                            IMEnt.CLINIC_DISCOUNT = Discount.ToString("#0.00");
                            IMEnt.TOTAL_DISCOUNT = Discount.ToString("#0.00");
                            IMEnt.HOSPITAL_SERVICE_TAX = tax.ToString("#0.00");
                            IMEnt.GRAND_TOTAL = PayAmountAfterDiscount.ToString("#0.00");
                            IMEnt.USER_INVOICE = userProfileEnt.UserName;
                            IMEnt.DOCTOR_DISOUNT = "Camp";
                            IMEnt.DOC_ID = ddlDoctor.SelectedValue;

                            IMEnt.IS_PRINTED = "0";
                            IMEnt.PRINT_TIME = "";
                            IMEnt.PRINTED_BY = "";
                            IMEnt.COPY_PRINT_NO = "0";
                            IMEnt.PAYMENT_TYPE = ddlPaymentMode.SelectedValue;
                            IMEnt.UNIQUE_TOKEN = lblunique_token.Text;
                            string invoicemasterid = IMSer.Insert(IMEnt, DT).ToString();
                            lblInvoiceMasterId.Text = invoicemasterid;

                            IDEnt = new INVOICE_DETAIL();
                            IDEnt.INVOICE_ID = invoicemasterid;
                            IDEnt.SERIAL_NO = "1";
                            IDEnt.SERVICE_ID = "Camp";
                            IDEnt.QUANTITY = "1";
                            IDEnt.RATE = PayAmount.ToString("#0.00");
                            IDEnt.TOTAL = PayAmountAfterDiscount.ToString("#0.00");
                            IDEnt.DISCOUNT = Discount.ToString("#0.00");
                            IDSer.Insert(IDEnt, DT);
                            #endregion

                            #region to update ticket table woth invoice pk_id
                            CDetailEnt = new CAMP_DETAIL();
                            CDetailEnt.PK_ID = tkregno;
                            CDetailEnt = (CAMP_DETAIL)CDetailSer.GetSingle(CDetailEnt, DT);
                            if (CDetailEnt != null)
                            {
                                CDetailEnt.INVOICE_ID = invoicemasterid;
                                CDetailSer.Update(CDetailEnt, DT);
                            }
                            #endregion

                            #region account portion
                            if (PG.AccountEnabled() == "ENABLE")
                            {
                                #region to insert in Voucher Master

                                VMEnt = new VOUCHER_MASTER();
                                VMEnt.VOUCHER_TYPE = "CV";
                                VMEnt.VOUCHER_NUMBER = hf.getNext_VM_ID("CV", hf.checkFiscalYear(hf.NepaliMonth(), hf.NepaliYear()));
                                VMEnt.VOUCHER_DATE = hf.GetTodayDate();

                                VMEnt.VOUCHER_DAY = nepalidate[0];
                                VMEnt.VOUCHER_MONTH = nepalidate[1];
                                VMEnt.VOUCHER_YEAR = nepalidate[2];
                                VMEnt.VOUCHER_FY = hf.checkFiscalYear(nepalidate[1], nepalidate[2]);
                                VMEnt.SYSTEM_DATE = hf.GetTodayDate();
                                VMEnt.TRN_AMOUNT = PayAmount.ToString();
                                VMEnt.NARRATION = lblCampname.Text + " Camp Charge of Dr. " + ddlDoctor.SelectedItem.ToString() + " " + txtRemarks.Text;
                                VMEnt.REF_TABLE = "Invoice Master";
                                VMEnt.REF_ID = lblInvoiceMasterId.Text;
                                VMEnt.PREPARE_BY = userProfileEnt.EmployeeID;
                                VMEnt.CHECKED_BY = userProfileEnt.EmployeeID;
                                VMEnt.APPROVED_BY = userProfileEnt.EmployeeID;
                                VMEnt.STATUS = "2";//status 2 is voucher approved
                                VMEnt.APPROVED_DATE = hf.GetTodayDate();
                                VMEnt.APPROVED_DAY = nepalidate[0];
                                VMEnt.APPROVED_MONTH = nepalidate[1];
                                VMEnt.APPROVED_YEAR = nepalidate[2];
                                VMEnt.APPROVED_FY = hf.checkFiscalYear(nepalidate[1], nepalidate[2]);
                                voucher_pk_id = VMSer.Insert(VMEnt, DT).ToString();
                                #endregion
                                #region to insert in to voucher child
                                int sno = 1;
                                #region for Dr Part
                                #region Cash or Bank
                                VCEnt = new VOUCHER_CHILD();
                                VCEnt.VOUCHER_ID = voucher_pk_id;
                                VCEnt.SNO = sno.ToString();
                                if (ddlPaymentMode.SelectedValue == "Cash")
                                    VCEnt.GL_CODE = "010102"; //GL_CODE of Cash
                                else if (ddlPaymentMode.SelectedValue == "QR Code")
                                {
                                    VCEnt.GL_CODE = "010101"; //GL_CODE of Bank
                                    BKEnt = new BANK_ACCOUNT();
                                    BKEnt.PK_ID = ddlBankName.SelectedValue;
                                    BKEnt = (BANK_ACCOUNT)BKSer.GetSingle(BKEnt);
                                    if (BKEnt != null)
                                        VCEnt.SGL_CODE = BKEnt.BANK_CODE;
                                }
                                VCEnt.DR_AMOUNT = PayAmountAfterDiscount.ToString();
                                VCEnt.CR_AMOUNT = "0";
                                VCEnt.REMARKS = "By";
                                if (PayAmountAfterDiscount > 0)
                                {
                                    VCSer.Insert(VCEnt, DT);
                                    sno++;
                                }
                                #endregion
                                #region Discount
                                VCEnt = new VOUCHER_CHILD();
                                VCEnt.VOUCHER_ID = voucher_pk_id;
                                VCEnt.SNO = sno.ToString();



                                VCEnt.DR_AMOUNT = Discount.ToString("#0.00");
                                VCEnt.CR_AMOUNT = "0";
                                VCEnt.REMARKS = "By";
                                if (Discount > 0) // Discount cha bhaye matra entry garni
                                {
                                    VCSer.Insert(VCEnt, DT);
                                    sno++;
                                }
                                #endregion
                                #endregion
                                #region for Cr Part
                                VCEnt = new VOUCHER_CHILD();
                                VCEnt.VOUCHER_ID = voucher_pk_id;
                                VCEnt.SNO = sno.ToString();

                                VCEnt.DR_AMOUNT = "0";
                                VCEnt.CR_AMOUNT = PayAmount.ToString("#0.00");
                                VCEnt.REMARKS = "To";
                                VCSer.Insert(VCEnt, DT);
                                #endregion
                                #endregion
                                #region to insert into ledger

                            }
                            #endregion

                            #endregion

                            if (DT.HAPPY == true)
                            {
                                DT.Commit();

                                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "printPartOfPage();", true);
                                clearFields();

                            }
                            else
                            {
                                if (flag == false)
                                {
                                    HelperFunction.MsgBox(this, this.GetType(), "Something goes wrong");
                                }
                            }
                        }

                      
                    }
                    else
                    {
                        

                    }
                }


                catch (Exception eee)
                {
                    DT.Abort();
                    HelperFunction.MsgBox(this, this.GetType(), "Something goes wrong");
                }

                DT.Dispose();
            }
        }
        else
        {
            HelperFunction.MsgBox(this, this.GetType(), "Ticket Already Saved");
            clearFields();
        }
    }
    protected void clearFields()
    {
        txtPatientId.Text = "";
        txtFName.Text = "";
        txtMName.Text = "";
        txtLName.Text = "";
        ddlGender.SelectedIndex = 0;
        txtDOBDay.Text = "";
        txtDOBMonth.Text = "";
        txtDOBYear.Text = "";
        txtAge.Text = "";
        ddlAgeType.SelectedIndex = 0;
        txtAddress.Text = "";
        txtMobileNo.Text = "";
        lblMsg.Text = "";
        LoadDepartment();
        LoadDoctor();
        txtEmailId.Text = "";
        txtRemarks.Text = "";
        patient_id = "";
        userProfileEnt = (UserProfileEntity)HttpContext.Current.Session["UserProfile"];
        lblunique_token.Text = userProfileEnt.UserName + hf.getmaxinvid();
    }




    protected void ddlDoctor_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = hf.GETTODAYCAMPDETAIL(hf.GetTodayDate(), null, ddlDoctor.SelectedValue );
        string amount = "";

        if (dt != null && dt.Rows.Count > 0)
        {
            amount = dt.Rows[0]["AMOUNT"].ToString();
        }
        txtamount.Text = amount;
    }
}

