using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Core.Batches;

/// <summary>
/// One production run with a specific, released recipe version.
/// Lifecycle: Created → Running → Completed or Aborted.
/// </summary>
public class Batch
{
    public string BatchNumber { get; }
    public RecipeVersion RecipeVersion { get; }
    public BatchStatus Status { get; private set; }
    public string? AbortReason { get; private set; }

    public Batch(string batchNumber, RecipeVersion recipeVersion)
    {
        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            throw new ArgumentException("Batch number must not be empty.", nameof(batchNumber));
        }

        if (recipeVersion.Status != RecipeStatus.Released)
        {
            throw new ArgumentException(
                $"Only a Released recipe version can be used. Current status: {recipeVersion.Status}.",
                nameof(recipeVersion));
        }

        BatchNumber = batchNumber;
        RecipeVersion = recipeVersion;
        Status = BatchStatus.Created;
    }

    public void Start()
    {
        EnsureStatus(BatchStatus.Created, nameof(Start));
        Status = BatchStatus.Running;
    }

    public void Complete()
    {
        EnsureStatus(BatchStatus.Running, nameof(Complete));
        Status = BatchStatus.Completed;
    }

    public void Abort(string reason)
    {
        EnsureStatus(BatchStatus.Running, nameof(Abort));

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("An abort reason is required.", nameof(reason));
        }

        AbortReason = reason;
        Status = BatchStatus.Aborted;
    }

    private void EnsureStatus(BatchStatus expected, string action)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException(
                $"Cannot {action} a batch in status {Status}; it must be {expected}.");
        }
    }
}