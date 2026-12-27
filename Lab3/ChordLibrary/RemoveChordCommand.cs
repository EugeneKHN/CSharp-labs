namespace ChordLibrary
{
    public class RemoveChordCommand : ICommand
    {
        private readonly Progression progression;
        private readonly int index;
        private Chord removed;

        public RemoveChordCommand(Progression progression, int index)
        {
            this.progression = progression;
            this.index = index;
        }

        public string Description
        {
            get { return "видалення акорду " + removed; }
        }

        public void Execute()
        {
            removed = progression.RemoveAt(index);
        }

        public void Undo()
        {
            progression.Insert(index, removed);
        }
    }
}
