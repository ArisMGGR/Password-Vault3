using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vault
{
    public class VaultItem
    {
        public int Id { get; set; }
        public string Service { get; set; }
        public string Username { get; set; }
        public string Mail { get; set; }
        public string PasswordEncrypted { get; set; }
        public string IV { get; set; }             
        public string Salt { get; set; }
        public int KdfIterations { get; set; }
        public string Notes { get; set; }
        public string CreatedAt { get; set; }
    }


}
