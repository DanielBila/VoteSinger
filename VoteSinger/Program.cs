namespace VoteSinger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedDictionary<string,int> votes = new SortedDictionary<string,int>();
            Console.Write("Enter file full path: ");
            string path = Console.ReadLine();
            try
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    if (!File.Exists(path))
                    {
                        new IOException("File does not exist");
                    }

                    while (!sr.EndOfStream)
                    {
                        string lines = sr.ReadLine();
                        string[] parts = lines.Split(',');
                        int voteCount = int.Parse(parts[1]);
                        if (!votes.ContainsKey(parts[0]))
                        {
                            votes.Add(parts[0], voteCount);
                        }
                        else
                        {
                            votes[parts[0]] += voteCount;
                        }
                    }
                    foreach (var item in votes)
                    {
                        Console.WriteLine($"{item.Key}: {votes.Values}");
                    }
                }
            }
            catch (IOException m)
            {
                Console.WriteLine("An error occurred while reading the file:");
                Console.WriteLine(m.Message);
            }
            catch(Exception m)
            {
                Console.WriteLine(m.Message);
            }
        }
    }
}
