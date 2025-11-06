// <copyright file="SchoolInitData.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>27-12-2024</date>
using School.Data.Entities;

namespace School.Data.Constants
{
    public static class SchoolInitData
    {
        // Constants for Employees and Student Name
        // List of Indian First Names
        public static readonly List<string> FirstNames = new List<string>
        {
            "Aarav", "Vivaan", "Aditya", "Sai", "Ishaan", "Reyansh", "Aadhya", "Ananya", "Saanvi", "Ishita",
            "Arjun", "Rohan", "Karan", "Aman", "Shivansh", "Krishna", "Harsh", "Vihan", "Tanvi", "Diya",
            "Kavya", "Aditi", "Siddharth", "Shruti", "Nitya", "Ritika", "Priya", "Simran", "Meera", "Sanya",
            "Anil", "Rahul", "Anirudh", "Tanisha", "Ravindra", "Jatin", "Madhav", "Alok", "Pooja", "Sahil",
            "Parth", "Nikhil", "Gauri", "Neha", "Maya", "Swara", "Tanvi", "Pranav", "Shreya", "Kripa"
        };

        // List of Indian Middle Names
        public static readonly List<string> MiddleNames = new List<string>
        {
            "Kumar", "Devi", "Sharma", "Reddy", "Patel", "Singh", "Verma", "Joshi", "Shastri", "Kaur",
            "Mishra", "Gupta", "Rai", "Chaudhary", "Yadav", "Nair", "Bhat", "Rao", "Siddiqui", "Khan",
            "Shukla", "Agarwal", "Mehta", "Bansal", "Thakur", "Naidu", "Deshmukh", "Rajput", "Khanna",
            "Jha", "Chatterjee", "Soni", "Mahajan", "Kamble", "Jadhav", "Patil", "Kashyap", "Shetty",
            "Shinde", "Kothari", "Gupta", "Tiwari", "Sharma", "Nath", "Vyas", "Awasthi", "Lal"
        };

        // List of Indian Last Names (Surnames)
        public static readonly List<string> LastNames = new List<string>
        {
            "Sharma", "Singh", "Patel", "Kumar", "Reddy", "Gupta", "Rai", "Yadav", "Verma", "Joshi",
            "Khan", "Jadhav", "Deshmukh", "Shukla", "Thakur", "Bansal", "Mehta", "Rajput", "Agarwal",
            "Shastri", "Bhat", "Rao", "Nair", "Chatterjee", "Tiwari", "Chaudhary", "Kaur", "Soni",
            "Siddiqui", "Shinde", "Khanna", "Awasthi", "Nath", "Jha", "Vyas", "Kashyap", "Patil", "Naidu",
            "Ramakrishnan", "Srinivasan", "Menon", "Kochhar", "Jain", "Mahajan", "Kothari", "Sharma",
            "Lal", "Tiwari", "Nair", "Iyer", "Dixit", "Mishra", "Agrawal", "Suryawanshi", "Sanghvi"
        };

        // Expanded list of Adjectives for Indian School Names
        public static readonly List<string> Adjectives = new List<string>
        {
            "Shining", "Radiant", "Majestic", "Golden", "Royal", "Divine", "Sacred", "Eternal", "Vibrant", "Pure",
            "Noble", "Bright", "Grand", "Serene", "Flourishing", "Bountiful", "Peaceful", "Radiant", "Inspiring", "Sacred",
            "Breeze", "Tranquil", "Luminous", "Joyful", "Sublime", "Blessed", "Exalted", "Celestial", "Infinite", "Eminent",
            "Glorious", "Prosperous", "Seraphic", "Celestial", "Everlasting", "Stellar", "Brilliant", "Enduring", "Infinite", "Virtuous"
        };

