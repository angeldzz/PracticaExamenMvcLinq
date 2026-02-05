using Microsoft.Data.SqlClient;
using PracticaExamenMvcLinq.Models;
using System.Data;

namespace PracticaExamenMvcLinq.Repositories
{
    public class RepositoryEmpleado
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaEmpleados;
        private DataTable tablaDepartamentos;
        public RepositoryEmpleado()
        {
            string connectionString = "Data Source=LOCALHOST\\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Encrypt=True;Trust Server Certificate=True";
            string sql = "Select * from EMP";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaEmpleados = new DataTable();
            ad.Fill(this.tablaEmpleados);
            string sqlDepartamentos = "Select * from DEPT";
            SqlDataAdapter adDepartamentos = new SqlDataAdapter(sqlDepartamentos, connectionString);
            this.tablaDepartamentos = new DataTable();
            adDepartamentos.Fill(this.tablaDepartamentos);
            //Para las funciones de accion necesitamos el sql de antes no Linq
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }
        public List<Empleado> GetEmpleados()
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           select datos;
            List<Empleado> empleados = new List<Empleado>();
            foreach (var row in consulta)
            {
                Empleado emp = new Empleado();
                emp.Emp_NO = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.Dept_no = row.Field<int>("DEPT_NO");
                empleados.Add(emp);
            }
            return empleados;
        }
        public Empleado GetEmpleado(int id)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<int>("EMP_NO") == id
                           select datos;
            Empleado emp = new Empleado();
            foreach (var row in consulta)
            {
                emp.Emp_NO = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.Dept_no = row.Field<int>("DEPT_NO");
            }
            return emp;
        }
        public List<string> GetOficios()
        {
            var consulta = (from datos in this.tablaEmpleados.AsEnumerable()
                            select datos.Field<string>("OFICIO")).Distinct();
            return consulta.ToList();
        }
        public List<int> GetDepartamentos()
        {
            var consulta = (from datos in this.tablaDepartamentos.AsEnumerable()
                            select datos.Field<int>("DEPT_NO")).Distinct();
            return consulta.ToList();
        }
        public EmpleadosResumenOficio GetEmpleadosOficio(string oficio)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<string>("OFICIO") == oficio
                           select datos;
            EmpleadosResumenOficio resumen = new EmpleadosResumenOficio();
            resumen.maximoSalario = (int)consulta.Max(x => x.Field<int>("SALARIO"));
            resumen.minimoSalario = (int)consulta.Min(x => x.Field<int>("SALARIO"));
            resumen.mediaSalario = (int)consulta.Average(x => x.Field<int>("SALARIO"));
            List<Empleado> empleados = new List<Empleado>();
            foreach (var row in consulta)
            {
                Empleado emp = new Empleado();
                emp.Emp_NO = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.Dept_no = row.Field<int>("DEPT_NO");
                empleados.Add(emp);
            }
            resumen.Empleados = empleados;
            return resumen;
        }
        public void DeleteEmpleado(int id)
        {
            string sql = "DELETE FROM EMP WHERE EMP_NO = @id";
            this.com.Parameters.AddWithValue("@id",id);
            this.cn.Open();
            this.com.CommandText = sql;
            this.com.CommandType = CommandType.Text;
            this.com.ExecuteNonQuery();
            this.com.Parameters.Clear();
            this.cn.Close();
        }
        public void UpdateEmpleado(Empleado emp)
        {
            string sql = "UPDATE EMP SET EMP_NO=@empNo, APELLIDO=@apellido, OFICIO=@oficio, SALARIO=@salario, DEPT_NO=@deptNo WHERE EMP_NO = @empNo";
            this.com.Parameters.AddWithValue("@empNo", emp.Emp_NO);
            this.com.Parameters.AddWithValue("@apellido", emp.Apellido);
            this.com.Parameters.AddWithValue("@oficio", emp.Oficio);
            this.com.Parameters.AddWithValue("@salario", emp.Salario);
            this.com.Parameters.AddWithValue("@deptNo", emp.Dept_no);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.com.Parameters.Clear();
            this.cn.Close();
        }
        public void CreateEmpleado(Empleado emp)
        {
            string sql = "INSERT INTO EMP (EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO) VALUES (@empNo, @apellido, @oficio, @salario, @deptNo);";
            this.com.Parameters.AddWithValue("@empNo", emp.Emp_NO);
            this.com.Parameters.AddWithValue("@apellido", emp.Apellido);
            this.com.Parameters.AddWithValue("@oficio", emp.Oficio);
            this.com.Parameters.AddWithValue("@salario", emp.Salario);
            this.com.Parameters.AddWithValue("@deptNo", emp.Dept_no);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.com.Parameters.Clear();
            this.cn.Close();
        }
    }
}
