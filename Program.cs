using Microsoft.EntityFrameworkCore;
using WarehouseApp;
using WarehouseApp.Models;

class Program
{
    static void Main(string[] args)
    {
        using var db = new AppDbContext();

        if (!db.Suppliers.Any())
        {
            Console.WriteLine("База пустая — добавляем тестовые данные...");

            var cat1 = new Category { Name = "Цемент" };
            var cat2 = new Category { Name = "Арматура" };
            var cat3 = new Category { Name = "Кирпич" };

            db.Categories.AddRange(cat1, cat2, cat3);
            db.SaveChanges();  // категории получили Id

            var mat1 = new Material { CategoryId = cat1.Id, Name = "Цемент М500", Unit = "кг", MinStock = 500 };
            var mat2 = new Material { CategoryId = cat1.Id, Name = "Цемент М400", Unit = "кг", MinStock = 300 };
            var mat3 = new Material { CategoryId = cat2.Id, Name = "Арматура А500 Ø12", Unit = "м", MinStock = 2000 };
            var mat4 = new Material { CategoryId = cat3.Id, Name = "Кирпич керамический", Unit = "шт", MinStock = 5000 };

            db.Materials.AddRange(mat1, mat2, mat3, mat4);
            db.SaveChanges();  // теперь материалы получили Id

            var склад1 = new Warehouse { Name = "Центральный", Address = "ул. Строителей 5" };
            var склад2 = new Warehouse { Name = "Западный", Address = "пос. Солнечный" };

            db.Warehouses.AddRange(склад1, склад2);
            db.SaveChanges();  // склады получили Id

            db.Stocks.AddRange(
                new Stock { MaterialId = mat1.Id, WarehouseId = склад1.Id, Quantity = 1200 },
                new Stock { MaterialId = mat1.Id, WarehouseId = склад2.Id, Quantity = 450 },
                new Stock { MaterialId = mat3.Id, WarehouseId = склад1.Id, Quantity = 3500 },
                new Stock { MaterialId = mat4.Id, WarehouseId = склад1.Id, Quantity = 12000 }
            );

            db.SaveChanges();

            var sup1 = new Supplier { Name = "ООО Цемент-Снаб", Phone = "+7(495)123-45-67", ContactPerson = "Иван Иванов" };
            var sup2 = new Supplier { Name = "АрматураПром", Phone = "+7(812)987-65-43" };

            db.Suppliers.AddRange(sup1, sup2);
            db.SaveChanges();

            Console.WriteLine("Всё добавлено: категории, материалы, склады, остатки, поставщики!");
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Учёт складских запасов ===\n");
            Console.WriteLine("1. Показать все материалы");
            Console.WriteLine("2. Показать остатки на складах");
            Console.WriteLine("3. Показать материалы, которые заканчиваются");
            Console.WriteLine("4. Добавить поставку материалов");
            Console.WriteLine("5. Удалить запись поставки");
            Console.WriteLine("6. Показать все поставки");
            Console.WriteLine("7. Изменить минимальный остаток материала");
            Console.WriteLine("0. Выход");

            Console.Write("\nВыбери: ");
            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    ShowAllMaterials(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;
                
                case "2":
                    ShowStocks(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;
                case "3":
                    ShowLowStocks(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;

                case "4":
                    CreateMovements(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;
                case "5":
                    DeleteMovements(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;
                case "6":
                    ShowAllMovements(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;
                case "7":
                    ChangeMinMaterial(db);
                    Console.WriteLine("\nНажми любую клавишу...");
                    Console.ReadKey(true);
                    break;
                case "0":
                    Console.WriteLine("Пока!");
                    return;

                default:
                    Console.WriteLine("Выбери нормально, а то пиздец");
                    Console.ReadKey(true);
                    break;
            }
        }
    }

    static void ShowAllMaterials(AppDbContext db)
    {
        var materials = db.Materials
            .Include(m => m.Category)
            .ToList();

        Console.WriteLine("\n=== Все материалы ===");

        if (materials.Count == 0)
        {
            Console.WriteLine("Пока материалов нет.");
            return;
        }   
        Console.WriteLine($"{"Номер", -6} | {"Материал",-30} | {"Категория",-20} | {"Мин. остаток",10} | {"Ед."}");
        Console.WriteLine(new string('-', 75));

        int count = 1;
        foreach (var m in materials)
        {
            Console.WriteLine(
                $"{count, -6} | " +
                $"{m.Name,-30} | " +
                $"{m.Category?.Name ?? "без категории",-20} | " +
                $"{m.MinStock,12} | " +
                $"{m.Unit}"
            );
            count++;
        }
    }

    static void ShowStocks(AppDbContext db)
    {
        var stocks = db.Stocks.Include(s => s.Material).ThenInclude(m => m.Category).Include(s => s.Warehouse).ToList();

        Console.WriteLine("\n=== Остатки на складах ===");

        if (stocks.Count == 0)
        {
            Console.WriteLine("Остатков нет.");
            return;
        }

        // заголовок таблицы
        Console.WriteLine($"{"Материал",-30} | {"Склад",-20} | {"Количество",10} | {"Ед."}");
        Console.WriteLine(new string('-', 75));

        foreach(var stock in stocks)
        {
            Console.WriteLine(
                $"{stock.Material.Name,-30} | " +
                $"{stock.Warehouse.Name,-20} | " +
                $"{stock.Quantity,10} | " +
                $"{stock.Material.Unit}" 
                );
        }
        Console.WriteLine("");
        Console.WriteLine($"=== Общий запас на всех складах ===");
        Console.WriteLine(new string('-', 75));
        var totalQuanityUnit = stocks
        .GroupBy(s => s.Material.Unit)
        .Select(
            g => new{
                Unit = g.Key,
                Total = g.Sum(s => s.Quantity),
            }).OrderByDescending(x => x.Total).ToList();
        Console.WriteLine($"{"Количество", 10} | {"Ед."}");
        Console.WriteLine(new string('-', 75));
        foreach (var item in totalQuanityUnit)
        {
            Console.WriteLine(
            $"{item.Total,-10} | " + 
            $"{item.Unit} "
            );
        }
    }

    static void ShowLowStocks(AppDbContext db)
    {
        //var stocks = db.Stocks.Include(s => s.Material).Where(s => s.Quantity <= s.Material.MinStock).OrderBy(s => s.Material.MinStock - s.Quantity).Include(s => s.Warehouse).ToList();
        var stocks = db.Stocks
            .Include(s => s.Material)
            .Include(s => s.Warehouse)
            .Where(s => s.Material != null && s.Quantity < s.Material.MinStock)
            .ToList()
            .OrderByDescending(s => s.Material.MinStock - s.Quantity)
            .ToList();
        
        
        
        Console.WriteLine("\n=== Заканчивающиеся материалы ===");
        if (stocks.Count == 0)
        {
            Console.WriteLine("Все материалы в достаточном количестве.");
            return;
        }

        Console.WriteLine($"{"Материал",-30} | {"Склад",-20} | {"Остаток",10} | {"Мин.",10} | {"Ед.",-6}");
        Console.WriteLine(new string('-', 75));

        foreach( var stock in stocks)
        {
            Console.WriteLine(
                $"{stock.Material.Name,-30} | " +
                $"{stock.Warehouse.Name,-20} | " +
                $"{stock.Quantity,10} | " +
                $"{stock.Material.MinStock,10} | " + 
                $"{stock.Material.Unit,-6}" 
            
            );
        }

    }

    static void CreateMovements(AppDbContext db)
    {
        //Показываем все материалы
        var materials = db.Materials
            .Include(m => m.Category)
            .ToList();
        Console.WriteLine("\n=== Все материалы ===");

        if (materials.Count == 0)
        {
            Console.WriteLine("Пока материалов нет.");
            return;
        }   
        Console.WriteLine($"{"Материал",-30} | {"Категория",-20} | {"Мин. остаток",10} | {"Ед."}");
        Console.WriteLine(new string('-', 75));
        int count = 1;
        foreach (var m in materials)
        {
            Console.WriteLine(
                $"{count} | " +
                $"{m.Name,-30} | " +
                $"{m.Category?.Name ?? "без категории",-20} | " +
                $"{m.MinStock,12} | " +
                $"{m.Unit}"
            );
            count++;
        }
        Console.Write("Выберите номер материала: ");
        //Выбираем материал
        if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > materials.Count)
        {
            Console.WriteLine("Нормально номер введите, от 1 до " + materials.Count);
            Console.ReadKey(true);
            return;
        }
        int materialChoosen = num - 1;
        //______________________________________________________

        //Показываем все склады
        var warehouses = db.Warehouses.ToList();
        Console.WriteLine("\n=== Все склады ===");

        if (warehouses.Count == 0)
        {
            Console.WriteLine("Пока складов нет.");
            return;
        }   
        Console.WriteLine($"{"Название",-30} | {"Адрес",-20}");
        Console.WriteLine(new string('-', 75));
        
        count = 1;
        foreach (var w in warehouses)
        {
            Console.WriteLine(
                $"{count} | " +
                $"{w.Name,-30} | " +
                $"{w.Address,-20}"
            );
            count++;
        }
        Console.Write("Выберите номер склада: ");
        //Выбираем склад
        if (!int.TryParse(Console.ReadLine(), out num) || num < 1 || num > warehouses.Count)
        {
            Console.WriteLine("Нормально номер введите, от 1 до " + warehouses.Count);
            Console.ReadKey(true);
            return;
        }
        int warehouseChoosen = num - 1;
        //_________________________________________________________

        //Показываем всех поставщиков
        var suppliers = db.Suppliers.ToList();
        Console.WriteLine("\n=== Все поставщики ===");

        if (suppliers.Count == 0)
        {
            Console.WriteLine("Пока поставщиков нет.");
            return;
        }   
        Console.WriteLine($"{"Название",-30} | {"Номер телефона",-20} | {"Контактное лицо"}");
        Console.WriteLine(new string('-', 75));
        
        count = 1;
        foreach (var s in suppliers)
        {
            Console.WriteLine(
                $"{count} | " +
                $"{s.Name,-30} | " +
                $"{s.Phone,-20} | " +
                $"{s.ContactPerson ?? "Не имеется"}"
            );
            count++;
        }
        Console.Write("Выберите номер поставщика: ");
        //Выбираем поставщика
        if (!int.TryParse(Console.ReadLine(), out num) || num < 1 || num > suppliers.Count)
        {
            Console.WriteLine("Нормально номер введите, от 1 до " + suppliers.Count);
            Console.ReadKey(true);
            return;
        }
        int suppliersChoosen = num - 1;
        //______________________________________________________________
        Console.Write($"Введите количество материала в {materials[materialChoosen].Unit}: ");
        if (!int.TryParse(Console.ReadLine(), out num) || num < 1)
        {
            Console.WriteLine("Нормально введите количество");
            Console.ReadKey(true);
            return;
        }
        int quantityChoosen = num;
        
  
        //Ищем остаток, если есть к нему добавляем, если нет, то создаём
        using var transaction = db.Database.BeginTransaction();
        int materialId = materials[materialChoosen].Id;
        int warehouseId = warehouses[warehouseChoosen].Id;


        var haveStocks = db.Stocks.FirstOrDefault(s => s.Material.Id == materialId && s.Warehouse.Id == warehouseId);

        if (haveStocks != null)
        {
            haveStocks.Quantity += quantityChoosen;
        }
        else
        {
            //Здесь надо создать новую запись в Stocks
            db.Stocks.Add(
                new Stock { MaterialId = materialId, WarehouseId = warehouseId, Quantity = quantityChoosen }
            );
            db.SaveChanges();
        }
        Console.Write("Введите комментарий к поставке: ");
        string comment = Console.ReadLine();

        db.Movements.Add(new Movements
        {
            MaterialId = materialId,
            WarehouseId = warehouseId,
            SupplierId = suppliers[suppliersChoosen].Id,
            Quantity = quantityChoosen,
            MovementDate = DateTime.Now,
            Comment = comment
        });
        try{
            db.SaveChanges();
            transaction.Commit();
            Console.WriteLine("Поставка успешно добавлена, остаток обновлён");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
        }
    
    }

    static void DeleteMovements(AppDbContext db)
    {
        var movements = db.Movements
        .Include(m => m.Material)
        .Include(m => m.Warehouse)
        .Include(m => m.Supplier)
        .ToList();
        Console.WriteLine(new string('-', 75));
        Console.WriteLine("\n=== Все поставки ===");

        if (movements.Count == 0)
        {
            Console.WriteLine("Пока поставок нет.");
            return;
        }   
        Console.WriteLine($"{"Номер", -6} | {"Склад", -16} | {"Поставщик", -16} | {"Материал", -23} | {"Количество", -10} | {"Дата", -18} | {"Комментарий", -20}");
        Console.WriteLine(new string('-', 75));
        
        int count = 1;
        foreach (var m in movements)
        {
            Console.WriteLine(
                $"{count,-6} | " +
                $"{m.Warehouse?.Name  ?? "—",-16} | " +
                $"{m.Supplier?.Name   ?? "—",-16} | " +
                $"{m.Material?.Name   ?? "—",-23} | " +
                $"{m.Quantity,-10} | " +
                $"{m.MovementDate:dd.MM.yy HH:mm,-18} | " +
                $"{m.Comment ?? "—",-20}"
                );
        }
        Console.Write("Выберите поставку: ");
        if (!int.TryParse(Console.ReadLine(),out int num) || num < 1 || num > movements.Count)
        {
            Console.WriteLine("Нормально номер введите, от 1 до " + movements.Count);
            Console.ReadKey(true);
            return;
        }
        int movementsChoosen = num - 1;
        var movementToDelete = movements[movementsChoosen];

        Console.WriteLine("ВЫ точно хотите удалить запись о поставке?(yes/no) ");
        string answer = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
        if (answer.StartsWith("yes") || answer == "y")
        {
            using var transaction = db.Database.BeginTransaction();
            try
            {
                db.Movements.Remove(movementToDelete);
                db.SaveChanges();
                Console.WriteLine("Запись о поставке успешно удалена!");
                transaction.Commit();
                Console.ReadKey(true);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine(ex);
                Console.ReadKey(true);
                return;
            }
        }
        else
        {
            Console.WriteLine("Удаление отменено");
            Console.ReadKey(true);
            return;
        }

        Console.Clear();
    }

    static void ShowAllMovements(AppDbContext db)
    {
        var movements = db.Movements
        .Include(m => m.Material)
        .Include(m => m.Warehouse)
        .Include(m => m.Supplier)
        .OrderByDescending(m => m.MovementDate)
        .ToList();
        Console.WriteLine("Выберите поставку");
        Console.WriteLine(new string('-', 75));
        Console.WriteLine("\n=== Все поставки ===");

        if (movements.Count == 0)
        {
            Console.WriteLine("Пока поставок нет.");
            return;
        }   
        Console.WriteLine($"{"Склад", -16} | {"Поставщик", -16} | {"Материал", -16} | {"Количество", -10} | {"Дата", -18} | {"Комментарий", -20}");
        Console.WriteLine(new string('-', 75));
        
        int count = 1;
        foreach (var m in movements)
        {
            Console.WriteLine(
                $"{m.Warehouse?.Name  ?? "—",-16} | " +
                $"{m.Supplier?.Name   ?? "—",-16} | " +
                $"{m.Material?.Name   ?? "—",-16} | " +
                $"{m.Quantity,-10} | " +
                $"{m.MovementDate:dd.MM.yy HH:mm,-18} | " +
                $"{m.Comment ?? "—",-20}"
                );
        }
    }

    static void ChangeMinMaterial(AppDbContext db)
    {
        ShowAllMaterials(db);  // показываем список
        Console.Write("Номер материала для изменения мин. остатка: ");
        if (!int.TryParse(Console.ReadLine(), out int num) || num < 1) return;

        var materials = db.Materials.ToList();
        if (num > materials.Count) { Console.WriteLine("Неверный номер"); return; }

        var mat = materials[num-1];
        Console.Write($"Текущий Минимальный остаток = {mat.MinStock}. Новый: ");
        if (int.TryParse(Console.ReadLine(), out int newMin))
        {
            mat.MinStock = newMin;
            db.SaveChanges();
            Console.WriteLine("Обновлено.");
        }
    }
}