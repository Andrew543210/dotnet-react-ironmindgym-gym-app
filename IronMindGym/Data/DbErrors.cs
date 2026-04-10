using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IronMindGym.Data;

public static class DbErrors
{
    public static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    // JSON and query strings can carry the NUL character or half of an emoji, which neither text nor jsonb can hold.
    public static bool IsUnstorableText(Exception ex) =>
        (ex as PostgresException ?? ex.InnerException as PostgresException) is
        {
            SqlState: PostgresErrorCodes.CharacterNotInRepertoire or PostgresErrorCodes.UntranslatableCharacter
                or PostgresErrorCodes.InvalidTextRepresentation
        };
}
