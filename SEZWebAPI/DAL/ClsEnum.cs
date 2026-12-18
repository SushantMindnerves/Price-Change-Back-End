using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class ClsEnum
    {

        public enum ExpR_User_Process_Types
        {
            Expense_Reimbursment = 3,
        }

        public enum Status
        {
            Saved = 1,
            Pending_for_approval = 2,
            Sent_Back = 3,
            Rejected = 4,
            Approved = 5,
            PendingForErpPost = 6,
            Closed = 7,
            Submitted_For_Approval=8
        }

        public enum Process
        {
            Salary_Reimbursement = 1,
            Bank_Key = 2,
            Expense_Reimbursement = 3,
            Vendor_Master_Creation = 4,
            Employee_Confirmation = 5,
            Approval_Expenses   = 6,
            GL_Acount = 7,
            Price_Change = 8,
            FacilityIndentForm = 9,
            MBD = 10,
            MBD_Declaration=11,
            Application_LandScape=12,
            Other_Expense_Reimbursement=13,
            Vendor_Block=14
        }

        public enum ExpR_User_Request_Status
        {
            Saved_1 = 1,
            Pending_for_approval_2 = 2,//this use for when request approve by final approver have grade s1 or above
            Sent_Back_3 = 3,
            Rejected_4 = 4,
            Approved_5 = 5,
            Pending_for_ERP_Post_6 = 6,
            Closed_7 = 7,
            Pending_for_approval_8 = 8,//this use for when request goes through two approver process, 
            //so for exculding part of email like print pdf and pdf is not generate at this status
        }

        public struct ExpR_User_Action_Types
        {
            public const string Initiator = "Initiator";
            public const string Approver1 = "Approver1";
            public const string Approver2 = "Approver2";
            public const string Cashier = "Cashier";
        }

        public struct ExpR_User_Activity_Log_Actions
        {
            public const string Request_Raised_By_Initiator = "Request Raised By Initiator";
            public const string Request_Approved_By_Approver = "Request Approved By";
            public const string Request_Rejected_By_Approver = "Request Rejected By";
            public const string Request_Completed_By_Cashier = "Request Completed By Cashier";
            public const string Request_Rejected_By_Cashier = "Request Rejected By Cashier";
        }


        public enum Process_Workflows
        {
            Bank_Key = 1480,
            Expense_Reimbursement = 1090,
            Salary_Reimbursement = 2428,
            Vendor_Master_Creation = 2183,
            Employee_Confirmation = 1097
            /*
1413	Customer Master
651	Bank Guarantee    
         */
        }

    }
}