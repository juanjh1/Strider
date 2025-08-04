public class ManipuladorDeCadenas
{
    private MiString _miString;

    public ManipuladorDeCadenas(MiString miString)
    {
        _miString = miString;
    }

    public string[] Dividir() => _miString.Contenido.Select(c => c.ToString()).ToArray();

    public string Unir(string[] caracteres) => string.Join("", caracteres);

    public string SubCadena(int inicio, int longitud) =>
        _miString.Contenido.Substring(inicio, longitud);

    public bool CompararCon(string otraCadena) =>
        _miString.Contenido == otraCadena;

    public bool Contiene(string subcadena) =>
        _miString.Contenido.Contains(subcadena);
}