using DemoAutoMapper.Data.Entities;

namespace DemoAutoMapper.Data.Interfaces
{
    public interface IPersonRepo
    {
        Person GetPersonById(int id);
    }
}
