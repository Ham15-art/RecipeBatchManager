namespace RecipeBatchManager.Core.Batches;

/// <summary>
/// The lifecycle state of a production batch: Created → Running → Completed or Aborted.
/// </summary>
public enum BatchStatus
{
    Created,
    Running,
    Completed,
    Aborted
}