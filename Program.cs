using System.Security.Cryptography;

Console.WriteLine("Границы целочисленных типов");
Console.WriteLine($"byte:  {byte.MinValue} .. {byte.MaxValue}");
Console.WriteLine($"short: {short.MinValue} .. {short.MaxValue}");
Console.WriteLine($"int:   {int.MinValue} .. {int.MaxValue}");
Console.WriteLine($"long:  {long.MinValue} .. {long.MaxValue}");

Console.WriteLine();
Console.WriteLine("Границы дробных типов");
Console.WriteLine($"float:  {float.MinValue} .. {float.MaxValue}");
Console.WriteLine($"double:  {double.MinValue} .. {double.MaxValue}");
Console.WriteLine($"decimal:  {decimal.MinValue} .. {decimal.MaxValue}");

Console.WriteLine();
Console.WriteLine("Перезаполнение byte");

byte maxByte = 255;
byte overFlowed = (byte)(maxByte + 1);
Console.WriteLine($"255 + 1 для byte = {overFlowed}");

Console.WriteLine();
Console.WriteLine("char");

char firstLetter = 'A';
char separator = '-';
int charAsNumber = firstLetter;

Console.WriteLine($"Символ: {firstLetter}, разделитель:{separator} ");
Console.WriteLine($"Код символа '{firstLetter} в Unicode: {charAsNumber}");
Console.WriteLine($"Табуляция:\tпосле таба");
Console.WriteLine($"Перенос:\nпосле переноса");

Console.WriteLine();
Console.WriteLine("decimal против double");

double priceDouble = 0.1 + 0.2;
decimal priceDecimal = 0.1m + 0.2m;

Console.WriteLine($"double: 0.1 + 0.2 = {priceDouble}");
Console.WriteLine($"decimal: 0.1 + 0.2 = {priceDecimal}");

Console.WriteLine();
Console.WriteLine("var");

var studentAge = 20;
var gpa = 4.75;
var fullName = "Смирнова А.С.";

Console.WriteLine($"{fullName}, возраст {studentAge}, средний балл {gpa}");


Console.WriteLine();
Console.WriteLine("Ввод текста");

Console.Write("Введите ваше имя: ");
string enteredName = Console.ReadLine();

Console.Write("Введите название вашей группы: ");
string enteredGroup = Console.ReadLine();

Console.WriteLine($"Здравствуйте, {enteredName} из группы {enteredGroup}!");

Console.WriteLine();
Console.WriteLine("Ввод чисел: Convert и Parce");

Console.Write("Введите ваш год рождения: ");
string birthYearInput = Console.ReadLine();

int birthYearConvert = Convert.ToInt32(birthYearInput);
int birthYearParce = int.Parse(birthYearInput);

Console.WriteLine($"Convert.ToInt32: {birthYearConvert}");
Console.WriteLine($"int.Parce:       {birthYearParce}");
Console.WriteLine($"В 2030 году вам будет: {2030 - birthYearConvert} лет");


Console.WriteLine();
Console.WriteLine("Ввод чисел: TryParce");

Console.Write("Введите количество прочитанных книг за семестр: ");
string booksInput = Console.ReadLine();

bool wasSuccessful = int.TryParse(booksInput, out int booksCount);

Console.WriteLine($"Удалось преобразовать: {wasSuccessful}");
Console.WriteLine($"Значение переменной booksCount: {booksCount}");


Console.Write("Введите имя и фамилию: ");
string fullName = Console.ReadLine() ?? "";

Console.Write("Введите группу: ");
string group = Console.ReadLine() ?? "";

Console.Write("Введите год рождения: ");
int birthYear = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Введите средний балл: ");
double gpa = double.Parse(Console.ReadLine()!.Replace(',', '.'), 
    System.Globalization.CultureInfo.InvariantCulture);

Console.Write("Введите любимую букву: ");
char favLetter = Console.ReadLine()![0];

int ageIn2030 = 2030 - birthYear;
bool isHighGpa = gpa >= 4.0;

Console.WriteLine();
Console.WriteLine("Анкета");
Console.WriteLine($"{fullName}, группа {group}");
Console.WriteLine($"Год рождения: {birthYear} (в 2030 будет {ageIn2030} год)");
Console.WriteLine($"Средний балл: {gpa}");
Console.WriteLine($"Любимая буква: {favLetter}");
Console.WriteLine($"Балл >= 4.0: {isHighGpa}");