using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace aoc_2026_05
{
	internal class Program
	{
		static Func<string, string> toFunc(string felirat)
		{
			if (felirat.Contains("*"))
				return s => (int.Parse(s) * int.Parse(felirat[2].ToString())).ToString();
			if (felirat.Contains("/"))
				return s => (int.Parse(s) / int.Parse(felirat[2].ToString())).ToString();
			if (felirat.Contains("->"))
				return s => s.Replace(felirat[1], felirat[4]);
			if (felirat == "[oct]")
				return s => Convert.ToString(int.Parse(s),8);
			if (felirat == "[bksp]")
				return s => s.Length <= 1 ? "0" : s.Substring(0, s.Length - 1); 
			return s => s == "0" ? felirat[1].ToString() : $"{s}{felirat[1]}";
		}


		static int[] uj_choice_fuggveny(int N) => new int[N].Select(x => -1).ToArray();

		
		static int kov_jo_valasztas_keresese(int[] C, int i, Func<string, string>[] lehetőségek, HashSet<string> szamok)
		{
			while (C[i] < lehetőségek.Length && !Jo2(C, i, lehetőségek, szamok))
				C[i]++;
			return C[i];
		}

		private static bool Jo2(int[] C, int i, Func<string, string>[] lehetőségek, HashSet<string> szamok) => szamok.Add(Lejatszik2(C, i, lehetőségek));
		private static bool Jo1(int[] C, int i, Func<string, string>[] lehetőségek, HashSet<string> szamok) => szamok.Add(Lejatszik1(C, i, lehetőségek))?true:true; //sorry

		private static string Lejatszik1(int[] c, int i, Func<string, string>[] lehetőségek)
		{
			string r = "0";
			for (int j = 0; j <= i; j++)
				r = lehetőségek[c[j]](r);
			return r;
		}
		private static string Lejatszik2(int[] c, int i, Func<string, string>[] lehetőségek)
		{
			string r = "0";
			for (int j = 0; j <= i; j++)
			{
				string uj = lehetőségek[c[j]](r);
				if (uj.Length <= 4)
					r = uj;
			}
			return r;
		}

		private static HashSet<string> Visszalepeses_kivalogatas(Func<string, string>[] lehetőségek)
		{
			int i = 0;
			int N = 10000; // első rész spec eset
			int[] C = uj_choice_fuggveny(N);
			HashSet<string> szamok = new HashSet<string>();
			while (-1 < i && i < N)
			{
				C[i]++; 
				C[i] = kov_jo_valasztas_keresese(C, i, lehetőségek, szamok);
				if (C[i] < lehetőségek.Length)
				{
					i++; 
					if (i == N) 
						i--;
					else
						C[i] = -1;
				}
				else
					C[i--] = -1;
			}
			return szamok;
		}
		static void Main(string[]args)
		{
			//string input = "teszt.txt";
			string input = "input.txt";
			Func<string, string>[] függvények = File.ReadAllText(input).Split(' ').Select(toFunc).ToArray();
			int[] szamok = Visszalepeses_kivalogatas(függvények).Select(int.Parse).OrderBy(x => x).ToArray();
			Console.WriteLine(string.Join("\n", szamok));
			Console.WriteLine($"Összesen: {szamok.Sum()}");
		}
	}
}
