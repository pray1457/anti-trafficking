using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotspotAndTips.Models
{


    public class State
    {
        public int StateId { get; set; }
        public string Name { get; set; }
    } // to select state 



    public class TraffickingStat
    {
        public int StatId { get; set; }
        public string Tips { get; set; }
        public int Reported { get; set; }
        public int KnownCases { get; set; }

        public int StateId { get; set; } // I hope this works as forgin key but you never know
    }
}