
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

List<Hero> heroes = new List<Hero>();
heroes.Add(yaroslav);
heroes.Add(anastasia);
heroes.Add(artem);
heroes.Add(alexander);
heroes.Add(sergey);

Console.WriteLine($"В списке: {heroes.Count}");

if (heroes.Count > 0) {
    Console.WriteLine($"Первый: {heroes[0].Name}");
    Console.WriteLine($"Последний: {heroes[heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

// Game cyberpunk = new Game("   Cyberpunk 2077   ", "2020", "RPG", -5);
// Game witcher = new Game("The Witcher 3", "2015", "RPG", 9.5);

// Console.WriteLine("До изменения:");
// cyberpunk.PrintInfo();
// Console.WriteLine();
// witcher.PrintInfo();

// cyberpunk.updateRating(8.5);
// cyberpunk.updateRating(15.0);

// Console.WriteLine();
// Console.WriteLine("После изменения:");
// cyberpunk.PrintInfo();
// Console.WriteLine();
// witcher.PrintInfo();
