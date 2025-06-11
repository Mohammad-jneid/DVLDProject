using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLDBusinessLayer
{
    public class clsTestAppointments
    {
        public enum enMode { Add, Update };
        public enMode Mode;

        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }

        // Default constructor
        public clsTestAppointments()
        {
            TestAppointmentID = -1;
            TestTypeID = -1;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            IsLocked = false;
            Mode = enMode.Add;
        }

        // Overloaded constructor
        public clsTestAppointments(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID,
                                   DateTime appointmentDate, decimal paidFees, int createdByUserID, bool isLocked)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            IsLocked = isLocked;
            Mode = enMode.Update;
        }

        public static DataTable GetData(int id)
        {
            return clsTestAppointmentsData.GetData(id);
        }

        public static DataTable GetData_View()
        {
            return clsTestAppointmentsData.GetData_View();
        }


        public static int GetCount()
        {
            return clsTestAppointmentsData.GetCount();
        }
       /* public static int GetCount()
        {
            return clsTestAppointmentsData.GetCount();
        }*/


        private bool _AddNewTestAppointment()
        {
            TestAppointmentID = clsTestAppointmentsData.AddNewTestAppointment(TestTypeID, LocalDrivingLicenseApplicationID,
                AppointmentDate, PaidFees, CreatedByUserID, IsLocked);

            return TestAppointmentID != -1;
        }

        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentsData.UpdateTestAppointment(TestAppointmentID, TestTypeID,
                LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked);
        }

        public static clsTestAppointments Find(int testAppointmentID)
        {
            int testTypeID = -1;
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;

            if (clsTestAppointmentsData.GetTestAppointmentByID(testAppointmentID, ref testTypeID,
                ref localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees,
                ref createdByUserID, ref isLocked))
            {
                return new clsTestAppointments(testAppointmentID, testTypeID, localDrivingLicenseApplicationID,
                    appointmentDate, paidFees, createdByUserID, isLocked);
            }

            return null;
        }
        public static clsTestAppointments FindByLDLAppID(int localDrivingLicenseApplicationID)
        {
            int testTypeID = -1;
            //int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;
            int testAppointmentID = -1;

            if (clsTestAppointmentsData.GetTestAppointmentByLDLAppID(ref testAppointmentID, ref testTypeID,
                 localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees,
                ref createdByUserID, ref isLocked))
            {
                return new clsTestAppointments(testAppointmentID, testTypeID, localDrivingLicenseApplicationID,
                    appointmentDate, paidFees, createdByUserID, isLocked);
            }

            return null;
        }

        public static bool DeleteTestAppointment(int testAppointmentID)
        {
            return clsTestAppointmentsData.DeleteTestAppointment(testAppointmentID);
        }

        public static bool IsTestAppointmentExist(int LDLAppID)
        {
            return clsTestAppointmentsData.IsTestAppointmentExist(LDLAppID);
        }

        public virtual bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddNewTestAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateTestAppointment();
            }
            return false;
        }
    }
}
