using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

string file = "mario.csv";
// make sure movie file exists
if (!File.Exists(file))
{
    logger.Error("File does not exist: {File}", file);
}
else
{
    // create parallel lists of character details
    // lists are used since we do not know number of lines of data
    List<UInt64> Ids = [];
    List<string> Names = [];
    List<string?> Descriptions = [];
    List<string?> Species = [];
    List<string?> FirstAppearance = [];
    List<Int32> YearCreated = [];
    // to populate the lists with data, read from the data file
    try
    {
        StreamReader sr = new(file);
        // first line contains column headers
        sr.ReadLine();
        while (!sr.EndOfStream)
        {
            string? line = sr.ReadLine();
            if (line is not null)
            {
                // character details are separated with comma(,)
                string[] characterDetails = line.Split(',');
                // 1st array element contains id
                Ids.Add(UInt64.Parse(characterDetails[0]));
                // 2nd array element contains character name
                Names.Add(characterDetails[1]);
                // 3rd array element contains character description
                Descriptions.Add(characterDetails[2]);
                // 4rd array element contains character description etc...
                Species.Add(characterDetails[3]);
                FirstAppearance.Add(characterDetails[4]);
                YearCreated.Add(Int32.Parse(characterDetails[5]));

            }
        }
        sr.Close();
    }
    catch (Exception ex)
    {
        logger.Error(ex.Message);
    }
    string? choice;
    do
    {
        // display choices to user
        Console.WriteLine("1) Add Character");
        Console.WriteLine("2) Display All Characters");
        Console.WriteLine("Enter to quit");

        // input selection
        choice = Console.ReadLine();
        logger.Info("User choice: {Choice}", choice);

        if (choice == "1")
        {
            // Add Character
            Console.WriteLine("Enter new character name: ");
            string? Name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(Name))
            {
                logger.Error("You must enter a name");
                continue;
            }
            // check for duplicate name
            List<string> LowerCaseNames = Names.ConvertAll(n => n.ToLower());
            if (LowerCaseNames.Contains(Name.ToLower()))
            {
                logger.Info($"Duplicate name {Name}");
                Console.WriteLine("Character name already exists.");
                continue;
            }
            // input character description
            Console.WriteLine("Enter description:");
            string? Description = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(Description)) Description = "N/A";
            // input character species
            Console.WriteLine("Enter species:");
            string? Specie = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(Specie)) Specie = "Unknown";
            // input character first appearance
            Console.WriteLine("Enter First-Appearance:");
            string? FirstAppear = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(FirstAppear)) FirstAppear = "Unknown";
            // input character year created
            Console.WriteLine("Enter Year-Created:");
            string? yearInput = Console.ReadLine();
            Int32 YearCreate;
            if (!Int32.TryParse(yearInput, out YearCreate))
            {
                logger.Error("Invalid year entered");
                Console.WriteLine("Invalid year. Please enter a valid integer.");
                continue;
            }
            // generate id - use max value in Ids + 1
            UInt64 Id = Ids.Count > 0 ? Ids.Max() + 1 : 1;
            // create file from data
            try
            {
                using (StreamWriter sw = new(file, true))
                {
                    sw.WriteLine($"{Id},{Name},{Description},{Specie},{FirstAppear},{YearCreate}");
                }
                // add new character details to Lists
                Ids.Add(Id);
                Names.Add(Name);
                Descriptions.Add(Description);
                Species.Add(Specie);
                FirstAppearance.Add(FirstAppear);
                YearCreated.Add(YearCreate);
                // log transaction
                logger.Info($"Character id {Id} added");
                Console.WriteLine("Character added successfully.");
            }
            catch (Exception ex)
            {
                logger.Error($"Error writing to file: {ex.Message}");
                Console.WriteLine("Error writing to file.");
            }
        }
        else if (choice == "2")
        {
            // Display All Characters
            if (Ids.Count == 0)
            {
                Console.WriteLine("No characters found.");
            }
            else
            {
                // loop thru Lists
                for (int i = 0; i < Ids.Count; i++)
                {
                    // display character details
                    Console.WriteLine($"Id: {Ids[i]}");
                    Console.WriteLine($"Name: {Names[i]}");
                    Console.WriteLine($"Description: {Descriptions[i]}");
                    Console.WriteLine($"Species: {Species[i]}");
                    Console.WriteLine($"First-Appearance: {FirstAppearance[i]}");
                    Console.WriteLine($"Year-Created: {YearCreated[i]}");
                    Console.WriteLine();
                }
            }
        }
    } while (choice == "1" || choice == "2");
}

logger.Info("Program ended");