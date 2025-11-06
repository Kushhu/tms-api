// <copyright file="DegreeSeed.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>23-07-2024</date>
// <summary>DegreeSeed class </summary>



using School.Data.Entities;
using School.Data.Helpers;
using School.DB.Context;

namespace School.DB.Seeds
{
    public class DegreeSeed : BaseSeed
    {
        public DegreeSeed(TenantContext context)
           : base(context)
        {

        }

        public override void Init()
        {
            IList<Degree> degrees = new List<Degree>();

            if(context.Degree.Count() == 0)
            {
                     degrees.Add(new Degree()
                     {
                         Uid = new Guid(Guid.NewGuid().ToString()),
                         Name = "Associate Degree",
                         Code = "AD",
                         Description = "A two-year undergraduate degree.",
                         CreatedOn = Utility.GetCurrentDateTime(),
                         IsDeleted = false,
                         IsActive = true,
                         });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Associate of Applied Science",
                        Code = "AAS",
                        Description = "A degree focused on practical skills and technical training.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Associate of Arts",
                        Code = "AA",
                        Description = "A two-year undergraduate degree in the arts and humanities.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Associate of Science",
                        Code = "AS",
                        Description = "A two-year undergraduate degree in the sciences.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Arts",
                        Code = "BA",
                        Description = "An undergraduate degree focused on arts, humanities, or social sciences.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Science",
                        Code = "BSc",
                        Description = "An undergraduate degree focused on science, engineering, or technology.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Business Administration",
                        Code = "BBA",
                        Description = "An undergraduate degree focused on business administration.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Engineering",
                        Code = "BE",
                        Description = "An undergraduate degree in engineering.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Fine Arts",
                        Code = "BFA",
                        Description = "An undergraduate degree focused on visual or performing arts.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });


                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Commerce",
                        Code = "BCom",
                        Description = "An undergraduate degree in commerce and related subjects.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Education",
                        Code = "BEd",
                        Description = "An undergraduate degree focused on education.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Science in Nursing",
                        Code = "BSN",
                        Description = "An undergraduate degree focused on nursing.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Laws",
                        Code = "LLB",
                        Description = "An undergraduate law degree.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Technology",
                        Code = "BTech",
                        Description = "An undergraduate degree in technology and engineering fields.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Architecture",
                        Code = "BArch",
                        Description = "An undergraduate degree in architecture.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Bachelor of Medicine, Bachelor of Surgery",
                        Code = "MBBS",
                        Description = "An undergraduate medical degree.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });


                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Arts",
                        Code = "MA",
                        Description = "A graduate degree focused on arts, humanities, or social sciences.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Science",
                        Code = "MSc",
                        Description = "A graduate degree focused on science, engineering, or technology.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Business Administration",
                        Code = "MBA",
                        Description = "A graduate degree focused on business administration.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Engineering",
                        Code = "ME",
                        Description = "A graduate degree in engineering.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Fine Arts",
                        Code = "MFA",
                        Description = "A graduate degree focused on visual or performing arts.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Education",
                        Code = "MEd",
                        Description = "A graduate degree focused on education.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Public Administration",
                        Code = "MPA",
                        Description = "A graduate degree focused on public administration.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Public Health",
                        Code = "MPH",
                        Description = "A graduate degree focused on public health.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Social Work",
                        Code = "MSW",
                        Description = "A graduate degree focused on social work.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Master of Philosophy",
                        Code = "MPhil",
                        Description = "A graduate degree focused on philosophy and research.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Medicine",
                        Code = "MD",
                        Description = "A professional degree in medicine.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Juris Doctor",
                        Code = "JD",
                        Description = "A professional degree in law.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Philosophy",
                        Code = "PhD",
                        Description = "The highest academic degree awarded by universities in most fields.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Education",
                        Code = "EdD",
                        Description = "A doctoral degree focused on education.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Dental Surgery",
                        Code = "DDS",
                        Description = "A professional degree in dentistry.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Veterinary Medicine",
                        Code = "DVM",
                        Description = "A professional degree in veterinary medicine.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Psychology",
                        Code = "PsyD",
                        Description = "A professional degree in psychology.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Pharmacy",
                        Code = "PharmD",
                        Description = "A professional degree in pharmacy.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Physical Therapy",
                        Code = "DPT",
                        Description = "A professional degree in physical therapy.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                    degrees.Add(new Degree()
                    {
                        Uid = new Guid(Guid.NewGuid().ToString()),
                        Name = "Doctor of Nurse Anesthesia Practice",
                        Code = "DNAP",
                        Description = "A professional degree in nurse anesthesia practice.",
                        CreatedOn = Utility.GetCurrentDateTime(),
                        IsDeleted = false,
                        IsActive = true,
                    });

                context.Degree.AddRange(degrees);
                context.SaveChanges();
            }
        }
    }
}
