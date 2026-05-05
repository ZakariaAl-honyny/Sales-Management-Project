using SalesManagement.DataAccess;
using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SalesManagement.Busniess
{

    /// <summary>
    /// This class represents person information.
    /// </summary>
    public class clsPerson
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enGender { Male = 0, Female = 1 };
        public enGender Gender { set; get; }

        public int PersonID { set; get; }

        public string NationalNo { set; get; }

        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public DateTime DateOfBirth { set; get; }

        public string Address { set; get; }

        public string Phone { set; get; }


        private string _ImagePath;

        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }

        public clsPerson()

        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gender = clsPerson.enGender.Male;
            this.Address = "";
            this.Phone = "";
            this.ImagePath = "";

            Mode = enMode.AddNew;

        }

        private clsPerson(int PersonID, string NationalNo, string FirstName,string LastName,
            DateTime DateOfBirth, enGender Gendor, string Address,
            string Phone, string ImagePath)

        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.ImagePath = ImagePath;

            Mode = enMode.Update;

        }

        /// <summary>
        /// Add new Person and returns the result.
        /// </summary>
        /// <returns>If person added successfully return <see langword="true"/>, otherwise <see langword="false"/>.</returns>
        private bool _AddNewPerson()
        {
            //call DataAccess Layer 

            this.PersonID = clsPersonData.AddNewPerson(this.NationalNo, this.FirstName, this.LastName,
                this.DateOfBirth, (byte) this.Gender, this.Address, this.Phone, this.ImagePath);

            return (this.PersonID != -1);
        }

        /// <summary>
        /// Update Person info and returns the result.
        /// </summary>
        /// <returns>If person updated successfully return <see langword="true"/>, otherwise <see langword="false"/>.</returns>
        private bool _UpdatePerson()
        {
            //call DataAccess Layer 

            return clsPersonData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName,this.LastName,
                this.DateOfBirth, (byte) this.Gender, this.Address, this.Phone, this.ImagePath);

        }

        /// <summary>
        /// Find Person info by <paramref name="PersonID"/> and returns the result.
        /// </summary>
        /// <param name="PersonID">The person id for find person info.</param>
        /// <returns>If person find successfully return Person <seealso cref="object"/>, otherwise <see langword="null"/>.</returns>
        public static clsPerson Find(int PersonID)
        {

            string NationalNo = "", FirstName = "", LastName = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            byte Gendor = (byte)clsPerson.enGender.Male;

            if (clsPersonData.GetPersonInfoByID(PersonID, ref NationalNo, ref FirstName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref ImagePath))

                return new clsPerson(PersonID, NationalNo, FirstName, LastName, DateOfBirth, (clsPerson.enGender) Gendor, Address, Phone, ImagePath);
            else
                return null!;

        }

        /// <summary>
        /// Find Person info by <paramref name="NationalNo"/> and returns the result.
        /// </summary>
        /// <param name="NationalNo">The National No for find person info.</param>
        /// <returns>If person find successfully return Person <seealso cref="object"/>, otherwise <see langword="null"/>.</returns>
        public static clsPerson Find(string NationalNo)
        {

            int PersonID = -1;
            string FirstName = "", LastName = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            byte Gendor = (byte)clsPerson.enGender.Male;

            if (clsPersonData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref ImagePath))

                return new clsPerson(PersonID, NationalNo, FirstName, LastName, DateOfBirth, (clsPerson.enGender) Gendor, Address, Phone, ImagePath);
            else
                return null!;

        }

        /// <summary>
        /// If Mode add new so will add new person and returns the result, 
        /// if Mode update so will Save person changes and returns the result.
        /// </summary>
        /// <returns>If person save successfully into database return <see langword="true"/>, otherwise <see langword="false"/>.</returns>
        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePerson();

            }




            return false;
        }

        /// <summary>
        /// This function will get all persons from database. 
        /// </summary>
        /// <returns>All persons info into <seealso cref="DataView"/> class.</returns>
        public static async Task<DataView> GetAllPeople()
        {
            return await clsPersonData.GetAllPeopleAsync();
        }

        /// <summary>
        /// This function will delete person from database if <paramref name="PersonID"/> is exists and returns the result.
        /// </summary>
        /// <param name="PersonID">The Person ID for delete person info.</param>
        /// <returns>If person deleted successfully from database return <see langword="true"/>, otherwise <see langword="false"/>.</returns>
        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        /// <summary>
        /// This function will check if person exists into database by <paramref name="PersonID"/> and returns the result, 
        /// </summary>
        /// <param name="PersonID">The Person ID for check person is exists.</param>
        /// <returns>If person exists return <see langword="true"/>, otherwise <see langword="false"/>.</returns>
        public static bool isPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }

        /// <summary>
        /// This function will check if person exists in database by <paramref name="NationalNo"/> and returns the result, 
        /// </summary>
        /// <param name="NationalNo">The National No for check person is exists.</param>
        /// <returns>If person exists return <see langword="true"/>, otherwise <see langword="false"/>.</returns>
        public static bool isPersonExist(string NationalNo)
        {
            return clsPersonData.IsPersonExist(NationalNo);
        }

    }
}
