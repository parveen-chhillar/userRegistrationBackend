using Microsoft.Data.SqlClient;
using NLog;
using System.Data;
using UserRegistrationAPI.HelperClasses;

namespace UserRegistrationAPI.BusinessLogic
{
    public class City
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly string _connectionString;
        public City(string connectionString) { 
            _connectionString = connectionString;
        }

        public async Task<List<Dictionary<string, object>>?> GetAllCityListAsync()
        {
            try
            {
                ADOClasses _ado = new ADOClasses(_connectionString);
                #region Query
                string query = @"select Id, Name from Cities";
                #endregion

                DataTable dtResult = await _ado.GetDataTableAsync(query);

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    var records = (from DataRow dr in dtResult.Rows
                                   select dtResult.Columns.Cast<DataColumn>()
                                       .ToDictionary(dc => dc.ColumnName, dc => dr[dc.ColumnName]))
                                   .ToList();                   
                    return records;
                }
                else
                {
                    Logger.Debug("No records found in City table.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.ToString());
                return null;
            }
        }

        public List<Dictionary<string, object>> GetAllCityListByStateIdAsync(int _stateId)
        {
            try
            {
                ADOClasses _ado = new ADOClasses(_connectionString);
                #region Query
                string query = @"select Id, Name from Cities where StateId = @Id";
                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = _stateId });
                #endregion

                DataTable dtResult = _ado.GetDataTable(query,CommandType.Text,param.ToArray());

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    var records = (from DataRow dr in dtResult.Rows
                                   select dtResult.Columns.Cast<DataColumn>()
                                       .ToDictionary(dc => dc.ColumnName, dc => dr[dc.ColumnName]))
                                   .ToList();
                    return records;
                }
                else
                {
                    Logger.Debug("No records found in City table.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.ToString());
                return null;
            }
        }

    }
}
