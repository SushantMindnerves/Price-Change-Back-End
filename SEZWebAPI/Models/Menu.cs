using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;

namespace SEZWebAPI.Models
{
    public class Menu
    {
        public int MenuId { get; set; }
        public int RoleId { get; set; }
        public string MenuText { get; set; }
        public string Area { get; set; }
        public string Controller { get; set; }
        public string ActionName { get; set; }
        public string IconClass { get; set; }
    }

    public class MenuItem
    {
        public MenuItem()
        {
            SubMenu = new List<MenuItem>();
        }

        [JsonIgnore]
        public int MenuId { get; set; }
        [JsonIgnore]
        public int ParentMenuId { get; set; }
        public string DisplayName { get; set; }
        public string Url { get; set; }
        public string IconClass { get; set; }
        public List<MenuItem> SubMenu { get; set; }
    }

    public static class Common
    {
        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }
    }
}