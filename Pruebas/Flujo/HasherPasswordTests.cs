using Abstracciones.Seguridad;

namespace Pruebas;

public class HasherPasswordTests
{
    private const string Clave = "MiClave123";
    private const string ClaveIncorrecta = "OtraClave";

    [Fact]
    public void HasherPassword_ClaveEnTextoPlano()
    {
        
        string hash = HasherPassword.Hashear(Clave);
        
        Assert.NotEqual(Clave, hash);
        Assert.DoesNotContain(Clave, hash);
    }

    [Fact]
    public void HashearPassword_MismaClave_HashesDistintos()
    {
        // Son distintos porque cada llamada a Hashear genera una sal aleatoria nueva
        // (16 bytes con RandomNumberGenerator) y la mezcla con la clave antes de calcular el hash.
        // Así dos usuarios con la misma clave no tienen el mismo hash guardado, y un atacante
        // no puede usar tablas precalculadas (rainbow tables) para adivinarla.

        string hash1 = HasherPassword.Hashear(Clave);
        string hash2 = HasherPassword.Hashear(Clave);
        
        Assert.NotEqual(hash2, hash1);
    }

    [Fact]
    public void Verif_ClaveCorrecta()
    {
        string hash = HasherPassword.Hashear(Clave);
        bool resultado = HasherPassword.Verificar(Clave, hash);
        
        Assert.True(resultado);
    }

    [Fact]
    public void Verif_ClaveIncorrecta()
    {
        string hash = HasherPassword.Hashear(Clave);
        bool resultado = HasherPassword.Verificar(ClaveIncorrecta, hash);
        
        Assert.False(resultado);
    }

    [Fact]
    public void Verif_HashCorrupto()
    {
        bool resultado = HasherPassword.Verificar(Clave, "yukiko karusho");
        Assert.False(resultado);
    }
}