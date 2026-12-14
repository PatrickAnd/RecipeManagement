using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.Persistence;

internal static class SaveChangesExtensions
{
    private const int SqliteUniqueConstraintFailed = 2067;
    private const int SqliteForeignKeyConstraintFailed = 787;

    /// <summary>
    /// ON DELETE RESTRICT wird wie ein Trigger durchgesetzt, daher meldet SQLite den Verstoß mit dem
    /// Trigger-Fehlercode.
    /// </summary>
    private const int SqliteRestrictConstraintFailed = 1811;

    /// <summary>
    /// Speichert und übersetzt Verstöße gegen Datenbankregeln: einen eindeutigen Index in
    /// <see cref="NameConflictException"/>, einen Fremdschlüssel in <see cref="RuleViolationException"/>. Fehlt die
    /// passende Meldung, wird der Fehler weitergeworfen. Nach einem Fehler wird der Change Tracker geleert, damit
    /// spätere Speichervorgänge im selben Scope die fehlgeschlagene Änderung nicht wiederholen.
    /// </summary>
    internal static async Task SaveChangesOrTranslateAsync(this DbContext context, CancellationToken token,
        string? nameConflictMessage = null, string? inUseMessage = null)
    {
        try
        {
            await context.SaveChangesAsync(token);
        }
        catch (DbUpdateException exception)
        {
            context.ChangeTracker.Clear();

            switch ((exception.InnerException as SqliteException)?.SqliteExtendedErrorCode)
            {
                case SqliteUniqueConstraintFailed when nameConflictMessage is not null:
                    throw new NameConflictException(nameConflictMessage, exception);
                case SqliteForeignKeyConstraintFailed or SqliteRestrictConstraintFailed when inUseMessage is not null:
                    throw new RuleViolationException(inUseMessage, exception);
                default:
                    throw;
            }
        }
    }
}
