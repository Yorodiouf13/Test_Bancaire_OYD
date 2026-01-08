using Microsoft.VisualStudio.TestTools.UnitTesting;
using BanqueOYD;
using System;

namespace BanqueTest
{
    [TestClass]
    public class CompteBancaireTest
    {
        // ========================
        // Tests pour Débiter
        // ========================

        [TestMethod]
        public void Debiter_MontantValide_SoustraitDuSolde()
        {
            double soldeInitial = 500000;
            double montant = 100000;
            double soldeAttendu = soldeInitial - montant;

            var compte = new CompteBancaire("Client Test", soldeInitial);
            compte.Debiter(montant);

            Assert.AreEqual(soldeAttendu, compte.Solde, 0.001);
        }

        [TestMethod]
        public void Debiter_MontantSuperieurAuSolde_LanceException()
        {
            var compte = new CompteBancaire("Client Test", 100);

            Assert.Throws<ArgumentOutOfRangeException>(() => compte.Debiter(200));
        }

        [TestMethod]
        public void Debiter_MontantNegatif_LanceException()
        {
            var compte = new CompteBancaire("Client Test", 100);

            Assert.Throws<ArgumentOutOfRangeException>(() => compte.Debiter(-50));
        }

        [TestMethod]
        public void Debiter_CompteBloque_LanceException()
        {
            var compte = new CompteBancaire("Client Test", 100);
            compte.BloquerCompte();

            Assert.Throws<Exception>(() => compte.Debiter(50));
        }

        // ========================
        // Tests pour Créditer
        // ========================

        [TestMethod]
        public void Crediter_MontantValide_AjouteAuSolde()
        {
            double soldeInitial = 500000;
            double montant = 200000;
            double soldeAttendu = soldeInitial + montant;

            var compte = new CompteBancaire("Client Test", soldeInitial);
            compte.Crediter(montant);

            Assert.AreEqual(soldeAttendu, compte.Solde, 0.001);
        }

        [TestMethod]
        public void Crediter_MontantNegatifOuZero_LanceException()
        {
            var compte = new CompteBancaire("Client Test", 100);

            Assert.Throws<ArgumentOutOfRangeException>(() => compte.Crediter(-50));
            
        }

        [TestMethod]
        public void Crediter_CompteBloque_LanceException()
        {
            var compte = new CompteBancaire("Client Test", 100);
            compte.BloquerCompte();

            Assert.Throws<Exception>(() => compte.Crediter(50));
        }

        // ========================
        // Tests pour Virement
        // ========================

        [TestMethod]
        public void Virement_MontantValide_TransfereCorrectement()
        {
            var source = new CompteBancaire("Source", 500);
            var destination = new CompteBancaire("Destination", 100);
            double montant = 200;

            source.Virement(destination, montant);

            Assert.AreEqual(300, source.Solde, 0.001);
            Assert.AreEqual(300, destination.Solde, 0.001);
        }

        [TestMethod]
        public void Virement_MontantSuperieurAuSoldeSource_LanceException()
        {
            var source = new CompteBancaire("Source", 100);
            var destination = new CompteBancaire("Destination", 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => source.Virement(destination, 200));
        }

        [TestMethod]
        public void Virement_MontantNegatif_LanceException()
        {
            var source = new CompteBancaire("Source", 500);
            var destination = new CompteBancaire("Destination", 100);

            Assert.Throws<ArgumentOutOfRangeException>(() => source.Virement(destination, -50));
        }

        [TestMethod]
        public void Virement_CompteSourceBloque_LanceException()
        {
            var source = new CompteBancaire("Source", 500);
            var destination = new CompteBancaire("Destination", 100);
            source.BloquerCompte();

            Assert.Throws<Exception>(() => source.Virement(destination, 200));
        }

        [TestMethod]
        public void Virement_CompteDestinationBloque_LanceException()
        {
            var source = new CompteBancaire("Source", 500);
            var destination = new CompteBancaire("Destination", 100);
            destination.BloquerCompte();

            Assert.Throws<Exception>(() => source.Virement(destination, 200));
        }
    }
}