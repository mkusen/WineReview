using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WineReview.Model;

namespace WineReview.Controller
{
    internal class ProcessingReviewersAux
    {

        public List<Reviewer> Reviewers { get; set; }
       
        public ProcessingReviewersAux() 
        {
            Reviewers = new List<Reviewer>();
        }


        /// <summary>
        /// Saves data about new user (reviewer)
        /// </summary>
        internal void SaveReviewer(int id, string fn, string ln, string eml, string pass)
        {
            Auxiliary auxiliary = new();
            try
            {
                var reviewers = Auxiliary.LoadData();
                reviewers.Add(new Reviewer
                {
                    Id = id,
                    FirstName = fn,
                    LastName = ln,
                    Email = eml,
                    Password = pass
                });
                auxiliary.SaveData(reviewers);
            }
            catch (Exception)
            {
                Console.WriteLine("Došlo je do pogreške, pokušajte ponovno");
                ProcessingReviewer.SingIn();
            }
           
        }

        //test for entered first and last name
        public static bool TestName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   name.All(character => char.IsLetter(character) || character == '-');
        }

        //test for entered password
        public static bool TestPassword(string pass)
        {
            return !string.IsNullOrEmpty(pass) && pass.Length >= 4;
        }

        //test for entered email
        internal static bool IsValidEmail(string email)
        {
            try
            {
                MailAddress mailAddress = new MailAddress(email);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }

        }

    }
}
