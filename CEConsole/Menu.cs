using libCompEmp;

namespace CEConsole;

public class Menu
{
	private readonly ApplicationContext _context;
	private readonly Repository _repo;

	public Menu()
	{
		var init = AppContextInitializer.Initialize();
		_context = init.context;
		_repo = init.repo;
	}

	public void Run()
	{
		while (true)
		{
			ViewUtils.ClearScreen();
			ViewUtils.PrintHeader("Консольный менеджер компаний и сотрудников");
			Console.WriteLine("Основное меню:");
			Console.WriteLine("1. Менеджмент компаний");
			Console.WriteLine("2. Менеджмент сотрудников");
			Console.WriteLine("3. Просмотр данных");
			Console.WriteLine("4. Очистить все данные");
			Console.WriteLine("0. Выход");

			var choice = ConsoleInput.ReadInt("Выберите пункт: ");
			switch (choice)
			{
				case 1: ManageCompanies(); break;
				case 2: ManageEmployees(); break;
				case 3: ViewData(); break;
				case 4: ClearAllData(); break;
				case 0: return;
				default: ViewUtils.PrintError("Неверный ввод. Нажмите любую клавишу..."); Console.ReadKey(); break;
			}
		}
	}

	private void ManageCompanies()
	{
		while (true)
		{
			ViewUtils.ClearScreen();
			ViewUtils.PrintHeader("Менеджмент компаний");

			var companies = _repo.GetCompanies().ToList();
			Console.WriteLine($"Всего компаний: {companies.Count}");
			if (companies.Any())
			{
				foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
				ViewUtils.PrintSeparator();
			}

			Console.WriteLine("1. Добавить компанию");
			Console.WriteLine("2. Добавить несколько компаний сразу");
			Console.WriteLine("3. Обновить компанию");
			Console.WriteLine("4. Удалить компанию");
			Console.WriteLine("5. Найти компанию по ID");
			Console.WriteLine("6. Получить все компании");
			Console.WriteLine("0. Назад");

			var choice = ConsoleInput.ReadInt("Выберите пункт: ");
			switch (choice)
			{
				case 1: AddCompany(); break;
				case 2: AddCompaniesBulk(); break;
				case 3: UpdateCompany(); break;
				case 4: DeleteCompany(); break;
				case 5: FindCompanyById(); break;
				case 6: ShowAllCompanies(); break;
				case 0: return;
				default: ViewUtils.PrintError("Неверный ввод."); Console.ReadKey(); break;
			}
		}
	}

	private void AddCompany()
	{
		ViewUtils.PrintHeader("Добавить компанию");
		var name = ConsoleInput.ReadString("Название компании: ");
		if (name == null) { ViewUtils.PrintError("Имя не может быть пустым."); Console.ReadKey(); return; }

		_repo.AddCompany(name);
		ViewUtils.PrintMessage("Компания добавлена. Нажмите любую клавишу...");
		Console.ReadKey();
	}

	private void AddCompaniesBulk()
	{
		ViewUtils.PrintHeader("Добавить несколько компаний");
		var count = ConsoleInput.ReadInt("Сколько компаний добавить? ");
		if (count <= 0) { ViewUtils.PrintError("Некорректное число."); Console.ReadKey(); return; }

		var newCompanies = new List<Company>();
		for (int i = 1; i <= count; i++)
		{
			var name = ConsoleInput.ReadString($"Название компании #{i}: ");
			if (name != null) newCompanies.Add(new Company(name, i));
		}

		_repo.AddCompanies(newCompanies);
		ViewUtils.PrintMessage($"Добавлено компаний: {newCompanies.Count}. Нажмите любую клавишу...");
		Console.ReadKey();
	}

	private void UpdateCompany()
	{
		ViewUtils.PrintHeader("Обновить компанию");
		var id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
		var company = _repo.GetCompany(id);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var newName = ConsoleInput.ReadString($"Текущее название: {company.Name}. Введите новое: ");
		if (newName != null)
		{
			_repo.UpdateCompany(new Company(newName, company.Id));
			ViewUtils.PrintMessage($"Обновлено: {newName}. Нажмите любую клавишу...");
		}
		Console.ReadKey();
	}

