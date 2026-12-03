
// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);
// Hero alexander = new Hero("   Александр   ", 150);
// Hero sergey = new Hero("Сергей", 110);

// alexander.TakeDamage(10);
// alexander.Heal(10);

// Guild guild = new Guild("Гильдия героев");
// guild.Heroes.Add(yaroslav);
// guild.Heroes.Add(anastasia);
// guild.Heroes.Add(artem);
// guild.Heroes.Add(alexander);
// guild.Heroes.Add(sergey);

// Console.WriteLine($">>> {guild.Name}: перекличка <<<");
// Console.WriteLine($"Участников: {guild.Heroes.Count}");

// if (guild.Heroes.Count > 0) {
//     Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
//     Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
// }

// Console.WriteLine();
// foreach (Hero hero in guild.Heroes) {
//     Console.WriteLine(hero.GetInfo());
//     Console.WriteLine();
// }

// int strongCount = 0;
// foreach (Hero hero in guild.Heroes) {
//     if (hero.Health >= 120) {
//         strongCount += 1;
//     }
// }
// Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

// if (guild.Heroes.Count > 0) {
//     Hero strongest = guild.Heroes[0];
//     foreach (Hero hero in guild.Heroes) {
//         if (hero.Health > strongest.Health) {
//             strongest = hero;
//         }
//     }
//     Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
// }



Game cyberpunk = new Game("   Cyberpunk 2077   ", "2020", "RPG", -5);
Game witcher = new Game("The Witcher 3", "2015", "RPG", 9.5);
Game portal = new Game("Portal 2", "2011", "Puzzle", 9.8);
Game stalker = new Game("S.T.A.L.K.E.R.", "2007", "Shooter", 8.8);

GameLibrary library = new GameLibrary("Моя коллекция игр");
library.Games.Add(cyberpunk);
library.Games.Add(witcher);
library.Games.Add(portal);
library.Games.Add(stalker);


cyberpunk.updateRating(8.5);
Console.WriteLine($"{library.Name}");

Console.WriteLine($"Всего игр: {library.Games.Count}");

if (library.Games.Count > 0) {
    Console.WriteLine($"Первая игра: {library.Games[0].Name}");
    Console.WriteLine($"Последняя игра: {library.Games[library.Games.Count - 1].Name}");
}

Console.WriteLine();
foreach (Game game in library.Games) {
    game.PrintInfo();
    Console.WriteLine();
}

int topGamesCount = 0;
foreach (Game game in library.Games) {
    if (game.Rating >= 9.0) {
        topGamesCount += 1;
    }
}
Console.WriteLine($"Игр с рейтингом от 9.0: {topGamesCount}");
