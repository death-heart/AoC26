// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;
using System.IO;

List<int> nums = new List<int>();
String line;
StreamReader input = new StreamReader("./input.txt");

line = input.ReadLine();

while(line != null)
{
    nums.Add(Int32.Parse(line));
    line = input.ReadLine();
}

var most = nums.GroupBy(i=>i).OrderByDescending(grp=>grp.Count()).Select(grp=>grp.Key).ToList();

Console.WriteLine(most[0] * most[1] * most[2]);

Console.WriteLine(most[most.Count-1] * most[most.Count-2] * most[most.Count-3]);