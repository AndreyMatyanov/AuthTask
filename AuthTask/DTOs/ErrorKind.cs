namespace AuthTask.DTOs
{
    public enum ErrorKind
    {
        None,
        EmailTaken,
        InvalidCredentials,
        UserBlocked,
        InvalidToken,
        Unexpected
    }
}
