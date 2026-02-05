namespace PracticaExamenMvcLinq.Models
{
    public class EmpleadosResumenOficio
    {
        public int maximoSalario { get; set; }
        public int minimoSalario { get; set; }
        public int mediaSalario { get; set; }
        public List<Empleado> Empleados { get; set; }
    }
}
