namespace jaeminlang
{
    class Program
    {
        static int Main(string[] args)
        {
            try
            {
                return Run(args);
            }
            catch (Exception e)
            {
                JMLException.FromException(e).logError();
                return 1;
            }
        }

        private static int Run(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("jaeminlang by Pro203S (https://github.com/Pro203S/jaeminlang)\n아래에 재민랭을 입력하세요.");
                for (; ; )
                {
                    try
                    {
                        string? line = Console.ReadLine();
                        if (line == null)
                            return 0;

                        if (line.Length == 0)
                        {
                            Console.WriteLine();
                            continue;
                        }

                        if (line.StartsWith("러스트"))
                        {
                            Console.WriteLine("여기서 러스트 못쓴다");
                            continue;
                        }

                        JMLCommand cmd = new(line, null);
                        cmd.Execute();
                        Console.WriteLine();
                    }
                    catch (Exception e) when (e is not JMLException { IsFatal: true })
                    {
                        JMLException.FromException(e).logError();
                    }
                }
            }

            if (args[0] == "-h" || args[0] == "--help")
            {
                PrintHelp();
                return 0;
            }

            if (args[0].StartsWith('-'))
            {
                new JMLException("엄 이 옵션은 안산에도 없다;;", null, null).logError();
                return 1;
            }

            string jmlFilePath = args[0];
            if (!File.Exists(jmlFilePath))
            {
                new JMLException("아니 하;; 파일을 왜 안주냐고;;", null, null).logError();
                return 1;
            }

            JMLParser parse = new JMLParser(jmlFilePath);
            parse.Run();

            return 0;
        }

        private static void PrintHelp()
        {
            Console.WriteLine("""
                jaeminlang
                by Pro203S (https://github.com/Pro203S/jaeminlang)

                콘솔에서 실행:
                    jaeminlang

                실행:
                    jaeminlang <source.jml>

                도움말:
                    jaeminlang --help
                """);
        }
    }
}
