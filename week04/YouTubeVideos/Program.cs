using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video01 = new Video("Pepe Grillo y sus Amigos", "Pinocho", 15000);
        Video video02 = new Video("Peter The Cricket and his Friends", "Pinocchio", 15000);
        Video video03 = new Video("Los Rangers del Poder", "MadHouse", 5000);
        Video video04 = new Video("The Power Rangers", "MadHouse", 5000);

        video01.AddComment(new Comment("Pepe", "Esto me recuerda a mi infancia. Es la hostia!"));
        video01.AddComment(new Comment("Padre de Pinocho", "Ey! Y en que parte de la peli aparezco yo?"));
        video01.AddComment(new Comment("Pinocho", "Jope papá! Esta peli no es acerca de ti, sino del señor Pepe Grillo."));
        video01.AddComment(new Comment("Padre de Pinocho", "Pues para ser de Pepe Grillo bien que apareces tú, Pinocho."));

        video02.AddComment(new Comment("Peter", "I come from the video in Spanish and the dubbing is better there."));
        video02.AddComment(new Comment("Toni", "For sure you are latino, that's why you think so."));
        video02.AddComment(new Comment("Peter", "The Spanish version is dubbed into Castilian, no Latin American Spanish. You fool!"));
        video02.AddComment(new Comment("Toni", "They're the same, aren't they?"));

        video03.AddComment(new Comment("Peter", "Recuerdo ver esto de niño."));
        video03.AddComment(new Comment("Poni", "Soy yo, o antes las peleas eran mejores?"));
        video03.AddComment(new Comment("Peter", "Seguro lo recuerdas así porque tú tambien eras un niño. Todo se ve mejor cuando eres niño, pero aún es un gran programa."));
        video03.AddComment(new Comment("MadHouse", "Gracias por tu comentario!"));

        video04.AddComment(new Comment("Peter", "I just left a comment in the Spanish version of this video and the show's author answered my comment."));
        video04.AddComment(new Comment("Poni", "And what's so great about it? Your are such a geek."));
        video04.AddComment(new Comment("Peter", "Yes, I am. So what?"));
        video04.AddComment(new Comment("MadHouse Productions", "Ey! Calm down in the comments sections. This isn't Twitter."));

        videos.Add(video01);
        videos.Add(video02);
        videos.Add(video03);
        videos.Add(video04);

        foreach (Video video in videos)
        {
            video.ShowVideoInfo();
            Console.WriteLine("");
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine("");
        }
    }
}