using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLDBusinessLayer
{
    public class clsTest
    {
        // Enum for Mode
        public enum enMode { Add, Update };
        public enMode Mode;

        // Properties
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        // Constructors
        public clsTest()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = string.Empty;
            this.CreatedByUserID = -1;
            Mode = enMode.Add;
        }

        public clsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            this.TestID = testID;
            this.TestAppointmentID = testAppointmentID;
            this.TestResult = testResult;
            this.Notes = notes;
            this.CreatedByUserID = createdByUserID;
            this.Mode = enMode.Update;
        }

        // Data Access Methods
        public static DataTable GetData()
        {
            return clsTestData.GetData();
        }

        public static int GetCount()
        {
            return clsTestData.GetCount();
        }

        private bool _AddNewTest()
        {
            TestID = clsTestData.AddNewTest(
                this.TestAppointmentID,
                this.TestResult,
                this.Notes,
                this.CreatedByUserID
            );
            return TestID != -1;
        }

        private bool _UpdateTestInfo()
        {
            return clsTestData.UpdateTest(
                this.TestID,
                this.TestAppointmentID,
                this.TestResult,
                this.Notes,
                this.CreatedByUserID
            );
        }

        public static clsTest Find(int TestID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = string.Empty;
            int createdByUserID = -1;

            if (clsTestData.GetTestById(TestID,
                ref testAppointmentID, ref testResult, ref notes, ref createdByUserID))
            {
                return new clsTest(TestID, testAppointmentID, testResult, notes, createdByUserID);
            }
            return null;
        }

        public static bool IsTestExist(int TestID)
        {
            return clsTestData.IsTestExist(TestID);
        }

        public static bool DeleteTest(int TestID)
        {
            return clsTestData.DeleteTest(TestID);
        }

        virtual public bool Save()
        {
            if (true) // Optionally add validation
            {
                switch (Mode)
                {
                    case enMode.Add:
                        if (_AddNewTest())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    case enMode.Update:
                        return _UpdateTestInfo();
                }
                return false;
            }
            else return false;
        }
    }
}
