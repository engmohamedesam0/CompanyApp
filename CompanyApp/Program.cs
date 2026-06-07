using CompanyApp.Models;
using Microsoft.EntityFrameworkCore;

bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine("Company Management System :");
    Console.WriteLine("║------------ Add -------------║");
    Console.WriteLine("  1. Add Department               ");
    Console.WriteLine("  2. Add Employee                 ");
    Console.WriteLine("  3. Add Project                  ");
    Console.WriteLine("  4. Assign Employee to Project   ");
    Console.WriteLine("║---------- Display -----------║");
    Console.WriteLine("  5. Display Departments          ");
    Console.WriteLine("  6. Display Employees            ");
    Console.WriteLine("  7. Display Projects             ");
    Console.WriteLine("  0. Exit                         ");
    Console.Write("\nYour choice: ");

    string choice = Console.ReadLine()?.Trim() ?? "";

    switch (choice)
    {
        case "1": AddDepartment();              break;
        case "2": AddEmployee();                break;
        case "3": AddProject();                 break;
        case "4": AssignEmployeeToProject();    break;
        case "5": DisplayDepartments();         break;
        case "6": DisplayEmployees();           break;
        case "7": DisplayProjects();            break;
        case "0": running = false;              break;
        default:
            Console.WriteLine("\nInvalid choice. Press any key...");
            Console.ReadKey();
            break;
    }
}

Console.WriteLine("\nGoodbye!");


//  ADD 

void AddDepartment()
{
    Console.Clear();
    Console.WriteLine("=== Add Department ===\n");

    Console.Write("Department Name: ");
    string name = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("\nName cannot be empty.");
        Console.ReadKey();
        return;
    }

    using var context = new CompanyDbContext();

    var dept = new Department { Name = name };
    context.Departments.Add(dept);
    context.SaveChanges();

    Console.WriteLine($"\n✔ Department added! ID: {dept.DepartmentId}");
    Console.ReadKey();
}

