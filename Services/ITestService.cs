public interface ITestService
{
    IEnumerable<Test> GetAll();
    void Create(Test test);
    bool Delete(int id);
}
