using System;
using System.Web.UI.WebControls;
using Entity.Components;
using Service.Components;
using Entity.Framework;
using System.Globalization;

public partial class Camp_campdoctor : System.Web.UI.Page
{
    CAMP_DOCTOR CDEnt = new CAMP_DOCTOR();
    CAMP_DOCTORService CDSer = new CAMP_DOCTORService();

    CAMP_MASTER CMEnt = new CAMP_MASTER();
    CAMP_MASTERService CMSer = new CAMP_MASTERService();

    DEPARTMENT DEnt = new DEPARTMENT();
    DEPARTMENTService DSer = new DEPARTMENTService();

    doctor DocEnt = new doctor();
    doctorService DocSer = new doctorService();

    HelperFunction HF = new HelperFunction();
    EntityList theList = new EntityList();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCamp();
            LoadDepart();
            LoadDoctor();
        }
    }

    protected void LoadCamp()
    {
        ddlCamplist.DataSource = HF.UpcomingCamps();
        ddlCamplist.DataTextField = "CAMP_NAME";
        ddlCamplist.DataValueField = "PK_ID";
        ddlCamplist.DataBind();
        ddlCamplist.Items.Insert(0, "Select");
    }



    protected void LoadDepart()
    {
        DEnt = new DEPARTMENT();
        ddlDepartment.DataSource = DSer.GetAll(DEnt);
        ddlDepartment.DataTextField = "DEP_NAME";
        ddlDepartment.DataValueField = "DEP_ID";
        ddlDepartment.DataBind();
        ddlDepartment.Items.Insert(0, "Select");
    }

    protected void LoadDoctor()
    {

        DocEnt = new doctor();
        DocEnt.DEP_ID = ddlDepartment.SelectedValue;
        ddlDoctor.DataSource = DocSer.GetAll(DocEnt);
        ddlDoctor.DataTextField = "FIRST_NAME";
        ddlDoctor.DataValueField = "DOC_ID";
        ddlDoctor.DataBind();
        ddlDoctor.Items.Insert(0, "Select");
    }


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if(txtAmount.Text != "")
        {
            CDEnt = new CAMP_DOCTOR();
            CDEnt.CAMP_ID = ddlCamplist.SelectedValue;
            CDEnt.DOCTOR_ID = ddlDoctor.SelectedValue;
            CDEnt.AMOUNT = txtAmount.Text;
            CDEnt.STATUS = ddlStatus.SelectedValue;
            string pk_id = CDSer.Insert(CDEnt).ToString();

            AddNewGridDoctor(pk_id);
            GridDoctor.Visible = true;
        }
        else
        {
            HelperFunction.MsgBox(this, this.GetType(), "Please enter the amount");

        }


    }

    protected void AddNewGridDoctor(string pk_id)
    {
        CDEnt = new CAMP_DOCTOR();
        CDEnt.PK_ID = pk_id;
        GridDoctor.DataSource = CDSer.GetAll(CDEnt);
        GridDoctor.DataBind();
    }

    protected void loadGridDoctor()
    {
        CDEnt = new CAMP_DOCTOR();
        GridDoctor.DataSource = CDSer.GetAll(CDEnt);
        GridDoctor.DataBind();
    }

    protected void ddlDoctor_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadDoctor();
    }



    protected void GridDoctor_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) == 0)
        {
            Label lbLDeptG = (Label)e.Row.FindControl("lbLDeptG");
            Label lbLDoctorG = (Label)e.Row.FindControl("lbLDoctorG");
            Label lblShowDoctorG = (Label)e.Row.FindControl("lblShowDoctorG");

            Label lblCampG = (Label)e.Row.FindControl("lblCampG");
            Label lblShowCampG = (Label)e.Row.FindControl("lblShowCampG");

            Label lblStatusG = (Label)e.Row.FindControl("lblStatusG");
            Label lblShowStatusG = (Label)e.Row.FindControl("lblShowStatusG");

            CMEnt = new CAMP_MASTER();
            CMEnt.PK_ID = lblCampG.Text;
            CMEnt = (CAMP_MASTER)CMSer.GetSingle(CMEnt);
            if (CMEnt != null)
            {
                lblShowCampG.Text = CMEnt.CAMP_NAME;
            }

            DocEnt = new doctor();
            DocEnt.DOC_ID = lbLDoctorG.Text;
            DocEnt = (doctor)DocSer.GetSingle(DocEnt);
            if (DocEnt != null)
            {
                lblShowDoctorG.Text = DocEnt.FIRST_NAME;
            }


            if (lblStatusG.Text == "1")
            {
                lblShowStatusG.Text = "Available";
            }
            else
            {
                lblShowStatusG.Text = "Unavailable";
            }

            Label lblDoctorId = (Label)e.Row.FindControl("lbLDoctorG");
            Label lblDept = (Label)e.Row.FindControl("lbLDeptG");

            if (lblDoctorId != null && lblDept != null)
            {
                doctor doc = new doctor();
                doc.DOC_ID = lblDoctorId.Text;

                doc = (doctor)DocSer.GetSingle(doc);

                if (doc != null && !string.IsNullOrEmpty(doc.DEP_ID))
                {
                    DEPARTMENT dept = new DEPARTMENT();
                    dept.DEP_ID = doc.DEP_ID;
                    dept = (DEPARTMENT)DSer.GetSingle(dept);

                    if (dept != null)
                    {
                        lblDept.Text = dept.DEP_NAME;
                    }
                }
            }


        }
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) != 0)
        {
            DropDownList ddlCampE = (DropDownList)e.Row.FindControl("ddlCampE");
            Label lblShowCampE = (Label)e.Row.FindControl("lblShowCampE");

            DropDownList ddlDeptE = (DropDownList)e.Row.FindControl("ddlDeptE");
            DropDownList ddlDoctorE = (DropDownList)e.Row.FindControl("ddlDoctorE");
            Label lblShowDoctorE = (Label)e.Row.FindControl("lblShowDoctorE");

            DropDownList ddlStatusE = (DropDownList)e.Row.FindControl("ddlStatusE");
            Label lblStatusE = (Label)e.Row.FindControl("lblStatusE");
           


            DocEnt = new doctor();
            DocEnt.DOC_ID = lblShowDoctorE.Text;
            DocEnt = (doctor)DocSer.GetSingle(DocEnt);
            if (DocEnt != null)
            {
                ddlDeptE.DataSource = DSer.GetAll(DEnt);
                ddlDeptE.DataTextField = "DEP_NAME";
                ddlDeptE.DataValueField = "DEP_ID";
                ddlDeptE.DataBind();
                ddlDeptE.Items.Insert(0, "Select");

                ddlDeptE.SelectedValue = DocEnt.DEP_ID;
            }
            if (ddlDoctorE != null)
            {
                doctor deptDoc = new doctor();
                deptDoc.DEP_ID = ddlDeptE.SelectedValue;

                ddlDoctorE.DataSource = DocSer.GetAll(deptDoc);
                ddlDoctorE.DataTextField = "FIRST_NAME";
                ddlDoctorE.DataValueField = "DOC_ID";
                ddlDoctorE.DataBind();
                ddlDoctorE.Items.Insert(0, new ListItem("Select", ""));

                if (!string.IsNullOrEmpty(lblShowDoctorE.Text))
                {
                    try
                    {
                        ddlDoctorE.SelectedValue = lblShowDoctorE.Text;
                    }
                    catch
                    {
                        ddlDoctorE.SelectedIndex = 0;
                    }
                }
            }



            ddlCampE.DataSource = HF.UpcomingCamps();
            ddlCampE.DataTextField = "CAMP_NAME";
            ddlCampE.DataValueField = "PK_ID";
            ddlCampE.DataBind();
            ddlCampE.Items.Insert(0, "Select");

            ddlCampE.SelectedValue = lblShowCampE.Text;
        }
    }

    protected void GridDoctor_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void GridDoctor_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridDoctor.EditIndex = e.NewEditIndex;
        loadGridDoctor();
    }

    protected void GridDoctor_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridViewRow row = GridDoctor.Rows[e.RowIndex];
        Label lblPkidE = (Label)row.FindControl("lblPkidE");
        DropDownList ddlCampE = (DropDownList)row.FindControl("ddlCampE");
        DropDownList ddlDeptE = (DropDownList)row.FindControl("ddlDeptE");
        DropDownList ddlDoctorE = (DropDownList)row.FindControl("ddlDoctorE");
        TextBox txtAmountE = (TextBox)row.FindControl("txtAmountE");
        DropDownList ddlStatusE = (DropDownList)row.FindControl("ddlStatusE");

        CDEnt.PK_ID = lblPkidE.Text;
        CDEnt = (CAMP_DOCTOR)CDSer.GetSingle(CDEnt);

        if (CDEnt != null)
        {

            CDEnt.CAMP_ID = ddlCampE.SelectedValue;
            CDEnt.DOCTOR_ID = ddlDoctorE.SelectedValue;
            CDEnt.AMOUNT = txtAmountE.Text;
            CDEnt.STATUS = ddlStatusE.SelectedValue;

            CDSer.Update(CDEnt);
        }
        GridDoctor.EditIndex = -1;
        loadGridDoctor();

    }

    protected void GridDoctor_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridDoctor.EditIndex = -1;
        loadGridDoctor();
    }

    protected void btnList_Click(object sender, EventArgs e)
    {
        loadGridDoctor();
        GridDoctor.Visible = true;
    }

    protected void ddlDeptE_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddlDeptE = (DropDownList)sender;
        GridViewRow row = (GridViewRow)ddlDeptE.NamingContainer;


        DropDownList ddlDoctorE = (DropDownList)row.FindControl("ddlDoctorE");
        Label lblShowDoctorE = (Label)row.FindControl("lblShowDoctorE");


        if (ddlDoctorE != null)
        {
            DocEnt = new doctor();
            DocEnt.DEP_ID = ddlDeptE.SelectedValue;

            ddlDoctorE.DataSource = DocSer.GetAll(DocEnt);
            ddlDoctorE.DataTextField = "FIRST_NAME";
            ddlDoctorE.DataValueField = "DOC_ID";
            ddlDoctorE.DataBind();
            ddlDoctorE.Items.Insert(0, "Select");

        }

    }
}