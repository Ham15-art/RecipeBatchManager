using RecipeBatchManager.Core.Batches;
using RecipeBatchManager.Core.Recipes;
using System.Text.RegularExpressions;

namespace RecipeBatchManager.Core.Tests.Batches;

public class BatchTests
{
    // Rule 1: only a Released recipe version may be used
    [Fact]
    public void Constructor_WithDraftVersion_Throws()
    {
        var draft = CreateDraftVersion();

        Assert.Throws<ArgumentException>(() => new Batch("B-001", draft));
    }

    [Fact]
    public void Constructor_WithObsoleteVersion_Throws()
    {
        var obsolete = CreateObsoleteVersion();

        Assert.Throws<ArgumentException>(() => new Batch("B-001", obsolete));
    }

    // Rule 2: the batch number must not be empty
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyBatchNumber_Throws(string batchNumber)
    {
        var released = CreateReleasedVersion();

        Assert.Throws<ArgumentException>(() => new Batch(batchNumber, released));
    }

    // Rule 3: a new batch starts as Created
    [Fact]
    public void Constructor_WithReleasedVersion_StartsAsCreated()
    {
        var released = CreateReleasedVersion();

        var batch = new Batch("B-001", released);

        Assert.Equal("B-001", batch.BatchNumber);
        Assert.Same(released, batch.RecipeVersion);
        Assert.Equal(BatchStatus.Created, batch.Status);
        Assert.Null(batch.AbortReason);
    }

    // Rule 4: Start only from Created
    [Fact]
    public void Start_WhenCreated_BecomesRunning()
    {
        var batch = CreateBatch();

        batch.Start();

        Assert.Equal(BatchStatus.Running, batch.Status);
    }

    [Fact]
    public void Start_WhenRunning_Throws()
    {
        var batch = CreateRunningBatch();

        Assert.Throws<InvalidOperationException>(() => batch.Start());
    }

    // Rule 5: Complete only from Running
    [Fact]
    public void Complete_WhenRunning_BecomesCompleted()
    {
        var batch = CreateRunningBatch();

        batch.Complete();

        Assert.Equal(BatchStatus.Completed, batch.Status);
    }

    [Fact]
    public void Complete_WhenCreated_Throws()
    {
        var batch = CreateBatch();

        Assert.Throws<InvalidOperationException>(() => batch.Complete());
    }

    // Rule 6: Abort only from Running, and only with a reason
    [Fact]
    public void Abort_WhenRunning_BecomesAbortedWithReason()
    {
        var batch = CreateRunningBatch();

        batch.Abort("Temperature alarm");

        Assert.Equal(BatchStatus.Aborted, batch.Status);
        Assert.Equal("Temperature alarm", batch.AbortReason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Abort_WithEmptyReason_ThrowsAndKeepsRunning(string reason)
    {
        var batch = CreateRunningBatch();

        Assert.Throws<ArgumentException>(() => batch.Abort(reason));
        Assert.Equal(BatchStatus.Running, batch.Status);
    }

    [Fact]
    public void Abort_WhenCreated_Throws()
    {
        var batch = CreateBatch();

        Assert.Throws<InvalidOperationException>(() => batch.Abort("Operator stop"));
    }

    // Rule 7: Completed and Aborted are final
    [Fact]
    public void Completed_IsFinal_NoFurtherTransitions()
    {
        var batch = CreateCompletedBatch();

        Assert.Throws<InvalidOperationException>(() => batch.Start());
        Assert.Throws<InvalidOperationException>(() => batch.Complete());
        Assert.Throws<InvalidOperationException>(() => batch.Abort("Late stop"));
    }

    [Fact]
    public void Aborted_IsFinal_NoFurtherTransitions()
    {
        var batch = CreateAbortedBatch();

        Assert.Throws<InvalidOperationException>(() => batch.Start());
        Assert.Throws<InvalidOperationException>(() => batch.Complete());
        Assert.Throws<InvalidOperationException>(() => batch.Abort("Second stop"));
    }

    // --- Helpers: recipe versions in a given state (created the real way, via Recipe) ---

    private static RecipeVersion CreateDraftVersion()
    {
        var recipe = new Recipe("Tomato sauce", "TS-01");
        return recipe.CreateNewVersion();
    }

    private static RecipeVersion CreateReleasedVersion()
    {
        var recipe = new Recipe("Tomato sauce", "TS-01");
        var version = recipe.CreateNewVersion();
        recipe.ReleaseDraft();
        return version;
    }

    private static RecipeVersion CreateObsoleteVersion()
    {
        var recipe = new Recipe("Tomato sauce", "TS-01");
        var first = recipe.CreateNewVersion();
        recipe.ReleaseDraft();
        recipe.CreateNewVersion();
        recipe.ReleaseDraft();          // releasing v2 retires v1
        return first;
    }

    // --- Helpers: batches in a given state ---

    private static Batch CreateBatch() => new Batch("B-001", CreateReleasedVersion());

    private static Batch CreateRunningBatch()
    {
        var batch = CreateBatch();
        batch.Start();
        return batch;
    }

    private static Batch CreateCompletedBatch()
    {
        var batch = CreateRunningBatch();
        batch.Complete();
        return batch;
    }

    private static Batch CreateAbortedBatch()
    {
        var batch = CreateRunningBatch();
        batch.Abort("Operator stop");
        return batch;
    }
}