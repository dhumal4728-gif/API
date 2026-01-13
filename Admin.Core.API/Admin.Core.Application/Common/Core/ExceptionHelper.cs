using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Common.Core
{
    public class ExceptionHelper
    {
        /// <summary>
        /// Function used to populate exception object for the purpose of detailed logging
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="exception"></param>
        public static void PopulateCustomDataExceptionObject(object entity, ref SqlException exception)
        {
            var parameters = entity.GetType().GetProperties().Select(p => p);
            var obj = entity.GetType().GetProperties().FirstOrDefault();
            foreach (var item in parameters)
            {
                if (item is object && item.PropertyType.Name.Contains("Model"))
                {
                    var entityProperties = item.GetValue(entity, null);

                    foreach (var itemObj in entityProperties.GetType().GetProperties())
                    {
                        //exception.Data.Add(itemObj.Name, itemObj.GetValue(props, null));
                        //exception.Data.Add(itemObj.Name, GetPropertyValue(item, itemObj.Name));

                        //exception.Data.Add(itemObj.Name, props.GetType().GetProperty(itemObj.Name).GetValue(props, null));
                        exception.Data.Add(itemObj.Name, GetPropertyValue(entityProperties, itemObj.Name));
                    }
                }
                else
                {
                    exception.Data.Add(item.Name, item.GetValue(entity, null));
                }
            }
        }

        /// <summary>
        /// Function used to get property values based on Object and Property Name
        /// </summary>
        /// <param name="src"></param>
        /// <param name="propName"></param>
        /// <returns></returns>
        public static object GetPropertyValue(object src, string propName)
        {
            if (src == null) throw new ArgumentException("Value cannot be null.", "src");
            if (propName == null) throw new ArgumentException("Value cannot be null.", "propName");

            if (propName.Contains("."))//complex type nested
            {
                var temp = propName.Split(new char[] { '.' }, 2);
                return GetPropertyValue(GetPropertyValue(src, temp[0]), temp[1]);
            }
            else
            {
                var prop = src.GetType().GetProperty(propName);
                return prop?.GetValue(src, null);
            }
        }

        /// <summary>
        /// Function used to format exception message
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        public static string FormatExceptionMessage(Exception exception)
        {
            return string.Format("Inner Exception: {0} Message: {1} Stack Trace: {2}", exception.InnerException, exception.Message, exception.StackTrace);
        }
    }
}

