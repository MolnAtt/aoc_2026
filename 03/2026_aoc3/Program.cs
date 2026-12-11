using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2026_aoc3
{
	internal class Program
	{
		static void Main(string[] args)
		{
			string[] m = File.ReadAllLines($"input.txt");
			int N = m.Length;
			int db = 0;
			for (int i = 0; i < N - 1; i++)
				for (int j = 0; j < N - 1; j++)
					for (int s = 1; s < N; s++)
						for (int x = 0; x<s; x++) // első résznél csak x=0
							if (negyzet(m, N, i, j, x, s-x))
								db++;

			Console.WriteLine($"input.txt: {db} db");
		}

		private static bool negyzet(string[] m, int N, int i, int j, int x, int y)
		{
			(int hx, int hy) = (i,j);
			for (int c = 0; c < 4; c++)
			{
				if (hx < 0 || hy < 0 || N <= hx || N <= hy || m[hx][hy] != '#')
					return false;
				(hx, hy) = (hx + x, hy + y);
				(x, y) = (y, -x);
			}
			return true;
		}
		
	}
}
