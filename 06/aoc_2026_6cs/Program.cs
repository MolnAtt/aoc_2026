using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace aoc_2026_6cs
{
	public static class Extensions
	{
		public static List<int> WhereI<T>(this T[] t, Func<T, bool> p)
		{
			List<int> result = new List<int>();
			for (int i = 0; i < t.Length; i++)
				if (p(t[i]))
					result.Add(i);
			return result;
		}
		public static List<int> WhereI<T>(this T[] t, Func<int, T, bool> p)
		{
			List<int> result = new List<int>();
			for (int i = 0; i < t.Length; i++)
				if (p(i, t[i]))
					result.Add(i);
			return result;
		}
		public static int MaxI<T>(this T[] t, Func<T, T, int> c)
		{
			int maxi = 0;
			for (int i = 1; i < t.Length; i++)
				if (c(t[maxi], t[i]) < 0)
					maxi = i;
			return maxi;
		}
	}
	internal class Program
	{
		static List<int>[] Beolvas(string fajlnev)
		{
			List<int>[] graf = new List<int>[2027];

			for (int i = 0; i < 2027; i++)
				graf[i] = new List<int>();

			foreach (string sor in File.ReadAllLines(fajlnev))
			{
				string[] t = sor.Split('-');
				int honnan = int.Parse(t[0]);
				foreach (int hova in t[1].Split(',').Select(int.Parse))
				{
					graf[honnan].Add(hova);
					graf[hova].Add(honnan);
				}
			}
			return graf;
		}

		static int[] tavolsagmeres(List<int>[] graf, List<int> starts)
		{
			Queue<int> todos = new Queue<int>();
			bool[] felfedezett = new bool[graf.Length];
			int[] tav = new int[graf.Length].Select(x => -1).ToArray();

			foreach (int start in starts)
			{
				todos.Enqueue(start);
				tav[start] = 0;
				felfedezett[start] = true;
			}

			while (todos.Count > 0)
			{
				int ez = todos.Dequeue();
				foreach (int az in graf[ez])
				{
					if (!felfedezett[az])
					{
						tav[az] = tav[ez] + 1;
						todos.Enqueue(az);
						felfedezett[az] = true;
					}
				}
			}

			return tav;
		}

		static (int, int)[] koordinatizalas(List<int>[] graf, int N, int[] saroktol_valo_tavolsag, int sarok, int sarok_x, int sarok_y)
		{
			(int, int)[] koordinatai = new (int, int)[2027].Select(x => (-1, -1)).ToArray();

			koordinatai[sarok] = (0, 0);
			koordinatai[sarok_x] = (1, 0);
			koordinatai[sarok_y] = (0, 1);

			int akt_x = sarok_x;
			int akt_y = sarok_y;
			while (graf[akt_x].Count != 2) //&& graf[akt_y].Count != 2)
			{
				(int x, _) = koordinatai[akt_x];
				int kov_x = graf[akt_x].First(n => graf[n].Count <= 3 && koordinatai[n].Item1 == -1);
				koordinatai[kov_x] = (x + 1, 0);
				akt_x = kov_x;
				//Console.WriteLine($"{kov_x} -> ({x + 1};{0})");

				(_, int y) = koordinatai[akt_y];
				int kov_y = graf[akt_y].First(n => graf[n].Count <= 3 && koordinatai[n].Item1 == -1);
				koordinatai[kov_y] = (0, y + 1);
				akt_y = kov_y;
				//Console.WriteLine($"{kov_y} -> ({0};{y+1})");
			}

			for (int tav = 2; tav <= N + N - 2; tav++)
			{
				//Console.WriteLine($"{tav} távolságra lévő rácspontok koordinátakiosztása");
				foreach (int csucs in graf.WhereI((n, l) => saroktol_valo_tavolsag[n] == tav && (l.Count == 4 || N <= tav)))
				{
					List<int> mar_koordinatizalt_csucsok = graf[csucs].Where(x => koordinatai[x].Item1 != -1).ToList();

					(int x_0, int y_0) = koordinatai[mar_koordinatizalt_csucsok[0]];
					(int x_1, int y_1) = koordinatai[mar_koordinatizalt_csucsok[1]];

					(int uj_x, int uj_y) = (Math.Max(x_0, x_1), Math.Max(y_0, y_1));

					koordinatai[csucs] = (uj_x, uj_y);
					//Console.WriteLine($"{csucs} -> ({uj_x};{uj_y})");
				}
			}
			return koordinatai;
		}

		static void diagnosztika((int, int)[] koordinatakiosztas)
		{
			int[,] m = mátrix_készítése(koordinatakiosztas);

			for (int i = 0; i < m.GetLength(0); i++)
			{
				for (int j = 0; j < m.GetLength(1); j++)
				{
					Console.Write($"{m[i, j]}\t");
				}
				Console.WriteLine();
			}


			// feladat koordinátái
			(int x1, int y1) = (47, 30);
			(int x2, int y2) = (29, 59);
			(int x3, int y3) = (56, 35);
			(int vx12, int vy12) = (x2 - x1, y2 - y1);
			(int vx13, int vy13) = (x3 - x1, y3 - y1);

			// én koordinátáim:

			(int myx1, int myy1) = koordinatakiosztas[1];
			(int myx2, int myy2) = koordinatakiosztas[2];
			(int myx3, int myy3) = koordinatakiosztas[3];
			(int myvx12, int myvy12) = (myx2 - myx1, myy2 - myy1);
			(int myvx13, int myvy13) = (myx3 - myx1, myy3 - myy1);

			bool jo = (myvx12, myvy12) == (vx12, vy12) && (myvx13, myvy13) == (vx13, vy13);


			Console.WriteLine($"v12 = ({vx12},{vy12}) vs ({myvx12},{myvy12})");
			Console.WriteLine($"v23 = ({vx13},{vy13}) vs ({myvx13},{myvy13})");
			Console.WriteLine
("-----------------------------------------------------------------------------------------------------------------------------------");
		}


		static bool jo_orientacio((int, int)[] koordinatakiosztas, (int, int) p1, (int, int) p2, (int, int) p3)
		{

			(int fx1, int fy1) = p1;
			(int fx2, int fy2) = p2;
			(int fx3, int fy3) = p3;
			(int fv12_x, int fv12_y) = (fx2 - fx1, fy2 - fy1);
			(int fv13_x, int fv13_y) = (fx3 - fx1, fy3 - fy1);

			(int x1, int y1) = koordinatakiosztas[1];
			(int x2, int y2) = koordinatakiosztas[2];
			(int x3, int y3) = koordinatakiosztas[3];
			(int v12_x, int v12_y) = (x2 - x1, y2 - y1);
			(int v13_x, int v13_y) = (x3 - x1, y3 - y1);

			return (fv12_x, fv12_y) == (fv12_x, fv12_y) && (fv13_x, fv13_y) == (fv13_x, fv13_y);

		}
		private static int[,] mátrix_készítése((int, int)[] koordinatakiosztas)
		{
			int[,] m = new int[41, 41];
			for (int i = 0; i < koordinatakiosztas.Length; i++)
			{
				(int x, int y) = koordinatakiosztas[i];
				if ((x, y) != (-1, -1))
				{
					m[x, y] = i;
				}
			}
			return m;
		}

		static void Main(string[] args)
		{
			/** /
			List<int>[] graf = Beolvas("teszt.txt");
			/*/
			List<int>[] graf = Beolvas("input.txt");
			/**/
			int N = (int)Math.Sqrt(graf.Count(x => x.Count > 0));
			Console.WriteLine($"{N}x{N}");
			List<int> sarkok = graf.WhereI(x => x.Count == 2);
			int feladat1 = tavolsagmeres(graf, sarkok).MaxI((x, y) => x.CompareTo(y));
			Console.WriteLine(feladat1);

			// feladat koordinátái
			(int fx1, int fy1) = (47, 30);
			(int fx2, int fy2) = (29, 59);
			(int fx3, int fy3) = (56, 35);

			(int, int)[] kr = jo_orientacioju_koordinatarendszer_keresese(graf, N, sarkok, (fx1, fy1), (fx2, fy3), (fx3, fy3));
			diagnosztika(kr);

			(int x1, int y1) = kr[1];
			(int x2, int y2) = kr[2];
			(int x3, int y3) = kr[3];

			(int vx, int vy) = (fx1 - x1, fy1 - y1);

			(int, int)[] a_kr = kr.Select(p => (p.Item1 + vx, p.Item2 + vy)).ToArray();
			(int mo_x, int mo_y) = a_kr[2026];
			Console.WriteLine($"a 2026 koordinátái: ({mo_x}, {mo_y}) "); 

		}

		private static (int, int)[] jo_orientacioju_koordinatarendszer_keresese(List<int>[] graf, int N, List<int> sarkok, (int, int) p1, (int, int) p2, (int, int) p3)
		{
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					(int, int)[] koordinatakiosztas = koordinatizalas(graf, N, tavolsagmeres(graf, new List<int> { sarkok[i] }), sarkok[i], graf[sarkok[i]][j], graf[sarkok[i]][1 - j]);
					if (jo_orientacio(koordinatakiosztas,p1,p2,p3))
						return koordinatakiosztas;
				}
			}
			return null;
		}
	}
}
