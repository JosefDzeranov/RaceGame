using Microsoft.VisualBasic.ApplicationServices;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Formatting = System.Xml.Formatting;

namespace Race
{
        public static class UserResults
        {
            public static string Path = "results.json";

            public static List<User> Results { get; set; }

            public static List<User> GetUserResults()
            {
                if (!FileSystem.Exists(Path))
                {
                    return new List<User>();
                }
                var Data = FileSystem.GetData(Path);
                var userResult = JsonConvert.DeserializeObject<List<User>>(Data);
                return userResult;
            }

            private static void Save(List<User> userResult)
            {
                var jsonData = JsonConvert.SerializeObject(userResult, (Newtonsoft.Json.Formatting)Formatting.Indented);
                FileSystem.Replace(Path, jsonData);
            }

            public static void SaveUserResult(User user)
            {
                var usersResults = GetUserResults();
                usersResults.Add(user);
                Save(usersResults);
            }

            public static void DeleteUserResult()
            {
                FileSystem.Delete(Path);
            }

        }
}
