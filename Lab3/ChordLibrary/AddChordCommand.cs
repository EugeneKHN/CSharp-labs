namespace ChordLibrary
{
    public class AddChordCommand : ICommand
    {
        private readonly Progression progression;
        private readonly Chord chord;

        public AddChordCommand(Progression progression, Chord chord)
        {
            this.progression = progression;
            this.chord = chord;
        }

        public string Description
        {
            get { return "додавання акорду " + chord; }
        }

        public void Execute()
        {
            progression.Insert(progression.Count, chord);
        }

        public void Undo()
        {
            progression.RemoveAt(progression.Count - 1);
        }
    }
}
