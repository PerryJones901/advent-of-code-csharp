using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day01(bool isTest) : DayBase(1, isTest)
    {
        public override string Part1() => GetResult(isPart2: false).ToString();
        public override string Part2() => GetResult(isPart2: true).ToString();

        private int GetResult(bool isPart2)
        {
            var result = GetInput()
                .GroupBy(x => x)
                .Select(x => new { x.Key, Count = x.Count() })
                .OrderBy(x => isPart2 ? x.Count : -x.Count)
                .Take(3)
                .Aggregate(1, (acc, x) => acc * x.Key);

            return result;
        }

        private int[] GetInput()
            => FileInputAssistant.GetIntRowsFromFile(TextInputFilePath);
    }
}
