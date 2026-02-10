using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Data;

namespace WebApplication1.Models
{
    public class dataLayer
    {
        string conString;
        SqlConnection _con;
        IConfiguration _configuration;
        public dataLayer(IConfiguration config)
        {
            _configuration = config;
            conString = _configuration.GetConnectionString("ProjectCon");
            _con = new SqlConnection(conString);
            
        }

        public List<emp> FetchAll() { 
            List<emp> empList = new List<emp>();
            try
            {
                SqlCommand cmd = new SqlCommand("usp_employee_getAll", _con);
                cmd.CommandType = CommandType.StoredProcedure;
                _con.Open();
                SqlDataReader dr=cmd.ExecuteReader();
                while (dr.Read()) { 
                    emp obj = new emp();
                    //obj.f_id = Convert.ToInt32(dr["f_id"]);
                    //obj.fname = Convert.ToString(dr["fname"]);
                    //obj.lname = Convert.ToString(dr["lname"]);
                    //obj.salary = Convert.ToInt32(dr["salary"]);
                    //obj.hire_date = Convert.ToDateTime(dr["hire_date"]);
                    obj.f_id = dr.IsDBNull(dr.GetOrdinal("f_id"))
                                 ? 0
                                 : dr.GetInt32(dr.GetOrdinal("f_id"));
                    obj.fname = dr.IsDBNull(dr.GetOrdinal("fname"))
                                   ? string.Empty
                                   : dr.GetString(dr.GetOrdinal("fname"));
                    obj.lname = dr.IsDBNull(dr.GetOrdinal("lname"))
                                  ? string.Empty
                                  : dr.GetString(dr.GetOrdinal("lname"));
                    obj.salary = dr.IsDBNull(dr.GetOrdinal("salary"))
                                     ? 0
                                    : dr.GetInt32(dr.GetOrdinal("salary"));

                    obj.hire_date = dr.IsDBNull(dr.GetOrdinal("hire_date"))
                                        ? (DateTime?)null
                                        : dr.GetDateTime(dr.GetOrdinal("hire_date"));




                    empList.Add(obj);
                }
            }
            catch (Exception ex) { throw; }
            finally { _con.Close(); }
            return empList;
        }

        public List<Product> FetchAllProduct()
        {
            List<Product> productList = new List<Product>();
            try
            {
                SqlCommand cmd = new SqlCommand("Select * from product", _con);
                _con.Open();
                SqlDataReader pdr = cmd.ExecuteReader();
                while (pdr.Read())
                {
                    Product obj1 = new Product();
                    obj1.p_id = Convert.ToInt32(pdr["p_id"]);
                    obj1.p_name = Convert.ToString(pdr["p_name"]);
                    obj1.qty = Convert.ToInt32(pdr["qty"]);
                    obj1.price = Convert.ToInt32(pdr["price"]);
                    obj1.profit = Convert.ToInt32(pdr["profit"]);
                    obj1.discount = Convert.ToInt32(pdr["discount"]);
                    obj1.dop = Convert.ToDateTime(pdr["dop"]);
                    productList.Add(obj1);

                }
            }
            catch(Exception ex) { throw; }
            finally { _con.Close(); }
            return productList;


        }

        public bool Delete(int empId)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("use_employee_delete", _con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fId", empId);
                _con.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally { _con.Close(); }
        }
        public emp GetDetail(int empId)
        {
            emp obj = new emp();
            try
            {
                
                SqlCommand cmd = new SqlCommand("usp_employee_getById", _con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", empId);
                _con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    //obj.f_id = Convert.ToInt32(dr["f_id"]);
                    //obj.fname = Convert.ToString(dr["fname"]);
                    //obj.lname = Convert.ToString(dr["lname"]);
                    //obj.salary = Convert.ToInt32(dr["salary"]);
                    //obj.hire_date = Convert.ToDateTime(dr["hire_date"]);

                    obj.f_id = dr.IsDBNull(dr.GetOrdinal("f_id"))
                                 ? 0
                                 : dr.GetInt32(dr.GetOrdinal("f_id"));
                    obj.fname = dr.IsDBNull(dr.GetOrdinal("fname"))
                                   ? string.Empty
                                   : dr.GetString(dr.GetOrdinal("fname"));
                    obj.lname = dr.IsDBNull(dr.GetOrdinal("lname"))
                                  ? string.Empty
                                  : dr.GetString(dr.GetOrdinal("lname"));
                    obj.salary = dr.IsDBNull(dr.GetOrdinal("salary"))
                                     ? 0
                                    : dr.GetInt32(dr.GetOrdinal("salary"));

                    obj.hire_date = dr.IsDBNull(dr.GetOrdinal("hire_date"))
                                        ? (DateTime?)null
                                        : dr.GetDateTime(dr.GetOrdinal("hire_date"));


                }
            }
            catch(Exception ex) { throw; }
            finally {  _con.Close(); }
            return obj;
        }
         public bool Create(emp obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_employee_insert", _con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fname", obj.fname);
                cmd.Parameters.AddWithValue("@lname", obj.lname);
                cmd.Parameters.AddWithValue("@salary", obj.salary);
                cmd.Parameters.Add("@hire_date", SqlDbType.DateTime)
                     .Value = (object?)obj.hire_date ?? DBNull.Value;

                _con.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally { _con.Close(); }
        }

        public bool Update(emp obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_employee_update", _con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fId", obj.f_id);
                cmd.Parameters.AddWithValue("@fname", obj.fname);
                cmd.Parameters.AddWithValue("@lname", obj.lname);
                cmd.Parameters.AddWithValue("@salary", obj.salary);
                cmd.Parameters.Add("@hiredate", SqlDbType.DateTime)
                     .Value = (object?)obj.hire_date ?? DBNull.Value;

                _con.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
            catch
            {
                return false;
            }
            finally { _con.Close(); }
        }

        public List<emp> SearchAll(string Name)
        {
            List<emp> empList = new List<emp>();
            try
            {
                SqlCommand cmd = new SqlCommand("usp_employee_searchGetById", _con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", Name);
                _con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    emp obj = new emp();
                    //obj.f_id = Convert.ToInt32(dr["f_id"]);
                    //obj.fname = Convert.ToString(dr["fname"]);
                    //obj.lname = Convert.ToString(dr["lname"]);
                    //obj.salary = Convert.ToInt32(dr["salary"]);
                    //obj.hire_date = Convert.ToDateTime(dr["hire_date"]);
                    obj.f_id = dr.IsDBNull(dr.GetOrdinal("f_id"))
                                 ? 0
                                 : dr.GetInt32(dr.GetOrdinal("f_id"));
                    obj.fname = dr.IsDBNull(dr.GetOrdinal("fname"))
                                   ? string.Empty
                                   : dr.GetString(dr.GetOrdinal("fname"));
                    obj.lname = dr.IsDBNull(dr.GetOrdinal("lname"))
                                  ? string.Empty
                                  : dr.GetString(dr.GetOrdinal("lname"));
                    obj.salary = dr.IsDBNull(dr.GetOrdinal("salary"))
                                     ? 0
                                    : dr.GetInt32(dr.GetOrdinal("salary"));

                    obj.hire_date = dr.IsDBNull(dr.GetOrdinal("hire_date"))
                                        ? (DateTime?)null
                                        : dr.GetDateTime(dr.GetOrdinal("hire_date"));




                    empList.Add(obj);
                }
            }
            catch (Exception ex) { throw; }
            finally { _con.Close(); }
            return empList;
        }


    }
}
