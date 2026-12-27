using System;
using ChordLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChordLibrary.Tests
{
    [TestClass]
    public class CommandTests
    {
        [TestMethod]
        public void AddChord_Execute_AppendsChord()
        {
            Progression progression = Create("Am", "F");
            ICommand command = new AddChordCommand(
                progression, Chord.Parse("C"));

            command.Execute();

            Assert.AreEqual("Am F C", progression.ToString());
        }

        [TestMethod]
        public void AddChord_Undo_RemovesAddedChord()
        {
            Progression progression = Create("Am", "F");
            ICommand command = new AddChordCommand(
                progression, Chord.Parse("C"));
            command.Execute();

            command.Undo();

            Assert.AreEqual("Am F", progression.ToString());
        }

        [TestMethod]
        public void RemoveChord_Execute_RemovesChordByIndex()
        {
            Progression progression = Create("Am", "F", "C");
            ICommand command = new RemoveChordCommand(progression, 1);

            command.Execute();

            Assert.AreEqual("Am C", progression.ToString());
        }

        [TestMethod]
        public void RemoveChord_Undo_ReturnsChordToSamePlace()
        {
            Progression progression = Create("Am", "F", "C");
            ICommand command = new RemoveChordCommand(progression, 1);
            command.Execute();

            command.Undo();

            Assert.AreEqual("Am F C", progression.ToString());
        }

        [TestMethod]
        public void RemoveChord_WrongIndex_ThrowsArgumentException()
        {
            Progression progression = Create("Am");
            ICommand command = new RemoveChordCommand(progression, 5);

            Action action = () => command.Execute();

            Assert.ThrowsException<ArgumentException>(action);
        }

        [TestMethod]
        public void Transpose_Execute_ShiftsAllChords()
        {
            Progression progression = Create("Am", "F", "C");
            ICommand command = new TransposeCommand(progression, 2);

            command.Execute();

            Assert.AreEqual("Bm G D", progression.ToString());
        }

        [TestMethod]
        public void Transpose_Undo_RestoresChords()
        {
            Progression progression = Create("Am", "F", "C");
            ICommand command = new TransposeCommand(progression, 2);
            command.Execute();

            command.Undo();

            Assert.AreEqual("Am F C", progression.ToString());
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
