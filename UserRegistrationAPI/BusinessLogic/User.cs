using Microsoft.Data.SqlClient;
using NLog;
using System.Data;
using UserRegistrationAPI.DTOs;
using UserRegistrationAPI.HelperClasses;

namespace UserRegistrationAPI.BusinessLogic
{
    public class User
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly string _connectionString;
        public User(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<string> InsertUser(UserDto user)
        {
            try
            {
                ADOClasses _ado = new ADOClasses(_connectionString);
                string hobbiesCsv = user.Hobbies != null && user.Hobbies.Any()
                    ? string.Join(",", user.Hobbies)
                    : null;

                //Logger.Debug("hobby csv is ::" + hobbiesCsv);

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Name", user.Name),
                    new SqlParameter("@Gender", user.Gender),
                    new SqlParameter("@DateOfBirth", DateTime.ParseExact(user.Dob, "dd/MM/yyyy", null)),
                    new SqlParameter("@Email", string.IsNullOrEmpty(user.Email) ? DBNull.Value : user.Email),
                    new SqlParameter("@Mobile", string.IsNullOrEmpty(user.Mobile) ? DBNull.Value : user.Mobile),
                    new SqlParameter("@Phone", string.IsNullOrEmpty(user.Phone) ? DBNull.Value : user.Phone),
                    new SqlParameter("@StateId", user.State),
                    new SqlParameter("@CityId", user.City),
                    //new SqlParameter("@PhotoPath", string.IsNullOrEmpty(photoPath) ? DBNull.Value : photoPath),
                    new SqlParameter("@IsTermsAccepted", user.Agree),
                    new SqlParameter("@HobbiesCsv", string.IsNullOrEmpty(hobbiesCsv) ? DBNull.Value : hobbiesCsv)
                };
                string query = @"DECLARE @UserId INT;

                                Insert into Users
                                (Name, Gender, DateOfBirth, Email, Mobile, Phone, StateId, CityId,  IsTermsAccepted)
                                values
                                (@Name, @Gender, @DateOfBirth, @Email, @Mobile, @Phone, @StateId, @CityId,  @IsTermsAccepted);

                                SET @UserId = SCOPE_IDENTITY();

                               Insert into UserHobbies (UserId, HobbyId)
                                select @UserId, Id
                                from Hobbies
                                where Name IN (select value from STRING_SPLIT(@HobbiesCsv, ','));
                                ";

                int result = await _ado.InsertUpdateDeleteWithIntRessultAsync(query, CommandType.Text, parameters.ToArray());
                if (result > 0)
                {
                    return "Success";
                }
                else
                {
                    return "Failed";
                }
            }

            catch (Exception ex)
            {
                Logger.Error("error on change bus stand status " + ex.Message.ToString());
                return ex.Message.ToString();
            }
        }

        public async Task<List<Dictionary<string, object>>> GetAllUsersAsync()
        {
            try
            {
                ADOClasses _ado = new ADOClasses(_connectionString);
                #region Query
                string query = @"select u.Id as UserID, u.Gender, u.Name as Name, u.Email, Format(u.DateofBirth, 'dd/MM/yyyy') as DOB, u.Mobile, u.Phone, c.Name as City, s.Name as State  from users u
                        left join Cities c on c.Id = u.CityId
                        left join States s on s.Id = u.StateId ";
               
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

    }
}
