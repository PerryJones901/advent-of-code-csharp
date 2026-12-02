using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day02(bool isTest) : DayBase(2, isTest)
    {
        private const string WAYPOINTS = "roygbv";

        public override string Part1()
        {
            var input = GetInput();
            var totalDistance = GetTotalDistance(input);

            return totalDistance.ToString();
        }

        public override string Part2()
        {
            var input = GetInput();
            var charToIndex = GetCharToWaypointsIndex();
            var charToInputCount = input
                .GroupBy(x => x)
                .ToDictionary(x => x.Key, x => x.Count());

            // The best first choice is WAYPOINTS[0] (if it exists in input). Then, next best is WAYPOINTS[n-1], then work backwards
            // Best case is e.g. "rrr..rvvv...vbbb...bggg..."
            var improvedInputStringParts = charToInputCount
                .OrderByDescending(x => DistanceTraveled(charToIndex[x.Key]))
                .Select(x => new string([.. Enumerable.Repeat(x.Key, x.Value)]));

            var improvedInput = string.Join("", improvedInputStringParts);

            var totalDistance = GetTotalDistance(improvedInput);

            return totalDistance.ToString();
        }

        private IDictionary<char, int> GetCharToWaypointsIndex()
            => WAYPOINTS
                .Select((x, ind) => new { Char = x, Index = ind })
                .ToDictionary(x => x.Char, x => x.Index);

        private int GetTotalDistance(string robotProgram)
        {
            var charToIndex = GetCharToWaypointsIndex();

            var currentIndex = 0;
            var totalDistanceTraveled = 0;

            foreach (var wayPointTarget in robotProgram)
            {
                var newIndex = charToIndex[wayPointTarget];
                var distanceTraveled = DistanceTraveled(newIndex - currentIndex);

                totalDistanceTraveled += distanceTraveled;
                currentIndex = newIndex;
            }

            return totalDistanceTraveled;
        }

        private int DistanceTraveled(int wayPointsIndexDifference)
            => (wayPointsIndexDifference + WAYPOINTS.Length - 1) % WAYPOINTS.Length + 1;

        private string GetInput()
            => FileInputAssistant.GetStringFromFile(TextInputFilePath);
    }
}
