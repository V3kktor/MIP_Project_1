using System.Text.RegularExpressions;
using ProjectKeywords;
namespace ProjectModerator
{

    public enum Verdict { Permis, Cenzurat, Blocat }

    public record ModerationResult(
        string? Text,
        Verdict Verdict,
        IReadOnlyList<string> Found,
        string? CensoredText);

    public class Moderator : KeywordHandler
    {
        private readonly List<string> Keywords;

        public Moderator() :base()
        {
            this.Keywords = base.GetKeywords();
        }

        public ModerationResult Moderate(string text)
        {
            List<string> foundWords = new();
            int contorKeywords = 0;
            string censoredText = text;
            foreach (string keyword in Keywords)
            {
                string pattern = $@"\b{Regex.Escape(keyword)}\b";
                MatchCollection matches = Regex.Matches(censoredText, pattern, RegexOptions.IgnoreCase);
                if (matches.Count > 0)
                {
                    censoredText = Regex.Replace(
                        censoredText,
                        pattern,
                        match => new string('*', match.Length),
                        RegexOptions.IgnoreCase
                    );
                    contorKeywords += matches.Count;
                    foundWords.Add($"{keyword} ({matches.Count})");
                }
            }

            Verdict verdict;
            if (contorKeywords == 0)
                verdict = Verdict.Permis;
            else if (contorKeywords < 3)
                verdict = Verdict.Cenzurat;
            else
                verdict = Verdict.Blocat;

            return new ModerationResult(text, verdict, foundWords, censoredText);
        }
    }
}