using Microsoft.Data.SqlClient;
using NLog;
using System.Data;
using UserRegistrationAPI.HelperClasses;

namespace UserRegistrationAPI.BusinessLogic
{
    public class State
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly string _connectionString;
        public State(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<List<Dictionary<string, object>>?> GetAllStateListAsync()
        {
            try
            {
                ADOClasses _ado = new ADOClasses(_connectionString);
                #region Query
                string query = @"select * from States";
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
                    Logger.Debug("No records found in States table.");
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
