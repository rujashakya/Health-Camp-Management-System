<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.master" AutoEventWireup="true" CodeFile="Camp_Master.aspx.cs" Inherits="Camp_Camp_Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container-fluid">

        <div style="width: 80%; padding: 30px">
            <table class="campdetails">
                <tr runat="server" id="trListing">
                    <td style="width: 200px">Fiscal Year<br />
                        <asp:DropDownList ID="ddlFiscalYear" OnSelectedIndexChanged="ddlFiscalYear_SelectedIndexChanged" AutoPostBack="true" runat="server"></asp:DropDownList>
                    </td>
                    <td style="padding-left: 10px; width: 114px;">
                        <br />
                        <asp:Button ID="btnaddcamps" runat="server" Text="Add " Width="120px" OnClick="btnaddcamps_Click" />
                    </td>

                </tr>

                <tr>
                    <td>
                        <br />
                    </td>
                </tr>

                <tr runat="server" visible="false" id="trCameName">

                    <td style="width: 114px">Camp Name<br />
                        <asp:TextBox ID="txtcampname" runat="server" Width="200px"></asp:TextBox></td>



                    <td style="padding-left: 13px; width: 200px;">Camp Date
                        <br />
                        <asp:TextBox ID="txtcampdate" runat="server" AutoCompleteType="None"></asp:TextBox>
                    </td>

                    <td style="padding-left: 10px;">
                        <br />
                        <asp:Button ID="btnAdd" runat="server" Text="Add" Width="120px" OnClick="btnAdd_Click" /></td>

                    <td style="padding-left: 10px;">
                        <br />
                        <asp:Button ID="btnBack" runat="server" Text="Back" Width="120px" OnClick="btnBack_Click" /></td>
                </tr>

            </table>
            <br />
            <br />

            <asp:GridView ID="GridCampMaster" runat="server"  Width="50%" cssclass="gridtable" AutoGenerateColumns="False"
                OnRowCommand="gridcamp_RowCommand"
                OnRowDataBound="gridcamp_RowDataBound"
                OnRowEditing="gridcamp_RowEditing"
                OnRowUpdating="gridcamp_RowUpdating" OnRowCancelingEdit="gridcamp_RowCancelingEdit">

                <Columns>
                    <asp:TemplateField HeaderText="Sn">
                        <ItemTemplate>
                            <asp:Label ID="lblPkidG" runat="server" Text='<%# Bind("PK_ID") %>' Visible="false"></asp:Label>
                            <asp:Label ID="lblSnG" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblPkidE" Text='<%# Bind("PK_ID") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Camp Name">

                        <ItemTemplate>
                            <asp:Label ID="lblCampNameG" runat="server" Text='<%# Bind("CAMP_NAME") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtCampNameE" Text='<%# Bind("CAMP_NAME") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Date">

                        <ItemTemplate>
                            <asp:Label ID="lbLDateG" runat="server" ></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDateE" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Edit">

                        <EditItemTemplate>
                            <asp:ImageButton ID="imgbtnUpdate" runat="server" ImageUrl="~/images/icons/upload.png" CommandName="Update" />
                            <asp:ImageButton ID="imgbtnCancel" runat="server" ImageUrl="~/images/icons/delete.gif" CommandName="Cancel" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:ImageButton ID="ImgBtnEdit" runat="server" ImageUrl="~/images/icons/edit.png" CommandName="Edit" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>
        </div>
    </div>

   <script type="text/javascript">
        window.onload = function () {
            // Initialize all datepickers with their respective formats            
            initializeGridDatePickers();
            document.getElementById("<%= txtcampdate.ClientID %>").NepaliDatePicker({ dateFormat: "DD/MM/YYYY", miniEnglishDates: true });
        };

        function initializeGridDatePickers() {
            var grid = document.getElementById("<%= GridCampMaster.ClientID %>");
            if (grid) {
                var inputs = grid.getElementsByTagName("input");
                for (var i = 0; i < inputs.length; i++) {
                    if (inputs[i].id.indexOf("txtDateE") !== -1) {
                        inputs[i].NepaliDatePicker({
                            dateFormat: "DD/MM/YYYY",
                            miniEnglishDates: true,
                            ndpEnglishInput: false,
                            ndpMonth: true,
                            ndpYear: true,
                            ndpYearCount: 10
                        });
                    }
                }
            }
        }



        if (typeof (Sys) !== 'undefined') {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                initializeGridDatePickers();
            });
        }

    </script>

</asp:Content>

