using System.ComponentModel;
using Microsoft.Data.SqlClient;

using WebApplication1.Models;

namespace WebApplication1.Controllers.Profile
{
    public static class ProfileRepasitory
    {

        public static BindingList<Models.Profile> profiles = new BindingList<Models.Profile>();
        private static string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Взрослая академия\\Desktop\\Новая папка\\AspNetProject\\WebApplication1\\DataBase\\Database1.mdf\";Integrated Security=True";

        public static BindingList<Models.Profile> GetProfiles()
        {
            profiles.Clear();
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                using( SqlCommand cmd = new SqlCommand("select * from [dbo].[Profile]", conn)) 
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {                           
                            profiles.Add(new Models.Profile(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetDateTime(4).ToString(), (Models.Profile.Role)Enum.Parse(typeof(Models.Profile.Role),reader.GetString(5))));
                        }
                    }
                }
            return profiles;
            }
        }
    }
}
