namespace School.Data.Constants
{
    public class Message
    {
        public const string SomethingWentWrong = "Something went wrong. Please refresh the page or try again later.";
        public const string Unauthorized = "Unauthorized Request.";
        public const string NoUserFound = "User does not found.";
        public const string InvalidLogin = "Invalid Username or Password.";
        public const string NotFound = "The resource you are looking for is not found.";
        public const string InvalidOperation = "Invalid Operation.";
        public const string RecordExist = "Record already exist.";
        public const string AddSuccess = "Record added successfully.";
        public const string UpdateSuccess = "Record updated successfully.";
        public const string UpdateError = "The record you are trying to update is not found.";
        public const string DeleteSuccess = "Record deleted successfully.";
        public const string DeleteError = "The resource you are trying to delete is not found.";
        public const string InvalidInfoCode = "Invalid infocode {0}.";
        public const string FirstNameValidationError = "First Name should not be more than 100 characters.";
        public const string MiddleNameValidationError = "Middle Name should not be more than 100 characters.";
        public const string LastNameValidationError = "Last Name should not be more than 100 characters.";
        public const string UserNameValidationError = "User Name should not be more than 100 characters.";
        public const string EmailValidationError = "Invalid email address.";
        public const string PasswordValidationError = "Password length should be between 6 to 15 and must contain one lower case, upper case and digit.";
        public const string NameLengthError = "Name should not be greater than 100 characters.";
        public const string StringLength50Error = "Name should not be greater than 50 characters.";
        public const string StringLength30Error = "Name should not be greater than 30 characters.";
        public const string CodeLength5Error = "Code length should not be greater than 5 characters.";
        public const string CodeLength3Error = "Code length should not be greater than 3 characters.";
        public const string MaxLength10Error = "Max 10 char supported for this field";
        public const string MaxLength20Error = "Max 20 char supported for this field";
        public const string MaxLength50Error = "Max 50 char supported for this field";
        public const string MaxLength100Error = "Max 100 char supported for this field";
        public const string MaxLength200Error = "Max 200 char supported for this field";
        public const string StringLength = "Maximun length should be {0} char.";
        public const string StringLength20 = "Maximun length should be 20 char.";
        public const string StringLength50 = "Maximun length should be 50 char.";
        public const string StringLength100 = "Maximun length should be 100 char.";
        public const string StringLength255 = "Maximun length should be 255 char.";
        public const string VerificationCodeIsRequired = "Verification code is required. Please enter verification code.";
        public const string VerificationHashIsEmpty = "Verification hash is empty. Please refresh the page and try again.";
        public const string VerificationTokenInvalid = "Invalid verification token. Please resed verification code and try again.";
        public const string InvalidEmailAddress = "Invalid email address. Please enter valid email address.";
        public const string VerificationCodeInvalid = "Either verification code is invalid or expired. Resend code and try again.";
        public const string VerificationCodeExpired = "Verification code has been expired. Resed code and try again.";
        public const string VerificationCodeUsed = "Verification code has been used. Resend code and try again.";
        public const string VerificationCodeSent = "Verification code has been sent on your registered email.";
        public const string AccountVerified = "Your account has been verified.";
        public const string ResetPasswordValidationFailed = "Reset Password token is invalid. Resend ocde and try again.";
        public const string AccountPasswordReset = "Your account password has been reset.";
        public const string UserNotFound = "Email {0} does not associated with any account. Please try with valid email.";
        public const string UserDoesNotExist = "User does not exist. Please try with valid Username or Email";
        public const string VrifyEmail = "Email {0} is not verified. Please verify it and try again later.";
        public const string UserBlocked = "Either user is deleted or blocked for login. Please contact Administrator.";
        public const string PasswordUpdated = "Password updated successfully.";
        public const string LoggedOutSuccess = "Logged out successfully.";
        public const string LoggedInSuccess = "Login successfully.";
        public const string UserExist = "User with {0} already registered.";
        public const string RequiredFieldError = "'{0}' field is required.";
        public const string InvalidToken = "Invalid Access Token";
        public const string InvalidRefreshToken = "Invalid Refresh Token";
        public const string DuplicateSubject = "This subject is already added.";
        public const string SubjectNameNotNull = "Subject name should not null.";
        public const string InvalidFileTypeError = "Invalid file type.";
        public const string CountryCodeIsNull = "The country code is not null here.";
        public const string StateCodeIsNull = "The state code is not null here.";
        public const string DistrictCodeIsNull = "The district code is not null here.";
        public const string CityCodeIsNull = "The district code is not null here.";
        public const string FailedStudentRecordCreate = "Failed to create student record: student information is incomplete or invalid.";
        public const string FailedStudentRecordUpdate = "Failed to update student record: student information is incomplete or invalid.";
        public const string FileUploadFailed = "File upload failed.";
        public const string FailedSchoolRecordCreate = "Failed to create school record: school information is incomplete or invalid.";
        public const string FailedEmployeeRecordCreate = "Failed to create employee record: employee information is incomplete or invalid.";
        public const string StartDateNotInFuture = "Start date cannot be in the future.";
        public const string EndDateNotSmaller = "End date must be greater than start date.";
        public const string StudentDataNotNull = "Student list should not null hear.";
        public const string ExperianceNotNull = "Experiance url should not null here.";
        public const string DocumentUrlNotNull = "Document url should not null here.";
        public const string CertificateNotNullHere = "Certificate file should not null here.";
        public const string RefreshTokenExpired = "Refresh token expired.";
        public const string LogoUploadFailed = "Logo upload failed.";
        public const string PhotoUploadFailed = "Photo upload failed.";
        public const string SubjectListNotNull = "Subject list not null here.";
        public const string DuplicateThemeName = "A theme with the same name already exists.";
        public const string DuplicateThemeCode = "A theme with the same code already exists.";
        public const string DuplicateDefaultTheme = "A default theme already exists.";
        public const string DuplicateThemeComponentName = "A theme-component with the same name already exists.";
        public const string DuplicateThemeComponentCode = "A theme-component with the same code already exists.";
        public const string ThemeNameNotNull = "Theme name should not null here.";
        public const string DivisionNameNotNull = "Division name should not null.";
        public const string DuplicateDivision = "This division is already added.";
        public const string SectionNameNotNull = "Section name should not null.";
        public const string DuplicateSection = "This section is already added.";
        public const string DuplicateEducation = "This education year is already added.";
        public const string DuplicateStream = "This stream is already added.";
        public const string DuplicateShift = "This shift is already added.";
        public const string DuplicateFeeComponent = "This fee component is already added.";
        public const string DuplicateBoard = "This board is already added.";
        public const string DuplicateClassFee = "Using this class, a class fee already exists.";
        public const string NoClassFeeAvl = "Using this class and education, no fee is available..";
        public const string NoClassStudentAvl = "Using this class and education, no student is available.";
        public const string DuplicateClassStudent = "Using this class, a class student already exists.";
        public const string DuplicateClassShift = "Using this class, a class shift already exists.";
        public const string NoClassShiftAvl = "Using this class and education, no shift is available.";
        public const string DuplicateClassSubject = "Using this class, a class subject already exists.";
        public const string NoClassSubjectAvl = "Using this class and education, no class subject is available.";
        public const string NoStudentfeeAvl = "No Student fee data found.";
        public const string NoClassDataFound = "Class data not found.";
        public const string DuplicateMedium = "This medium is already added.";
        public const string DuplicateSchool = "This school is already added.";
        public const string DuplicateWorkEmail = "This workEmail is already added.";
        public const string DuplicatePersonalEmail = "This personal Email is already added.";
        public const string DuplicatePhone = "This phone number is already added.";
        public const string DuplicateAlternatePhone = "This alternate phone number is already added.";
        public const string DuplicateLeaveType = "This leave type is already added.";
        public const string DuplicateLeaveStatus = "This leave status is already added.";
        public const string DuplicateLeaveDuration = "This leave duration is already added.";
        public const string NoLeaveTypeAvl = "Please enter valid leave type.";
        public const string LimmitExceeded = "Leave limit exceeded.";
        public const string LeaveAlredyExist = "leave alredy exist with selected dates";
        public const string NoThemeComponentLinkFound = "Theme component data not found.";
        public const string DuplicatePolicy = "This policy is already added.";
        public const string DuplicateHoliday = "This holiday is already added.";
        public const string DuplicateAnnouncement = "This announcement is already added.";
        public const string DuplicateStudentFamilyInfo = "This Name is already added.";
        public const string DuplicateSalaryComponents = "This Salary Component is already added.";
        public const string StudentFamilyInfoNameNotNull = "Name should not null here";
        public const string NoThemeAvl = "This theme is not exist.";
        public const string EmailConfig = "SMTP configuration is missing or incomplete.";
        public const string LeaveApplicationNotFound = "Leave application not found.";
        public const string LeaveTypesNotFound = "Required leave types or statuses not found.";
        public const string FilterNotNull = "Filter cannot be null.";
        public const string StudentNotFound = "Student not found.";
        public const string DateNotValid = "Custom date range requires both FromDate and ToDate.";
        public const string InvalidFilterType = "Invalid filter type.";

