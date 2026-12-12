
using WineReview;

try
{
    MainMenu.Start();
}
catch (InvalidOperationException exception) when (
    exception.Message == "Ulazni tok je zavrsen.")
{
    Console.WriteLine("Nema vise dostupnih ulaznih podataka.");
}
