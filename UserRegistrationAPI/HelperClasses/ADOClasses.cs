using Azure.Core.Pipeline;
using Microsoft.Data.SqlClient;
using NLog;
using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
namespace UserRegistrationAPI.HelperClasses
{
    public class ADOClasses
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly string _connectionString;
        private readonly int _commandTimeout;
        public ADOClasses(string connectionString, int commandTimeout = 30)
        {
            _connectionString = connectionString;
            _commandTimeout = commandTimeout;
        }

        public async Task<DataTable> GetDataTableAsync(string query)
        {
            DataTable dt = new DataTable();
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandText = query;
                    cmd.CommandTimeout = _commandTimeout;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    await Task.Run(() => sda.Fill(dt));
                    return dt;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("GetDataTableAsync Exception: " + ex.Message.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(null, ex);
                return dt;
            }
            finally
            {
                con?.Close();
            }
        }

        public DataTable GetDataTable(string query, CommandType ct, SqlParameter[] param)
        {
            SqlConnection con = null;
            DataTable dt = new DataTable();
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    con.OpenAsync();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandText = query;
                    cmd.CommandTimeout = _commandTimeout;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    foreach (SqlParameter p in param)
                    {
                        if (p.Value == null)
                            p.Value = DBNull.Value;
                        if (p.Value.ToString() == "null")
                            p.Value = DBNull.Value;
                    }
                    sda.SelectCommand.Parameters.AddRange(param);
                    sda.SelectCommand.CommandType = ct;
                    dt = new DataTable();
                    sda.Fill(dt);
                    sda.SelectCommand.Parameters.Clear();
                    return dt;
                }

            }
            catch (Exception ex)
            {
                Logger.Error("GetDataTable with sqlparam Exception: " + ex.Message);
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(param, ex);
                return dt;
            }
            finally
            {
                con?.Close();
            }
        }

        public async Task<int> InsertUpdateDeleteWithIntRessultAsync(string query)
        {
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();
                    using (SqlTransaction trans = con.BeginTransaction())
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            try
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.Transaction = trans as SqlTransaction;
                                cmd.CommandTimeout = _commandTimeout;


                                int result = await cmd.ExecuteNonQueryAsync();
                                if (result >= 0)
                                {
                                    trans.Commit();
                                    return result;
                                }
                                else
                                {
                                    Logger.Debug("InsertUpdateDeleteWithIntRessultAsync , result:" + result + "query:" + query);
                                    GetCallingMethodStacktrace();
                                    return result;
                                }
                            }
                            catch (Exception exe)
                            {
                                Logger.Error("DatabaseConnection.InsertUpdateDeleteWithIntRessultAsync Inner" + exe.Message.ToString());
                                Logger.Debug("Query: " + query);

                                GetCallingMethodStacktrace(null, exe);
                                trans.Rollback();
                                return -1;

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("DatabaseConnection.InsertUpdateDeleteWithIntRessultAsync" + ex.Message.ToString());
                Logger.Debug("Query: " + query);

                GetCallingMethodStacktrace(null, ex);
                return -1;

            }
            finally
            {
                con?.Close();
            }
        }

        public async Task<int> InsertUpdateDeleteWithIntRessultAsync(string query, CommandType commandType, SqlParameter[] param)
        {
            SqlConnection con = null;
            //SqlTransaction trans = null;
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();
                    using (SqlTransaction trans = con.BeginTransaction())
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            try
                            {
                                cmd.CommandType = commandType;
                                cmd.CommandTimeout = _commandTimeout;
                                cmd.Transaction = trans as SqlTransaction;
                                foreach (SqlParameter p in param)
                                {
                                    if (p.Value == null)
                                        p.Value = DBNull.Value;
                                    if (p.Value.ToString() == "null")
                                        p.Value = DBNull.Value;
                                }
                                cmd.Parameters.AddRange(param);

                                int result = await cmd.ExecuteNonQueryAsync();

                                cmd.Parameters.Clear();
                                if (result >= 0)
                                {
                                    trans.Commit();
                                    return result;
                                }
                                else
                                {
                                    Logger.Debug("InsertUpdateDeleteWithIntRessultAsync:WithSQLParams , result:" + result + "query:" + query);
                                    GetCallingMethodStacktrace(param);
                                    return result;
                                }
                            }
                            catch (DbException dbe)
                            {
                                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultAsync:WithSQLParams Inner DbException:" + dbe.ToString());
                                Logger.Debug("Query: " + query);
                                GetCallingMethodStacktrace(param, dbe);

                                trans.Rollback();
                                return -1;
                            }
                            catch (Exception exe)
                            {
                                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultAsync:WithSQLParams Inner Exception:" + exe.ToString());
                                Logger.Debug("Query: " + query);
                                GetCallingMethodStacktrace(param, exe);
                                trans.Rollback();
                                return -1;

                            }

                        }
                    }
                }
            }
            catch (DbException de)
            {
                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultAsync:WithSQLParams DbException:" + de.ToString());
                GetCallingMethodStacktrace(param, de);
                Logger.Debug("Query: " + query);
                return -1;
            }
            catch (Exception ex)
            {
                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultAsync:WithSQLParams Exception:" + ex.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(param, ex);
                return -1;
            }

            finally
            {
                con?.Close();
            }
        }

        public async Task<int> InsertUpdateDeleteWithIntRessultWithoutTransactionAsync(string query, CommandType commandType, SqlParameter[] param)
        {
            SqlConnection con = null;
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        try
                        {
                            cmd.CommandType = commandType;
                            cmd.CommandTimeout = _commandTimeout;
                            foreach (SqlParameter p in param)
                            {
                                if (p.Value == null)
                                    p.Value = DBNull.Value;
                                if (p.Value.ToString() == "null")
                                    p.Value = DBNull.Value;
                            }
                            cmd.Parameters.AddRange(param); ;
                            int result = await cmd.ExecuteNonQueryAsync();
                            cmd.Parameters.Clear();
                            if (result >= 0)
                            {
                                return result;
                            }
                            else
                            {
                                Logger.Debug("InsertUpdateDeleteWithIntRessultWithoutTransactionAsync:WithSQLParams , result:" + result + "query:" + query);
                                return result;
                            }
                        }
                        catch (DbException dbe)
                        {
                            Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultWithoutTransactionAsync:WithSQLParams Inner DbException:" + dbe.ToString());
                            Logger.Debug("Query: " + query);
                            GetCallingMethodStacktrace(param, dbe);
                            return -1;
                        }
                        catch (Exception exe)
                        {
                            Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultWithoutTransactionAsync:WithSQLParams Inner Exception:" + exe.ToString());
                            Logger.Debug("Query: " + query);
                            GetCallingMethodStacktrace(param, exe);
                            return -1;

                        }

                    }
                }

            }
            catch (DbException de)
            {
                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultWithoutTransactionAsync:WithSQLParams DbException:" + de.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(param, de);
                return -1;
            }
            catch (Exception ex)
            {
                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessultWithoutTransactionAsync:WithSQLParams Exception:" + ex.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(param, ex);
                return -1;
            }

            finally
            {
                con?.Close();
            }
        }

        public int InsertUpdateDeleteWithIntRessult(string query)
        {
            SqlConnection con = null;
            //SqlTransaction trans = null;
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    con.OpenAsync();
                    using (SqlTransaction trans = con.BeginTransaction())
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            try
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandTimeout = _commandTimeout;
                                cmd.Transaction = trans as SqlTransaction;


                                int result = cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();
                                if (result >= 0)
                                {
                                    trans.Commit();
                                    return result;
                                }
                                else
                                {
                                    Logger.Debug("InsertUpdateDeleteWithIntRessult , result:" + result + "query:" + query);
                                    GetCallingMethodStacktrace();
                                    return result;
                                }
                            }
                            catch (Exception exe)
                            {
                                Logger.Error("DatabaseConnection.InsertUpdateDeleteWithIntRessult Inner" + exe.Message.ToString());
                                Logger.Debug("Query: " + query);
                                GetCallingMethodStacktrace(null, exe);
                                trans.Rollback();
                                return -1;

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("DatabaseConnection.InsertUpdateDelete" + ex.Message.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(null, ex);
                return -1;

            }
            finally
            {
                con?.Close();
            }
        }

        public int InsertUpdateDeleteWithIntRessult(string query, CommandType commandType, SqlParameter[] param)
        {
            SqlConnection con = null;
            //SqlTransaction trans = null;
            try
            {
                using (con = new SqlConnection(_connectionString))
                {
                    con.Open();
                    using (SqlTransaction trans = con.BeginTransaction())
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            try
                            {
                                cmd.CommandType = commandType;
                                cmd.CommandTimeout = _commandTimeout;
                                cmd.Transaction = trans as SqlTransaction;
                                foreach (SqlParameter p in param)
                                {
                                    if (p.Value == null)
                                        p.Value = DBNull.Value;
                                    if (p.Value.ToString() == "null")
                                        p.Value = DBNull.Value;
                                }
                                cmd.Parameters.AddRange(param);

                                int result = cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();
                                if (result >= 0)
                                {
                                    trans.Commit();
                                    return result;
                                }
                                else
                                    return result;
                            }
                            catch (DbException dbe)
                            {
                                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessult Inner DbException:" + dbe.ToString());
                                Logger.Debug("Query: " + query);
                                GetCallingMethodStacktrace(param, dbe);
                                trans.Rollback();
                                return -1;
                            }
                            catch (Exception exe)
                            {
                                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessult Inner Exception:" + exe.ToString());
                                Logger.Debug("Query: " + query);
                                GetCallingMethodStacktrace(param, exe);
                                trans.Rollback();
                                return -1;

                            }
                        }
                    }
                }
            }
            catch (DbException de)
            {
                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessult DbException:" + de.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(param, de);

                return -1;
            }
            catch (Exception ex)
            {
                Logger.Error("ADOClasses.InsertUpdateDeleteWithIntRessult" + ex.ToString());
                Logger.Debug("Query: " + query);
                GetCallingMethodStacktrace(param, ex);
                return -1;

            }
            finally
            {
                con?.Close();
            }
        }

        public void GetCallingMethodStacktrace(SqlParameter[] parameters = null, Exception exe = null)
        {
            try
            {
                StackTrace stackTrace = new System.Diagnostics.StackTrace();
                StackFrame[] frames = stackTrace.GetFrames();
                StringBuilder sb = new StringBuilder();
                sb.Append("----------ADO Stack trace start--------------");
                if (exe != null)
                    sb.Append(exe.StackTrace);
                if (parameters != null)
                    if (parameters.Length > 0)
                    {
                        foreach (var param in parameters)
                        {
                            string paramValue = string.Empty;
                            try
                            {
                                paramValue = param.Value.ToString();
                            }
                            catch { }
                            sb.Append("Sql Parameter Name:" + param.ParameterName + ", Value:" + paramValue + Environment.NewLine);

                        }
                    }
                sb.Append("----------ADO Stack trace end--------------");
                Logger.Error(sb.ToString());
                Logger.Error(exe);

            }
            catch (Exception ex)
            {
                Logger.Error("Stack Trace Exception" + ex.ToString());
            }
        }


    }
}
