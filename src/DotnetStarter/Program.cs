// Simpelt .NET starter-program.
// Kør det med F5 i VS Code, eller fra terminalen med:
//     dotnet run --project src/DotnetStarter

using DotnetStarter;

Console.WriteLine("Hej! Velkommen til dit .NET starter-projekt 🚀");
Console.Write("Hvad hedder du? ");
var navn = Console.ReadLine();

Console.WriteLine($"Godt at møde dig, {navn}!");

var a = 4;
var b = 7;
Console.WriteLine($"Bare for sjov: {a} + {b} = {Calculator.Add(a, b)}");
