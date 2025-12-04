


class MergeIntervals
{
    //static void Main()
    //{
    //    Console.WriteLine("Hello, World!");

    //    var input = new int[][] { [1, 4], [9, 11], [3, 5], [8, 12], [6, 7] };
    //    List<int[]> output = mergeOverlap(input);
    //    foreach (var interval in output)
    //    {
    //        Console.WriteLine($"[{interval[0]}, {interval[1]}]");
    //    }
    //}

    // Make mergeOverlap static to match usage in Main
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

