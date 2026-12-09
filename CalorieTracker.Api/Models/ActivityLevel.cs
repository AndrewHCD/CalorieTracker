namespace CalorieTracker.Api.Models
{
    // How active the user is in a normal week. The calculator multiplies
    // resting calories by a number that goes up with each level.
    public enum ActivityLevel
    {
        Sedentary = 0,          // little or no exercise
        LightlyActive = 1,      // exercise 1 to 3 days a week
        ModeratelyActive = 2,   // exercise 3 to 5 days a week
        VeryActive = 3,         // exercise 6 to 7 days a week
        ExtremelyActive = 4     // hard exercise every day, or a physical job
    }
}