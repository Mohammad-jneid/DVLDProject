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
    public class clsLocalDrivingLicenseApplications_View
    {
        // Auto-implemented Properties
        public enum enMode { Add, Update };
        public enMode Mode;
        public int LocalDrivingLicenseApplicationID { get; set; }
        public string ClassName { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int PassedTestCount { get; set; }
        public string Status { get; set; }

        // Constructors
        public clsLocalDrivingLicenseApplications_View()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.ClassName = string.Empty;
            this.NationalNo = string.Empty;
            this.FullName = string.Empty;
            this.ApplicationDate = DateTime.Now;
            this.PassedTestCount = 0;
            this.Status = string.Empty;
            Mode = enMode.Add;
        }

        public clsLocalDrivingLicenseApplications_View(int localDrivingLicenseApplicationID, string className, string nationalNo,
            string fullName, DateTime applicationDate, int passedTestCount, string status)
        {
            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.ClassName = className;
            this.NationalNo = nationalNo;
            this.FullName = fullName;
            this.ApplicationDate = applicationDate;
            this.PassedTestCount = passedTestCount;
            this.Status = status;
            this.Mode = enMode.Update;
        }

        public static DataTable GetData()
        {
            return clsLocalDrivingLicenseApplications_ViewData.GetData();
        }

        public static int GetCount()
        {
            return clsLocalDrivingLicenseApplications_ViewData.GetCount();
        }

        private bool _AddNewLocalDrivingLicenseApplication_View()
        {
            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplications_ViewData.AddNewLocalDrivingLicenseApplication_View(
                this.ClassName, this.NationalNo, this.FullName, this.ApplicationDate, this.PassedTestCount, this.Status);

            return this.LocalDrivingLicenseApplicationID != -1;
        }

        private bool _UpdateLocalDrivingLicenseApplication_View()
        {
            return clsLocalDrivingLicenseApplications_ViewData.UpdateLocalDrivingLicenseApplication_View(
                this.LocalDrivingLicenseApplicationID, this.ClassName, this.NationalNo, this.FullName,
                this.ApplicationDate, this.PassedTestCount, this.Status);
        }

        public static clsLocalDrivingLicenseApplications_View Find(int localDrivingLicenseApplicationID)
        {
            string className = "", nationalNo = "", fullName = "", status = "";
            DateTime applicationDate = DateTime.Now;
            int passedTestCount = 0;

            if (clsLocalDrivingLicenseApplications_ViewData.GetLocalDrivingLicenseApplication_ViewById(
                localDrivingLicenseApplicationID, ref className, ref nationalNo, ref fullName,
                ref applicationDate, ref passedTestCount, ref status))
            {
                return new clsLocalDrivingLicenseApplications_View(
                    localDrivingLicenseApplicationID, className, nationalNo, fullName,
                    applicationDate, passedTestCount, status);
            }
            return null;
        }

        public static clsLocalDrivingLicenseApplications_View Find(string nationalNo)
        {
            string className = "", fullName = "", status = "";
            DateTime applicationDate = DateTime.Now;
            int passedTestCount = 0, localDrivingLicenseApplicationID = -1;

            if (clsLocalDrivingLicenseApplications_ViewData.GetLocalDrivingLicenseApplication_ViewByNationalNo(
                ref localDrivingLicenseApplicationID, ref className, nationalNo, ref fullName,
                ref applicationDate, ref passedTestCount, ref status))
            {
                return new clsLocalDrivingLicenseApplications_View(
                    localDrivingLicenseApplicationID, className, nationalNo, fullName,
                    applicationDate, passedTestCount, status);
            }
            return null;
        }

        public static bool IsLocalDrivingLicenseApplication_ViewExist(int localDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplications_ViewData.IsLocalDrivingLicenseApplication_ViewExist(localDrivingLicenseApplicationID);
        }

        public static bool IsLocalDrivingLicenseApplication_ViewExist(string nationalNo)
        {
            return clsLocalDrivingLicenseApplications_ViewData.IsLocalDrivingLicenseApplication_ViewExist(nationalNo);
        }

        public static bool DeleteLocalDrivingLicenseApplication_View(int localDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplications_ViewData.DeleteLocalDrivingLicenseApplication_View(localDrivingLicenseApplicationID);
        }

        virtual public bool Save()
        {
            if (true) // Validate()
            {
                switch (Mode)
                {
                    case enMode.Add:
                        if (_AddNewLocalDrivingLicenseApplication_View())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    case enMode.Update:
                        return _UpdateLocalDrivingLicenseApplication_View();
                }
                return false;
            }
            else
                return false;
        }
    }
}