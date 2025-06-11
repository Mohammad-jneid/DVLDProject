using System;
using System.Data;
using DVLD_DataAccessLayer;

namespace DVLDBusinessLayer
{
    public class LocalDrivingLicenseApplications
    {
        public enum enMode { Add, Update };
        public enMode Mode;

        // Properties
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        // Default Constructor
        public LocalDrivingLicenseApplications()
        {
            LocalDrivingLicenseApplicationID = -1;
            ApplicationID = -1;
            LicenseClassID = -1;
            Mode = enMode.Add;
        }

        // Parameterized Constructor
        public LocalDrivingLicenseApplications(int localAppID, int applicationID, int licenseClassID)
        {
            LocalDrivingLicenseApplicationID = localAppID;
            ApplicationID = applicationID;
            LicenseClassID = licenseClassID;
            Mode = enMode.Update;
        }

        // Add New
        private bool _AddNew()
        {
            LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsData.AddNew(
                ApplicationID, LicenseClassID
            );

            return LocalDrivingLicenseApplicationID != -1;
        }

        // Update
        private bool _Update()
        {
            return clsLocalDrivingLicenseApplicationsData.Update(
                LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID
            );
        }

        // Save
        public bool Save()
        {
            if (Mode == enMode.Add)
            {
                if (_AddNew())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;
            }
            else
            {
                return _Update();
            }
        }

        // Delete
        public static bool Delete(int localDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.Delete(localDrivingLicenseApplicationID);
        }

        // Find by ID
        public static LocalDrivingLicenseApplications Find(int localDrivingLicenseApplicationID)
        {
            int applicationID = -1;
            int licenseClassID = -1;

            if (clsLocalDrivingLicenseApplicationsData.GetByID(localDrivingLicenseApplicationID, ref applicationID, ref licenseClassID))
            {
                return new LocalDrivingLicenseApplications(localDrivingLicenseApplicationID, applicationID, licenseClassID);
            }

            return null;
        }

        public static LocalDrivingLicenseApplications FindByAppID(int applicationID)
        {
            int localDrivingLicenseApplicationID = -1;
            int licenseClassID = -1;

            if (clsLocalDrivingLicenseApplicationsData.GetByAppIDGetByID(ref localDrivingLicenseApplicationID,  applicationID, ref licenseClassID))
            {
                return new LocalDrivingLicenseApplications(localDrivingLicenseApplicationID, applicationID, licenseClassID);
            } 

            return null;
        }

        // Get All
        public static DataTable GetAll()
        {
            return clsLocalDrivingLicenseApplicationsData.GetAll();
        }

        // Check Existence
        public static bool Exists(int localDrivingLicenseApplicationID)
        {
            int applicationID = -1;
            int licenseClassID = -1;

            return clsLocalDrivingLicenseApplicationsData.GetByID(localDrivingLicenseApplicationID, ref applicationID, ref licenseClassID);
        }

        // Count
        public static int GetCount()
        {
            return clsLocalDrivingLicenseApplicationsData.GetCount();
        }
    }
}
