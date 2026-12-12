using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WineReview.Model;

namespace WineReview.Controller
{
    internal class ProcessingEventPlace
    {
        public List<EventPlace> Events { get; set; }

        public ProcessingEventPlace()
        {
            Events = new List<EventPlace>();
          
        }

        /// <summary>
        /// Shows menu to work with events
        /// </summary>
        internal void ShowEventsMenu()
        {
            ConsoleLayout.PrintMenu(
                "Izbornik za rad s događajima",
                ("1", "Pregled svih događaja"),
                ("2", "Dodaj novi događaj"),
                ("3", "Izmijeni događaj"),
                ("4", "Obriši događaj"),
                ("5", "Povratak na glavni izbornik"));
            SelectedMenuOption();

        }

        private void SelectedMenuOption()
        {
            MainMenu mainMenu = new MainMenu();

            switch (Auxiliary.TestInputNumbers("Odaberite stavku izbornika", 1,5))
            {
                case 1:
                    EventList();
                    break;
                case 2:
                    AddNewEvent();
                    break;
                case 3:
                    UpdateEvent();
                    break;
                case 4:
                    DeleteEvent();
                    break;
                case 5:
                    mainMenu.Menu();
                    break;
            }

        }

        internal void EventList()
        {

            Console.WriteLine("lista događaja");

        }

        private void AddNewEvent()
        {
            var newEvent = ConsoleLayout.ReadRequired("Dodaj novi događaj: ");
            Events.Add(new EventPlace
            {
                Id = Events.Count == 0 ? 1 : Events.Max(item => item.Id) + 1,
                EventName = newEvent
            });
            Console.WriteLine("Događaj je dodan.");
           
        }

        private void UpdateEvent()
        {
            Console.WriteLine("izmijeni događaj");
        }
        private void DeleteEvent()
        {
            Console.WriteLine("obriši događaj");
        }





    }
}
