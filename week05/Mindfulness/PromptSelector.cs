using System;
using System.Collections.Generic;

public class PromptSelector
{
    private List<string> _prompts;
    private List<string> _unusedPrompts;
    private Random _random;

    public PromptSelector(List<string> prompts)
    {
        _prompts = prompts;
        _unusedPrompts = new List<string>(prompts);
        _random = new Random();
    }

    public string GetRandomPrompt()
    {
        // Reset only after every prompt has been used.
        if (_unusedPrompts.Count == 0)
        {
            _unusedPrompts = new List<string>(_prompts);
        }

        int index = _random.Next(_unusedPrompts.Count);

        string selectedPrompt = _unusedPrompts[index];

        _unusedPrompts.RemoveAt(index);

        return selectedPrompt;
    }
}