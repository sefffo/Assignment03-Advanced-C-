using System.Collections;

namespace Assignment03_Advanced_C_
{
    internal class Program
    {

        public static Dictionary<int, int> CountFrequency(int[] arr)
        {
            Dictionary<int, int> frequencyMap = new Dictionary<int, int>();

            foreach (int element in arr)
            {
                if (frequencyMap.ContainsKey(element))
                {
                    frequencyMap[element]++;
                }
                else
                {
                    frequencyMap[element] = 1;
                }
            }

            return frequencyMap;
        }
        static void Main(string[] args)
        {
            #region 1 

            //int[] arr = { 1, 2, 2, 3, 4, 5, 6, 76, 22, 2, 1 };

            //Dictionary<int, int> result = CountFrequency(arr);

            //foreach (var element in result)
            //{
            //    Console.WriteLine($"Element {element.Key} -> {element.Value} times");

            //}
            #endregion

            #region 2 
            //Hashtable ht = new Hashtable();
            //ht["a"] = 10;
            //ht["b"] = 25;
            //ht["c"] = 5;
            //ht["d"] = 40;

            //string maxKey = null;
            //int maxValue = int.MinValue;

            //foreach (DictionaryEntry entry in ht)
            //{
            //    int value = (int)entry.Value;
            //    if (value > maxValue)
            //    {
            //        maxValue = value;
            //        maxKey = (string)entry.Key;
            //    }
            //}

            //Console.WriteLine($"Key with highest value: {maxKey}, Value: {maxValue}");

            #endregion

            #region 3 Find all keys for a specific targetValue in Hashtable
            //Hashtable fruits = new Hashtable();
            //fruits["key1"] = "apple";
            //fruits["key2"] = "banana";
            //fruits["key3"] = "apple";

            //string targetValue = "apple";
            //bool found = false;

            //foreach (DictionaryEntry entry in fruits)
            //{
            //    if ((string)entry.Value == targetValue)
            //    {
            //        Console.WriteLine(entry.Key);
            //        found = true;
            //    }
            //}

            //if (!found)
            //    Console.WriteLine("Key not found");
            #endregion

            #region 4 Group Anagrams together
            //string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };
            //var groups = new Dictionary<string, List<string>>();

            //foreach (var word in words)
            //{
            //    char[] chars = word.ToCharArray();
            //    Array.Sort(chars);
            //    string key = new string(chars);

            //    if (!groups.ContainsKey(key))
            //        groups[key] = new List<string>();

            //    groups[key].Add(word);
            //}

            //foreach (var group in groups.Values)
            //{
            //    Console.WriteLine(string.Join(", ", group));
            //}
            #endregion

            #region 5 Check if array contains duplicates
            //int[] nums = { 1, 2, 3, 4, 5, 1 };
            //HashSet<int> set = new HashSet<int>();
            //bool hasDuplicate = false;

            //foreach (var n in nums)
            //{
            //    if (!set.Add(n))
            //    {
            //        hasDuplicate = true;
            //        break;
            //    }
            //}
            //Console.WriteLine(hasDuplicate ? "Contains duplicates" : "No duplicates");
            #endregion
            #region 6 SortedDictionary for Student IDs
            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();
            //students.Add(3, "Ali");
            //students.Add(1, "Sara");
            //students.Add(2, "Omar");

            //students.Remove(2);

            //foreach (var s in students)
            //{
            //    Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
            //}
            #endregion

            #region 7 Employee Directory using SortedList
            //SortedList employees = new SortedList();
            //employees.Add(102, "John");
            //employees.Add(101, "Mona");
            //employees.Add(103, "Sam");

            //foreach (DictionaryEntry e in employees)
            //{
            //    Console.WriteLine($"ID: {e.Key}, Name: {e.Value}");
            //}
            #endregion

            #region 8 Find Missing Numbers in array 1..N
            //int N = 10;
            //int[] arrNums = { 1, 2, 4, 6, 7, 10 };
            //HashSet<int> present = new HashSet<int>(arrNums);

            //for (int i = 1; i <= N; i++)
            //{
            //    if (!present.Contains(i))
            //        Console.WriteLine($"Missing: {i}");
            //}
            #endregion

            #region 9 Unique values using HashSet
            //List<int> list = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            //HashSet<int> unique = new HashSet<int>(list);

            //foreach (var u in unique)
            //    Console.WriteLine(u);
            #endregion

            #region 10 Swap keys and values in Hashtable
            //Hashtable table = new Hashtable();
            //table[1] = "one";
            //table[2] = "two";
            //table[3] = "three";

            //Hashtable swapped = new Hashtable();
            //foreach (DictionaryEntry entry in table)
            //{
            //    swapped[entry.Value] = entry.Key;
            //}

            //foreach (DictionaryEntry entry in swapped)
            //{
            //    Console.WriteLine($"{entry.Key} -> {entry.Value}");
            //}
            #endregion

            #region 11 Union of two sets
            //HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            //HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };

            //set1.UnionWith(set2);

            //foreach (var n in set1)
            //    Console.WriteLine(n);
            #endregion

            #region 12 Count keys starting with targetChar
            //Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //    { "apple", 1 },
            //    { "animal", 2 },
            //    { "airport", 3 },
            //    { "banana", 4 }
            //};
            //char targetChar = 'a';
            //int count = 0;

            //foreach (var key in dict.Keys)
            //{
            //    if (key.StartsWith(targetChar.ToString()))
            //        count++;
            //}

            //Console.WriteLine(count);
            #endregion

            #region 13 Elements greater than target in SortedSet
            //SortedSet<int> sortedSet = new SortedSet<int>() { 1, 5, 10, 20, 30 };
            //int target = 10;
            //List<int> greater = new List<int>();

            //foreach (var n in sortedSet)
            //{
            //    if (n > target)
            //        greater.Add(n);
            //}

            //Console.WriteLine("Greater elements: " + string.Join(", ", greater));
            #endregion

            #region 14 Find keys with even values in SortedList
            //SortedList sl = new SortedList();
            //sl[1] = 11;
            //sl[2] = 20;
            //sl[3] = 33;
            //sl[4] = 44;

            //foreach (DictionaryEntry entry in sl)
            //{
            //    int val = (int)entry.Value;
            //    if (val % 2 == 0)
            //        Console.WriteLine($"Key: {entry.Key}");
            //}
            #endregion


        }
    }
}
