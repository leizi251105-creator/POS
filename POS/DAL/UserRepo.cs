using POS.MODEL;
using POS.UTIL;
using System;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace POS.DAL
{
    public class UserRepo
    {
        private object command;

        public User GetUserByUserName(string userName)
        {
            User user = null;
            string sql = @"SELECT u.UserId,u UserName,u.PasswordHash,u.Fullname,u.RoleId,r.RoleName FROM User u INNER JOIN Roles r ON u.RoleId= r.RoleId WHERE u.Username =@Username";

            using (SqlConnection connection = DBConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                   // cmd.Parameters.AddWithValue("@Username",userName);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd .ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    PasswordHash = reader.GetString(2),
                                    Fullname = reader.GetString(3),
                                    RoleId = reader.GetInt32(4),
                                    RoleName = reader.GetString(5),

                                };
                            }
                        }
                    }
                    catch (Exception ex) 
                    {
                        throw new Exception(" Lỗi truy vấn người dùng:\n" + ex.Message);
                    }
                    
                }
                    
            }   
            return user;
        }
    }
}