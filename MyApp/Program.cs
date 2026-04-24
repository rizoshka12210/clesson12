using lesson_12.Domain;

//Classtask
//1
// Shop shop = new Shop();
// Phone phone1 = new Phone();
// phone1.Name = "iPhone";
// phone1.Brand = "Apple";
// phone1.Price = 1200;
// Phone phone2 = new Phone();
// phone2.Name = "Galaxy";
// phone2.Brand = "Samsung";
// phone2.Price = 900;
// Car car1 = new Car();
// car1.Name = "Toyota";
// car1.Model = "Camry";
// car1.Price = 25000;
// Car car2 = new Car();
// car2.Name = "BMW";
// car2.Model = "X5";
// car2.Price = 60000;
// shop.AddProduct(phone1);
// shop.AddProduct(phone2);
// shop.AddProduct(car1);
// shop.AddProduct(car2);
// Console.WriteLine("Products in shop:");
// shop.PrintProductList();
// Console.WriteLine("Adding new product:");
// Phone phone3 = new Phone();
// phone3.Name = "Redmi";
// phone3.Brand = "Xiaomi";
// phone3.Price = 500;
// shop.AddProduct(phone3);
// shop.PrintProductList();
// Console.WriteLine("\nRemoving one product:");
// shop.RemoveProduct(phone1);
// shop.PrintProductList();


//Hometask
//1
// SmartPhone phone = new SmartPhone(8, 128, "Touch", 5);
// phone.PrintInfo();
// phone.TakeSelfie();
// Console.WriteLine();
// Laptop laptop = new Laptop(16, 512, "Mechanical", 2.2);
// laptop.PrintInfo();
// laptop.WeightCheck();


//2
PassengerCar car = new PassengerCar("Toyota", 180, 4, 5);
car.PrintInfo();
Console.WriteLine();
CargoPlane plane = new CargoPlane("Boeing", 900, 2, 20000);
plane.PrintInfo();
Console.WriteLine();
Train train = new Train("FastTrain", 200, 10);
train.PrintInfo();
