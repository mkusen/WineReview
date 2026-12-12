using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WineReview.Controller;
using WineReview.Interface;

namespace WineReview
{
    internal class MainMenu : IMainMenu
    {
        

        public MainMenu()
        {
             
        }

        public static void Start()
        {
            ConsoleLayout.Clear();
            ConsoleLayout.PrintHeader("Dobrodošli u aplikaciju za ljubitelje vina");
            ChooseLoginOrSingin();
        }


        /// <summary>
        /// Menu to select login or singin
        /// </summary>
        public static void ChooseLoginOrSingin()
        {
            ConsoleLayout.PrintMenu(
                "Odabir korisnika",
                ("1", "Postojeći korisnik"),
                ("2", "Novi korisnik"));

            switch (Auxiliary.TestInputNumbers("Molim odabrati", 1, 2))
            {
                case 1:
                    ProcessingReviewer.Select(1);
                    break;
                case 2:
                    ProcessingReviewer.Select(2);
                    break;
            }

        }


        /// <summary>
        /// Main menu asks users to pick one entry
        /// </summary>        
        public void Menu()
        {
            var processingEventPlace = new ProcessingEventPlace(); 

            ConsoleLayout.PrintMenu(
                "Glavni izbornik",
                ("1", "Popis događaja"),
                ("2", "Vina"),
                ("3", "Recenzije"));

            switch (Auxiliary.TestInputNumbers("Molim odabrati", 1, 3))
            {
                case 1:
                    processingEventPlace.ShowEventsMenu();
                    break;
                case 2:
                    Console.WriteLine("Dio za upravljanje vinima još nije povezan.");
                    Menu();
                    break;
                case 3:
                    Console.WriteLine("Dio za recenzije još nije povezan.");
                    Menu();
                    break;
            }

        }
    }
}
