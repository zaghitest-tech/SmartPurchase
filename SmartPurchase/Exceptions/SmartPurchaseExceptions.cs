namespace SmartPurchase.Exceptions
{
    public class QuantiteInvalideException : Exception
    {
        public QuantiteInvalideException(string message = "La quantité doit être strictement supérieure à zéro.")
            : base(message) { }
    }

    public class DemandeDejaTraiteeException : Exception
    {
        public DemandeDejaTraiteeException(string message = "Cette demande a déjà été traitée et ne peut plus être modifiée.")
            : base(message) { }
    }

    public class ReceptionDepasseCommandeException : Exception
    {
        public ReceptionDepasseCommandeException(string message = "La quantité réceptionnée dépasse la quantité commandée.")
            : base(message) { }
    }
}