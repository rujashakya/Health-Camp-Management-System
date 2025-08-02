using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

using DataAccess.Framework;
using DataHelper.Framework;
using Entity.Components;
using Entity.Framework;

namespace DataAccess.Components
{
    public class CAMP_DETAILDAO :DataAccess.Framework.AbstractDAO
    {
        #region Constructor
        public CAMP_DETAILDAO()
        {

        }
        #endregion

        #region Override Properties
        protected override string SelectCommand
        {
            get
            {
                return "PKJ_CAMP_SELECT.SELECT_CAMP_DETAIL";
            }
        }

        protected override string InsertCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_DETAIL";
            }
        }

        protected override string UpdateCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_DETAIL";
            }
        }

        protected override string DeleteCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_DETAIL";
            }
        }
        #endregion
	
		#region Overridden Methods
		
        protected override EntityBase CreateAndBuildEntity(DataHelper.Framework.SafeDataReader dr)
        {
            CAMP_DETAIL theEntity = new CAMP_DETAIL();

            theEntity.PK_ID = !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty;

            theEntity.CAMP_ID = !dr.IsDBNull(1) ? dr.GetValue(1).ToString() : string.Empty;
	
			theEntity.PATIENT_ID = !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty;
	
			theEntity.AGE = !dr.IsDBNull(3) ? dr.GetValue(3).ToString() : string.Empty;

            theEntity.AGE_TYPE = !dr.IsDBNull(4) ? dr.GetValue(4).ToString() : string.Empty;

            theEntity.DOCTOR_ID = !dr.IsDBNull(5) ? dr.GetValue(5).ToString() : string.Empty;

            theEntity.TICKET_TIME = !dr.IsDBNull(6) ? dr.GetValue(6).ToString() : string.Empty;

            theEntity.PAY_AMOUNT = !dr.IsDBNull(7) ? dr.GetValue(7).ToString() : string.Empty;

            theEntity.CANCEL_STATUS = !dr.IsDBNull(8) ? dr.GetValue(8).ToString() : string.Empty;

            theEntity.TOKEN_NUMBER = !dr.IsDBNull(9) ? dr.GetValue(9).ToString() : string.Empty;

            theEntity.USER_ID = !dr.IsDBNull(10) ? dr.GetValue(10).ToString() : string.Empty;

            theEntity.UNIQUE_TOKEN = !dr.IsDBNull(11) ? dr.GetValue(11).ToString() : string.Empty;

            theEntity.INVOICE_ID = !dr.IsDBNull(12) ? dr.GetValue(12).ToString() : string.Empty;


            return theEntity;
		}
	
		protected override IDbDataParameter[] CreateSelectParameters(EntityBase anEntity)
        {
            CAMP_DETAIL theEntity = (CAMP_DETAIL)anEntity;
			List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));
	
			if(!string.IsNullOrEmpty(theEntity.PATIENT_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PATIENT_ID", theEntity.PATIENT_ID));
	
			if(!string.IsNullOrEmpty(theEntity.AGE))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE", theEntity.AGE));

            if (!string.IsNullOrEmpty(theEntity.AGE_TYPE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE_TYPE", theEntity.AGE_TYPE));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));

            if (!string.IsNullOrEmpty(theEntity.TICKET_TIME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TICKET_TIME", theEntity.TICKET_TIME));

            if (!string.IsNullOrEmpty(theEntity.PAY_AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PAY_AMOUNT", theEntity.PAY_AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.CANCEL_STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CANCEL_STATUS", theEntity.CANCEL_STATUS));

            if (!string.IsNullOrEmpty(theEntity.TOKEN_NUMBER))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TOKEN_NUMBER", theEntity.TOKEN_NUMBER));

            if (!string.IsNullOrEmpty(theEntity.USER_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_USER_ID", theEntity.USER_ID));

            if (!string.IsNullOrEmpty(theEntity.UNIQUE_TOKEN))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_UNIQUE_TOKEN", theEntity.UNIQUE_TOKEN));

            if (!string.IsNullOrEmpty(theEntity.INVOICE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_INVOICE_ID", theEntity.INVOICE_ID));


            cmdParams.Add(DataAccessFactory.CreateDataParameter("Result", ""));
         
	
            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateInsertParameters(EntityBase anEntity)
        {
            CAMP_DETAIL theEntity = (CAMP_DETAIL)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "i"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));

            if (!string.IsNullOrEmpty(theEntity.PATIENT_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PATIENT_ID", theEntity.PATIENT_ID));

            if (!string.IsNullOrEmpty(theEntity.AGE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE", theEntity.AGE));

            if (!string.IsNullOrEmpty(theEntity.AGE_TYPE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE_TYPE", theEntity.AGE_TYPE));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));

            if (!string.IsNullOrEmpty(theEntity.TICKET_TIME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TICKET_TIME", theEntity.TICKET_TIME));

            if (!string.IsNullOrEmpty(theEntity.PAY_AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PAY_AMOUNT", theEntity.PAY_AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.CANCEL_STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CANCEL_STATUS", theEntity.CANCEL_STATUS));

            if (!string.IsNullOrEmpty(theEntity.TOKEN_NUMBER))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TOKEN_NUMBER", theEntity.TOKEN_NUMBER));

            if (!string.IsNullOrEmpty(theEntity.USER_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_USER_ID", theEntity.USER_ID));

            if (!string.IsNullOrEmpty(theEntity.UNIQUE_TOKEN))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_UNIQUE_TOKEN", theEntity.UNIQUE_TOKEN));

            if (!string.IsNullOrEmpty(theEntity.INVOICE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_INVOICE_ID", theEntity.INVOICE_ID));


            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateUpdateParameters(EntityBase anEntity)
        {
            CAMP_DETAIL theEntity = (CAMP_DETAIL)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "u"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));

            if (!string.IsNullOrEmpty(theEntity.PATIENT_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PATIENT_ID", theEntity.PATIENT_ID));

            if (!string.IsNullOrEmpty(theEntity.AGE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE", theEntity.AGE));

            if (!string.IsNullOrEmpty(theEntity.AGE_TYPE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE_TYPE", theEntity.AGE_TYPE));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));

            if (!string.IsNullOrEmpty(theEntity.TICKET_TIME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TICKET_TIME", theEntity.TICKET_TIME));

            if (!string.IsNullOrEmpty(theEntity.PAY_AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PAY_AMOUNT", theEntity.PAY_AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.CANCEL_STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CANCEL_STATUS", theEntity.CANCEL_STATUS));

            if (!string.IsNullOrEmpty(theEntity.TOKEN_NUMBER))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TOKEN_NUMBER", theEntity.TOKEN_NUMBER));

            if (!string.IsNullOrEmpty(theEntity.USER_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_USER_ID", theEntity.USER_ID));

            if (!string.IsNullOrEmpty(theEntity.UNIQUE_TOKEN))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_UNIQUE_TOKEN", theEntity.UNIQUE_TOKEN));

            if (!string.IsNullOrEmpty(theEntity.INVOICE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_INVOICE_ID", theEntity.INVOICE_ID));


            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateDeleteParameters(EntityBase anEntity)
        {
            CAMP_DETAIL theEntity = (CAMP_DETAIL)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "d"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));

            if (!string.IsNullOrEmpty(theEntity.PATIENT_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PATIENT_ID", theEntity.PATIENT_ID));

            if (!string.IsNullOrEmpty(theEntity.AGE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE", theEntity.AGE));

            if (!string.IsNullOrEmpty(theEntity.AGE_TYPE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AGE_TYPE", theEntity.AGE_TYPE));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));

            if (!string.IsNullOrEmpty(theEntity.TICKET_TIME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TICKET_TIME", theEntity.TICKET_TIME));

            if (!string.IsNullOrEmpty(theEntity.PAY_AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PAY_AMOUNT", theEntity.PAY_AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.CANCEL_STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CANCEL_STATUS", theEntity.CANCEL_STATUS));

            if (!string.IsNullOrEmpty(theEntity.TOKEN_NUMBER))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_TOKEN_NUMBER", theEntity.TOKEN_NUMBER));

            if (!string.IsNullOrEmpty(theEntity.USER_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_USER_ID", theEntity.USER_ID));

            if (!string.IsNullOrEmpty(theEntity.UNIQUE_TOKEN))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_UNIQUE_TOKEN", theEntity.UNIQUE_TOKEN));

            if (!string.IsNullOrEmpty(theEntity.INVOICE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_INVOICE_ID", theEntity.INVOICE_ID));


            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
		}
	
		#endregion
    }
}

	