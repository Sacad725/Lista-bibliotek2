using System;
using System.Collections;
using System.Threading.Channels;

namespace Lista_exercise_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
			// Skapa en konsolapplikation som hanterar en samling böcker.
			// titile(string)
			//Författare(string)
			//YearPublished(int)
			//Skapa en List<Bok> för att lagra böcker.
			//I menyn ska användaren kunna:
			//📗 Lägga till en bok(be om titel, författare och årtal). 
			//📖 Visa alla böcker i samlingen.
			//🔍 Söka efter en bok genom titel och visa dess detaljer.
			//💡 Tips:
			//Använd foreach för att visa alla böcker.
			//Använd if och ToLower() för enkel sökning utan att vara känslig för stora / små bokstäver.

			// skapa en lista för att lagra böcker
			List<Bok> böcker = new List<Bok>();
			




			// skapa en meny för användaren 
			Console.WriteLine("Välkommen till bokmeny: välja en av alternaterna ");
			Console.WriteLine("1. Lägg till en bok");
			Console.WriteLine("2. Visa alla böcker");
			Console.WriteLine("3. Sök efter en bok genom titel");
			Console.WriteLine("4. Avsluta programmet");

			// loop för att hantera användarens val och swish case
			bool programRunning = true;
			while (programRunning)
			{
				Console.WriteLine(" välja en alternaterna (1-4): ");
				string userchoice = Console.ReadLine();
				switch (userchoice)
				{
					case "1":
						
						Console.WriteLine("Ange titel på boken: ");
						string boktitle = Console.ReadLine();
						Console.WriteLine("Ange författare på boken: ");
						string bokförfattare = Console.ReadLine();
						Console.WriteLine("Ange årtalet på boken: ");
						int bokårutgiven = Convert.ToInt32(Console.ReadLine());
						Bok newbok = new Bok(boktitle, bokförfattare, bokårutgiven);
						böcker.Add(newbok);
						Console.WriteLine("Boken har lagts till i bibliteket.");
						break;

					case "2":
						Console.WriteLine("Alla böcker i samlingen: ");
						if(böcker.Count==0)
						{
							Console.WriteLine("ingen böcker hittats än");

						}

						else
						{
							foreach (var bok in böcker)
							{
								bok.SkrivUtInfo();
							}
							
						}
						break;
							

					case "3":
						Console.WriteLine("Ange titel på boken du vill söka efter: ");
						string searchtitle = Console.ReadLine();

						bool BOkhittat = false;

						foreach (var bok in böcker)
						{
							
							if (bok.title.ToLower() == searchtitle)
							{
								Console.WriteLine("Boken hittades:");
								bok.SkrivUtInfo();
								BOkhittat = true;

								if (! BOkhittat)
								{
									Console.WriteLine("Boken hittades inte.");

								}
								


							}

							
						}
						break;
						


						


					case "4":
						Console.WriteLine("Avslutar programmet. Hej då!");
						programRunning = false;
						break;
					default:

						Console.WriteLine("Ogiltigt val, försök igen.");
                     break;
				    

															

						
						










				}




			}















		}
	}
}
