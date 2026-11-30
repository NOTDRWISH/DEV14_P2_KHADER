using DEV14_P1_MARCHAL;

namespace DEV14_P1_KHADER
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Veuillez décliner votre identité : ");
            string titulaire = Console.ReadLine();

            Console.Write("Veuillez saisir votre numéro de compte : ");
            int numeroCompte = Convert.ToInt32(Console.ReadLine());

            Console.Write("Veuillez saisir votre solde actuel : ");
            double solde = Convert.ToDouble(Console.ReadLine().Replace(".", ","));

            Compte compte = new Compte(titulaire, numeroCompte, solde);
            Console.WriteLine("Instance du compte bancaire créee.");
            Console.WriteLine("Vous êtes" + compte.titulaire + ".");
            Console.WriteLine("Vous possèdez le compte N°" + compte.numeroCompte + ".");
            Console.WriteLine("Vous avez actuellement un solde de" + compte.RecupererSolde() + "euros.");

            Random random = new Random();
            int numeroCarte = random.Next(1, 99999);
            string codePin = random.Next(1000, 9999).ToString();
            Carte carte = new Carte(compte, numeroCarte, codePin);
            Console.WriteLine("Vous disposez désormais d'une carte N°" + numeroCarte + "dont le code" + "PIN est " + codePin + "sur votre compte N°" + numeroCompte + ".");
            do
            {
                Console.WriteLine("Veillez choisir une action.");
                Console.WriteLine("Tapez 1 pour effectuer un paiement.");
                Console.WriteLine("Tapez 2 pour effecteur une mise en opposition.");
                Console.Write("Votre choix (1 ou 2) ? ");
                string choix = Console.ReadLine();

                switch(choix)
                {
                    case "1":
                        Console.Write("Quel est le montant du paiement ? ");
                        double montantPaiement = Convert.ToDouble(Console.ReadLine().Replace(".",","));

                        Console.Write("Veuillez saisir votre code PIN : ");
                        codePin = Console.ReadLine();

                        bool etatPaiement = carte.Paiement(montantPaiement, codePin);

                        if (etatPaiement)
                        {
                            Console.WriteLine("Code PIN correct. Paiement autorisé.");
                        }
                        else 
                        {
                            Console.WriteLine("Code PIN incorret. Paiement annulé.");
                        }

                        break;

                    case "2":

                        Console.WriteLine("Vous avez mettre en opposition votre carte N°"+ carte.RecupererNumero().ToString() + ".");
                        Console.WriteLine("Êtes-vous sûr de vouloir effectuer cette opération ?");
                        Console.Write("Veuillez saisir \"OUI\" ou \"Non\" : ");
                        string confirmationOpposition = Console.ReadLine();
                        
                        if (confirmationOpposition == "Oui")
                        {
                            carte.DeclencherOpposition();
                            Console.WriteLine("carte et opposition");
                        }
                        else
                        {
                            Console.WriteLine("Annulation mise en opposition");
                        }
                        break;

                    default:

                        Console.WriteLine("Choix sélectionné inconnu. Veuillez réessayer");

                        break;

                }
            }
            while (carte.RecupererEtatOppositon() == false);
               //ou : while (!carte.RecupererEtatOpposition());
        }
    }
}

