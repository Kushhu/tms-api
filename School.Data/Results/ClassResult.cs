// <copyright file="ClassResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>30-07-2024</date>
// <summary>Class list result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ClassResult : Class
    {
        public string? Division { get; set; }
        public string? Medium { get; set; }
        public string? Section { get; set; }
        public string? Stream { get; set; }
        public string? Board { get; set; }

        public ClassResult(Class entity, Division? division, Medium? medium, Section? section, Streams? stream, Board? board)
        {
            Uid = entity.Uid;
            CreatedBy = entity.CreatedBy;
            CreatedOn = entity.CreatedOn;
            UpdatedOn = entity.UpdatedOn;
            UpdatedBy = entity.UpdatedBy;
            TenantId = entity.TenantId;
            IsDeleted = entity.IsDeleted;
            DeletedOn = entity.DeletedOn;
            Name = entity.Name;
            StreamId = entity.StreamId;
            MediumId = entity.MediumId;
            DivisionId = entity.DivisionId;
            SectionId = entity.SectionId;
            MainSubject = entity.MainSubject;
            BoardId = entity.BoardId;
            IsActive = entity.IsActive;
            Division = division == null ? "" : division.Name;
            Medium = medium == null ? "" : medium.Name;
            Section = section == null ? "" : section.Name;
            Stream = stream == null ? "" :stream.Name;
            Board = board == null ? "" : board.Name;
        }

    }
}
