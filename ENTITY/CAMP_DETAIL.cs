using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class CAMP_DETAIL : Entity.Framework.EntityBase
    {
        private string _pK_ID;
        private string _cAMP_ID;
        private string _pATIENT_ID;
        private string _aGE;
        private string _aGE_TYPE;
        private string _dOCTOR_ID;
        private string _tICKET_TIME;
        private string _pAY_AMOUNT;
        private string _cANCEL_STATUS;
        private string _tOKEN_NUMBER;
        private string _uSER_ID;
        private string _uNIQUE_TOKEN;
        private string _iNVOICE_ID;

        public string PK_ID
        {
            get { return _pK_ID; }
            set { _pK_ID = value; }
        }

        public string CAMP_ID
        {
            get { return _cAMP_ID; }
            set { _cAMP_ID = value; }
        }

        public string PATIENT_ID
        {
            get { return _pATIENT_ID; }
            set { _pATIENT_ID = value; }
        }

        public string AGE
        {
            get { return _aGE; }
            set { _aGE = value; }
        }

        public string AGE_TYPE
        {
            get { return _aGE_TYPE; }
            set { _aGE_TYPE = value; }
        }

        public string DOCTOR_ID
        {
            get { return _dOCTOR_ID; }
            set { _dOCTOR_ID = value; }
        }

        public string TICKET_TIME
        {
            get { return _tICKET_TIME; }
            set { _tICKET_TIME = value; }
        }

        public string PAY_AMOUNT
        {
            get { return _pAY_AMOUNT; }
            set { _pAY_AMOUNT = value; }
        }

        public string CANCEL_STATUS
        {
            get { return _cANCEL_STATUS; }
            set { _cANCEL_STATUS = value; }
        }

        public string TOKEN_NUMBER
        {
            get { return _tOKEN_NUMBER; }
            set { _tOKEN_NUMBER = value; }
        }

        public string USER_ID
        {
            get { return _uSER_ID; }
            set { _uSER_ID = value; }
        }

        public string UNIQUE_TOKEN
        {
            get { return _uNIQUE_TOKEN; }
            set { _uNIQUE_TOKEN = value; }
        }

        public string INVOICE_ID
        {
            get { return _iNVOICE_ID; }
            set { _iNVOICE_ID = value; }
        }

        #region Methods

        public CAMP_DETAIL()
            : base(string.Empty)
        {
        }
        #endregion
    }
}
