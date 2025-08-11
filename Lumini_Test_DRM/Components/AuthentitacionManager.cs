using System;
using System.Text;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

using System.Data;
using System.DirectoryServices;

namespace Lumini_Test_DRM.Components
{
    public class AuthenticationManager
    {
        private string _path;
        private string _filterAttribute;

        public AuthenticationManager(string path)
        {
            _path = path;
        }

        private static DirectoryEntry getDirectoryEntry()
        {
            string domainAndUsername = ConfigurationManager.AppSettings["ADDOMAIN"] + @"\" + ConfigurationManager.AppSettings["ADUSER"];
            DirectoryEntry entry = new DirectoryEntry(ConfigurationManager.AppSettings["ADPATH"], domainAndUsername, ConfigurationManager.AppSettings["ADPWD"]);

            return entry;
        }


        //public bool IsAuthenticated(string domain, string username, string pwd)
        public bool IsAuthenticated(string username, string pwd)
        {
            string domainAndUsername = ConfigurationManager.AppSettings["ADDOMAIN"] + @"\" + username;
            DirectoryEntry entry = new DirectoryEntry(_path, domainAndUsername, pwd);

            try
            {
                //Bind to the native AdsObject to force authentication.
                object obj = entry.NativeObject;

                DirectorySearcher search = new DirectorySearcher(entry);

                search.Filter = "(SAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();

                if (null == result)
                {
                    return false;
                }

                //Update the new path to the user in the directory.
                _path = result.Path;
                _filterAttribute = (string)result.Properties["cn"][0];
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return true;
        }

        public static string GetEmail(string userName)
        {

            string mail = "";
            DirectorySearcher search = new DirectorySearcher(getDirectoryEntry());
            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("mail");
            SearchResult result = search.FindOne();

            if (result != null)
            {

                mail = result.Properties["mail"][0].ToString();

            }


            return mail;

        }

        public static string GetDisplayName(string userName)
        {

            string displayName = "";
            DirectorySearcher search = new DirectorySearcher(getDirectoryEntry());

            userName = GetUserByLogonName(userName);
            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("displayName");
            SearchResult result = search.FindOne();

            if (result != null)
            {

                displayName = result.Properties["displayName"][0].ToString();

            }


            return displayName;

        }

        public static string GetUserByLogonName(string logonname)
        {


            string[] result = logonname.Split('\\');

            return result[result.Length - 1];


        }

        public static bool IsInGroup(string userName, string groupName)
        {

            string groups = AuthenticationManager.GetGroups(userName);
            string[] result = groups.Split('|');

            foreach (string grupo in result)
            {

                if (grupo.CompareTo(groupName) == 0)
                {

                    return true;
                }


            }
            return false;


        }


        /// <summary>
        /// Pasar usuario desde HttpContext.Current.User.Identity.Name
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static string GetGroups(string userName)
        {
            DirectorySearcher search = new DirectorySearcher(getDirectoryEntry());
            userName = GetUserByLogonName(userName);
            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("memberOf");
            StringBuilder groupNames = new StringBuilder();

            try
            {
                SearchResult result = search.FindOne();
                int propertyCount = result.Properties["memberOf"].Count;
                string dn;
                int equalsIndex, commaIndex;

                for (int propertyCounter = 0; propertyCounter < propertyCount; propertyCounter++)
                {
                    dn = ((string)result.Properties["memberOf"][propertyCounter]);
                    equalsIndex = dn.IndexOf("=", 1);
                    commaIndex = dn.IndexOf(",", 1);
                    if (-1 == equalsIndex)
                    {
                        return null;
                    }
                    groupNames.Append(dn.Substring((equalsIndex + 1), (commaIndex - equalsIndex) - 1));
                    groupNames.Append("|");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error obtaining group names. " + ex.Message);
            }
            return groupNames.ToString();
        }

        public static string[] GetAllGroups()
        {
            try
            {
                List<string> groups = new List<string>();

                DirectoryEntry de = getDirectoryEntry();

                //create instance fo the direcory searcher
                DirectorySearcher deSearch = new DirectorySearcher();

                //set the search filter

                deSearch.SearchRoot = de;
                deSearch.PropertiesToLoad.Add("cn"); deSearch.Filter = "(&(objectClass=group)(cn=*))";

                //find the first instance
                SearchResultCollection results = deSearch.FindAll();

                //if there are results (there should be some!!), then convert the results

                //into a dataset to be returned.
                if (results.Count > 0)
                {
                    //iterate through collection and populate the table with

                    //the Group Name
                    foreach (SearchResult Result in results)
                    {
                        groups.Add(Result.Properties["cn"][0].ToString());
                    }
                }

                return groups.ToArray();

            }
            catch (Exception)
            {

                throw;
            }
        }

        public static string[] GetAllGroupsByPrefix()
        {
            try
            {
                System.Configuration.AppSettingsReader reader = new AppSettingsReader();
                object value = reader.GetValue("PREFIJO_ROL_AD", typeof(string));
                string prefix = value as string;

                List<string> groupsPac = new List<string>();
                string[] groups = GetAllGroups();

                foreach (string group in groups)
                {
                    if (group.StartsWith(prefix))
                        groupsPac.Add(group);
                }

                return groupsPac.ToArray();
            }
            catch (Exception)
            {

                throw;
            }
        }



    }
}