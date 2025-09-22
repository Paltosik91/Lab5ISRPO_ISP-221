//void SayHello() => Console.WriteLine("Hello");
//
//void SayHello2() => Console.WriteLine("Hello");
//void SayHello() {
//    Console.WriteLine("Hello");
//}
//SayHello();
//Console.Write("Введите ваше имя: ");
//string name = Console.ReadLine();

//Console.Write("Введите ваш язык (русский, немецкий, английский: ");
//string language = Console.ReadLine().ToLower();

//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
//switch(language) {
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    case "английский": SayHelloEn(); break;
//    default: Console.WriteLine("Язык не найден"); break;
//}

//void Print(string message) {
//    Console.WriteLine(message);
//}
//void Sum(int x, int y) {
//    int result = x + y;
//    Console.WriteLine(result);
//}
//Sum(12, 12);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);

//void PrintPerson(string personName = "Неизвестный", int age = 18, string vuz = "Неизвестно") {
//    Console.WriteLine($"Имя: {personName}, возраст: {age}, вуз - {vuz}");
//}
//PrintPerson();
//PrintPerson("Тимофей", 20, "ВФ ВолГУ");
//PrintPerson(vuz: "ВФ ВолГУ", age: 20, personName: "Андрей");

//string GetMessage() {
//    return "Hello";
//    Console.WriteLine("Hello");
//}
//int GetNumber() => 4;

//var result = GetMessage();
//Console.WriteLine(result);
//Console.WriteLine(GetMessage());

//int Sum(int a, int b) => a + b;
//var sum = Sum(10, 20);
//Console.WriteLine(sum);
//Console.WriteLine(Sum(34, 45));

//Console.WriteLine("Введите ваш возраст: ");
//int number = Convert.ToInt32(Console.ReadLine());

//void CheckValue(int number) {
//    if (number < 0) {
//        Console.WriteLine("Число отрицательное");
//        //return;
//    }
//    Console.WriteLine("Число положительное");
//}
//CheckValue(number);

//Random random = new Random();
//int number = random.Next(1, 100);
//Console.WriteLine(number);

//void ShowWelcomeMessage() => Console.WriteLine("Здравствуйте!");
//void ShowGoodbyeMessage() => Console.WriteLine("Хорошего дня!");
//string GetWeather() {
//    string[] weathers = ["Солнечно", "Пасмурно", "Cнежно", "Дождливо", "Ураган"];
//    Random random = new();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//ShowWelcomeMessage();
//Console.WriteLine($"Погода на сегодня: {GetWeather()}");
//ShowGoodbyeMessage();

int Factoriral(int n) {
    if (n == 1) return 1;
    return n * Factoriral(n - 1);
}
Console.WriteLine(Factoriral(5));