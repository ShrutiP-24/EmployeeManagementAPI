using EmployeeManagementAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

List<Employee> employees = new List<Employee>
{
    new Employee
    {
        Id = 1,
        Name = "Shruti",
        Department = "IT",
        Salary = 35000
    },
    new Employee
    {
        Id = 2,
        Name = "Rahul",
        Department = "HR",
        Salary = 30000
    }
};

// GET: All Employees
app.MapGet("/api/employees", () =>
{
    return Results.Ok(employees);
});

// GET: Employee By ID
app.MapGet("/api/employees/{id}", (int id) =>
{
    var employee = employees.FirstOrDefault(x => x.Id == id);

    return employee == null
        ? Results.NotFound("Employee not found")
        : Results.Ok(employee);
});

// POST: Add Employee
app.MapPost("/api/employees", (Employee employee) =>
{
    employee.Id = employees.Count == 0
        ? 1
        : employees.Max(x => x.Id) + 1;

    employees.Add(employee);

    return Results.Created(
        $"/api/employees/{employee.Id}", employee);
});

// PUT: Update Employee
app.MapPut("/api/employees/{id}", (int id, Employee updatedEmployee) =>
{
    var employee = employees.FirstOrDefault(x => x.Id == id);

    if (employee == null)
        return Results.NotFound("Employee not found");

    employee.Name = updatedEmployee.Name;
    employee.Department = updatedEmployee.Department;
    employee.Salary = updatedEmployee.Salary;

    return Results.Ok(employee);
});

// DELETE: Delete Employee
app.MapDelete("/api/employees/{id}", (int id) =>
{
    var employee = employees.FirstOrDefault(x => x.Id == id);

    if (employee == null)
        return Results.NotFound("Employee not found");

    employees.Remove(employee);

    return Results.Ok("Employee deleted successfully");
});

app.MapGet("/api/employees/search/{name}", (string name) =>
{
    var result = employees
        .Where(x => x.Name.Contains(
            name,
            StringComparison.OrdinalIgnoreCase))
        .ToList();

    return Results.Ok(result);
});

app.Run();