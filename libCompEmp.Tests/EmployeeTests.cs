using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
{
	[Fact]
	public void AddEmployee_WithoutFactory_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var company = new Company("Test", 1);
		var result = repo.AddEmployee("Ivan", company);
		Assert.Null(result);
	}

	[Fact]
	public void AddEmployee_ByCompanyObject_CreatesAndLinksEmployee()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;

		var result = repo.AddEmployee("Ivan", company);

		Assert.NotNull(result);
		Assert.Same(company, result!.Company);
	}

	[Fact]
	public void AddEmployee_ByCompanyId_CreatesAndLinksEmployee()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;

		var result = repo.AddEmployee("Petrov", company.Id);

		Assert.NotNull(result);
		Assert.Same(company, result!.Company);
	}

	[Fact]
	public void AddEmployees_ReplacesCollectionAndReturnsCount()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;

		var newList = new List<Employee>
		{
			new Employee("E1", 1, company.Id),
			new Employee("E2", 2, company.Id)
		};

		var count = repo.AddEmployees(newList, company);

		Assert.Equal(2, count);
		Assert.Equal(2, company.Employees.Count);
	}

	[Fact]
	public void GetEmployees_ReturnsCompanyEmployees()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;
		repo.AddEmployee("E1", company);
		repo.AddEmployee("E2", company);

		var result = repo.GetEmployees(company).ToList();

		Assert.Equal(2, result.Count);
	}

	[Fact]
	public void GetEmployee_ByIds_ReturnsEmployee()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;
		var emp = repo.AddEmployee("E1", company)!;

		var result = repo.GetEmployee(emp.Id, company.Id);

		Assert.Same(emp, result);
	}

	[Fact]
	public void GetEmployee_InvalidIds_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		Assert.Null(repo.GetEmployee(0, 1));
		Assert.Null(repo.GetEmployee(1, 0));
		Assert.Null(repo.GetEmployee(-1, -1));
	}

	[Fact]
	public void UpdateEmployee_ChangesName()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;
		var emp = repo.AddEmployee("Old", company)!;

		var result = repo.UpdateEmployee(new Employee("New", emp.Id, company.Id), company);

		Assert.Equal("New", result!.Name);
	}

	[Fact]
	public void RemoveEmployee_RemovesFromCompanyCollection()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;
		var emp = repo.AddEmployee("E1", company)!;

		repo.RemoveEmployee(emp, company);

		Assert.DoesNotContain(emp, company.Employees);
		Assert.Null(emp.Company);
	}
}