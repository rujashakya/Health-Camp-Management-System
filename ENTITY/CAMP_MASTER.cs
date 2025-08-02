using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class CAMP_MASTER : Entity.Framework.EntityBase
    {
        private string _pK_ID;
        private string _cAMP_NAME;
        private string _cAMP_DAY;
        private string _cAMP_MONTH;
        private string _cAMP_YEAR;
        private string _cAMP_FISCAL_YEAR;
        private string _cAMP_DATE;

        public string PK_ID
        {
            get
            {
                return _pK_ID;
            }

            set
            {
                _pK_ID = value;
            }
        }

        public string CAMP_NAME
        {
            get
            {
                return _cAMP_NAME;
            }

            set
            {
                _cAMP_NAME = value;
            }
        }

        public string CAMP_DAY
        {
            get
            {
                return _cAMP_DAY;
            }

            set
            {
                _cAMP_DAY = value;
            }
        }

        public string CAMP_MONTH
        {
            get
            {
                return _cAMP_MONTH;
            }

            set
            {
                _cAMP_MONTH = value;
            }
        }

        public string CAMP_YEAR
        {
            get
            {
                return _cAMP_YEAR;
            }

            set
            {
                _cAMP_YEAR = value;
            }
        }

        public string CAMP_FISCAL_YEAR
        {
            get
            {
                return _cAMP_FISCAL_YEAR;
            }

            set
            {
                _cAMP_FISCAL_YEAR = value;
            }
        }


        public string CAMP_DATE
        {
            get
            {
                return _cAMP_DATE;
            }

            set
            {
                _cAMP_DATE = value;
            }
        }

        #region Methods

        public CAMP_MASTER()
            : base(string.Empty)
        {
        }
        #endregion
    }
}
