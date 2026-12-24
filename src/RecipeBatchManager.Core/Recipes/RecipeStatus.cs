namespace RecipeBatchManager.Core.Recipes;

/// <summary>
/// The lifecycle state of a recipe version: Draft → Released → Obsolete.
/// </summary>
public enum RecipeStatus
{
    Draft,
    Released,
    Obsolete
}