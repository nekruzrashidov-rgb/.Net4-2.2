using Main;

var cars = new List<Car>
{
    new Car { Model = "Toyota Camry", Price = 28000, Color = "White", Year = 2022 },
    new Car { Model = "Honda Civic", Price = 22000, Color = "Blue", Year = 2021 },
    new Car { Model = "BMW X5", Price = 65000, Color = "Black", Year = 2023 },
    new Car { Model = "Mercedes C-Class", Price = 52000, Color = "Red", Year = 2022 },
    new Car { Model = "Hyundai Sonata", Price = 25000, Color = "Gray", Year = 2020 },
    new Car { Model = "Kia Sportage", Price = 31000, Color = "White", Year = 2023 },
    new Car { Model = "Volkswagen Golf", Price = 27000, Color = "Blue", Year = 2021 },
    new Car { Model = "Audi A4", Price = 48000, Color = "Black", Year = 2022 },
    new Car { Model = "Tesla Model 3", Price = 45000, Color = "Red", Year = 2023 },
    new Car { Model = "Buggati", Price = 100000, Color = "Yellow", Year = 2020 },
    new Car { Model = "Lambarghini", Price = 108000, Color = "Yellow", Year = 2020 },
    new Car { Model = "Ford Gt", Price = 400000, Color = "Yellow", Year = 2020 }
};

var orders = new List<Order>
{
    new Order { Customer = "Иван Иванов", Value = 1250.75m },
    new Order { Customer = "Мария Петрова", Value = 890.50m },
    new Order { Customer = "Алексей Сидоров", Value = 2340.00m },
    new Order { Customer = "Ольга Смирнова", Value = 675.25m },
    new Order { Customer = "Дмитрий Козлов", Value = 1540.80m },
    new Order { Customer = "Анна Морозова", Value = 980.00m },
    new Order { Customer = "Сергей Попов", Value = 3200.50m },
    new Order { Customer = "Екатерина Волкова", Value = 1450.00m },
    new Order { Customer = "Павел Орлов", Value = 750.90m },
    new Order { Customer = "Татьяна Лебедева", Value = 1870.25m }
};

var employees = new List<Employee>
{
    new Employee { Name = "Александр Иванов", Department = "IT", Position = "Senior Developer" },
    new Employee { Name = "Елена Смирнова", Department = "HR", Position = "HR Manager" },
    new Employee { Name = "Максим Петров", Department = "Sales", Position = "Sales Manager" },
    new Employee { Name = "Анна Козлова", Department = "IT", Position = "Junior Developer" },
    new Employee { Name = "Дмитрий Соколов", Department = "Marketing", Position = "Marketing Specialist" },
    new Employee { Name = "Ольга Морозова", Department = "Finance", Position = "Accountant" },
    new Employee { Name = "Сергей Волков", Department = "IT", Position = "Team Lead" },
    new Employee { Name = "Мария Орлова", Department = "Sales", Position = "Sales Representative" },
    new Employee { Name = "Игорь Лебедев", Department = "HR", Position = "Recruiter" },
    new Employee { Name = "Екатерина Попова", Department = "IT", Position = "QA Engineer" }
};

//Task1
// decimal avgcar = cars.AsParallel().Average(c => c.Price);
// var car = cars.AsParallel().Where(c => c.Price > avgcar);
//
// foreach (var item in car)
// {
//     Console.WriteLine(item.Model);
// }
//
// var car2 = cars.AsParallel().Sum(c => c.Price);
//


//Task2
// var avgprice = orders.GroupBy(o => o.Customer)
//     .Select(o => new
//     {
//         Customer = o.Key,
//         TotalValue = o.Sum(o => o.Value),
//         OrderCount = o.Count(),
//         AverageValue = o.Average(o => o.Value)
//     });
// foreach (var item in avgprice)
// {
//     Console.WriteLine($"Customer: {item.Customer}");
//     Console.WriteLine($"Total: {item.TotalValue}");
//     Console.WriteLine($"Count: {item.OrderCount}");
//     Console.WriteLine($"Average: {item.AverageValue}");
//     Console.WriteLine();
//     Console.WriteLine();
// }
//


//Query syntax
// var avgprice2 =
//     from order in orders
//     group order by order.Customer into g
//     select new
//     {
//         Customer = g.Key,
//         TotalValue = g.Sum(x => x.Value),
//         OrderCount = g.Count(),
//         AverageValue = g.Average(x => x.Value)
//     };


//Task3
// var topcar = cars
//     .OrderByDescending(o => o.Price)
//     .Select(o => new
//     {
//         Modell = o.Model,
//         Price = o.Price
//     }).Take(10);
//
// foreach (var item in topcar)
// {
//     Console.WriteLine($"{item.Modell} - {item.Price}");
// }
//
// //Query syntax
// var topcar2 =
//     (from car in cars
//     orderby car.Price descending 
//     select new
//     {
//         Modell = car.Model,
//         Pricce = car.Price
//     }).Take(10);
//
// foreach (var item in topcar2)
// {
//     Console.WriteLine($"{item.Modell} - {item.Pricce}");
//     Console.WriteLine();
// }    


//Task4
// var uniquecolor = cars
//     .AsParallel()
//     .Select(c => c.Color)
//     .Distinct()
//     .ToList();
//
//
// foreach (var item in uniquecolor)
// {
//     Console.WriteLine($"{item}");
// }
//
//
// //Query syntax
// var uniquecolor2 =
//     (from car in cars
//         select car.Color
//     ).Distinct().ToList();
// foreach (var item in uniquecolor2)
// {
//     Console.WriteLine($"{item}");
// }



//Task5
// var orderby = employees.OrderBy(e => e.Department).ThenBy(e => e.Position).ThenBy(e => e.Name )
//     .Select(emp => new
//     {
//         Department = emp.Department,
//         Position = emp.Position,
//         Name = emp.Name
//     }).ToList();
// foreach (var order in orderby)
// {
//     Console.WriteLine(order);
// }
//
//
// var orderby2 = 
//     from employee in employees
//     orderby employee.Department, employee.Position,  employee.Name
//     select  employee;