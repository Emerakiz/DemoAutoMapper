namespace DemoAutoMapper.Data.Entities
{
    public class Person
    {
        public int PersonId { get; set; }
        public string PersonName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public Person(int personId, string personName, string email, string phoneNumber)
        {
            PersonId = personId;
            PersonName = personName;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}