        public const string DuplicateMenuName = "A menu with the same name already exist";
        public const string DuplicateMenuCode = "A menu with the same code alredy exist";
        public const string DuplicateDefaultMenu = "A default menu already exist";
        public const string DuplicateFinancialYear = "This financial year is already added.";
        public const string DuplicatePayConfig = "This payroll configuration has already been added.";
        public const string PayrollAlreadyGenerated = "This payroll is already generated.";
        public const string ProvidePayroll = "Please provide payroll information.";
        public const string EmployeePayrollNotExist = "Employee's payroll data does not exist.";

        public const string DuplicateBrand = "This brand is already added.";
        public const string BrandNameNotNull = "Brand name should not null.";
        public const string DuplicateProductCategory = "This productCategory is already added.";
        public const string ProductCategoryNameNotNull = "ProductCategory name should not null.";
        public const string ProductNameNotNull = "Product name should not null.";
        public const string DuplicateProduct = "This product is already added.";
        public const string ProductSerialNumberNotNull = "Product serial number should not null.";
        public const string DuplicateSerialNumber = "This Serial number is already added.";
        public const string NoProductCategoryAvl = "Product category not found.";



        public const string DuplicateMenuSort = "A menu with the same sort index already exist";
        public const string DuplicateMenuComponentName = "A menu component with the same name already exist";
        public const string DuplicateMenuComponentCode = "A menu component with the same code already exist";
        public const string NoMenuItemAvl = "This Menu Item does not exist";
        public const string DuplicateMenuItemCode = "A menu item with same code already exist";
        public const string DuplicateMenuItemSort = "A menu item with same sort already exist";
        public const string DuplicateMenuItemName = "A menu item with same name already exist";
        public const string UnauthorizedOperation = "You are not authorized to perform this operation";

