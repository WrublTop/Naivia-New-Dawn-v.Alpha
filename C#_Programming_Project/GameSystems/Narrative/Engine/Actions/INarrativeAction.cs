namespace C__Programming_Project.GameSystems.Narrative.Engine.Actions;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                          NARRATIVE ACTION INTERFACE                                                                                        ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Interface for any atomic action that can happen in a scene.
/// </summary>
internal interface INarrativeAction
{
    /// <summary>
    /// Executes the action.
    /// </summary>
    /// <returns>True if execution should continue to the next action, False if it should pause (e.g., waiting for input).</returns>
    bool Execute(NarrativeContext context);

    /// <summary>
    /// Resets the action state (e.g., marks it as not executed).
    /// </summary>
    void Reset();
}
