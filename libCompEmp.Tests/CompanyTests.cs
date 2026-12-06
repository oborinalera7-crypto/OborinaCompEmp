using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class CompanyTests
{
	[Fact]
	public void AddCompany_WithoutFactory_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var result = repo.AddCompany("Test");
		Assert.Null(result);
	}

	[Fact]
	public void AddCompany_WithFactory_CreatesCompanyAndAddsToContext()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var result = repo.AddCompany("Test");

		Assert.NotNull(result);
		Assert.Equal(1, result!.Id);
		Assert.Contains(result, context.Companies);
	}

	[Fact]
	public void AddCompanies_ReplacesCollectionAndReturnsCount()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var newCompanies = new List<Company>
		{
			new Company("A", 1), new Company("B", 2), new Company("C", 3)
		};

		var count = repo.AddCompanies(newCompanies);

		Assert.Equal(3, count);
		Assert.Equal(3, context.Companies.Count);
	}

	[Fact]
	public void GetCompanies_ReturnsAllCompanies()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		repo.AddCompany("A");
		repo.AddCompany("B");

		var result = repo.GetCompanies().ToList();

		Assert.Equal(2, result.Count);
	}

	[Fact]
	public void GetCompany_ById_ReturnsCompany()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("A")!;

		var result = repo.GetCompany(company.Id);

		Assert.Same(company, result);
	}

	[Fact]
	public void GetCompany_InvalidId_ReturnsNull()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		Assert.Null(repo.GetCompany(0));
		Assert.Null(repo.GetCompany(-1));
	}

	[Fact]
	public void UpdateCompany_ExistingCompany_ChangesName()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Old")!;

		var result = repo.UpdateCompany(new Company("New", company.Id));

		Assert.Equal("New", result!.Name);
	}

	[Fact]
	public void RemoveCompany_RemovesAndDetachesEmployees()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);
		var company = repo.AddCompany("Test")!;
		var emp = repo.AddEmployee("Ivan", company)!;

		repo.RemoveCompany(company);

		Assert.Null(repo.GetCompany(company.Id));
		Assert.Null(emp.Company);
	}
}