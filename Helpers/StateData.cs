using HotspotAndTips.Models;
using Microsoft.EntityFrameworkCore;

namespace HotspotAndTips.Helpers
{
    public static class StateData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<State>().HasData(
            new State { StateId = 1, Name = "Tennessee" },
            new State { StateId = 2, Name = "California" },
            new State { StateId = 3, Name = "Alabama" },
            new State { StateId = 4, Name = "Alaska" },
            new State { StateId = 5, Name = "Arizona" },
            new State { StateId = 6, Name = "Arkansas" },
            new State { StateId = 7, Name = "Colorado" },
            new State { StateId = 8, Name = "Connecticut" },
            new State { StateId = 9, Name = "Delaware" },
            new State { StateId = 10, Name = "Florida" },
            new State { StateId = 11, Name = "Georgia" },
            new State { StateId = 12, Name = "Hawaii" },
            new State { StateId = 13, Name = "Idaho" },
            new State { StateId = 14, Name = "Illinois" },
            new State { StateId = 15, Name = "Indiana" },
            new State { StateId = 16, Name = "Iowa" },
            new State { StateId = 17, Name = "Kansas" },
            new State { StateId = 18, Name = "Kentucky" },
            new State { StateId = 19, Name = "Louisiana" },
            new State { StateId = 20, Name = "Maine" },
            new State { StateId = 21, Name = "Maryland" },
            new State { StateId = 22, Name = "Massachusetts" },
            new State { StateId = 23, Name = "Michigan" },
            new State { StateId = 24, Name = "Minnesota" },
            new State { StateId = 25, Name = "Mississippi" },
            new State { StateId = 26, Name = "Missouri" },
            new State { StateId = 27, Name = "Montana" },
            new State { StateId = 28, Name = "Nebraska" },
            new State { StateId = 29, Name = "Nevada" },
            new State { StateId = 30, Name = "New Hampshire" },
            new State { StateId = 31, Name = "New Jersey" },
            new State { StateId = 32, Name = "New Mexico" },
            new State { StateId = 33, Name = "New York" },
            new State { StateId = 34, Name = "North Carolina" },
            new State { StateId = 35, Name = "North Dakota" },
            new State { StateId = 36, Name = "Ohio" },
            new State { StateId = 37, Name = "Oklahoma" },
            new State { StateId = 38, Name = "Oregon" },
            new State { StateId = 39, Name = "Pennsylvania" },
            new State { StateId = 40, Name = "Rhode Island" },
            new State { StateId = 41, Name = "South Carolina" },
            new State { StateId = 42, Name = "South Dakota" },
            new State { StateId = 43, Name = "Texas" },
            new State { StateId = 44, Name = "Utah" },
            new State { StateId = 45, Name = "Vermont" },
            new State { StateId = 46, Name = "Virginia" },
            new State { StateId = 47, Name = "Washington" },
            new State { StateId = 48, Name = "West Virginia" },
            new State { StateId = 49, Name = "Wisconsin" },
            new State { StateId = 50, Name = "Wyoming" });
        }
           //alll statessss :))))))))))))

    };//end of states 
}
