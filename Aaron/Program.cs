class Programs
{
    static void  Main()
    {
        List<Heroe> misHeroes= new List<Heroe>();
        Guerrero miGuerrero = new Guerrero();
        miGuerrero.PuntosVida = 150;
        miGuerrero.Fuerza = 50;

        Mago miMago = new Mago();
        miMago.PuntosVida = 80;

        misHeroes.Add(miGuerrero);
        misHeroes.Add(miMago);

        foreach (Heroe h in misHeroes)
        {
            h.atacar();
        }
        Console.ReadKey();
    }
}