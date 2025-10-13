using System;
using System.Data;
using DLVDProject;
using DVLD_DataAccessLayer;

namespace DVLDBusinessLayer
{
    public class clsApplications
    {
        public enum enMode { Add, Update };
        public enMode Mode;

        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };

        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };
        // Properties
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
            public clsApplicationTypes ApplicationTypeInfo;
        public int ApplicationTypeID { get; set; }
        public enApplicationStatus ApplicationStatus { get; set; }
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
            //ApplicationStatus = -1;
            LastStatusDate = DateTime.Now;
            this.ApplicationStatus = enApplicationStatus.New;
            PaidFees = 0;
            CreatedByUserID = -1;
            Mode = enMode.Add;
        }

        // Parameterized Constructor
        public clsApplications(int applicationID, int applicantPersonID, DateTime applicationDate,
            int applicationTypeID, enApplicationStatus applicationStatus, DateTime lastStatusDate,
            int paidFees, int createdByUserID)
        {
            ApplicationID = applicationID;
            ApplicantPersonID = applicantPersonID;
            ApplicationDate = applicationDate;
            ApplicationTypeID = applicationTypeID;
            this.ApplicationTypeInfo = clsApplicationTypes.Find(ApplicationTypeID);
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
                (int)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID
            );

            return ApplicationID != -1;
        }

        // Update
        private bool _UpdateApplication()
        {
            return clsApplicationsData.UpdateApplication(
                ApplicationID, ApplicantPersonID, ApplicationDate,
                ApplicationTypeID, (int)ApplicationStatus, LastStatusDate,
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
                    applicationTypeID,(enApplicationStatus) applicationStatus, lastStatusDate, paidFees, createdByUserID);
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
                    applicationTypeID,(enApplicationStatus) applicationStatus, lastStatusDate, paidFees, createdByUserID);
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

        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return clsApplicationsData.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return DoesPersonHaveActiveApplication(this.ApplicantPersonID, ApplicationTypeID);
        }

        public static int GetActiveApplicationID(int PersonID, clsApplications.enApplicationType ApplicationTypeID)
        {
            return clsApplicationsData.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }
        public int GetActiveApplicationID()
        {
            return clsApplicationsData.GetActiveApplicationID(this.ApplicantPersonID, (int)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplications.enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationsData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }

        public int GetActiveApplicationID(clsApplications.enApplicationType ApplicationTypeID)
        {
            return GetActiveApplicationID(this.ApplicantPersonID, ApplicationTypeID);
        }
    }
}
