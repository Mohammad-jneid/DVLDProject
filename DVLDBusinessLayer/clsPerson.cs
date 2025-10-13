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
    public class clsPerson
    {
        // Auto-implemented Properties
        public enum enMode { Add, Update };
        public enMode Mode;
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public short Gendor { get; set; }
        public string Address { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
        public clsCountries countireinfo { get; set; }

        // Constructors
        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = string.Empty;
            this.SecondName = string.Empty;
            this.ThirdName = string.Empty;
            this.NationalNo = string.Empty;
            this.LastName = string.Empty;
            this.DateOfBirth = DateTime.Now;
            this.Address = string.Empty;
            this.Phone = 0;
            this.Email = string.Empty;
            NationalityCountryID = -1;
            this.ImagePath = string.Empty;
            Mode = enMode.Add;
        }
        public clsPerson(int personID, string firstName, string secondName, string thirdName,
                   string nationalNo, string lastName, DateTime dateOfBirth, short gendor,
                   string address, string email, int phone, int nationalityCountryID, string imagePath)
        {
            this.PersonID = personID;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.NationalNo = nationalNo;
            this.LastName = lastName;
            this.DateOfBirth = dateOfBirth;
            this.Gendor = gendor;
            this.Address = address;
            this.Phone = phone;
            this.Email = email;
            this.NationalityCountryID = nationalityCountryID;
            this.ImagePath = imagePath;
            this.Mode = enMode.Update;
            this.countireinfo = clsCountries.Find(nationalityCountryID);
        }

        public static DataTable GetData()
        {
            return clsPersonData.GetData();
        }

        public static int GetCount()
        {
            return clsPersonData.GetCount();
        }
        private bool _AddNewPerson()
        {
            PersonID = clsPersonData.AddNewPerson(this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.NationalNo, this.DateOfBirth,
                this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return PersonID != -1;
        }

        private bool _UpdatePersonInfo()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                                              this.NationalNo, this.DateOfBirth, this.Gendor, this.Address, this.Phone,
                                              this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public static clsPerson Find(int PersonID)
        {
            string firstName = ""; string secondName = ""; string thirdName = "";
            string nationalNo = ""; string lastName = ""; DateTime dateOfBirth = DateTime.Now; short gendor = 0;
            string address = ""; string email = ""; int phone = 0; int nationalityCountryID = 0; string imagePath = "";
            if (clsPersonData.GetPersonById(PersonID, ref firstName, ref secondName, ref thirdName,
                   ref nationalNo, ref lastName, ref dateOfBirth, ref gendor,
                   ref address, ref email, ref phone, ref nationalityCountryID, ref imagePath))
            {
                return new clsPerson(PersonID, firstName, secondName, thirdName, nationalNo, lastName, dateOfBirth, gendor
                    , address, email, phone, nationalityCountryID, imagePath);
            }
            return null;

        }

        public static clsPerson Find(string NationalNO)
        {
            string firstName = ""; string secondName = ""; string thirdName = "";
            int PersonID = -1; string lastName = ""; DateTime dateOfBirth = DateTime.Now; short gendor = 0;
            string address = ""; string email = ""; int phone = 0; int nationalityCountryID = 0; string imagePath = "";
            if (clsPersonData.GetPersonByNationalNo(ref PersonID, ref firstName, ref secondName, ref thirdName,
                   NationalNO, ref lastName, ref dateOfBirth, ref gendor,
                   ref address, ref email, ref phone, ref nationalityCountryID, ref imagePath))
            {
                return new clsPerson(PersonID, firstName, secondName, thirdName, NationalNO, lastName, dateOfBirth, gendor
                    , address, email, phone, nationalityCountryID, imagePath);
            }
            return null;

        }
        public static bool IsPersonExist(string NationalNO)
        {
            return clsPersonData.IsPersonExist(NationalNO);

        }
        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);

        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }
        virtual public bool Save()
        {
            if (true)//Validate())
            {
                switch (Mode)
                {
                    case enMode.Add:
                        if (_AddNewPerson()) { 
                        
                        Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    case enMode.Update:
                        return _UpdatePersonInfo();
                }
                return false;
            }
            else return false;
        }
    }
}
 