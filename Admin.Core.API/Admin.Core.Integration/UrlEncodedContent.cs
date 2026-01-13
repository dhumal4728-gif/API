using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Integration
{
    public class UrlEncodedContent : FormUrlEncodedContent
    {
        public UrlEncodedContent(object nameValueCollection)
            : base(nameValueCollection as IEnumerable<KeyValuePair<string, string>>)
        {
        }
    }
}
