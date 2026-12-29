namespace ArcherTools_0._0._1.utilities.strings
{
    public static class MathExtension
    {
        /// <summary>
        /// Returns a negative number as positive or positive number as negative.
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static int ConvertNumber(this int i)
        {
            return i + (i >> 31) ^ i >> 31;
        }
        /// <summary>
        /// Returns a bool regarding if a group of intengers are sequential (n+1)
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsSequential(this int[] array)
        {
            return array.OrderBy(a => a).Zip(array.Skip(1), (a, b) => a + 1 == b).All(x => x) || array.Zip(array.Skip(1), (a, b) => a - 1 == b).All(x => x);
        }
        /// <summary>
        /// Returns lists containing sequences of numbers (n+1), overload will allow lone items to be returned as well.
        /// </summary>
        /// <param name="numSequence"></param>
        /// <param name="AllowLoneItems"></param>
        /// <returns></returns>
        public static List<int[]>? ReturnListOfSequences(List<int> numSequence, bool AllowLoneItems = false)
        {
            int a = 0; int b = 0;
            var sequencesRemaining = numSequence.Count;
            var ListOfSequences = new List<int[]>();
            var index = 0;
            while (sequencesRemaining > 0)
            {
                var processedCount = 0;
                var SeqList = new List<int>();
                int[]? Sequence = null;
                for (int i = 0; i < sequencesRemaining; i++)
                {
                    if (i + 1 > sequencesRemaining || index + 1 >= numSequence.Count)
                    {
                        if (sequencesRemaining == 1)
                        {
                            sequencesRemaining--;
                        }
                        continue;
                    }
                    a = numSequence[index];
                    b = numSequence[index + 1 >= numSequence.Count ? index : index + 1];

                    if (a + 1 == b)
                    {
                        if (!SeqList.Contains(numSequence[index]))
                            SeqList.Add(numSequence[index]);
                        if (!SeqList.Contains(numSequence[index + 1]))
                            SeqList.Add(numSequence[index + 1]);
                        index++;
                        continue;
                    }
                    else
                    {
                        if (AllowLoneItems)
                            if (!SeqList.Contains(numSequence[index]))
                                SeqList.Add(numSequence[index]);
                        // Sets the sequence end number in order to subtract from the remaining sequences count
                        processedCount = i;
                        index++;
                        break;
                    }
                }
                sequencesRemaining = sequencesRemaining - (processedCount > 0 ? processedCount : 1);
                Sequence = SeqList.ToArray();
                if (Sequence.Length > 0)
                    ListOfSequences.Add(Sequence);
            }
            return ListOfSequences;
        }
    }
}