	private void DeleteCompany()
	{
		ViewUtils.PrintHeader("Удалить компанию");
		var id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
		var company = _repo.GetCompany(id);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		if (ConsoleInput.Confirm($"Удалить компанию {company.Name}? (yes/no): "))
		{
			_repo.RemoveCompany(company);
			ViewUtils.PrintMessage("Компания удалена. Нажмите любую клавишу...");
		}
		else ViewUtils.PrintMessage("Отменено.");
		Console.ReadKey();
	}

	private void FindCompanyById()
	{
		ViewUtils.PrintHeader("Найти компанию по ID");
		var id = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(id);
		if (company != null)
		{
			ViewUtils.PrintCompanyInfo(company);
			foreach (var e in company.Employees) ViewUtils.PrintEmployeeInfo(e);
		}
		else ViewUtils.PrintError("Компания не найдена.");
		Console.ReadKey();
	}

	private void ShowAllCompanies()
	{
		ViewUtils.PrintHeader("Все компании");
		var companies = _repo.GetCompanies().ToList();
		if (companies.Any())
			foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
		else ViewUtils.PrintMessage("Нет компаний.");
		Console.ReadKey();
	}

	private void ManageEmployees()
	{
		while (true)
		{
			ViewUtils.ClearScreen();
			ViewUtils.PrintHeader("Менеджмент сотрудников");

			var companies = _repo.GetCompanies().ToList();
			Console.WriteLine($"Доступно компаний: {companies.Count}");
			if (companies.Any())
			{
				foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
				ViewUtils.PrintSeparator();
			}
			else
			{
				ViewUtils.PrintError("Сначала добавьте компании.");
				Console.ReadKey();
				return;
			}

			Console.WriteLine("1. Добавить сотрудника (указать компанию)");
			Console.WriteLine("2. Добавить сотрудника по ID компании");
			Console.WriteLine("3. Добавить нескольких сотрудников сразу");
			Console.WriteLine("4. Обновить сотрудника");
			Console.WriteLine("5. Удалить сотрудника");
			Console.WriteLine("6. Получить всех сотрудников компании");
			Console.WriteLine("7. Найти сотрудника по ID и company ID");
			Console.WriteLine("0. Назад");

			var choice = ConsoleInput.ReadInt("Выберите пункт: ");
			switch (choice)
			{
				case 1: AddEmployeeWithCompany(); break;
				case 2: AddEmployeeByCompanyId(); break;
				case 3: AddEmployeesBulk(); break;
				case 4: UpdateEmployee(); break;
				case 5: DeleteEmployee(); break;
				case 6: ShowEmployees(); break;
				case 7: FindEmployeeById(); break;
				case 0: return;
				default: ViewUtils.PrintError("Неверный ввод."); Console.ReadKey(); break;
			}
		}
	}

	private void AddEmployeeWithCompany()
	{
		ViewUtils.PrintHeader("Добавить сотрудника");
		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var name = ConsoleInput.ReadString("Имя сотрудника: ");
		if (name == null) { ViewUtils.PrintError("Имя не может быть пустым."); Console.ReadKey(); return; }

		_repo.AddEmployee(name, company);
		ViewUtils.PrintMessage("Сотрудник добавлен. Нажмите любую клавишу...");
		Console.ReadKey();
	}

	private void AddEmployeeByCompanyId()
	{
		ViewUtils.PrintHeader("Добавить сотрудника по ID компании");
		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var name = ConsoleInput.ReadString("Имя сотрудника: ");
		if (name == null) { ViewUtils.PrintError("Имя не может быть пустым."); Console.ReadKey(); return; }

		_repo.AddEmployee(name, companyId);
		ViewUtils.PrintMessage("Сотрудник добавлен. Нажмите любую клавишу...");
		Console.ReadKey();
	}

	private void AddEmployeesBulk()
	{
		ViewUtils.PrintHeader("Добавить нескольких сотрудников");

		var companies = _repo.GetCompanies().ToList();
		Console.WriteLine("Доступные компании:");
		foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);

		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var count = ConsoleInput.ReadInt("Сколько сотрудников добавить? ");
		if (count <= 0) { ViewUtils.PrintError("Некорректное число."); Console.ReadKey(); return; }

		var list = new List<Employee>();
		for (int i = 1; i <= count; i++)
		{
			var name = ConsoleInput.ReadString($"Имя сотрудника #{i}: ");
			if (name != null) list.Add(new Employee(name, i, companyId));
		}

