namespace MedVault.Shared.Constants
{
    public static class MessageConstants
    {
        #region Common
        public const string InternalServerError = "Internal Server Error";
        public const string NotFound = "Data Not Found";
        public const string BadRequest = "Invalid Request";
        public const string Ok = "Operation Success";
        #endregion

        #region Patient
        public const string PatientExists = "Patient with the same Email Id already exists";
        public const string CreationError = "Error while registering a new patient";
        public const string PatientAdded = "Patient registered successfully";
        #endregion

        #region Doctor
        public const string DoctorExists = "Doctor with the same Email Id already exists";
        public const string DoctorCreationError = "Error while registering a new doctor";
        public const string DoctorAdded = "Doctor registered successfully";
        #endregion

        #region user
        public const string UserNotFound = "User Not Found.Invalid Credentials";
        public const string LoginSuccess = "Logged in successfully";
        #endregion
    }
}
