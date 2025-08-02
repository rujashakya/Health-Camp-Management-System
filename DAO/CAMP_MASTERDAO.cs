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
    public class CAMP_MASTERDAO :DataAccess.Framework.AbstractDAO
    {
        #region Constructor
        public CAMP_MASTERDAO()
        {

        }
        #endregion

        #region Override Properties
        protected override string SelectCommand
        {
            get
            {
                return "PKJ_CAMP_SELECT.SELECT_CAMP_MASTER";
            }
        }

        protected override string InsertCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_MASTER";
            }
        }

        protected override string UpdateCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_MASTER";
            }
        }

        protected override string DeleteCommand
        {
            get
            {
                return "PKJ_CAMP_MODIFY.MODIFY_CAMP_MASTER";
            }
        }
        #endregion
	
		#region Overridden Methods
		
        protected override EntityBase CreateAndBuildEntity(DataHelper.Framework.SafeDataReader dr)
        {
            CAMP_MASTER theEntity = new CAMP_MASTER();

            theEntity.PK_ID = !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty;

            theEntity.CAMP_NAME = !dr.IsDBNull(1) ? dr.GetValue(1).ToString() : string.Empty;
	
			theEntity.CAMP_DAY = !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty;
	
			theEntity.CAMP_MONTH = !dr.IsDBNull(3) ? dr.GetValue(3).ToString() : string.Empty;

            theEntity.CAMP_YEAR = !dr.IsDBNull(4) ? dr.GetValue(4).ToString() : string.Empty;

            theEntity.CAMP_FISCAL_YEAR = !dr.IsDBNull(5) ? dr.GetValue(5).ToString() : string.Empty;

            theEntity.CAMP_DATE = !dr.IsDBNull(6) ? dr.GetValue(6).ToString() : string.Empty;


            return theEntity;
		}
	
		protected override IDbDataParameter[] CreateSelectParameters(EntityBase anEntity)
        {
            CAMP_MASTER theEntity = (CAMP_MASTER)anEntity;
			List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
	
			if(!string.IsNullOrEmpty(theEntity.PK_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));
	
			if(!string.IsNullOrEmpty(theEntity.CAMP_NAME))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_NAME", theEntity.CAMP_NAME));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DAY))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DAY", theEntity.CAMP_DAY));

            if (!string.IsNullOrEmpty(theEntity.CAMP_MONTH))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_MONTH", theEntity.CAMP_MONTH));

            if (!string.IsNullOrEmpty(theEntity.CAMP_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_YEAR", theEntity.CAMP_YEAR));

            if(!string.IsNullOrEmpty(theEntity.CAMP_FISCAL_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_FISCAL_YEAR", theEntity.CAMP_FISCAL_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DATE", theEntity.CAMP_DATE));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("Result", ""));
	
            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateInsertParameters(EntityBase anEntity)
        {
            CAMP_MASTER theEntity = (CAMP_MASTER)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "i"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_NAME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_NAME", theEntity.CAMP_NAME));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DAY))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DAY", theEntity.CAMP_DAY));

            if (!string.IsNullOrEmpty(theEntity.CAMP_MONTH))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_MONTH", theEntity.CAMP_MONTH));

            if (!string.IsNullOrEmpty(theEntity.CAMP_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_YEAR", theEntity.CAMP_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_FISCAL_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_FISCAL_YEAR", theEntity.CAMP_FISCAL_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DATE", theEntity.CAMP_DATE));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateUpdateParameters(EntityBase anEntity)
        {
            CAMP_MASTER theEntity = (CAMP_MASTER)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "u"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_NAME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_NAME", theEntity.CAMP_NAME));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DAY))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DAY", theEntity.CAMP_DAY));

            if (!string.IsNullOrEmpty(theEntity.CAMP_MONTH))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_MONTH", theEntity.CAMP_MONTH));

            if (!string.IsNullOrEmpty(theEntity.CAMP_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_YEAR", theEntity.CAMP_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_FISCAL_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_FISCAL_YEAR", theEntity.CAMP_FISCAL_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DATE", theEntity.CAMP_DATE));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));


            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateDeleteParameters(EntityBase anEntity)
        {
            CAMP_MASTER theEntity = (CAMP_MASTER)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode", "d"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.CAMP_NAME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_NAME", theEntity.CAMP_NAME));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DAY))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DAY", theEntity.CAMP_DAY));

            if (!string.IsNullOrEmpty(theEntity.CAMP_MONTH))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_MONTH", theEntity.CAMP_MONTH));

            if (!string.IsNullOrEmpty(theEntity.CAMP_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_YEAR", theEntity.CAMP_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_FISCAL_YEAR))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_FISCAL_YEAR", theEntity.CAMP_FISCAL_YEAR));

            if (!string.IsNullOrEmpty(theEntity.CAMP_DATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_CAMP_DATE", theEntity.CAMP_DATE));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));

            return cmdParams.ToArray();
		}
	
		#endregion
    }
}

	