void AddEmployee()
{
    Console.Clear();
    Console.WriteLine("=== Add Employee ===\n");

    using var context = new CompanyDbContext();

    var departments = context.Departments.AsNoTracking().ToList();

    if (!departments.Any())
    {
        Console.WriteLine("No departments found. Please add a department first.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Departments:");
    foreach (var d in departments)
        Console.WriteLine($"  [{d.DepartmentId}] {d.Name}");

    Console.Write("\nFirst Name: ");
    string firstName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Last Name: ");
    string lastName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Department ID: ");
    if (!int.TryParse(Console.ReadLine(), out int deptId) ||
        !departments.Any(d => d.DepartmentId == deptId))
    {
        Console.WriteLine("\nInvalid Department ID.");
        Console.ReadKey();
        return;
    }

    if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
    {
        Console.WriteLine("\nName fields cannot be empty.");
        Console.ReadKey();
        return;
    }

    var employee = new Employee
    {
        FirstName = firstName,
        LastName  = lastName,
        DepartmentId = deptId
    };

    context.Employees.Add(employee);
    context.SaveChanges();

    Console.WriteLine($"\n✔ Employee added! ID: {employee.EmployeeId}");
    Console.ReadKey();
}

void AddProject()
{
    Console.Clear();
    Console.WriteLine("=== Add Project ===\n");

    Console.Write("Project Name: ");
    string name = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("\nName cannot be empty.");
        Console.ReadKey();
        return;
    }

    Console.Write("Start Date (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly startDate))
    {
        Console.WriteLine("\nInvalid date format.");
        Console.ReadKey();
        return;
    }

    Console.Write("End Date (yyyy-MM-dd) or press Enter to skip: ");
    string endInput = Console.ReadLine()?.Trim() ?? "";
    DateOnly? endDate = null;

    if (!string.IsNullOrEmpty(endInput))
    {
        if (!DateOnly.TryParse(endInput, out DateOnly parsedEnd))
        {
            Console.WriteLine("\nInvalid date format.");
            Console.ReadKey();
            return;
        }
        endDate = parsedEnd;
    }

    using var context = new CompanyDbContext();

    var project = new Project
    {
        Name      = name,
        StartDate = startDate,
        EndDate   = endDate
    };

    context.Projects.Add(project);
    context.SaveChanges();

    Console.WriteLine($"\n✔ Project added! ID: {project.ProjectId}");
    Console.ReadKey();
}

void AssignEmployeeToProject()
{
    Console.Clear();
    Console.WriteLine("=== Assign Employee to Project ===\n");

    using var context = new CompanyDbContext();

    var employees = context.Employees.AsNoTracking().ToList();
    var projects  = context.Projects.AsNoTracking().ToList();

    if (!employees.Any() || !projects.Any())
    {
        Console.WriteLine("Make sure you have both Employees and Projects added first.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Employees:");
    foreach (var e in employees)
        Console.WriteLine($"  [{e.EmployeeId}] {e.FirstName} {e.LastName}");

    Console.Write("\nEmployee ID: ");
    if (!int.TryParse(Console.ReadLine(), out int empId) ||
        !employees.Any(e => e.EmployeeId == empId))
    {
        Console.WriteLine("\nInvalid Employee ID.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("\nProjects:");
    foreach (var p in projects)
        Console.WriteLine($"  [{p.ProjectId}] {p.Name}");

    Console.Write("\nProject ID: ");
    if (!int.TryParse(Console.ReadLine(), out int projId) ||
        !projects.Any(p => p.ProjectId == projId))
    {
        Console.WriteLine("\nInvalid Project ID.");
        Console.ReadKey();
        return;
    }

    bool alreadyAssigned = context.EmployeeProjects
        .Any(ep => ep.EmployeeId == empId && ep.ProjectId == projId);

    if (alreadyAssigned)
    {
        Console.WriteLine("\nThis employee is already assigned to this project.");
        Console.ReadKey();
        return;
    }

    Console.Write("Role (e.g. Developer, Tester): ");
    string role = Console.ReadLine()?.Trim() ?? "Member";

    var ep = new EmployeeProject
    {
        EmployeeId = empId,
        ProjectId  = projId,
        Role       = string.IsNullOrEmpty(role) ? "Member" : role
    };

    context.EmployeeProjects.Add(ep);
    context.SaveChanges();

    Console.WriteLine("\n✔ Assignment saved successfully!");
    Console.ReadKey();
}

//  DISPLAY 

void DisplayDepartments()
{
    Console.Clear();
    Console.WriteLine("=== Departments ===\n");

    using var context = new CompanyDbContext();

    var departments = context.Departments
        .Include(d => d.Employees)
        .AsNoTracking()
        .ToList();

    if (!departments.Any())
    {
        Console.WriteLine("No departments found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"{"ID",-5} {"Name",-25} {"Employees",-10}");
    Console.WriteLine(new string('-', 40));

    foreach (var d in departments)
        Console.WriteLine($"{d.DepartmentId,-5} {d.Name,-25} {d.Employees.Count,-10}");

    Console.WriteLine($"\nTotal: {departments.Count} departments.");
    Console.ReadKey();
}

void DisplayEmployees()
{
    Console.Clear();
    Console.WriteLine("=== Employees ===\n");

    using var context = new CompanyDbContext();

    var employees = context.Employees
        .Include(e => e.Department)
        .AsNoTracking()
        .ToList();

    if (!employees.Any())
    {
        Console.WriteLine("No employees found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"{"ID",-5} {"First Name",-15} {"Last Name",-15} {"Department",-20}");
    Console.WriteLine(new string('-', 55));

    foreach (var e in employees)
        Console.WriteLine($"{e.EmployeeId,-5} {e.FirstName,-15} {e.LastName,-15} {e.Department?.Name ?? "N/A",-20}");

    Console.WriteLine($"\nTotal: {employees.Count} employees.");
    Console.ReadKey();
}

void DisplayProjects()
{
    Console.Clear();
    Console.WriteLine("=== Projects ===\n");

    using var context = new CompanyDbContext();

    var projects = context.Projects
        .Include(p => p.EmployeeProjects)
            .ThenInclude(ep => ep.Employee)
        .AsNoTracking()
        .ToList();

    if (!projects.Any())
    {
        Console.WriteLine("No projects found.");
        Console.ReadKey();
        return;
    }

    foreach (var p in projects)
    {
        string end = p.EndDate.HasValue ? p.EndDate.Value.ToString() : "Ongoing";
        Console.WriteLine($"[{p.ProjectId}] {p.Name}  |  Start: {p.StartDate}  |  End: {end}");

        if (p.EmployeeProjects.Any())
        {
            Console.WriteLine("    Assigned Employees:");
            foreach (var ep in p.EmployeeProjects)
                Console.WriteLine($"      - {ep.Employee.FirstName} {ep.Employee.LastName}  ({ep.Role})");
        }
        else
        {
            Console.WriteLine("    No employees assigned yet.");
        }

        Console.WriteLine();
    }

    Console.WriteLine($"Total: {projects.Count} projects.");
    Console.ReadKey();
}
