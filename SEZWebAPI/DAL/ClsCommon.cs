using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Web;

namespace SEZWebAPI.DAL
{
    public  static class ClsCommon
    {
        public static string words(string numbers, Boolean paisaconversion = false)
        {
            var pointindex = numbers.ToString().IndexOf(".");
            var paisaamt = 0;

            if (pointindex > 0)
                paisaamt = Convert.ToInt32(numbers.ToString().Substring(pointindex + 1, 2));

            //int number = Convert.ToInt32(numbers);
            int number = 0;
            if (numbers.Contains("."))
            {
                string n = numbers.Split('.')[0].ToString();
                number = Convert.ToInt32(n);
            }
            else
            {
                number = Convert.ToInt32(numbers);
            }


            if (number == 0) return "Zero";
           // if (number == -2147483648) return "Minus Two Hundred and Fourteen Crore Seventy Four Lakh Eighty Three Thousand Six Hundred and Forty Eight";
            int[] num = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            if (number < 0)
            {
                sb.Append("Minus ");
                number = -number;
            }
            string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
            string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
            string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };
            num[0] = number % 1000; // units
            num[1] = number / 1000;
            num[2] = number / 100000;
            num[1] = num[1] - 100 * num[2]; // thousands
            num[3] = number / 10000000; // crores
            num[2] = num[2] - 100 * num[3]; // lakhs
            for (int i = 3; i > 0; i--)
            {
                if (num[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (num[i] == 0) continue;
                u = num[i] % 10; // ones
                t = num[i] / 10;
                h = num[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    //if (h > 0 || i == 0) sb.Append("And ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }

            if (paisaamt == 0 && paisaconversion == false)
            {
                sb.Append("Rupees Only");
            }
            else if (paisaamt > 0)
            {
                var paisatext = words(Convert.ToString(paisaamt), true);
                sb.AppendFormat("Rupees {0} Paise Only", paisatext);
            }
            return sb.ToString().TrimEnd();
        }


        public static List<ClsSearchResponse> searchUser(string searchText)
        {
            List<ClsSearchResponse> list = new List<ClsSearchResponse>();
            string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
            DirectoryEntry entry = new DirectoryEntry(LDAPPath);
            entry.AuthenticationType = AuthenticationTypes.Secure;
            DirectorySearcher dsSystem = new DirectorySearcher(entry);
            dsSystem.PropertiesToLoad.Add("name");
            dsSystem.PropertiesToLoad.Add("givenname");
            dsSystem.PropertiesToLoad.Add("sn");
            dsSystem.PropertiesToLoad.Add("samaccountname");
            dsSystem.PropertiesToLoad.Add("mail");
            dsSystem.PropertiesToLoad.Add("department");
            dsSystem.PropertiesToLoad.Add("employeeId");

            dsSystem.PropertiesToLoad.Add("title");

            dsSystem.Filter = "(&(objectCategory=User)(objectClass=person)(name=" + searchText + "*))";

            SearchResultCollection srSystem = dsSystem.FindAll();

            foreach (SearchResult sr in srSystem)
            {
                ClsSearchResponse dto = new ClsSearchResponse();
                dto.fullNameValue = (sr.Properties["name"] != null && sr.Properties["name"].Count > 0) ? Convert.ToString(sr.Properties["name"][0]) : "";
                dto.firstName = (sr.Properties["givenname"] != null && sr.Properties["givenname"].Count > 0) ? Convert.ToString(sr.Properties["givenname"][0]) : "";
                dto.lastName = (sr.Properties["sn"] != null && sr.Properties["sn"].Count > 0) ? Convert.ToString(sr.Properties["sn"][0]) : "";
                dto.email = (sr.Properties["mail"] != null && sr.Properties["mail"].Count > 0) ? Convert.ToString(sr.Properties["mail"][0]) : "";
                dto.domainId = (sr.Properties["samaccountname"] != null && sr.Properties["samaccountname"].Count > 0) ? Convert.ToString(sr.Properties["samaccountname"][0]) : "";
                dto.department = (sr.Properties["department"] != null && sr.Properties["department"].Count > 0) ? Convert.ToString(sr.Properties["department"][0]) : "";
                string empCode = (sr.Properties["employeeId"] != null && sr.Properties["employeeId"].Count > 0) ? Convert.ToString(sr.Properties["employeeId"][0]) : "0";
                dto.employeeNumber = empCode.All(char.IsNumber) ? Convert.ToInt64(empCode).ToString() : "0";
                string title =  (sr.Properties["title"] != null && sr.Properties["title"].Count > 0) ? Convert.ToString(sr.Properties["title"][0]) : "0";
                list.Add(dto);
            }
            return list;
        }

        public static string ConvertTableToString(DataTable dt)
        {
            string result = "";
            if (dt.Rows.Count > 0)
            {
                result += "<table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;'><tr>";
                //Get DataTable Column's Header
                foreach (DataColumn column in dt.Columns)
                {
                    //Write in new column
                    result += "<td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' valign='middle' style='font-size:11.0pt; font-family:Calibri; background:#806000; color:white;'>";
                    //Get column headers  and make it as bold in excel columns
                    result += "<b>";
                    result += column.ToString().Replace("&", "&amp;");
                    result += "</b>";
                    result += "</td>";
                }
                result += "</tr>";
                foreach (DataRow dtRow in dt.Rows)
                {
                    result += "<tr>";
                    for (int i = 0; i <= dt.Columns.Count - 1; i++)
                    {
                        result += "<td>" + dtRow[i].ToString() + "</td>";
                    }
                    result += "</tr>";
                }
                result += "</table>";
            }
            return result;
        }

    }
}