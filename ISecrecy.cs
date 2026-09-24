using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SBSM_GRP_PRJ_WEB
{
    [ServiceContract]
    public interface ISecrecy
    {
        [OperationContract]
        string HashPassword(string password);
    }
}
