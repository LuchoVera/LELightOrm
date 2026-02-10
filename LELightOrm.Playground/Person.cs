using LELightOrm.Abstractions.Attributes;

namespace LELightOrm.Playground
{
    [Table("Persons")]
    public class Person
    {
        [PrimaryKey]
        public int Id { get; set; }

        [Column("Name")]
        [MaxLength(50)]
        public string Name { get; set; }
        public decimal Salary { get; set; }

        [Ignore]
        public decimal AnualSalary => Salary * 12;
    }
}
