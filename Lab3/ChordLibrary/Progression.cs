using System;
using System.Collections.Generic;

namespace ChordLibrary
{
    public class Progression
    {
        private readonly List<Chord> chords = new List<Chord>();

        public int Count
        {
            get { return chords.Count; }
        }

        public void Insert(int index, Chord chord)
        {
            if (index < 0 || index > chords.Count)
            {
                throw new ArgumentException("Немає такої позиції.");
            }
            chords.Insert(index, chord);
        }

        public Chord RemoveAt(int index)
        {
            if (index < 0 || index >= chords.Count)
            {
                throw new ArgumentException("Немає акорду з таким номером.");
            }
            Chord removed = chords[index];
            chords.RemoveAt(index);
            return removed;
        }

        public void Transpose(int semitones)
        {
            for (int i = 0; i < chords.Count; i++)
            {
                chords[i] = chords[i].Transpose(semitones);
            }
        }

        public override string ToString()
        {
            return chords.Count == 0 ? "(порожньо)" : string.Join(" ", chords);
        }
    }
}
