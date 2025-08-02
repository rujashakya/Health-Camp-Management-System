<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.master" AutoEventWireup="true" CodeFile="campdoctor.aspx.cs" Inherits="Camp_campdoctor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container-fluid">
        <div style="width: 80%; padding: 30px">
            <table>
                <tr>
                    <td>Camp:  </td>
                    <td>
                        <asp:DropDownList ID="ddlCamplist" runat="server" Width="120px"></asp:DropDownList></td>

                    <td style="padding-left: 13px;">Department:</td>
                    <td>
                        <asp:DropDownList ID="ddlDepartment" runat="server" Width="120px" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                    </td>

                    <td style="padding-left: 13px;">Doctor:</td>
                    <td>
                        <asp:DropDownList ID="ddlDoctor" runat="server" Width="120px" OnSelectedIndexChanged="ddlDoctor_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                    </td>

                    <td style="padding-left: 13px;">Amount:</td>
                    <td>
                        <asp:TextBox ID="txtAmount" runat="server" Width="120px"></asp:TextBox></td>

                    <td style="padding-left: 13px;">Status:</td>
                    <td>
                        <asp:DropDownList ID="ddlStatus" runat="server" Width="120px">
                            <asp:ListItem Text="Available" Value="1" />
                            <asp:ListItem Text="Unavailable" Value="0" />

                        </asp:DropDownList>
                    </td>

                    <td style="padding-left: 10px;">
                        <asp:Button ID="btnAdd" runat="server" Text="Add" Width="120px" OnClick="btnAdd_Click" /></td>

                    <td style="padding-left: 10px;">
                        <asp:Button ID="btnList" runat="server" Text="List" CssClass="btn btn-primary" Width="120px" OnClick="btnList_Click" />
                    </td>

                </tr>
            </table>
            <br /> <br />
            <asp:GridView ID="GridDoctor" runat="server" cssclass="gridtable" Width="65%" AutoGenerateColumns="False"
                OnRowCancelingEdit="GridDoctor_RowCancelingEdit"
                OnRowCommand="GridDoctor_RowCommand"
                OnRowDataBound="GridDoctor_RowDataBound"
                OnRowEditing="GridDoctor_RowEditing"
                OnRowUpdating="GridDoctor_RowUpdating">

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

                    <asp:TemplateField HeaderText="Camp">

                        <ItemTemplate>
                            <asp:Label ID="lblCampG" runat="server" Visible="false" Text='<%# Bind("CAMP_ID") %>'></asp:Label>
                            <asp:Label ID="lblShowCampG" runat="server"></asp:Label>

                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlCampE" runat="server" />
                            <asp:label ID="lblShowCampE" Visible="false" Text='<%# Bind("CAMP_ID") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Department">
                        <ItemTemplate>
                            <asp:Label ID="lbLDeptG" runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlDeptE" AutoPostBack="true" OnSelectedIndexChanged="ddlDeptE_SelectedIndexChanged"
                                 DataTextField="DEP_NAME" DataValueField="DEP_ID" runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Doctor">
                        <ItemTemplate>
                            <asp:Label ID="lbLDoctorG" runat="server" Visible="false" Text='<%# Bind("DOCTOR_ID") %>'></asp:Label>
                            <asp:Label ID="lblShowDoctorG" runat="server"></asp:Label>

                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlDoctorE"  runat="server" />
                            <asp:label ID="lblShowDoctorE" Visible="false" Text='<%# Bind("DOCTOR_ID") %>' runat="server" />

                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Amount">
                        <ItemTemplate>
                            <asp:Label ID="lbLAmountG" runat="server" Text='<%# Bind("AMOUNT") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAmountE" Text='<%# Bind("AMOUNT") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status">

                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlStatusE" Text='<%# Bind("STATUS") %>'  runat="server">
                                  <asp:ListItem Text="Available" Value="1" />
                            <asp:ListItem Text="Unavailable" Value="0" />
                            </asp:DropDownList>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblStatusG" runat="server" Visible="false" Text='<%# Bind("STATUS") %>'></asp:Label>
                            <asp:Label ID="lblShowStatusG" runat="server"></asp:Label>
                        </ItemTemplate>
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



</asp:Content>

