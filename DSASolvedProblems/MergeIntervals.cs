namespace DSASolvedProblems
{



    class MergeIntervals
    {
        public static List<int[]> mergeOverlap(int[][] intervals)
        {
            Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

            var currentInterval = intervals[0];
            List<int[]> results = new List<int[]>();
            results.Add(currentInterval);
            foreach (var interval in intervals)
            {
                var nextStart = interval[0];
                var nextEnd = interval[1];
                var currentEndTime = currentInterval[1];

                if (nextStart <= currentEndTime)
                {
                    currentInterval[1] = Math.Max(nextEnd, currentEndTime);
                }
                else
                {
                    currentInterval = interval;
                    results.Add(currentInterval);
                }
            }

            return results;
        }
    }
}
