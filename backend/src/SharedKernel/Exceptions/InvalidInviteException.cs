namespace SharedKernel.Exceptions;

public class InvalidInviteException : Exception
{
    public InvalidInviteException()
        : base("The invite link is invalid.") { }
}
