namespace DEV14_P1_KHADER
{
    public class Compte
    {
        public string titulaire;
        public int numeroCompte;
        private double solde;

        public Compte(string titulaire, int numeroCompte, double solde = 0)
        {
            this.titulaire = titulaire;
            this.numeroCompte = numeroCompte;
            this.solde = solde;
        }

        public void Deposer(double montant)
        {
            solde = solde + montant;
            // ou solde += montant;
        }

        public void Retirer(double montant)
        {
            solde = solde - montant;
            // ou solde -= montant;
        }

        public double RecupererSolde()
        {
            return solde;
        }
    }
}
