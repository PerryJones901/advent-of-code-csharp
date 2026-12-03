using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day03(bool isTest) : DayBase(3, isTest)
    {
        private const char TREE_CHAR = '#';

        public override string Part1() => GetSquareCount(isPart2: false).ToString();
        public override string Part2() => GetSquareCount(isPart2: true).ToString();

        private int GetSquareCount(bool isPart2)
        {
            // Iterate through input cells
            // Once we hit a tree, treat this corner as the "top-most" tree in a potential square
            // (with the exception of squares oriented parallel to the grid edges, in which case, treat it as "top-left-most" tree)
            // We then grab all other trees East or South-East of this root - this forms an edge of the potential square
            // We have then determined where the other two corners MUST be - we check if trees exist in both places
            //  if so: we have a square!

            var input = GetInput();
            var squareCount = 0;

            for (var rootRowIndex = 0; rootRowIndex < input.Length - 1; rootRowIndex++)
            {
                for (var rootColIndex = 0; rootColIndex < input[0].Length - 1; rootColIndex++)
                {
                    var root = input[rootRowIndex][rootColIndex];
                    if (root != TREE_CHAR) continue;

                    // If Part 1, we want "Cell 2" in the same row. The 'for' loop is actually then just one loop.
                    // If Part 2, we want "Cell 2" to be either in the same row or below.
                    var cell2RowIndexMax = isPart2 ? input.Length - 1 : rootRowIndex;

                    for (var cell2RowIndex = rootRowIndex; cell2RowIndex <= cell2RowIndexMax; cell2RowIndex++)
                    {
                        for (var cell2colIndex = rootColIndex + 1; cell2colIndex < input[0].Length; cell2colIndex++)
                        {
                            var cell2Value = input[cell2RowIndex][cell2colIndex];
                            if (cell2Value != TREE_CHAR) continue;

                            // We have an edge!
                            // Check the cells at corners 3 and 4

                            var verticalDiff = cell2RowIndex - rootRowIndex;
                            var horizontalDiff = cell2colIndex - rootColIndex;

                            var cell3RowIndex = rootRowIndex + horizontalDiff;
                            var cell3ColIndex = rootColIndex - verticalDiff;
                            var cell4RowIndex = cell2RowIndex + horizontalDiff;
                            var cell4ColIndex = cell2colIndex - verticalDiff;

                            if (!IsInBounds(cell3RowIndex, cell3ColIndex, input)
                                || !IsInBounds(cell4RowIndex, cell4ColIndex, input))
                                continue;

                            var cell3Value = input[cell3RowIndex][cell3ColIndex];
                            var cell4Value = input[cell4RowIndex][cell4ColIndex];

                            if (cell3Value != TREE_CHAR || cell4Value != TREE_CHAR)
                                continue;

                            squareCount++;
                        }
                    }
                }
            }

            return squareCount;
        }

        private string[] GetInput()
            => FileInputAssistant.GetStringArrayFromFile(TextInputFilePath);

        private static bool IsInBounds(int rowIndex, int colIndex, string[] input)
        {
            return 0 <= rowIndex && rowIndex < input.Length
                && 0 <= colIndex && colIndex < input[0].Length;
        }
    }
}
