namespace VoteSinger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedDictionary<string,int> votes = new SortedDictionary<string,int>();
            Console.Write("Enter file full path: ");
            string? path = Console.ReadLine();
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    throw new FileNotFoundException("File does not exist", path);
                }

                using (StreamReader sr = new StreamReader(path))
                {
                    while (!sr.EndOfStream)
                    {
                        string? line = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] parts = line.Split(',');
                        string name = parts[0].Trim();
                        int voteCount = int.Parse(parts[1].Trim());
                        if (!votes.ContainsKey(name))
                        {
                            votes.Add(name, voteCount);
                        }
                        else
                        {
                            votes[name] += voteCount;
                        }
                    }
                }

                foreach (var item in votes)
                {
                    Console.WriteLine($"{item.Key}: {item.Value}");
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
