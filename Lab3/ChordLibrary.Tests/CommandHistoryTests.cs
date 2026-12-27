using System;
using ChordLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChordLibrary.Tests
{
    [TestClass]
    public class CommandHistoryTests
    {
        [TestMethod]
        public void Undo_TwoCommands_CancelsInReverseOrder()
        {
            Progression progression = Create("Am", "F");
            CommandHistory history = new CommandHistory();
            history.Execute(new TransposeCommand(progression, 2));
            history.Execute(new RemoveChordCommand(progression, 0));

            history.Undo();
            string afterFirst = progression.ToString();
            history.Undo();
            string afterSecond = progression.ToString();

            Assert.AreEqual("Bm G", afterFirst);
            Assert.AreEqual("Am F", afterSecond);
        }

        [TestMethod]
        public void Redo_AfterUndo_RepeatsCommand()
        {
            Progression progression = Create("Am", "F");
            CommandHistory history = new CommandHistory();
            history.Execute(new TransposeCommand(progression, 2));
            history.Undo();

            history.Redo();

            Assert.AreEqual("Bm G", progression.ToString());
            Assert.IsTrue(history.CanUndo);
        }

        [TestMethod]
        public void Execute_NewCommandAfterUndo_ClearsRedo()
        {
            Progression progression = Create("Am", "F");
            CommandHistory history = new CommandHistory();
            history.Execute(new TransposeCommand(progression, 2));
            history.Undo();

            history.Execute(new RemoveChordCommand(progression, 0));

            Assert.IsFalse(history.CanRedo);
        }

        [TestMethod]
        public void Execute_FailedCommand_IsNotStored()
        {
            Progression progression = Create("Am", "F");
            CommandHistory history = new CommandHistory();

            Action action = () => history.Execute(
                new RemoveChordCommand(progression, 9));

            Assert.ThrowsException<ArgumentException>(action);
            Assert.IsFalse(history.CanUndo);
        }

        [TestMethod]
        public void Undo_EmptyHistory_ThrowsInvalidOperationException()
        {
            CommandHistory history = new CommandHistory();

            Action action = () => history.Undo();

            Assert.ThrowsException<InvalidOperationException>(action);
        }

        [TestMethod]
        public void Redo_EmptyHistory_ThrowsInvalidOperationException()
        {
            CommandHistory history = new CommandHistory();

            Action action = () => history.Redo();

            Assert.ThrowsException<InvalidOperationException>(action);
        }

        private static Progression Create(params string[] names)
        {
            Progression progression = new Progression();
            foreach (string name in names)
            {
                progression.Insert(progression.Count, Chord.Parse(name));
            }
            return progression;
        }
    }
}
