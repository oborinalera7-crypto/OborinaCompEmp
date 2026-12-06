using System.Linq;

namespace libCompEmp;

public class Repository : IRepository
{
	private CEFactory? _factory;

	public ApplicationContext Context { get; }

	public Repository(ApplicationContext context)
	{
		Context = context ?? throw new ArgumentNullException(nameof(context));
	}

	public void FactoryRegistration(CEFactory factory)
	{
		_factory = factory ?? throw new ArgumentNullException(nameof(factory));
	}


	public Company? AddCompany(string companyName)
	{
		if (_factory is null) return null;
		return _factory.CreateCompany(companyName);
	}

	public int AddCompanies(List<Company> companieslist)
	{
		if (companieslist is null) throw new ArgumentNullException(nameof(companieslist));

		Context.Companies.Clear();
		foreach (var company in companieslist)
		{
			if (company != null) Context.Companies.Add(company);
		}
		return Context.Companies.Count;
	}

	public Company? UpdateCompany(Company company)
	{
		if (company is null) throw new ArgumentNullException(nameof(company));
		if (string.IsNullOrWhiteSpace(company.Name)) throw new ArgumentException("Name cannot be null or empty.", nameof(company));

		var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (existing is null) return null;

		existing.Name = company.Name;
		return existing;
	}

	public void RemoveCompany(Company company)
	{
		if (company is null) return;

		foreach (var employee in company.Employees)
		{
			employee.Company = null;
		}
		company.Employees.Clear();

		Context.Companies.Remove(company);
	}

	public IEnumerable<Company> GetCompanies()
	{
		return Context.Companies.ToList();
	}

	public Company? GetCompany(int id)
	{
		if (id <= 0) return null;
		return Context.Companies.FirstOrDefault(c => c.Id == id);
	}

	public Employee? AddEmployee(string employeeName, Company company)
	{
		if (_factory is null) return null;
		return _factory.CreateEmployee(employeeName, company);
	}

	public Employee? AddEmployee(string employeeName, int companyId)
	{
		if (_factory is null) return null;
		return _factory.CreateEmployee(employeeName, companyId);
	}

	public int AddEmployees(List<Employee> emplist, Company company)
	{
		if (company is null) throw new ArgumentNullException(nameof(company));
		if (emplist is null) throw new ArgumentNullException(nameof(emplist));

		foreach (var emp in company.Employees)
		{
			emp.Company = null;
		}
		company.Employees.Clear();

		foreach (var emp in emplist)
		{
			if (emp != null)
			{
				emp.CompanyId = company.Id;
				emp.Company = company;
				company.Employees.Add(emp);
			}
		}
		return company.Employees.Count;
	}

	public Employee? UpdateEmployee(Employee employee, Company company)
	{
		if (employee is null) throw new ArgumentNullException(nameof(employee));
		if (company is null) throw new ArgumentNullException(nameof(company));

		var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (existingCompany is null) return null;

		var existingEmployee = existingCompany.Employees.FirstOrDefault(e => e.Id == employee.Id);
		if (existingEmployee is null) return null;

		if (string.IsNullOrWhiteSpace(employee.Name)) throw new ArgumentException("Name cannot be null or empty.", nameof(employee));

		existingEmployee.Name = employee.Name;
		return existingEmployee;
	}

	public void RemoveEmployee(Employee employee, Company company)
	{
		if (employee is null || company is null) return;

		var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		if (existingCompany is null) return;

		var existingEmployee = existingCompany.Employees.FirstOrDefault(e => e.Id == employee.Id);
		if (existingEmployee is not null)
		{
			existingEmployee.Company = null;
			existingCompany.Employees.Remove(existingEmployee);
		}
	}

	public IEnumerable<Employee> GetEmployees(Company company)
	{
		if (company is null) return Enumerable.Empty<Employee>();

		var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
		return existingCompany?.Employees.ToList() ?? new List<Employee>();
	}

	public Employee? GetEmployee(int employeeId, int companyId)
	{
		if (employeeId <= 0 || companyId <= 0) return null;

		var company = GetCompany(companyId);
		return company?.Employees.FirstOrDefault(e => e.Id == employeeId);
	}
}