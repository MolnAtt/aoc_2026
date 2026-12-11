using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2026_aoc_4
{
	internal class Program
	{
		static bool Jo_helyzet(string s, char[] t, int i, int m)
		{

			if (!$"?{t[m]}".Contains(s[i]))
			{
				if (t[m] != '?')
					return false;
				t[m] = s[i];
			}
			return true;
		}
		static bool Jo_periodus(string s, int p, char[] t)
		{
			for (int i = 0; i < s.Length; i++)
				if (!Jo_helyzet(s, t, i, i % p))
					return false;
			return true;
		}
		static int Megold(string s)
		{
			for (int p = 1; p <= s.Length; p++)
				if (Jo_periodus(s,p, new char[p].Select(x => '?').ToArray()))
					return p;
			return -1;
		}
		static void Main(string[] args)
		{
			Console.WriteLine(File.ReadAllLines("input.txt").Sum(Megold));
			Console.WriteLine(Megold(File.ReadAllText("input.txt").Replace("\r\n", "")));
		}
	}
}
