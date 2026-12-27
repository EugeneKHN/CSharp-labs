using System;
using System.Text.RegularExpressions;

namespace ChordLibrary
{
    public class Chord
    {
        private static readonly string[] Notes =
        {
            "C", "C#", "D", "D#", "E", "F",
            "F#", "G", "G#", "A", "A#", "B"
        };

        private static readonly Regex Pattern = new Regex(
            "^([A-G])([#b]?)(m|7|m7|maj7|6|m6|9|dim|sus2|sus4|add9)?$");

        private readonly int root;
        private readonly string type;

        private Chord(int root, string type)
        {
            this.root = (root % 12 + 12) % 12;
            this.type = type;
        }

        public string Root
        {
            get { return Notes[root]; }
        }

        public string Type
        {
            get { return type; }
        }

        public static Chord Parse(string text)
        {
            Match match = Pattern.Match(text ?? "");
            if (!match.Success)
            {
                throw new FormatException("Невідомий акорд: " + text);
            }

            int root = Array.IndexOf(Notes, match.Groups[1].Value);
            if (match.Groups[2].Value == "#")
            {
                root++;
            }
            if (match.Groups[2].Value == "b")
            {
                root--;
            }
            return new Chord(root, match.Groups[3].Value);
        }

        public Chord Transpose(int semitones)
        {
            return new Chord(root + semitones % 12, type);
        }

        public override bool Equals(object obj)
        {
            Chord other = obj as Chord;
            return other != null && root == other.root && type == other.type;
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public override string ToString()
        {
            return Root + type;
        }
    }
}
