using WineReview.Interface;
using WineReview.Model;

namespace WineReview.Controller
{
    internal class ProcessingReviewer : IProcesingReviewer
    {
        public static void Select(int selectedNum)
        {
            if (selectedNum == 1)
            {
                LogIn();
            }
            else
            {
                SingIn();
            }
        }

        public static void LogIn()
        {
            string email;
            while (true)
            {
                email = ConsoleLayout.ReadRequired("Molim unesite e-mail: ");
                if (ProcessingReviewersAux.IsValidEmail(email))
                {
                    break;
                }

                Console.WriteLine("Email nije dobro upisan.");
            }

            string password;
            while (true)
            {
                password = ConsoleLayout.ReadRequired("Molim unesite lozinku: ");
                if (ProcessingReviewersAux.TestPassword(password))
                {
                    break;
                }

                Console.WriteLine("Lozinka mora imati najmanje cetiri znaka.");
            }

            GetUser(email, password);
        }

        public static void GetUser(string email, string password)
        {
            var reviewers = Auxiliary.LoadData();
            var reviewer = reviewers.FirstOrDefault(item =>
                item.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                item.Password == password);

            if (reviewer is null)
            {
                ConsoleLayout.PrintHeader("Podaci nisu ispravni");
                Console.WriteLine("Nema korisnika s navedenim e-mailom i lozinkom.");
                ChooseLoginAgain();
                return;
            }

            Console.WriteLine("Dobrodosli, {0} {1}!", reviewer.FirstName, reviewer.LastName);
            new MainMenu().Menu();
        }

        private static void ChooseLoginAgain()
        {
            MainMenu.ChooseLoginOrSingin();
        }

        public static void SingIn()
        {
            var reviewers = Auxiliary.LoadData();
            var id = reviewers.Count == 0 ? 1 : reviewers.Max(item => item.Id) + 1;

            string firstName;
            while (true)
            {
                firstName = ConsoleLayout.ReadRequired("Molim unesite svoje ime: ");
                if (ProcessingReviewersAux.TestName(firstName))
                {
                    break;
                }

                Console.WriteLine("Ime nije dobro upisano.");
            }

            string lastName;
            while (true)
            {
                lastName = ConsoleLayout.ReadRequired("Molim unesite svoje prezime: ");
                if (ProcessingReviewersAux.TestName(lastName))
                {
                    break;
                }

                Console.WriteLine("Prezime nije dobro upisano.");
            }

            string email;
            while (true)
            {
                email = ConsoleLayout.ReadRequired("Molim unesite e-mail: ");
                if (!ProcessingReviewersAux.IsValidEmail(email))
                {
                    Console.WriteLine("Email nije dobro upisan.");
                }
                else if (reviewers.Any(item =>
                    item.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Korisnik s tim e-mailom vec postoji.");
                }
                else
                {
                    break;
                }
            }

            string password;
            while (true)
            {
                password = ConsoleLayout.ReadRequired("Molim unesite lozinku: ");
                if (ProcessingReviewersAux.TestPassword(password))
                {
                    break;
                }

                Console.WriteLine("Lozinka mora imati najmanje cetiri znaka.");
            }

            var reviewerSaver = new ProcessingReviewersAux();
            reviewerSaver.SaveReviewer(id, firstName, lastName, email, password);
            Console.WriteLine("Korisnik je uspjesno spremljen.");
            new MainMenu().Menu();
        }
    }
}
