using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;

namespace TareasAPI.Test
{
    public class TareasTests : IClassFixture<WebApplicationFactory<Program>>
    {

        private readonly HttpClient _client;

        public TareasTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task ListarTareas_Responde200()
        {
            var respuesta = await _client.GetAsync("/api/tareas");
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task IdInexistente_Responde404()
        {
            var respuesta = await _client.GetAsync("/api/tareas/999");
            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task TituloVacio_Responde400()
        {
            var tarea = new
            {
                Titulo = "",
                Descripcion = "Descripción de prueba",
                Prioridad = "Media",
                FechaLimite = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
            };
            var respuesta = await _client.PostAsJsonAsync("/api/tareas", tarea);
            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("Titulo", cuerpo);
        }

        [Fact]
        public async Task FechaPasada_Responde400()
        {
            var tarea = new
            {
                Titulo = "Tarea de prueba",
                Descripcion = "Descripción de prueba",
                Prioridad = "Media",
                FechaLimite = DateOnly.FromDateTime(DateTime.Today.AddDays(-1))
            };
            var respuesta = await _client.PostAsJsonAsync("/api/tareas", tarea);
            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("La fecha límite no puede ser pasada.", cuerpo);
        }

        
    }
}
