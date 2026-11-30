using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    [DataContract]
    public class UserInputDTO
    {
        [DataMember]
        public string UserInput { get; set; } = string.Empty;
        [DataMember]
        public string? UserId { get; set; }
    }
}
