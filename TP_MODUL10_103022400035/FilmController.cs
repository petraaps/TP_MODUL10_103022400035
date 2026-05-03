using Microsoft.AspNetCore.Mvc;

namespace TP_MODUL10_103022400035
{
    //Membuat controller dengan nama "FilmController" yang mewarisi dari ControllerBase
    [Route("api/[controller]")]
    [ApiController]
    
    public class FilmController : ControllerBase
    {
        //Menggunakan variabel "static" untuk menyimpan list Film
        private static List<Film> _films = new List<Film>
        {
            new Film("Inception", "Christopher Nolan", "2010", "Sci-Fi", "9.0"),
            new Film("Interstellar", "Christopher Nolan", "2014", "Sci-Fi", "8.7"),
            new Film("Parasite", "Bong Joon-ho", "2019", "Thriller", "8.6")
        };

        //GET /api/Film: Mengembalikan semua objek Film
        [HttpGet]
        public ActionResult<IEnumerable<Film>> GetAll()
        {
            return Ok(_films);
        }

        //GET /api/Film/{id}: Mengembalikan objek Film berdasarkan index
        [HttpGet("{id}")]
        public ActionResult<Film> GetByIndex(int id)
        {
            //Asumsi input user selalu benar (index tersedia dalam range)
            return Ok(_films[id]);
        }

        //POST /api/Film: Menambahkan objek Film baru
        [HttpPost]
        public ActionResult Post([FromBody] Film newFilm)
        {
            _films.Add(newFilm);
            return CreatedAtAction(nameof(GetByIndex), new { id = _films.Count - 1 }, newFilm);
        }

        //DELETE /api/Film/{id}: Menghapus objek Film berdasarkan index
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            //Asumsi input user selalu benar
            _films.RemoveAt(id);
            return NoContent(); // Mengembalikan status 204 (Success)
        }
    }
}
