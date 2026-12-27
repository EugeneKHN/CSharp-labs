using System;
using System.Collections.Generic;

namespace ChordLibrary
{
    public class CommandHistory
    {
        private readonly Stack<ICommand> undoStack = new Stack<ICommand>();
        private readonly Stack<ICommand> redoStack = new Stack<ICommand>();

        public bool CanUndo
        {
            get { return undoStack.Count > 0; }
        }

        public bool CanRedo
        {
            get { return redoStack.Count > 0; }
        }

        public void Execute(ICommand command)
        {
            command.Execute();
            undoStack.Push(command);
            redoStack.Clear();
        }

        public ICommand Undo()
        {
            if (!CanUndo)
            {
                throw new InvalidOperationException("Немає дій для скасування.");
            }
            ICommand command = undoStack.Pop();
            command.Undo();
            redoStack.Push(command);
            return command;
        }

        public ICommand Redo()
        {
            if (!CanRedo)
            {
                throw new InvalidOperationException("Немає дій для повторення.");
            }
            ICommand command = redoStack.Pop();
            command.Execute();
            undoStack.Push(command);
            return command;
        }
    }
}
