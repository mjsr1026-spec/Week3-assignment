string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

List<string> lines = new List<string>();

foreach(Creature creature in creatures)
{
    lines.Add(creature.ToFileLine());

}

File.WriteAllLines(path, lines);
Console.WriteLine("Creatures saved successfully");

string[] lineFromFile = File.ReadAllLines(path);

List<Creature> loadedCreature = new List<Creature>();

foreach(string line in lineFromFile)
{
    string[] parts = line.Split('|');

    if(parts.Length != 3)
    {
        continue;
    }

    if(int.TryParse(parts[2], out int energy))
    {
        Creature creature = new Creature ( parts[0], parts[1], energy);

        loadedCreature.Add(creature);
    }

}

foreach(Creature creature in loadedCreature)
{
    Console.WriteLine($"{creature.Name}|{creature.Species}|{creature.Energy}");

}

Console.WriteLine($"\nTotal creates loaded: {loadedCreature.Count}");



