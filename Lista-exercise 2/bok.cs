

namespace Lista_exercise_2
{
	public class Bok
	{

		public string title { get; set; }
		public string författare { get; set; }
		public int årutgivare { get; set; }

		// konstruckor för att skapa objekt av klassen bok
		public Bok(string title, string författare, int årutgivare)
		{
			this.title = title;
			this.författare = författare;
			this.årutgivare = årutgivare;
		}

		// metod för att skriva ut information om boken
		public void SkrivUtInfo()
		{ 
			Console.WriteLine($"bokTitel: {title}, bokFörfattare: {författare}, bokutgivareår {årutgivare} ");
		}



	}
}
