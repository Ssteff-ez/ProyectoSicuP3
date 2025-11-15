using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL
{
    public class EstudianteService 
    {
        private readonly EstudianteRepository estudianteRepository;

        public EstudianteService()
        {
            estudianteRepository = new EstudianteRepository();
        }
        public Response<Estudiante> Insertar(Estudiante estudiante)
        {
            try
            {
                if (estudiante == null)
                {
                    return new Response<Estudiante>(false, "Los datos del estudiante son requeridos", null, null);
                }

                var validacionDocumento = ValidarDocumento(estudiante.Documento, estudiante.TipoDocumento);
                if (!validacionDocumento.Exito)
                {
                    return validacionDocumento;
                }

                var validacionNombres = ValidarNombres(estudiante.Nombres);
                if (!validacionNombres.Exito)
                {
                    return validacionNombres;
                }

                var validacionApellidos = ValidarApellidos(estudiante.Apellidos);
                if (!validacionApellidos.Exito)
                {
                    return validacionApellidos;
                }

                var validacionCorreo = ValidarCorreo(estudiante.Correo);
                if (!validacionCorreo.Exito)
                {
                    return validacionCorreo;
                }

                estudiante.Documento = estudiante.Documento.Trim();
                estudiante.Nombres = NormalizarTexto(estudiante.Nombres);
                estudiante.Apellidos = NormalizarTexto(estudiante.Apellidos);
                estudiante.Correo = estudiante.Correo.Trim().ToLower();
                estudiante.Estado = "Activo"; 

                if (!string.IsNullOrWhiteSpace(estudiante.Carrera))
                {
                    estudiante.Carrera = NormalizarTexto(estudiante.Carrera);
                }

                if (!string.IsNullOrWhiteSpace(estudiante.Telefono))
                {
                    estudiante.Telefono = estudiante.Telefono.Trim();
                }
                return estudianteRepository.Insertar(estudiante);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio al insertar el estudiante: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> Actualizar(Estudiante estudiante)
        {
            try
            {
                if (estudiante == null)
                {
                    return new Response<Estudiante>(false, "Los datos del estudiante son requeridos", null, null);
                }

                if (estudiante.IdEstudiante <= 0)
                {
                    return new Response<Estudiante>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                var validacionNombres = ValidarNombres(estudiante.Nombres);
                if (!validacionNombres.Exito)
                {
                    return validacionNombres;
                }
                var validacionApellidos = ValidarApellidos(estudiante.Apellidos);
                if (!validacionApellidos.Exito)
                {
                    return validacionApellidos;
                }
                var validacionCorreo = ValidarCorreo(estudiante.Correo);
                if (!validacionCorreo.Exito)
                {
                    return validacionCorreo;
                }
                var validacionEstado = ValidarEstado(estudiante.Estado);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                estudiante.Nombres = NormalizarTexto(estudiante.Nombres);
                estudiante.Apellidos = NormalizarTexto(estudiante.Apellidos);
                estudiante.Correo = estudiante.Correo.Trim().ToLower();

                if (!string.IsNullOrWhiteSpace(estudiante.Carrera))
                {
                    estudiante.Carrera = NormalizarTexto(estudiante.Carrera);
                }

                if (!string.IsNullOrWhiteSpace(estudiante.Telefono))
                {
                    estudiante.Telefono = estudiante.Telefono.Trim();
                }
                return estudianteRepository.Actualizar(estudiante);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio al actualizar el estudiante: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Estudiante>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                var estudianteExistente = estudianteRepository.ObtenerPorId(id);
                if (!estudianteExistente.Exito || estudianteExistente.Data == null)
                {
                    return new Response<Estudiante>(false, "No se encontró el estudiante con el ID especificado", null, null);
                }

                return estudianteRepository.Eliminar(id);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio al eliminar el estudiante: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Estudiante>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                return estudianteRepository.ObtenerPorId(id);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio al obtener el estudiante: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> ObtenerTodos()
        {
            try
            {
                return estudianteRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio al obtener los estudiantes: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> ObtenerEstudiantesActivos()
        {
            try
            {
                var resultado = estudianteRepository.ObtenerTodos();
                if (!resultado.Exito)
                {
                    return resultado;
                }

                var estudiantesActivos = resultado.DataList
                    .Where(e => e.Estado == "Activo")
                    .ToList();

                if (estudiantesActivos.Count > 0)
                {
                    return new Response<Estudiante>(true, $"Se encontraron {estudiantesActivos.Count} estudiantes activos", null, estudiantesActivos);
                }
                else
                {
                    return new Response<Estudiante>(true, "No hay estudiantes activos", null, estudiantesActivos);
                }
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al obtener estudiantes activos: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> BuscarPorNombre(string termino)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(termino))
                {
                    return new Response<Estudiante>(false, "El término de búsqueda es requerido", null, null);
                }

                var resultado = estudianteRepository.ObtenerTodos();
                if (!resultado.Exito)
                {
                    return resultado;
                }

                termino = termino.Trim().ToLower();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e => e.Nombres.ToLower().Contains(termino) ||
                               e.Apellidos.ToLower().Contains(termino))
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                {
                    return new Response<Estudiante>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes", null, estudiantesEncontrados);
                }
                else
                {
                    return new Response<Estudiante>(true, "No se encontraron estudiantes con ese término", null, estudiantesEncontrados);
                }
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al buscar estudiantes: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> CambiarEstado(int idEstudiante, string nuevoEstado)
        {
            try
            {
                if (idEstudiante <= 0)
                {
                    return new Response<Estudiante>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                var validacionEstado = ValidarEstado(nuevoEstado);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                var estudianteExistente = estudianteRepository.ObtenerPorId(idEstudiante);
                if (!estudianteExistente.Exito || estudianteExistente.Data == null)
                {
                    return new Response<Estudiante>(false, "No se encontró el estudiante con el ID especificado", null, null);
                }

                estudianteExistente.Data.Estado = nuevoEstado;
                return estudianteRepository.Actualizar(estudianteExistente.Data);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al cambiar el estado: {ex.Message}", null, null);
            }
        }
        private Response<Estudiante> ValidarDocumento(string documento, string tipoDocumento)
        {
            if (string.IsNullOrWhiteSpace(documento))
            {
                return new Response<Estudiante>(false, "El documento es requerido", null, null);
            }

            documento = documento.Trim();

            if (string.IsNullOrWhiteSpace(tipoDocumento))
            {
                return new Response<Estudiante>(false, "El tipo de documento es requerido", null, null);
            }

            switch (tipoDocumento.ToUpper())
            {
                case "CC": 
                    if (!Regex.IsMatch(documento, @"^\d{6,10}$"))
                    {
                        return new Response<Estudiante>(false, "La cédula debe contener entre 6 y 10 dígitos", null, null);
                    }
                    break;

                case "TI": 
                    if (!Regex.IsMatch(documento, @"^\d{6,11}$"))
                    {
                        return new Response<Estudiante>(false, "La tarjeta de identidad debe contener entre 6 y 11 dígitos", null, null);
                    }
                    break;

                case "CE": 
                    if (!Regex.IsMatch(documento, @"^\d{6,10}$"))
                    {
                        return new Response<Estudiante>(false, "La cédula de extranjería debe contener entre 6 y 10 dígitos", null, null);
                    }
                    break;

                case "PP": 
                    if (documento.Length < 6 || documento.Length > 12)
                    {
                        return new Response<Estudiante>(false, "El pasaporte debe tener entre 6 y 12 caracteres", null, null);
                    }
                    break;

                default:
                    return new Response<Estudiante>(false, "Tipo de documento no válido. Use: CC, TI, CE o PP", null, null);
            }

            return new Response<Estudiante>(true, "", null, null);
        }
        private Response<Estudiante> ValidarNombres(string nombres)
        {
            if (string.IsNullOrWhiteSpace(nombres))
            {
                return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);
            }

            nombres = nombres.Trim();

            if (nombres.Length < 2)
            {
                return new Response<Estudiante>(false, "Los nombres deben tener al menos 2 caracteres", null, null);
            }

            if (nombres.Length > 100)
            {
                return new Response<Estudiante>(false, "Los nombres no pueden exceder 100 caracteres", null, null);
            } 
            if (!Regex.IsMatch(nombres, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                return new Response<Estudiante>(false, "Los nombres solo pueden contener letras y espacios", null, null);
            }

            return new Response<Estudiante>(true, "", null, null);
        }
        private Response<Estudiante> ValidarApellidos(string apellidos)
        {
            if (string.IsNullOrWhiteSpace(apellidos))
            {
                return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);
            }

            apellidos = apellidos.Trim();

            if (apellidos.Length < 2)
            {
                return new Response<Estudiante>(false, "Los apellidos deben tener al menos 2 caracteres", null, null);
            }

            if (apellidos.Length > 100)
            {
                return new Response<Estudiante>(false, "Los apellidos no pueden exceder 100 caracteres", null, null);
            }
            if (!Regex.IsMatch(apellidos, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                return new Response<Estudiante>(false, "Los apellidos solo pueden contener letras y espacios", null, null);
            }

            return new Response<Estudiante>(true, "", null, null);
        }
        private Response<Estudiante> ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                return new Response<Estudiante>(false, "El correo es requerido", null, null);
            }

            correo = correo.Trim();

            string patronCorreo = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(correo, patronCorreo))
            {
                return new Response<Estudiante>(false, "El formato del correo no es válido", null, null);
            }

            if (correo.Length > 100)
            {
                return new Response<Estudiante>(false, "El correo no puede exceder 100 caracteres", null, null);
            }

            return new Response<Estudiante>(true, "", null, null);
        }
        private Response<Estudiante> ValidarEstado(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return new Response<Estudiante>(false, "El estado es requerido", null, null);
            }

            var estadosValidos = new[] { "Activo", "Inactivo", "Graduado", "Retirado" };
            if (!estadosValidos.Contains(estado))
            {
                return new Response<Estudiante>(false, "Estado no válido. Use: Activo, Inactivo, Graduado o Retirado", null, null);
            }

            return new Response<Estudiante>(true, "", null, null);
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return texto;

            texto = texto.Trim();

            var palabras = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < palabras.Length; i++)
            {
                if (palabras[i].Length > 0)
                {
                    palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1).ToLower();
                }
            }

            return string.Join(" ", palabras);
        }
    }
}
