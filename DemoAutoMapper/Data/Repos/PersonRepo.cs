using DemoAutoMapper.Data.Entities;
using DemoAutoMapper.Data.Interfaces;

namespace DemoAutoMapper.Data.Repos
{
    public class PersonRepo : IPersonRepo
    {
        public Person GetPersonById(int id)
        {
            var persons = new List<Person>
            {
                new Person(1, "John Doe", "john@123.se", "123456789"),
                new Person(2, "Jane Smith", "jane@jfh.se", "987654321")
            };

            return persons.SingleOrDefault(p => p.PersonId == id);
        }
    }
}
