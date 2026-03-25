namespace InheritanceDemo.Models
{
    public class Team : Sponsor
    {
        private string teamName;
        public Team(string teamName)
        {
            this.teamName = teamName;
        }
        /// <summary>
        /// PrintInfo returns string by concating owner and teamname
        /// </summary>
        public string PrintInfo()
        {
            return "Owner is : " + owner + " and Team name is : " + teamName;
        }
    }
}
