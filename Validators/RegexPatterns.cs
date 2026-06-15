namespace GestionEstudiantes.Validators
{
    public static class RegexPatterns
    {
        // Solo letras, espacios, tildes y ñ
        public const string SoloLetras =
            @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{2,50}$";

        // Correo electrónico
        public const string Email =
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        // Teléfono celular Bolivia
        // Ej: 71234567, 62345678, +59171234567
        public const string Telefono =
            @"^(\+591)?[67]\d{7}$";

        // CI Boliviano
        public const string Rut =
            @"^\d{5,10}$";

        // Código Postal Bolivia
        public const string CodigoPostal =
            @"^\d{4}$";
    }
}