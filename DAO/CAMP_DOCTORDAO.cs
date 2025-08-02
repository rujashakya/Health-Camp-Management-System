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
    public class CAMP_DOCTORDAO :DataAccess.Framework.AbstractDAO
    {
        #region Constructor
        public CAMP_DOCTORDAO()
        {

        }
        #endregion

        #region Override Properties
        protected override string SelectCommand
        {
            get
            {
                return "PKJ_CAMP_SELECT.SELECT_CAMP_DOCTOR";
            }
        }

        protected override string InsertCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_DOCTOR";
            }
        }

        protected override string UpdateCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_DOCTOR";
            }
        }

        protected override string DeleteCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_DOCTOR";
            }
        }
        #endregion
	
		#region Overridden Methods
		
        protected override EntityBase CreateAndBuildEntity(DataHelper.Framework.SafeDataReader dr)
        {
            CAMP_DOCTOR theEntity = new CAMP_DOCTOR();

            theEntity.PK_ID = !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty;

            theEntity.CAMP_ID = !dr.IsDBNull(1) ? dr.GetValue(1).ToString() : string.Empty;
	
			theEntity.DOCTOR_ID = !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty;	
	
			theEntity.AMOUNT = !dr.IsDBNull(3) ? dr.GetValue(3).ToString() : string.Empty;

            theEntity.STATUS = !dr.IsDBNull(4) ? dr.GetValue(4).ToString() : string.Empty;

            return  theEntity;
		}
	
		protected override IDbDataParameter[] CreateSelectParameters(EntityBase anEntity)
        {
            CAMP_DOCTOR theEntity = (CAMP_DOCTOR)anEntity;
			List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));
	
			if(!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));
			

            if (!string.IsNullOrEmpty(theEntity.AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AMOUNT", theEntity.AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS",theEntity.STATUS));
	
            cmdParams.Add(DataAccessFactory.CreateDataParameter("Result", ""));
         
	
            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateInsertParameters(EntityBase anEntity)
        {
            CAMP_DOCTOR theEntity = (CAMP_DOCTOR)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "i"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));


            if (!string.IsNullOrEmpty(theEntity.AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AMOUNT", theEntity.AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateUpdateParameters(EntityBase anEntity)
        {
            CAMP_DOCTOR theEntity = (CAMP_DOCTOR)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "u"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));


            if (!string.IsNullOrEmpty(theEntity.AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AMOUNT", theEntity.AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateDeleteParameters(EntityBase anEntity)
        {
            CAMP_DOCTOR theEntity = (CAMP_DOCTOR)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "d"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_ID", theEntity.CAMP_ID));

            if (!string.IsNullOrEmpty(theEntity.DOCTOR_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DOCTOR_ID", theEntity.DOCTOR_ID));


            if (!string.IsNullOrEmpty(theEntity.AMOUNT))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_AMOUNT", theEntity.AMOUNT));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
		}
	
		#endregion
    }
}

	