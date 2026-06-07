using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace LoginBO
{
    [DataContract]
    public class UserBO
    {
        [DataMember]
        public string UserName { get; set; }
        [DataMember] 
        public string Password { get; set; }
    }
}
