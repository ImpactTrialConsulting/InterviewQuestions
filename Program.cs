using System.Reflection;

namespace InterviewQuestions
{
    internal class Program
    {
        static void Main()
        {
            var input = GetInput();

            List<Shape> shapes = [];

            for (int i = 0; i < input.Count; i++)
            {
                // YOUR CODE HERE
            }

            var roundedSum = Math.Round(shapes.Sum(s => s.Area));
            Console.WriteLine($"Rounded sum is: {roundedSum}");
        }

        static Shape? CreateShape(string shapeType, ref int i, List<string> input)
        {
            // YOUR CODE HERE
        }

        /// <summary>
        /// Returns the question input as a list of strings
        /// </summary>
        private static List<string> GetInput()
        {
            List<string> lines = [];

            var assembly = Assembly.GetExecutingAssembly();

            using (var stream = assembly.GetManifestResourceStream("InterviewQuestions.input.txt"))
            {
                if (stream == null)
                {
                    throw new Exception("Error reading input resource");
                }

                using (var reader = new StreamReader(stream))
                {
                    while (!reader.EndOfStream)
                    {
                        lines.Add(reader.ReadLine()!);
                    }
                }
            }

            return lines;
        }
    }

    // YOUR CODE HERE
    abstract class Shape
    {
    }

}
