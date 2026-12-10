// Program.cs
// Multicast: jedan delegat drzi vise metoda.
// Metode se izvrsavaju redom; povratna vrijednost je zadnja.

int Double(int x) => x * 2;
int Triple(int x) => x * 3;

Func<int, int> operation = Double;
operation += Triple;
Console.WriteLine(operation(5));

void Anim() => Console.WriteLine("Death animation");
void Sound() => Console.WriteLine("Death sound");
void Menu() => Console.WriteLine("Respawn menu");

Action playerDeath = Anim;
playerDeath += Sound;
playerDeath += Menu;
playerDeath();
