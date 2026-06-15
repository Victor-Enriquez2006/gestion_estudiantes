namespace GestionEstudiantes.Models
{
    public class Estudiante
    {
        // Propiedades de estudiante
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public byte Edad { get; set; }
        public double Promedio { get; set; }
        // Método que determina si el estudiante está aprobado
        // Retorna true si el promedio es mayor o igual a 6
        public bool EstaAprobado()
        {
            return Promedio >= 6;
        }
        // Método que obtiene la categoría del estudiante según su promedio
        public string ObtenerCategoria()
        {
            if (Promedio >= 9)
                return "Excelente";
            if (Promedio >= 7)
                return "Bueno";
            if (Promedio >= 6)
                return "Suficiente";
            return "Insuficiente";
        }
        // Método que verifica si el estudiante es menor de edad
        public bool EsMenorDeEdad()
        {
            return Edad < 18;
        }
        // Retorna el promedio con 2 decimales
        public string PromedioFormateado()
        {
            return Promedio.ToString("F2");
        }
        // Sobrescribe el método ToString
        public override string ToString()
        {
            return $"{Nombre} - {Promedio} ({ObtenerCategoria()})";
        }
    }

}