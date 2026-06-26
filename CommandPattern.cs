using System;
using System.Collections.Generic;

namespace Lab05.Patterns
{
    public interface IAgentCommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }

    public class LogActionCommand(string actionName, List<string> log) : IAgentCommand
    {
        public string Description => $"Zapisz akcje: {actionName}";
        public void Execute()
        {
            log.Add($"[{DateTime.Now:HH:mm:ss}] Akcja: {actionName}");
            Console.WriteLine($" [LOG] Dodano wpis: {actionName}");
        }
        public void Undo()
        {
            if (log.Count > 0) {
                log.RemoveAt(log.Count - 1);
                Console.WriteLine($" [LOG] Usunieto ostatni wpis (cofnięto: {actionName})");
            }
        }
    }

    public class MacroCommand(string description, params IAgentCommand[] commands) : IAgentCommand
    {
        public string Description { get; } = description;
        public void Execute() {
            foreach (var cmd in commands) cmd.Execute();
        }
        public void Undo() {
            for (int i = commands.Length - 1; i >= 0; i--) commands[i].Undo();
        }
    }

    public class CommandHistory
    {
        private readonly Stack<IAgentCommand> _undoStack = new();
        private readonly Stack<IAgentCommand> _redoStack = new();

        public void ExecuteCommand(IAgentCommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
            Console.WriteLine($" [Historia] Wykonano: {command.Description}");
        }

        public void Undo()
        {
            if (_undoStack.Count == 0) return;
            var cmd = _undoStack.Pop();
            cmd.Undo();
            _redoStack.Push(cmd);
            Console.WriteLine($" [Historia] Cofnieto: {cmd.Description}");
        }

        public void Redo()
        {
            if (_redoStack.Count == 0) return;
            var cmd = _redoStack.Pop();
            cmd.Execute();
            _undoStack.Push(cmd);
            Console.WriteLine($" [Historia] Ponowiono: {cmd.Description}");
        }
    }
}
