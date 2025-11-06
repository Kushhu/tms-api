// <copyright file="SchoolInitService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>27-12-2024</date>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation for generating random schools
    /// </summary>
    public class SchoolInitService : ISchoolInitService
    {
        private readonly TenantContext _context;
        private readonly ICallerService _callerService;

        public SchoolInitService(TenantContext context, ICallerService callerService)
        {
            _context = context;
            _callerService = callerService;
        }

        /// <summary>
        /// Checks if all master fields have entries for the given tenant ID.
        /// </summary>
        /// <returns>A response indicating the completion status and details of each master field.</returns>
        public async Task<Response> CheckMasterFields()
        {
            // Get the tenant ID from the caller service
            var tenantId = _callerService.TenantId;

            // Check if each master field has entries for the given tenant ID
            var fieldValues = new List<bool>
            {
                await _context.Subject.AnyAsync(s => s.TenantId.Equals(tenantId) && !s.IsDeleted),
                await _context.Division.AnyAsync(d => d.TenantId.Equals(tenantId) && !d.IsDeleted),
                await _context.Shift.AnyAsync(s => s.TenantId.Equals(tenantId) && !s.IsDeleted),
                await _context.Streams.AnyAsync(s => s.TenantId.Equals(tenantId) && !s.IsDeleted),
                await _context.EducationYear.AnyAsync(e => e.TenantId.Equals(tenantId) && !e.IsDeleted),
                await _context.Section.AnyAsync(s => s.TenantId.Equals(tenantId) && !s.IsDeleted),
                await _context.Board.AnyAsync(b => b.TenantId.Equals(tenantId) && !b.IsDeleted),
                await _context.Medium.AnyAsync(m => m.TenantId.Equals(tenantId) && !m.IsDeleted),
                await _context.Class.AnyAsync(c => c.TenantId.Equals(tenantId) && !c.IsDeleted),
                await _context.FeeComponent.AnyAsync(c => c.TenantId.Equals(tenantId) && !c.IsDeleted)
            };

            // Calculate the total number of fields
            int totalFields = fieldValues.Count;

            // Calculate the number of fields that have entries
            int completedFields = fieldValues.Count(f => f);

            // Calculate the completion percentage
            int completionPercentage = (completedFields * 100) / totalFields;

            // Check if all fields have entries
            bool allFieldsFilled = completedFields == totalFields;

            // Return the response with the results
            return new Response
            {
                IsSuccess = allFieldsFilled,
                Model = new
                {
                    AllFieldsAvailable = allFieldsFilled,
                    CompletionPercentage = completionPercentage,
                    HasSubjects = fieldValues[0],
                    HasDivisions = fieldValues[1],
                    HasShifts = fieldValues[2],
                    HasStreams = fieldValues[3],
                    HasEducationYears = fieldValues[4],
                    HasSections = fieldValues[5],
                    HasBoards = fieldValues[6],
                    HasMediums = fieldValues[7],
                    HasClasses = fieldValues[8],
                    HasFeeComponents = fieldValues[9]
                }
            };
        }

        public async Task<Response> GenerateRandomSchool(SchoolInitVm schoolInit)
        {
            string schoolName = GenerateRandomSchoolName();
            School.Data.Entities.School school = new School.Data.Entities.School
            {
                Name = schoolName,
                TagLine = GenerateRandomString(15, 30),
                Phone1 = GenerateRandomPhoneNumber(),
                Email = $"{schoolName.ToLower().Replace(" ", "")}@school.com",
                Address1 = GenerateRandomString(15, 50),
                Country = "91",
                State = "32",
                District = "567",
                City = "5637",
                Pin = GenerateRandomPin(),
                Uid = Guid.NewGuid(),
                TenantId = _callerService.TenantId,
                CreatedOn = DateTime.Now,
                CreatedBy = _callerService.UserUid,
                IsActive = true,
                IsDeleted = false
            };
            var schools = _context.School.Add(school);
            await _context.SaveChangesAsync();
            await GenerateAndSaveMasterData(school.Uid);

            // Conditionally generate classes if count is provided
            if (schoolInit.ClassCount.HasValue && schoolInit.ClassCount.Value > 0)
            {
                await GenerateClassesForSchool(school.Uid, schoolInit.ClassCount.Value);
            }

            // Conditionally generate employees if count is provided
            if (schoolInit.EmployeeCount.HasValue && schoolInit.EmployeeCount.Value > 0)
            {
                await GenerateEmployeesForSchool(school.Uid, schoolInit.EmployeeCount.Value);
            }

            // Conditionally generate students if count is provided
            if (schoolInit.StudentCount.HasValue && schoolInit.StudentCount.Value > 0)
            {
                await GenerateStudentsForSchool(school.Uid, schoolInit.StudentCount.Value);
            }

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, school);
        }

        private async Task GenerateAndSaveMasterData(Guid schoolId)
        {
            // Generate and save subjects
            List<Subject> subject = [];
            var subjects = SchoolInitData.Subjects;
            foreach (var s in subjects)
            {
                var schoolSubject = new School.Data.Entities.Subject
                {
                    TenantId = schoolId,
                    Name = s,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                subject.Add(schoolSubject);
            }
            _context.Subject.AddRange(subject);

            // Generate and save divisions
            List<Division> division = [];
            var divisions = SchoolInitData.Divisions;
            foreach (var d in divisions)
            {
                var schoolDivision = new School.Data.Entities.Division
                {
                    TenantId = schoolId,
                    Name = d,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                division.Add(schoolDivision);
            }
            _context.Division.AddRange(division);

            // Generate and save shifts
            List<School.Data.Entities.Shift> shiftsList = new List<School.Data.Entities.Shift>();
            var shifts = SchoolInitData.Shifts;

            foreach (var s in shifts)
            {
                TimeSpan startTime;
                TimeSpan endTime;
                if (s == "Morning")
                {
                    startTime = new TimeSpan(8, 0, 0);
                    endTime = new TimeSpan(13, 0, 0);
                }
                else // Evening
                {
                    startTime = new TimeSpan(13, 30, 0);
                    endTime = new TimeSpan(18, 0, 0);
                }
                var schoolShift = new School.Data.Entities.Shift
                {
                    TenantId = schoolId,
                    Name = s,
                    StartTime = startTime.ToString("hh\\:mm\\:ss"),
                    EndTime = endTime.ToString("hh\\:mm\\:ss"),
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                shiftsList.Add(schoolShift);
            }

            // Add all shifts to the database
            _context.Shift.AddRange(shiftsList);
            await _context.SaveChangesAsync();

            // Generate and save streams
            List<Streams> stream = [];
            var streams = SchoolInitData.Streams;
            foreach (var s in streams)
            {
                var schoolStream = new School.Data.Entities.Streams
                {
                    TenantId = schoolId,
                    Name = s,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                stream.Add(schoolStream);
            }
            _context.Streams.AddRange(stream);

            // Generate and save sections
            List<Section> section = [];
            var sections = SchoolInitData.Sections;
            foreach (var s in sections)
            {
                var schoolSection = new School.Data.Entities.Section
                {
                    TenantId = schoolId,
                    Name = s,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                section.Add(schoolSection);
            }
            _context.Section.AddRange(section);

            // Generate and save education types
            List<EducationYear> educationYear = [];
            var educationTypes = SchoolInitData.EducationTypes;
            foreach (var e in educationTypes)
            {
                var years = e.Split('-');
                int startYear = int.Parse(years[0]);
                int endYear = int.Parse(years[1]);
                DateTime startDate = new DateTime(startYear, 6, 1);
                DateTime endDate = new DateTime(endYear, 5, 30);
                var schoolEducation = new School.Data.Entities.EducationYear
                {
                    TenantId = schoolId,
                    Name = e,
                    StartDate = startDate,
                    EndDate = endDate,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                educationYear.Add(schoolEducation);
            }
            _context.EducationYear.AddRange(educationYear);
            await _context.SaveChangesAsync();

            // Generate and save board types
            List<Board> board = [];
            var boards = SchoolInitData.Boards;
            foreach (var b in boards)
            {
                var schoolBoard = new School.Data.Entities.Board
                {
                    TenantId = schoolId,
                    Name = b,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                board.Add(schoolBoard);
            }
            _context.Board.AddRange(board);

            // Generate and save medium types
            List<Medium> medium = [];
            var mediums = SchoolInitData.Mediums;
            foreach (var m in mediums)
            {
                var schoolMedium = new School.Data.Entities.Medium
                {
                    TenantId = schoolId,
                    Name = m,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                medium.Add(schoolMedium);
            }
            _context.Medium.AddRange(medium);

            // Generate and save feeComponents types
            List<FeeComponent> feeComponent = [];
            var feeComponents = SchoolInitData.FeeComponents;
            foreach (var f in feeComponents)
            {
                var fees = new School.Data.Entities.FeeComponent
                {
                    TenantId = schoolId,
                    Name = f.Name,
                    DefaultAmount = f.DefaultAmount,
                    CreatedOn = DateTime.Now,
                    IsRequired = f.IsRequired,
                    CreatedBy = _callerService.UserUid
                };
                feeComponent.Add(fees);
            }
            _context.FeeComponent.AddRange(feeComponent);

            await _context.SaveChangesAsync();
        }

        private async Task GenerateEmployeesForSchool(Guid schoolId, int employeeCount)
        {
            // Predefined lists of names
            var firstNames = SchoolInitData.FirstNames;
            var middleNames = SchoolInitData.MiddleNames;
            var lastNames = SchoolInitData.LastNames;
            Random random = new Random();
            List<Employee> employees = new List<Employee>();
            for (int i = 0; i < employeeCount; i++)
            {
                // Generate random names from the lists
                string firstName = firstNames[random.Next(firstNames.Count)];
                string middleName = middleNames[random.Next(middleNames.Count)];
                string lastName = lastNames[random.Next(lastNames.Count)];
                // Create employee entity
                var employee = new Employee
                {
                    TenantId = schoolId,
                    FirstName = firstName,
                    MiddleName = middleName,
                    LastName = lastName,
                    WorkEmail = $"{firstName.ToLower()}.{lastName.ToLower()}@school.com",
                    Phone1 = GenerateRandomPhoneNumber(),
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                employees.Add(employee);
            }
            _context.Employee.AddRange(employees);
            await _context.SaveChangesAsync();
        }

        private async Task GenerateStudentsForSchool(Guid schoolId, int studentCount)
        {
            // Predefined lists of names
            var firstNames = SchoolInitData.FirstNames;
            var middleNames = SchoolInitData.MiddleNames;
            var lastNames = SchoolInitData.LastNames;
            Random random = new Random();
            List<Student> students = new List<Student>();
            for (int i = 0; i < studentCount; i++)
            {
                string firstName = firstNames[random.Next(firstNames.Count)];
                string middleName = middleNames[random.Next(middleNames.Count)];
                string lastName = lastNames[random.Next(lastNames.Count)];
                // Generate random dates
                DateTime dateOfBirth = DateTime.Now.AddYears(-random.Next(7, 18));
                DateTime dateOfAdmission = DateTime.Now;
                var student = new Student
                {
                    TenantId = schoolId,
                    FirstName = firstName,
                    MiddleName = middleName,
                    LastName = lastName,
                    DateOfBirth = dateOfBirth,
                    AdmissionDate = dateOfAdmission,
                    UniqueNo = GenerateRandomString(16, 16),
                    Email = $"{firstName.ToLower()}.{lastName.ToLower()}@school.com",
                    Phone1 = GenerateRandomPhoneNumber(),
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                students.Add(student);
            }
            _context.Student.AddRange(students);
            await _context.SaveChangesAsync();
        }

        private async Task GenerateClassesForSchool(Guid schoolId, int classCount)
        {
            var mediums = SchoolInitData.Mediums;
            var divisions = SchoolInitData.Divisions;
            var boards = SchoolInitData.Boards;
            var subjects = SchoolInitData.Subjects;
            var streams = SchoolInitData.Streams;
            Random random = new Random();
            List<Class> classes = new List<Class>();
            for (int i = 0; i < classCount; i++)
            {
                string className = GenerateClassName(i + 1, mediums, subjects);
                var mediumName = mediums[random.Next(mediums.Count)];
                var divisionName = divisions[random.Next(divisions.Count)];
                var boardName = boards[random.Next(boards.Count)];
                var subjectName = subjects[random.Next(subjects.Count)];
                var streamName = streams[random.Next(streams.Count)];

                var medium = await _context.Medium
                    .Where(m => m.Name == mediumName && m.TenantId == schoolId)
                    .Select(m => m.Uid)
                    .FirstOrDefaultAsync();

                var division = await _context.Division
                    .Where(d => d.Name == divisionName && d.TenantId == schoolId)
                    .Select(d => d.Uid)
                    .FirstOrDefaultAsync();

                var board = await _context.Board
                    .Where(b => b.Name == boardName && b.TenantId == schoolId)
                    .Select(b => b.Uid)
                    .FirstOrDefaultAsync();

                var subject = await _context.Subject
                    .Where(s => s.Name == subjectName && s.TenantId == schoolId)
                    .Select(s => s.Uid)
                    .FirstOrDefaultAsync();

                var stream = await _context.Streams
               .Where(s => s.Name == streamName && s.TenantId == schoolId)
               .Select(s => s.Uid)
               .FirstOrDefaultAsync();
                var schoolClass = new Class
                {
                    TenantId = schoolId,
                    Name = className,
                    MediumId = medium,
                    DivisionId = division,
                    BoardId = board,
                    StreamId = stream,
                    MainSubject = subject,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _callerService.UserUid
                };
                classes.Add(schoolClass);
            }
            _context.Class.AddRange(classes);
            await _context.SaveChangesAsync();
        }
        private string GenerateClassName(int classNumber, List<string> mediums, List<string> subjects)
        {
            Random random = new Random();
            string medium = mediums[random.Next(mediums.Count)];
            string subject = subjects[random.Next(subjects.Count)];
            return $"Class {classNumber}";
        }

        private static DateTime GenerateRandomDateOfBirth()
        {
            Random random = new Random();
            int currentYear = DateTime.Now.Year;
            int year = random.Next(currentYear - 18, currentYear - 6);
            int month = random.Next(1, 13);
            int day = random.Next(1, DateTime.DaysInMonth(year, month) + 1);
            return new DateTime(year, month, day);
        }

        private static string GenerateRandomSchoolName()
        {
            var adjectives = SchoolInitData.Adjectives;
            var nouns = SchoolInitData.Nouns;
            var locations = SchoolInitData.Locations;
            Random random = new Random();
            string adjective = adjectives[random.Next(adjectives.Count)];
            string noun = nouns[random.Next(nouns.Count)];
            string location = locations[random.Next(locations.Count)];
            return $"{adjective} {location} {noun}";
        }

        private static string GenerateRandomString(int minLength, int maxLength)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz ";
            Random random = new Random();
            int length = random.Next(minLength, maxLength + 1);

            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }
            return new string(result).Trim();
        }

        private static string GenerateRandomPhoneNumber()
        {
            Random random = new Random();
            return $"{random.Next(6, 10)}{random.Next(100000000, 999999999)}";
        }

        private static string GenerateRandomPin()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}
