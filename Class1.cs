using System;
using System.Reflection.Metadata.Ecma335;

namespace ClassLibraryLab2
{
    public class ExerciseGenerator
    {
        private string[] exercises =
        {
            "Push-ups – 3 sets of 10",
            "Squats – 3 sets of 12",
            "Plank – Hold for 30 seconds",
            "Jumping Jacks – 1 minute",
            "Lunges – 3 sets of 10 each leg"
        };

        public string GetRandomExercise()
        {
            Random rand = new Random();
            int index = rand.Next(exercises.Length);
            return $"Exercise: {exercises[index]}\nAnna Catanzaro";
        }
    }
}

