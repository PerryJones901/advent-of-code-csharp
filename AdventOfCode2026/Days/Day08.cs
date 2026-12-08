using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day08(bool isTest) : DayBase(8, isTest)
    {
        private const long PART2_OFFSET = 100000000000000;
        public override string Part1() => GetResult(isPart2: false);
        public override string Part2() => GetResult(isPart2: true);

        public string GetResult(bool isPart2)
        {
            var input = GetInput();
            var seed = input[0].Split(" ")[1];
            var start = long.Parse(input[1].Split(" ")[2]);
            if (isPart2)
                start += PART2_OFFSET;

            var length = int.Parse(input[2].Split(" ")[2]);
            var password = string.Empty;

            for (var i = start; i < start + length; i++)
            {
                var currentNumber = i;

                while (currentNumber > seed.Length)
                {
                    // Now for some crazy maths
                    // Consider a password of length 5
                    // The extended seed looks something like this:
                    // 12345 1 32 543 7654 98765 [11][10]9876 ...
                    // 
                    // The first 5 chars are the password, but the rest
                    // of the extended seed tell you what position to look
                    // at in the string (e.g the '9' says look at the
                    // char in the 9th position [which is a 5]).
                    //
                    // Now, given a starting position, we can work out it's
                    // value based on finding the first 'triangle' number
                    // (a number of the form N(N+1)/2) that is above it.
                    // Why?? Here's an example.
                    //
                    // Suppose we wanted to work out what the number was at
                    // position 18 (which is a 7 in the example)
                    // We minus off the length of the seed (18-5=13)
                    // We find the first triangle number above 13 (which is 15,
                    // the 5th triangle number. Set N=5)
                    // Because we ascend backwards in this weird extended seed
                    // algorithm, to go from the triangle number 15 to the ideal
                    // position 13, we need 2 steps.
                    //
                    // As N=5 is at position 15, and we move back 2 steps to
                    // position 13, that means our number is 5+2=7 (tada).
                    //
                    // Now, the maths to work out the next triangle number above
                    // a given number involves solving a quadratic (hence the
                    // square roots), then rounding up to get a whole number.
                    //
                    // If we end up with a position that is within the first seed
                    // part, we're done! (remembering to minus 1 for the 0-index)
                    // However if not, we repeat the process, and continue
                    // til we do.

                    var numberWithOffset = currentNumber - seed.Length;
                    var exactN = -0.5d + Math.Sqrt(0.25d + 2 * numberWithOffset);
                    var N = (long)Math.Ceiling(exactN);

                    var nthTriangle = N * (N + 1) / 2;

                    // Now, see the difference between nthTriangle letterPosBeyondInitial
                    var difference = nthTriangle - numberWithOffset;

                    currentNumber = N + difference;
                }

                var indexFromSeed = (int)(currentNumber - 1);
                password += seed[indexFromSeed];
            }

            return password;
        }

        private string[] GetInput()
            => FileInputAssistant.GetStringArrayFromFile(TextInputFilePath);
    }
}
