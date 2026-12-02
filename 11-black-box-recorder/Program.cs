string path = "blackbox.txt";

// TODO: Hvis filen ikke finnes, skriv eksempeldata.
// TODO: Les så alle linjene og skriv dem ut.

if(!File.Exists(path))
{

string[] blackbox =
{
    "system started",
    "system running",
    "system completed"
};

File.WriteAllLines(path,blackbox);

} 
else
{
    Console.WriteLine("File already exist.");
}

if(File.Exists(path))
{
   string[] blackbox = File.ReadAllLines(path);

    foreach(string line in blackbox)
    {
        Console.WriteLine($"{line}");
    }
}