        public const string ResignationReasonNotNull = "Reason should not null.";
        public const string ResignationAlredyApplied = "Resignation alreasy applied.";
        public const string ResignationNotFound = "Resignation not found.";

        public const string DublicateRegisterNumber = "This register number is already added.";


        public const string DuplicateClass = "Class with same details already exist";
        public const string DuplicateDefaultEducationYear = "Default education year already exists";
        public const string DuplicateOverlapStartDate = "Start date overlaped existing education year";
        public const string DuplicateOverlapEndDate = "End date overlaped existing education year";
        public const string DuplicateOverlapDates = "Dates overlaped existing education year";
        public const string DuplicateDataCode = "DPD";

        public const string DuplicateUser = "User already exist with this mobile or email or user name.";
        public const string SchoolIdNotNull = "School id should not null.";

        public const string FileUploadSize = "File size should not exceed {0}KB.";

        public const string DuplicateNotificationTopic = "This notification topic is already added.";

        public const string NoNotificationConfigAvl = "This notification config is not exist.";
        public const string FaceRecognitionFailed = "Face recognition failed";
        public const string NoRecognitionResultFound = "No recognition results found";
        public const string RecognitionSimilarity = "Insufficient recognition similarity";

        public const string DuplicateTemplateName = "Template with same name is already linked";
        public const string DuplicateTemplateId = "This Template Id already linked";
        public const string DuplicateTemplateCode = "This Template Code already linked";

        public const string AssessmentCreate = "Assessment Created";
        public const string AssessmentUpdate = "AssessmentUpdate";
        public const string AssessmentPushMessage = "Assessment {0} has been set in between {1} to {2}";
        public const string BioMetricConfigNotFound = "Bio metric config not found for this school";

        public const string PdfDllNotFound = "wkhtmltox.dll not found. Ensure it's in the correct directory.";
        public const string MissingFields = "Required Fields are missing";
        public const string NoFileUpload = "No file upload";
        public const string EmptyFile = "File is Empty";
        public const string DateFormatInvalid = "Date is not in valid format";
        public const string InvalidDataMessage = "{0} Record not added due to invalid data";
        public const string PageNotFound = "Page not found.";
        public const string DefaultMenuTemplate = "Default menu template already exists";
        public const string DuplicateMenuTemplateName = "Menu template with same name already exists";
        public const string DuplicateMenuTemplateCode = "Menu template with same code already exists";

        public const string DuplicateClassSection = "Using this class, a class section already exists.";
        public const string NoClassSectionAvl = "Using this class and education, no class section is available.";
        public const string SessionConflict = "This teacher has another session from {0} to {1}.";
        public const string WorkdayNotAvl = "Working days for the employee are unavailable.";
        public const string NoCompFound = "No salary components available for payroll generation.";

        public const string SchoolNotFound = "School could not be founded";
        public const string UserRoleNotFound = "Users role not found";
        public const string NoDefaultMenuTemplate = "No default menu template found";
        public const string MenuTemplateNotFound = "Menu template not found";
    }
}
