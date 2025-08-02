using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class CAMP_DOCTOR : Entity.Framework.EntityBase
    {
        private string _pK_ID;
        private string _cAMP_ID;
        private string _dOCTOR_ID;
        private string _aMOUNT;
        private string _sTATUS;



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

        public string DOCTOR_ID
        {
            get { return _dOCTOR_ID; }
            set { _dOCTOR_ID = value; }
        }


        public string AMOUNT
        {
            get { return _aMOUNT; }
            set { _aMOUNT = value; }
        }

        public string STATUS
        {
            get { return _sTATUS; }
            set { _sTATUS = value; }
        }

        #region Methods

        public CAMP_DOCTOR()
            : base(string.Empty)
        {
        }
        #endregion
    }
}
