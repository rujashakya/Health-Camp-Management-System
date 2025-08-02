using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PhyeGanCore;
using Entity.Components;
using Service.Components;

public partial class Camp_Camp_Master : System.Web.UI.Page

{
    CAMP_MASTER CMEnt = new CAMP_MASTER();
    CAMP_MASTERService CMSer = new CAMP_MASTERService();

    PhyeGanDate PGD = new PhyeGanDate();

    HelperFunction hf = new HelperFunction();

    FISCALYEAR FYEnt = new FISCALYEAR();
    FISCALYEARService FYSer = new FISCALYEARService();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            LoadFiscalYear();
            txtcampdate.Text = hf.GetTodayNepaliDate();

        }
    }

    protected void LoadFiscalYear()
    {
        FYEnt = new FISCALYEAR();
        ddlFiscalYear.DataSource = FYSer.GetAll(FYEnt);
        ddlFiscalYear.DataTextField = "FISCAL_YEAR";
        ddlFiscalYear.DataValueField = "FISCAL_YEAR";
        ddlFiscalYear.DataBind();
        ddlFiscalYear.Items.Insert(0, "Select");

    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtcampname.Text != "")
            {
                String[] NepaliDate = txtcampdate.Text.Split('/');
                CMEnt = new CAMP_MASTER();
                CMEnt.CAMP_NAME = txtcampname.Text;
                CMEnt.CAMP_DAY = NepaliDate[0];
                CMEnt.CAMP_MONTH = NepaliDate[1];
                CMEnt.CAMP_YEAR = NepaliDate[2];
                CMEnt.CAMP_DATE = PGD.ConvertNepaliTOEnglish(NepaliDate[0], NepaliDate[1], NepaliDate[2]);
                CMEnt.CAMP_FISCAL_YEAR = PGD.checkFiscalYear(NepaliDate[1], NepaliDate[2]);
                CMSer.Insert(CMEnt);

                string pk_id = CMSer.Insert(CMEnt).ToString();

                AddNewCampGrid(pk_id);
                GridCampMaster.Visible = true;
            }
            else
                HelperFunction.MsgBox(this, this.GetType(), "Please enter Camp Name");


        }
        catch (Exception exp)
        {
            String error = exp.ToString();
        }

    }

    protected void btnaddcamps_Click(object sender, EventArgs e)
    {
        trCameName.Visible = true;
        trListing.Visible = false;
        GridCampMaster.Visible = false;
    }

    protected void AddNewCampGrid(string pk_id)
    {
        CMEnt = new CAMP_MASTER();
        CMEnt.PK_ID = pk_id;
        GridCampMaster.DataSource = CMSer.GetAll(CMEnt);
        GridCampMaster.DataBind();
    }

    protected void loadGridCampMaster()
    {
        CMEnt = new CAMP_MASTER();
        CMEnt.CAMP_FISCAL_YEAR = ddlFiscalYear.SelectedValue;
        GridCampMaster.DataSource = CMSer.GetAll(CMEnt);
        GridCampMaster.DataBind();
    }



    protected void gridcamp_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) == 0)
        {
            Label lbLDateG = (Label)e.Row.FindControl("lbLDateG");
            Label lblPkidG = (Label)e.Row.FindControl("lblPkidG");


            String[] NepaliDate = txtcampdate.Text.Split('/');
            CMEnt = new CAMP_MASTER();
            CMEnt.PK_ID = lblPkidG.Text;
            CMEnt = (CAMP_MASTER)CMSer.GetSingle(CMEnt);
            if (CMEnt != null)
            {
                lbLDateG.Text = CMEnt.CAMP_DAY + '/' + CMEnt.CAMP_MONTH + '/' + CMEnt.CAMP_YEAR;
            }


        }

        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) != 0)
        {
            TextBox txtDateE = (TextBox)e.Row.FindControl("txtDateE");
            Label lblPkidE = (Label)e.Row.FindControl("lblPkidE");

            String[] NepaliDate = txtcampdate.Text.Split('/');
            CMEnt = new CAMP_MASTER();
            CMEnt.PK_ID = lblPkidE.Text;
            CMEnt = (CAMP_MASTER)CMSer.GetSingle(CMEnt);

            if (CMEnt != null)
            {
                txtDateE.Text = CMEnt.CAMP_DAY + '/' + CMEnt.CAMP_MONTH + '/' + CMEnt.CAMP_YEAR;
            }

        }

    }

    protected void gridcamp_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void gridcamp_RowEditing(object sender, GridViewEditEventArgs e)
    {



        GridCampMaster.EditIndex = e.NewEditIndex;
        loadGridCampMaster();


    }

    protected void gridcamp_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridViewRow row = GridCampMaster.Rows[e.RowIndex];
        Label lblPkidE = (Label)row.FindControl("lblPkidE");
        TextBox txtCampNameE = (TextBox)row.FindControl("txtCampNameE");
        TextBox txtDateE = (TextBox)row.FindControl("txtDateE");

        CAMP_MASTER CMEnt = new CAMP_MASTER();
        CMEnt.PK_ID = lblPkidE.Text;

        CMEnt = (CAMP_MASTER)CMSer.GetSingle(CMEnt);

        if (CMEnt != null)
        {

            string[] NepaliDate = txtcampdate.Text.Split('/');


            CMEnt.CAMP_NAME = txtCampNameE.Text;
            CMEnt.CAMP_DAY = NepaliDate[0];
            CMEnt.CAMP_MONTH = NepaliDate[1];
            CMEnt.CAMP_YEAR = NepaliDate[2];
            CMEnt.CAMP_DATE = PGD.ConvertNepaliTOEnglish(NepaliDate[0], NepaliDate[1], NepaliDate[2]);
            CMEnt.CAMP_FISCAL_YEAR = PGD.checkFiscalYear(NepaliDate[1], NepaliDate[2]);
            CMSer.Update(CMEnt);
        }

        GridCampMaster.EditIndex = -1;
        loadGridCampMaster();
    }



    protected void gridcamp_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridCampMaster.EditIndex = -1;
        loadGridCampMaster();
    }

    protected void ddlFiscalYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        loadGridCampMaster();
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        trListing.Visible = true;
        trCameName.Visible = false;


    }
}