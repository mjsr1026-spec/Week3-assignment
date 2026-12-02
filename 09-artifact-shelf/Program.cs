List<Artifact> artifacts = new List<Artifact>();

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.

artifacts.Add(new Artifact("Ancient coins", "Italy", 5));
artifacts.Add(new Artifact("Ancient jewellery", "India", 8));
artifacts.Add(new Artifact("Ancient Manuscript", "Egypt", 6));
artifacts.Add(new Artifact("Ancient stamps", "Brazil", 4));

foreach( Artifact artifact in artifacts)
{
    Console.WriteLine();
    Console.WriteLine($"Name: {artifact.Name}");
    Console.WriteLine($"Origin: {artifact.Origin}");
    Console.WriteLine($"Risk: {artifact.Risk}");
    Console.WriteLine();

}

Console.WriteLine($"Total number of Artifacts: {artifacts.Count}");

artifacts.Add(new Artifact("Silver Necklace", "Greece", 2));

Console.WriteLine($"Total after added: {artifacts.Count}");








