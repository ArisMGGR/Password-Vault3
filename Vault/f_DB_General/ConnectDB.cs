using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vault.DB_General
{
    //ConnectDB connDB = new ConnectDB();

    public class ConnectDB
    {
        //gets path of database
        public string get_db_path()
        {
            return Path.Combine(FileSystem.AppDataDirectory, "vault.sqlite");
        }
    }
}
