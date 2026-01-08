namespace BanqueOYD
{
    public class CompteBancaire
    {
        private readonly string? _nomClient;
        private bool _bloque = false;
        public double Solde { get; private set; }

        public CompteBancaire(string nomClient, double soldeInitial)
        {
            _nomClient = nomClient;
            Solde = soldeInitial;
        }

        public void Debiter(double montant)
        {
            if (_bloque)
            {
                throw new Exception("Compte bloqué");
            }

            if (montant > Solde)
            {
                throw new ArgumentOutOfRangeException(nameof(montant), "Montant débité doit être inférieur ou égal au solde disponible");
            }

            if (montant < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(montant), "Montant doit être positif");
            }

            Solde -= montant; // Bug corrigé
        }

        public void Crediter(double montant)
        {
            if (_bloque)
            {
                throw new Exception("Compte bloqué");
            }

            if (montant <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(montant), "Montant doit être positif");
            }

            Solde += montant;
        }

        public void Virement(CompteBancaire compteDestination, double montant)
        {
            this.Debiter(montant);
            compteDestination.Crediter(montant);
        }

        public void BloquerCompte() // Rendu public pour faciliter les tests (comme suggéré)
        {
            _bloque = true;
        }

        public void DebloquerCompte() // Rendu public pour faciliter les tests
        {
            _bloque = false;
        }
    }
}