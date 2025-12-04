string fileDirectoryPath = @"C:\data";
string fileName = "chuck.txt";

string fullFilePath = Path.Combine(fileDirectoryPath, fileName);


ReadFromFile(fullFilePath);


//if (File.Exists(fullFilePath))
//{
//    Console.WriteLine($"File {fileName} exists in {fileDirectoryPath}");
//    string[] chuckJokes = File.ReadAllLines(fullFilePath);
//    Console.WriteLine($"There are {chuckJokes.Length} jokes about Chuck Norris in the file.");

//    DisplayDataFromArray(chuckJokes);

//    //foreach(string joke in chuckJokes)
//    //{
//    //    Console.WriteLine(joke);
//    //}
//}
//else
//{
//    Console.WriteLine($"File {fileName} was not found.");
//}

static void DisplayDataFromArray(string[] someArray)
{
    foreach (string line in someArray)
    {
        Console.WriteLine(line);
    }
}

static void ReadFromFile(string filePath)
{
    if (File.Exists(filePath))
    {
        string[] tempArray = File.ReadAllLines(filePath);
        Console.WriteLine($"There are {tempArray.Length} lines in the file.");
        Console.WriteLine("Do you want to see all line or pick a random one? all/random");
        string userChoice = Console.ReadLine();

        if(userChoice == "all")
        {
            DisplayDataFromArray(tempArray);
        } 
        else if(userChoice == "random")
        {
            DisplayRandomElement(tempArray);
        }
        else
        {
            Console.WriteLine($"File was not found.");
        }
     

        //foreach(string joke in chuckJokes)
        //{
        //    Console.WriteLine(joke);
        //}
    }
    else
    {
        Console.WriteLine($"File was not found.");
    }

}
static void DisplayRandomElement(string[] someArray);
{
    Random rnd = new Random();
    int randomIndex = rnd.Next(0, someArray.Length);
    Console.WriteLine(someArray[randomIndex]);
}


