namespace ControlPrestamosVideojuegos
{
    public class Usuario : EntidadBase
    {
        public string Nombre { get; private set; }
        public string Correo { get; private set; }

        public Usuario(int id, string nombre, string correo)
            : base(id)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));

            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@'))
                throw new ArgumentException("Ingrese un correo electrónico válido.", nameof(correo));

            Nombre = nombre.Trim();
            Correo = correo.Trim();
        }

        public void ActualizarDatos(string? nuevoNombre, string? nuevoCorreo)
        {
            if (!string.IsNullOrWhiteSpace(nuevoNombre))
                Nombre = nuevoNombre.Trim();

            if (!string.IsNullOrWhiteSpace(nuevoCorreo))
            {
                if (!nuevoCorreo.Contains('@'))
                    throw new ArgumentException("Ingrese un correo electrónico válido.", nameof(nuevoCorreo));

                Correo = nuevoCorreo.Trim();
            }
        }

        public override string MostrarResumen()
        {
            return $"[{Id}] {Nombre} | Correo: {Correo}";
        }
    }
}