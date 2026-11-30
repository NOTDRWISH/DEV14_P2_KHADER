using DEV14_P1_KHADER;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace DEV14_P1_MARCHAL
{
    internal class Carte
    {
        private Compte compteBancaire;
        private int numero;
        private string codePin;
        private bool opposition = false;
        public Carte(Compte CompteBancaire, int numero, string codePin)
        {
            compteBancaire = CompteBancaire;
            this.numero = numero;
            this.codePin = codePin;
        }
        public bool Paiement(double montant, string pin)
        {
            if (codePin == pin)
            {
                compteBancaire.Retirer(montant);
                return true;

            }
            return false;
        }
        public void DeclencherOpposition()
        {
            opposition = true;
        }
        public bool RecupererEtatOppositon()
        {
            return opposition;
        }
        public int RecupererNumero()
        { 
            return numero; 
        }
    }
}