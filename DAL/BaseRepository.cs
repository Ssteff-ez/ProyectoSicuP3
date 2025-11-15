using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;



  
    namespace DAL
    {
        public abstract class BaseRepository : IDisposable
        {
            protected readonly string _connectionString;

            public BaseRepository()
            {
                _connectionString = "User Id=C##USER_SICU;Password=user123;Data Source=146.190.152.236:1521/XE";
            }
            protected OracleConnection CrearConexion()
            {
                return new OracleConnection(_connectionString);
            }
            protected OracleConnection CrearConexionSingleton()
            {
                return Conection.GetInstancia().CrearConexion();
            }
            public void Dispose()
            {
            }
        }
    }

