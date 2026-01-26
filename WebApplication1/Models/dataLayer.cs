using Microsoft.Data.SqlClient;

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
                SqlCommand cmd = new SqlCommand("Select * from employee", _con);
                _con.Open();
                SqlDataReader dr=cmd.ExecuteReader();
                while (dr.Read()) { 
                    emp obj = new emp();
                    obj.f_id = Convert.ToInt32(dr["f_id"]);
                    obj.fname = Convert.ToString(dr["fname"]);
                    obj.lname = Convert.ToString(dr["lname"]);
                    obj.salary = Convert.ToInt32(dr["salary"]);
                    obj.hire_date = Convert.ToDateTime(dr["hire_date"]);

                    empList.Add(obj);
                }
            }
            catch (Exception ex) { }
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
            catch(Exception ex) { }
            return productList;


        }
    }
}
