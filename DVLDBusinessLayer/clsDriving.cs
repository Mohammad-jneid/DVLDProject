using DVLD_Buisness;
using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsDriving
    {
        // Enum for object mode (Add or Update)
        public enum enMode { Add, Update };
        public enMode Mode;

        // Properties
        public int DriverID { get; set; }
        public clsPerson PersonInfo = null;
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        // Default Constructor
        public clsDriving()
        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;
            Mode = enMode.Add;
        }

        // Parameterized Constructor
        public clsDriving(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            this.DriverID = driverID;
            this.PersonID = personID;
            this.CreatedByUserID = createdByUserID;
            this.CreatedDate = createdDate;
            Mode = enMode.Update;
            this.PersonInfo = clsPerson.Find(personID);
        }

        // Get all drivers
        public static DataTable GetData()
        {
            return clsDrivingData.GetData();
        }


        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetDriverLicenses(DriverID);
        }
        // Count of drivers
        public static int GetCount()
        {
            return clsDrivingData.GetCount();
        }

        // Insert new driver
        private bool _AddNewDriver()
        {
            DriverID = clsDrivingData.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);
            return DriverID != -1;
        }

        // Update driver info
        private bool _UpdateDriverInfo()
        {
            return clsDrivingData.UpdateDriver(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreatedDate);
        }

        // Find by DriverID

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicense.GetDriverInternationalLicenses(DriverID);
        }

        public static clsDriving FindByPersonID(int PersonID)
        {

            int DriverID = -1; int CreatedByUserID = -1; DateTime CreatedDate = DateTime.Now;

            if (clsDrivingData.GetDriverInfoByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))

                return new clsDriving(DriverID, PersonID, CreatedByUserID, CreatedDate);
            else
                return null;

        }

        public static clsDriving Find(int driverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (clsDrivingData.GetDriverById(driverID, ref personID, ref createdByUserID, ref createdDate))
            {
                return new clsDriving(driverID, personID, createdByUserID, createdDate);
            }
            return null;
        }

        // Check if driver exists
        public static bool IsDriverExist(int driverID)
        {
            return clsDrivingData.IsDriverExist(driverID);
        }

        // Delete driver
        public static bool DeleteDriver(int driverID)
        {
            return clsDrivingData.DeleteDriver(driverID);
        }

        // Save (Insert or Update)
        virtual public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddNewDriver())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateDriverInfo();
            }
            return false;
        }
    }
}

