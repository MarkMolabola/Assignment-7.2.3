namespace Assignment_7._2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string s = "bread";
            string t = "dearv";
            Console.WriteLine($"Is '{s}' an anagram of '{t}'? {isAnagram(s, t)}");
        }
        static bool isAnagram(string s, string t)
        {
            if (s.Length != t.Length)
                return false;
            Dictionary<char, int> string1 = new Dictionary<char, int>();
            for (int i = 0; i < s.Length; i++)
            {
                if (string1.ContainsKey(s[i]))
                    string1[s[i]]++;
                else
                    string1[s[i]] = 1;
            }
            for (int i = 0; i < t.Length; i++)
            {
                if (string1.ContainsKey(t[i]))
                {
                    string1[t[i]]--;
                    if (string1[t[i]] < 0)// it wasnt there
                        return false;
                    if (string1[t[i]] == 0)
                        string1.Remove(t[i]);// remove it so we dont count it again
                }
                else
                    return false;
            }
            if (string1.Count == 0)
                return true;
            else                 
                return false;
        }
    }
}
