namespace C__Programming_Project.GameSystems.Narrative.Engine.Actions;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             CHOICE ACTION                                                                                                  ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal class ChoiceAction(List<ChoiceOption> choices, bool isContinue) : INarrativeAction
{
    private bool _presented;
    public IReadOnlyList<ChoiceOption> Choices => choices;
    public bool IsContinue => isContinue;

    public bool Execute(NarrativeContext context)
    {
        if (!_presented)
        {
            _presented = true;
            context.AwaitingInput = true; // Block execution until input

            // Add visual separator for multiple choices
            if (!isContinue && choices.Count > 1)
                context.DisplayLines.Add("");
        }

        // Return TRUE only if a choice has been made (context.SelectedChoice is set)
        // Otherwise return FALSE to halt execution loop
        return context.SelectedChoice.HasValue;
    }

    public void Reset() => _presented = false;
}
