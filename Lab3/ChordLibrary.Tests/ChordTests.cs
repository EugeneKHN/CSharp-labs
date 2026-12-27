using System;
using ChordLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChordLibrary.Tests
{
    [TestClass]
    public class ChordTests
    {
        [TestMethod]
        public void Parse_NaturalMinorChord_ReturnsRootAndType()
        {
            Chord chord = Chord.Parse("Am");

            Assert.AreEqual("A", chord.Root);
            Assert.AreEqual("m", chord.Type);
        }

        [TestMethod]
        public void Parse_FlatNote_ReturnsSharpEquivalent()
        {
            Chord chord = Chord.Parse("Bb7");

            Assert.AreEqual("A#7", chord.ToString());
        }

        [TestMethod]
        public void Parse_UnknownChord_ThrowsFormatException()
        {
            string text = "Hm";

            Action action = () => Chord.Parse(text);

            Assert.ThrowsException<FormatException>(action);
        }

        [TestMethod]
        public void Parse_Null_ThrowsFormatException()
        {
            Action action = () => Chord.Parse(null);

            Assert.ThrowsException<FormatException>(action);
        }

        [TestMethod]
        public void Transpose_UpOverOctaveEnd_WrapsAround()
        {
            Chord chord = Chord.Parse("Bm");

            Chord result = chord.Transpose(2);

            Assert.AreEqual("C#m", result.ToString());
        }

        [TestMethod]
        public void Transpose_DownOverOctaveStart_WrapsAround()
        {
            Chord chord = Chord.Parse("C");

            Chord result = chord.Transpose(-1);

            Assert.AreEqual("B", result.ToString());
        }

        [TestMethod]
        public void Transpose_FullOctave_ReturnsEqualChord()
        {
            Chord chord = Chord.Parse("F#m7");

            Chord result = chord.Transpose(12);

            Assert.AreEqual(chord, result);
        }

        [TestMethod]
        public void Equals_DifferentType_ReturnsFalse()
        {
            Chord major = Chord.Parse("A");
            Chord minor = Chord.Parse("Am");

            bool result = major.Equals(minor);

            Assert.IsFalse(result);
        }
    }
}
