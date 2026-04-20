namespace MyApi.Services;
public class TestService : ITestService
{
    private readonly ApplicationDBContext _dbContext;

    public TestService(ApplicationDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IEnumerable<Test> GetAll()
    {
        return _dbContext.Tests.ToList();
    }

    public void Create(Test test)
    {
        _dbContext.Tests.Add(test);
        _dbContext.SaveChanges();
    }

    public bool Delete(int id)
    {
        var test = _dbContext.Tests.Find(id);
        if (test == null)
        {
            return false;
        }

        _dbContext.Tests.Remove(test);
        _dbContext.SaveChanges();
        return true;
    }
}
