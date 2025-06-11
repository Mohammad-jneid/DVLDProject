using System;
using System.Data;
using DVLD_DataAccessLayer;

namespace DVLDBusinessLayer
{
    public class clsApplications
    {
        public enum enMode { Add, Update };
        public enMode Mode;

        // Properties
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public int ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public int PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        // Default Constructor
        public clsApplications()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1;
            ApplicationDate = DateTime.Now;
            ApplicationTypeID = -1;
            ApplicationStatus = -1;
            LastStatusDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            Mode = enMode.Add;
        }

        // Parameterized Constructor
        public clsApplications(int applicationID, int applicantPersonID, DateTime applicationDate,
            int applicationTypeID, int applicationStatus, DateTime lastStatusDate,
            int paidFees, int createdByUserID)
        {
            ApplicationID = applicationID;
            ApplicantPersonID = applicantPersonID;
            ApplicationDate = applicationDate;
            ApplicationTypeID = applicationTypeID;
            ApplicationStatus = applicationStatus;
            LastStatusDate = lastStatusDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            Mode = enMode.Update;
        }

        // Add New
        private bool _AddNewApplication()
        {
            ApplicationID = clsApplicationsData.AddNewApplication(
                ApplicantPersonID, ApplicationDate, ApplicationTypeID,
                ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID
            );

            return ApplicationID != -1;
        }

        // Update
        private bool _UpdateApplication()
        {
            return clsApplicationsData.UpdateApplication(
                ApplicationID, ApplicantPersonID, ApplicationDate,
                ApplicationTypeID, ApplicationStatus, LastStatusDate,
                PaidFees, CreatedByUserID
            );
        }

        // Save
        public bool Save()
        {
            if (Mode == enMode.Add)
            {
                if (_AddNewApplication())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;
            }
            else
            {
                return _UpdateApplication();
            }
        }

        // Delete
        public static bool DeleteApplication(int applicationID)
        {
            return clsApplicationsData.DeleteApplication(applicationID);
        }

        // Find by ID
        public static clsApplications Find(int applicationID)
        {
            int applicantPersonID = -1;
            DateTime applicationDate = DateTime.Now;
            int applicationTypeID = -1;
            int applicationStatus = -1;
            DateTime lastStatusDate = DateTime.Now;
            int paidFees = 0;
            int createdByUserID = -1;

            if (clsApplicationsData.GetApplicationByID(applicationID, ref applicantPersonID, ref applicationDate,
                ref applicationTypeID, ref applicationStatus, ref lastStatusDate, ref paidFees, ref createdByUserID))
            {
                return new clsApplications(applicationID, applicantPersonID, applicationDate,
                    applicationTypeID, applicationStatus, lastStatusDate, paidFees, createdByUserID);
            }

            return null;
        }

        public static clsApplications Find(int applicantPersonID, int applicationTypeID)
        {
            int applicationID = -1;
            //int applicantPersonID =-1;
            DateTime applicationDate = DateTime.Now;
           // int applicationTypeID = -1;
            int applicationStatus = -1;
            DateTime lastStatusDate = DateTime.Now;
            int paidFees = 0;
            int createdByUserID = -1;

            if (clsApplicationsData.GetApplicationByPersonIDAndAppTypeID(ref applicationID, applicantPersonID, 
                ref applicationDate, applicationTypeID, ref applicationStatus,
                ref lastStatusDate, ref paidFees, ref createdByUserID))
            {
                return new clsApplications(applicationID, applicantPersonID, applicationDate,
                    applicationTypeID, applicationStatus, lastStatusDate, paidFees, createdByUserID);
            }

            return null;
        }


        // Get All Applications
        public static DataTable GetAllApplications()
        {
            return clsApplicationsData.GetAllApplications();
        }

        // Check Existence
        public static bool IsApplicationExist(int applicationID)
        {
            int applicantPersonID = -1;
            DateTime applicationDate = DateTime.MinValue;
            int applicationTypeID = -1;
            int applicationStatus = -1;
            DateTime lastStatusDate = DateTime.MinValue;
            int paidFees = 0;
            int createdByUserID = -1;

            return clsApplicationsData.GetApplicationByID(
                applicationID,
                ref applicantPersonID,
                ref applicationDate,
                ref applicationTypeID,
                ref applicationStatus,
                ref lastStatusDate,
                ref paidFees,
                ref createdByUserID
            );
        }

        // Count
        public static int GetCount()
        {
            return clsApplicationsData.GetApplicationsCount();
        }
    }
}