        // Expanded list of Nouns for Indian School Names
        public static readonly List<string> Nouns = new List<string>
        {
            "Academy", "Institute", "Vidyalaya", "School", "Public School", "International School", "Trust", "Sanstha",
            "College", "Educational Trust", "Learning Center", "University", "Education Society", "Madrasa", "Center of Learning",
            "Kendra", "Shiksha", "Vidya", "Schooling", "Research Institute", "Foundation", "Knowledge Center", "Guru Kendra", "Sanskriti",
            "Brahmanand", "Vidyarthi Mandir", "Vidyapeeth", "Sanskrit Bharati", "Anand Vidyalaya", "Chhatrapati Vidya Mandir", "Shraddha",
            "Pragati Vidyalaya", "Arya Vidyalaya", "Madhav Vidyalaya", "Shanti Niketan", "Santiniketan", "Patanjali Vidya Mandir", "Satyam Vidyalaya"
        };

        // Expanded list of Locations for Indian School Names
        public static readonly List<string> Locations = new List<string>
        {
            "Vihar", "Bharat", "Ganga", "Narmada", "Ganges", "Shiva", "Krishna", "Raj", "Jal", "Sanskrit",
            "Saraswati", "Kaveri", "Bengal", "Mysore", "Patel", "Lucknow", "Vijay", "Chandni", "Kashi", "Udaipur",
            "Delhi", "Mumbai", "Jaipur", "Surat", "Kochi", "Chennai", "Bangalore", "Pune", "Amritsar", "Varanasi", "Hyderabad",
            "Agra", "Gurgaon", "Indore", "Ahmedabad", "Nagpur", "Vadodara", "Coimbatore", "Kanpur", "Chandigarh", "Kolhapur",
            "Mangalore", "Gwalior", "Patiala", "Rajkot", "Rishikesh", "Haridwar", "Shimla", "Darjeeling", "Madurai", "Chandrapur",
            "Madhya Pradesh", "Kolkata", "Bhubaneswar", "Chhattisgarh", "Uttarakhand", "Rajasthan", "Maharashtra", "Uttar Pradesh", "Bihar",
            "Odisha", "Jharkhand", "Haryana", "Himachal Pradesh", "Nagaland", "Goa", "Meghalaya", "Sikkim", "Karnataka", "Kerala",
            "Tamil Nadu", "Andhra Pradesh", "Telangana", "Mizoram", "Arunachal Pradesh", "Manipur", "Tripura", "Assam", "Ladakh", "Andaman"
        };

       
        // Static list of fee components used for initializing school data.
        public static List<FeeComponent> FeeComponents = new List<FeeComponent>
          {
           new FeeComponent { Name = "Tuition Fee", DefaultAmount = 5000, IsRequired = true },
           new FeeComponent { Name = "Library Fee", DefaultAmount = 1000, IsRequired = false },
           new FeeComponent { Name = "Sports Fee", DefaultAmount = 1500, IsRequired = true }
          };


        // Constants for Subjects
        public static readonly List<string> Subjects = new List<string>
        {
            "Math", "Science", "English", "History", "Geography"
        };

        // Constants for Divisions
        public static readonly List<string> Divisions = new List<string>
        {
            "A", "B", "C"
        };

        // Constants for Shifts
        public static readonly List<string> Shifts = new List<string>
        {
            "Morning", "Evening"
        };

        // Constants for Streams
        public static readonly List<string> Streams = new List<string>
        {
            "Science", "Commerce", "Arts"
        };

        // Constants for Sections
        public static readonly List<string> Sections = new List<string>
        {
            "Section 1", "Section 2", "Section 3"
        };

        // Constants for Education Types (Year Ranges)
        public static readonly List<string> EducationTypes = new List<string>
        {
            "2023-2024", "2024-2025"
        };

        // Constants for Board Types
        public static readonly List<string> Boards = new List<string>
        {
            "GSEB", "CBSE"
        };

        // Constants for Mediums
        public static readonly List<string> Mediums = new List<string>
        {
            "English", "Gujarati"
        };
    }
}
