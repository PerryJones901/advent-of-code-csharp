using AdventOfCodeCommon;
using AdventOfCodeCommon.Extensions;

namespace AdventOfCode2026.Days
{
    internal class Day03(bool isTest) : DayBase(3, isTest)
    {
        public override string Part1()
        {
            var input = GetInput();
            var rowsToColList = new Dictionary<int, List<int>>();

            for (var rowIndex = 0; rowIndex < input.Length; rowIndex++)
            {
                var row = input[rowIndex];
                rowsToColList[rowIndex] = [];

                for (var colIndex = 0; colIndex < row.Length; colIndex++)
                {
                    var cell = row[colIndex];
                    if (cell == '#')
                        rowsToColList[rowIndex].Add(colIndex);
                }
            }

            var squareCount = 0;
            // Go through each pair of points per row. Work out distance, and see if
            //  the third and fourth corners exist
            foreach (var rowToColList in rowsToColList)
            {
                var rowIndex = rowToColList.Key;
                var colList = rowToColList.Value;

                var allPossibleColPairs = colList.GetAllPairCombinations();

                foreach (var (firstColIndex, secondColIndex) in allPossibleColPairs)
                {
                    var squareLength = secondColIndex - firstColIndex;

                    var rowIndexToCheck = rowIndex + squareLength;

                    if (rowIndexToCheck >= input.Length) continue;

                    var thirdCornerCell = input[rowIndexToCheck][firstColIndex];
                    var fourthCornerCell = input[rowIndexToCheck][secondColIndex];

                    if (thirdCornerCell == '#' && fourthCornerCell == '#')
                        squareCount++;
                }
            }

            return squareCount.ToString();
        }

        public override string Part2()
        {
            var input = GetInput();

            return "Part 2";
        }

        private string[] GetInput()
            => FileInputAssistant.GetStringArrayFromFile(TextInputFilePath);
    }
}
