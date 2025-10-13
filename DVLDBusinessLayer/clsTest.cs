using DLVDProject;
using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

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
        clsTestAppointments TestAppointentsInfo { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        // Constructors
        public clsTest()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = string.Empty;
            TestAppointentsInfo = new clsTestAppointments();
            this.CreatedByUserID = -1;
            Mode = enMode.Add;
        }

        public clsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            this.TestID = testID;
            this.TestAppointmentID = testAppointmentID;
            this.TestResult = testResult;
            this.Notes = notes;
            TestAppointentsInfo = clsTestAppointments.Find(testAppointmentID);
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

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return clsTestData.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public static clsTest FindLastTestPerPersonAndLicenseClass
            (int PersonID, int LicenseClassID, clsTestTypes.enTestType TestTypeID)
        {
            int TestID = -1;
            int TestAppointmentID = -1;
            bool TestResult = false; string Notes = ""; int CreatedByUserID = -1;

            if (clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass
                (PersonID, LicenseClassID, (int)TestTypeID, ref TestID,
            ref TestAppointmentID, ref TestResult,
            ref Notes, ref CreatedByUserID))

                return new clsTest(TestID,
                        TestAppointmentID, TestResult,
                        Notes, CreatedByUserID);
            else
                return null;

        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            //if total passed test less than 3 it will return false otherwise will return true
            return GetPassedTestCount(LocalDrivingLicenseApplicationID) == 3;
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