		_repo.AddEmployees(list, company);
		ViewUtils.PrintMessage($"Добавлено сотрудников: {list.Count}. Нажмите любую клавишу...");
		Console.ReadKey();
	}

	private void UpdateEmployee()
	{
		ViewUtils.PrintHeader("Обновить сотрудника");
		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var employees = _repo.GetEmployees(company).ToList();
		if (!employees.Any()) { ViewUtils.PrintError("В компании нет сотрудников."); Console.ReadKey(); return; }
		foreach (var e in employees) ViewUtils.PrintEmployeeInfo(e);

		var empId = ConsoleInput.ReadInt("ID сотрудника для обновления: ");
		var emp = _repo.GetEmployee(empId, companyId);
		if (emp == null) { ViewUtils.PrintError("Сотрудник не найден."); Console.ReadKey(); return; }

		var newName = ConsoleInput.ReadString($"Текущее имя: {emp.Name}. Введите новое: ");
		if (newName != null)
		{
			_repo.UpdateEmployee(new Employee(newName, emp.Id, companyId), company);
			ViewUtils.PrintMessage($"Обновлено: {newName}. Нажмите любую клавишу...");
		}
		Console.ReadKey();
	}

	private void DeleteEmployee()
	{
		ViewUtils.PrintHeader("Удалить сотрудника");
		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var employees = _repo.GetEmployees(company).ToList();
		if (!employees.Any()) { ViewUtils.PrintError("В компании нет сотрудников."); Console.ReadKey(); return; }
		foreach (var e in employees) ViewUtils.PrintEmployeeInfo(e);

		var empId = ConsoleInput.ReadInt("ID сотрудника для удаления: ");
		var emp = _repo.GetEmployee(empId, companyId);
		if (emp == null) { ViewUtils.PrintError("Сотрудник не найден."); Console.ReadKey(); return; }

		if (ConsoleInput.Confirm($"Удалить сотрудника {emp.Name}? (yes/no): "))
		{
			_repo.RemoveEmployee(emp, company);
			ViewUtils.PrintMessage("Сотрудник удален. Нажмите любую клавишу...");
		}
		else ViewUtils.PrintMessage("Отменено.");
		Console.ReadKey();
	}

	private void ShowEmployees()
	{
		ViewUtils.PrintHeader("Сотрудники компании");
		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var company = _repo.GetCompany(companyId);
		if (company == null) { ViewUtils.PrintError("Компания не найдена."); Console.ReadKey(); return; }

		var employees = _repo.GetEmployees(company).ToList();
		if (employees.Any())
			foreach (var e in employees) ViewUtils.PrintEmployeeInfo(e);
		else ViewUtils.PrintMessage("В компании нет сотрудников.");

		Console.ReadKey();
	}

	private void FindEmployeeById()
	{
		ViewUtils.PrintHeader("Найти сотрудника по ID");
		var companyId = ConsoleInput.ReadInt("ID компании: ");
		var empId = ConsoleInput.ReadInt("ID сотрудника: ");

		var emp = _repo.GetEmployee(empId, companyId);
		if (emp != null) ViewUtils.PrintEmployeeInfo(emp);
		else ViewUtils.PrintError("Сотрудник не найден.");
		Console.ReadKey();
	}

	private void ViewData()
	{
		ViewUtils.ClearScreen();
		ViewUtils.PrintHeader("Просмотр данных");
		var companies = _repo.GetCompanies().ToList();
		Console.WriteLine($"Всего компаний: {companies.Count}");

		foreach (var c in companies)
		{
			ViewUtils.PrintCompanyInfo(c);
			foreach (var e in c.Employees) ViewUtils.PrintEmployeeInfo(e);
			ViewUtils.PrintSeparator();
		}
		Console.ReadKey();
	}

	private void ClearAllData()
	{
		ViewUtils.PrintHeader("Очистка всех данных");
		if (ConsoleInput.Confirm("Удалить все данные? (yes/no): "))
		{
			_context.Companies.Clear();
			ViewUtils.PrintMessage("Данные очищены. Нажмите любую клавишу...");
		}
		else ViewUtils.PrintMessage("Отменено.");
		Console.ReadKey();
	}
}