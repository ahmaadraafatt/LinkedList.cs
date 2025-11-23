namespace LinkedList.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var lesson1 = new YTvideo{Id = "YTV1",Title = "Variables",Duration = new TimeSpan(00,30,00)};
            var lesson2 = new YTvideo{Id = "YTV2",Title = "Classes and Strcts",Duration = new TimeSpan(01,20,00)};
            var lesson3 = new YTvideo{Id = "YTV3",Title = "Expressions",Duration = new TimeSpan(00,45,00)};
            var lesson4 = new YTvideo{Id = "YTV4",Title = "Iterations",Duration = new TimeSpan(01,10,00)};
            var lesson5 = new YTvideo{Id = "YTV5",Title = "Generics",Duration = new TimeSpan(00,20,00)};

            //LinkedList<YTvideo> playlist = new LinkedList<YTvideo>(new YTvideo[]{ lesson1, lesson2,lesson3, lesson4,lesson5});
            LinkedList<YTvideo> playlist = new LinkedList<YTvideo>();
            playlist.AddFirst(lesson1);

            playlist.AddAfter(playlist.First, lesson2);
            var node3 = new LinkedListNode<YTvideo>(lesson3);
            playlist.AddAfter(playlist.First.Next, lesson3);
            playlist.AddBefore(playlist.Last, lesson4);

            playlist.AddLast(lesson5);
            Print("C# from zero to hero",playlist);
        }


        static void Print(string title, LinkedList<YTvideo> playlist)
        {
            Console.WriteLine($"┌{title}");
            foreach (var i in playlist)
                Console.WriteLine(i);
                Console.WriteLine($"└");
                Console.WriteLine($"Total = {playlist.Count} item(s)");
         }
        class YTvideo
        {
            public string Id { get; set; }
            public string Title { get; set; }
            public TimeSpan Duration { get; set; }

            public override string ToString()
            {
                return $"|--- {Title} ({Duration})\n|\thttps://www.youtube.com/watch?v={Id}"; 
            }

        }
    }
}
