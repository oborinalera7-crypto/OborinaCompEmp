using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
	[Fact]
	public void FullWorkflow_AddCompaniesAndEmployees_EverythingIsLinked()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var c1 = repo.AddCompany("TechCorp")!;
		var c2 = repo.AddCompany("SoftStudio")!;
		var e1 = repo.AddEmployee("Ivan", c1)!;
		var e2 = repo.AddEmployee("Maria", c1.Id)!;
		var e3 = repo.AddEmployee("Alex", c2)!;

		Assert.Equal(2, context.Companies.Count);
		Assert.Equal(2, repo.GetEmployees(c1).Count());
		Assert.Single(repo.GetEmployees(c2));
		Assert.Same(e1, repo.GetEmployee(e1.Id, c1.Id));
	}

	[Fact]
	public void RemoveCompany_CascadeDeletesAndDetachesEmployees()
	{
		var context = new ApplicationContext();
		var repo = new Repository(context);
		var factory = new CEFactory(repo);
		repo.FactoryRegistration(factory);

		var company = repo.AddCompany("CascadeCompany")!;
		var emp1 = repo.AddEmployee("Employee 1", company)!;
		var emp2 = repo.AddEmployee("Employee 2", company)!;

		repo.RemoveCompany(company);

		Assert.Null(repo.GetCompany(company.Id));
		Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
		Assert.Null(emp1.Company);
		Assert.Null(emp2.Company);
		Assert.Empty(company.Employees);
	}
}