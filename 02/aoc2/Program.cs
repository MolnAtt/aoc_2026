using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace aoc2
{
	internal class Program
	{

		static int[,] tavolsagmatrix(int N)
		{
			int[,] tav = new int[N, N];
			for (int i = 0; i < N; i++)
				for (int j = 0; j < N; j++)
					tav[i, j] = i < j ? j - i : j - i + N;
			return tav;
		}

		static Dictionary<char,int> index_szotar(string szalag)
		{
			Dictionary<char, int> index = new Dictionary<char, int>();
			for (int i = 0; i < szalag.Length; i++)
				index[szalag[i]] = i;
			return index;
		}

		static int feladat1(string teszt, Dictionary<char, int> index, int[,] tav)
		{
			int innen = 0;
			int sum = 0;
			foreach (char c in teszt)
			{
				int ide = index[c];
				sum += tav[innen, ide];
				innen = ide;
			}
			return sum;
		}
		static int feladat2(string teszt, Dictionary<char, int> index, int[,] tav)
		{
			List<char> karakterlista = teszt.ToList();
			Gyorsrendezés(karakterlista, (x,y) => x=='r'? -1 : (y=='r'? 1 : index[y] - index[x]));
			string atrendezett = string.Join("", karakterlista);
			Console.WriteLine(atrendezett);
			return feladat1(atrendezett, index, tav);
		}
		#region gyorsrendezés

		static void Gyorsrendezés<T>(List<T> l, Func<T, T, int> comparator)
		  => Gyorsrendezés(l, 0, l.Count - 1, comparator);

		static void Gyorsrendezés<T>(List<T> l, int e, int v, Func<T, T, int> comparator)
		{
			if (e < v)
			{
				int i = Partíciókra_bontás(l, e, v, comparator);
				Gyorsrendezés(l, e, i - 1, comparator);
				Gyorsrendezés(l, i + 1, v, comparator);
			}
		}

		static int Partíciókra_bontás<T>(List<T> l, int e, int v, Func<T, T, int> comparator)
		{
			(int i, int j) = (e, v);
			while (i != j)
			{
				if (i < j != (comparator(l[i], l[j]) < 0))
				{
					(l[i], l[j]) = (l[j], l[i]);
					(i, j) = (j, i);
				}
				j += i.CompareTo(j);
			}
			return i;
		}


		#endregion
		static void Main(string[] args)
		{
			string szalag = "roygbv";
			Dictionary<char, int> index = index_szotar(szalag);
			int[,] tav = tavolsagmatrix(szalag.Length);

			string[] tesztek = new string[] { "obbvb", "roygbv", "vbgyor", "vvvvvv", "rybryb", "vgovogorroggbbgoobovbrgbvggrbvoggbvorbvbvovvovorogbrvrvrogggogoggvggrgrrbgogbborbbgbbrbrorgvgrvgbggrrbrrvvggovogvgrborbobrbogovroogvggrgrorbrovrogroggbvgggbgoorrrbrvogvbvvoooogrvvvbbvggoroggrvbogrrvorvbrbovbgvborogrgrbgbggrrrrvvrrbgorgborbvgrvrrogrggrrggrbbbbvovrorrrrvbvorgrvogbvgoorbvggggrogobvbgvgvoogrgvoggbbvogogbrgggvbvovvvbvrogorvbrbrrrrvovggrrvogoggrovvgggggbrbbbvbvgbogobbvrgvobvbgvbbvvgorvgrgogoobgvrvbvggorrrogrrbgbvgooggggoogogbgrrvoorrvgvbrgorgggbgvgovrrvrbgvgrrrvgogrvrgobggvbrgbgrvoggggovogorovvvorrgrorvorbvvrrgbbrgbrggbvggbbrorggboggvrobvbrgoorgvgrrbrovgrgbrgrobbgvvgbbooogovogvgovrbrogvrrvoborggvrvrvvrrgvvggvgbvogggrvgoogvrgrvrroggbrgvgbgorbgorrgbbvgbbbgovrvvgorrbvgvbvovvoovvgvgggbooovrvrrrgogbbogbgogrbrbbgrvbbrbvbgvrbgobgrobgggggorgggrrgoggrgrgvrrbgbobggbvrbrbggrogrborvvvbrbbrogrrggrovgrgvovgvorrrogobgogrvogvrgrgvovrgvgrrrrgobgvrvrbbgrgoorgrgbggrrobbgborbogbbvrvobgbbggbggogorrgoovoggobgggvvovbrogggvbgogobobgvbgbgogrvvbrgvrgrgbovbogrobogbogoogorbrgbrrbrrgroogggrbbggrbbggvborgroogrvrgvovvvooobbggrogvobogvgobooogoooggrogooggvvborogrgbbooorgvgovb" };

			foreach (string teszt in tesztek)
			{
				Console.WriteLine($"input:{teszt}\noutput1:{feladat1(teszt, index, tav)}\noutput2:{feladat2(teszt, index, tav)}\n-------");
			}

		}
	}
}
