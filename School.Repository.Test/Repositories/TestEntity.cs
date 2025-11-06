using System.ComponentModel.DataAnnotations;

namespace School.Repository.Test.Repositories
{
    public class TestEntity
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public bool IsDeleted { get; set; }
    }

    public class TestEntityWithLongId
    {
        [Key]
        public long Id { get; set; }

        public bool IsDeleted { get; set; }
    }
}
