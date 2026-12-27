namespace ChordLibrary
{
    public class TransposeCommand : ICommand
    {
        private readonly Progression progression;
        private readonly int semitones;

        public TransposeCommand(Progression progression, int semitones)
        {
            this.progression = progression;
            this.semitones = semitones;
        }

        public string Description
        {
            get { return "транспонування на " + semitones; }
        }

        public void Execute()
        {
            progression.Transpose(semitones);
        }

        public void Undo()
        {
            progression.Transpose(-semitones);
        }
    }
}
