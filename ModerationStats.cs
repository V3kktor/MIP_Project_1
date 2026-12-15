using System;
using ProjectModerator;
namespace StatsHandler
{
    public class ModerationStats
    {
        private static int _permis=0;
        private static int _cenzurat=0;
        private static int _blocat=0;

        private ModerationStats(){}
        private static ModerationStats? _instance;

        public static ModerationStats Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance= new ModerationStats();
                }
                return _instance;
            }
        }

        public void RecordStats(ModerationResult rezultat)
        {
            switch (rezultat.Verdict.ToString())
            {
                case "Permis": 
                    _permis++;
                break;
                
                case "Cenzurat":
                    _cenzurat++;
                break;

                case "Blocat":
                    _blocat++;
                break;
                default: break;
            }
        }
        
        public override string ToString() 
        {
            return "Permise: "+_permis+"\nCenzurat: "+_cenzurat+"\nBlocat: "+_blocat+"\n";
        }

    }



}