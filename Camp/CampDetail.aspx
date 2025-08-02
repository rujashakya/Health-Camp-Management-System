<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.master" AutoEventWireup="true" CodeFile="CampDetail.aspx.cs" Inherits="Camp_CampDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <asp:Label ID="lblNoCamp" runat="server" ForeColor="Red" Font-Size="X-Large" Font-Bold="true" Visible="false"
        Text="There is no camp today. Ticket form is not available."></asp:Label>


    <div style="width: 80%; padding: 30px" id="ticket_form" runat="server">

        <table class="tickettable">
            <tr>
                <th colspan="5">
                    <h1>
                        <asp:Label ID="lblCampname" runat="server" Text=""></asp:Label></h1>
                    <asp:Label ID="lblunique_token" runat="server" Text="" Visible="false"></asp:Label>

                </th>
            </tr>

            <!-- Patient ID and Search -->
            <tr>
                <td>Patient Id</td>
                <td>
                    <asp:TextBox ID="txtPatientId" OnTextChanged="btnSearch_Click" runat="server"></asp:TextBox></td>
                <td style="padding-left: 10px">
                    <asp:Button ID="btnSearch" runat="server" Width="100px" Text="Search" OnClick="btnSearch_Click" />
                </td>
                <td colspan="2"></td>
            </tr>

            <!-- Date -->
            <tr>
                <td>Date</td>
                <td>
                    <asp:Label ID="lblDate" runat="server" Font-Bold="True"></asp:Label></td>
                <td colspan="3"></td>
            </tr>

            <!-- Name -->
            <tr>
                <td>Name</td>
                <td colspan="4">
                    <asp:TextBox runat="server" ID="txtFName" AutoPostBack="true" Placeholder="First Name"
                        Width="205px" OnTextChanged="txtFName_TextChanged"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtMName" AutoPostBack="true" Placeholder="Middle Name"
                        Width="205px" OnTextChanged="txtMName_TextChanged"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtLName" AutoPostBack="true" Placeholder="Last Name"
                        Width="205px" OnTextChanged="txtLName_TextChanged"></asp:TextBox>
                </td>
            </tr>

            <!-- Gender -->
            <tr>
                <td>Gender</td>
                <td colspan="4">
                    <asp:DropDownList ID="ddlGender" runat="server" Width="80px" OnSelectedIndexChanged="ddlGender_SelectedIndexChanged">
                        <asp:ListItem Value="M">Male</asp:ListItem>
                        <asp:ListItem Value="F">Female</asp:ListItem>
                        <asp:ListItem Value="O">Other</asp:ListItem>
                    </asp:DropDownList>
                </td>


            </tr>

            <!-- DOB & Age -->
            <tr>
                <td>DOB</td>
                <td colspan="2">
                    <asp:TextBox ID="txtDOBDay" runat="server" Width="40px" TextMode="Number"></asp:TextBox>
                    /
                    <asp:TextBox ID="txtDOBMonth" runat="server" Width="40px" TextMode="Number"></asp:TextBox>
                    /
                    <asp:TextBox ID="txtDOBYear" runat="server" Width="80px" TextMode="Number"></asp:TextBox>
                    BS
                    <asp:Button ID="btnCalulateToAge" runat="server" Width="100px" Text="Calculate" OnClick="btnCalulateToAge_Click" />
                </td>
                <td>Age</td>
                <td style="width: 152px">
                    <asp:TextBox runat="server" Width="68px" ID="txtAge"></asp:TextBox>
                    <asp:DropDownList runat="server" ID="ddlAgeType" Width="80px">
                        <asp:ListItem>Years</asp:ListItem>
                        <asp:ListItem>Months</asp:ListItem>
                        <asp:ListItem>Days</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnCalcualateToDOB" runat="server" Text="Calculate" Visible="false" />
                </td>
            </tr>

            <!-- Address & District -->
            <tr>
                <td>Address</td>
                <td colspan="2">
                    <asp:TextBox runat="server" Width="310px" ID="txtAddress" OnTextChanged="txtAddress_TextChanged"></asp:TextBox>
                </td>
                <td>District</td>
                <td style="width: 152px">
                    <asp:DropDownList ID="ddlDistrict" runat="server" Width="150px" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged"></asp:DropDownList>
                </td>
            </tr>

            <!-- Mobile & Email -->
            <tr>
                <td>Mobile No</td>
                <td>
                    <asp:TextBox runat="server" ID="txtMobileNo" TextMode="Number"></asp:TextBox>
                </td>
                <td style="padding-left: 10px;">
                    <asp:Button ID="btnMobile" runat="server" Text="Confirm" Width="100px" />
                </td>
                <td>Email</td>
                <td style="width: 152px">
                    <asp:TextBox ID="txtEmailId" runat="server" Width="150px" TextMode="Email"></asp:TextBox>
                </td>
            </tr>

            <!-- Department & Doctor -->
            <tr>
                <td>Department</td>
                <td>
                    <asp:DropDownList runat="server" ID="ddlDepartment" AutoPostBack="True" Width="150px"
                        OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                        <asp:ListItem></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td></td>
                <td>Doctor</td>
                <td style="width: 152px">
                    <asp:DropDownList runat="server" ID="ddlDoctor" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddlDoctor_SelectedIndexChanged"></asp:DropDownList>
                </td>
            </tr>

            <!-- Payment Mode and Amount -->
            <tr>
                <td>Payment Mode</td>
                <td>
                    <asp:DropDownList runat="server" ID="ddlPaymentMode" AutoPostBack="True">
                    </asp:DropDownList>
                </td>

                <td></td>

                <td>Amount</td>
                <td style="width: 152px">
                    <asp:TextBox ID="txtamount" runat="server" Enabled="false" Width="150px" ></asp:TextBox>
                </td>



            </tr>
            
                
                    <asp:Label ID="lblInvoiceMasterId" runat="server" Visible="false"></asp:Label>
            
            

            <!-- Remarks -->
            <tr id="tr_bank" runat="server" visible="false">
                <td>Bank</td>
                <td>
                    <asp:DropDownList runat="server" ID="ddlBankName" Style="height: 22px" Width="100%">
                    </asp:DropDownList>
                </td>
                <td colspan="3"></td>
            </tr>
            <tr>
                <td>Remarks</td>
                <td colspan="4">
                    <asp:TextBox ID="txtRemarks" runat="server" Width="100%"></asp:TextBox>
                </td>
            </tr>
        </table>

        <!-- Action Buttons -->
        <table class="tickettable">
            <tr>
                <td colspan="5" style="text-align: center">
                    <asp:Button ID="btnSave" runat="server" Text="Save" Width="100px" OnClick="btnSave_Click" />
                    &nbsp;&nbsp;
                    <asp:Button ID="btnRePrint" runat="server" Text="Re-Print" Width="100px" />
                    &nbsp;&nbsp;
                    <asp:Button ID="btnInvoicePrint" Width="120px" runat="server" Text="Invoice Print" />
                    &nbsp;&nbsp;
                    <asp:Button ID="btnReset" Width="100px" runat="server" Text="New" />
                </td>
            </tr>
        </table>

        <!-- Message -->
        <table class="resulttable">
            <tr>
                <td colspan="5">
                    <asp:Label ID="lblMsg" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>


