namespace BruteForce1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Password generator, test
            BruteForceGenerator.Generate(@"d:\abc\output.txt", 1, 2, letters: false);

            // BruteForceGenerator.Generate(@"d:\abc\digits_only.txt", 1, 3, digits: true, letters: false);
            // BruteForceGenerator.Generate(@"d:\abc\letters_only.txt", 1, 2, digits: false, letters: true);
            // BruteForceGenerator.Generate(@"d:\abc\mixed.txt", 1, 2, digits: true, letters: true);

        }
    }
}
