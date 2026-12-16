using System;
using System.Reflection;
using FileException;
using WrongInputE;
namespace ProjectKeywords{

    public sealed class KeywordHandler
    {
        private List<string> Keywords=[];
        private static KeywordHandler? _instance;
        public static KeywordHandler Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance= new KeywordHandler();
                }
                return _instance;
            }
        }
        private  KeywordHandler()
        {
            try
            {
                StreamReader sr= new StreamReader("/home/bibi/Documents/MIP_Project_1/Keywords.txt");
                string? line=sr.ReadLine();
                while (line != null)
                {
                    Keywords.Add(line);
                    line= sr.ReadLine();
                }
                sr.Close();
            }catch(FileNotFoundException)
            {
                Console.WriteLine("Fisierul nu exista!");
            }catch(FileNotOpenException)
            {
                Console.WriteLine("Fisierul nu a putut fi deschis!");
            }
            
        }
        public void Afisare()
        {
            if (this.Keywords.Count == 0)
            {
                Console.WriteLine("Nu exista cuvinte cheie!\n Adauga unul");
                Console.WriteLine("Press any key to continue...");
                string? tmp= Console.ReadLine();
            }
            this.Keywords.Order();
            foreach(String el in this.Keywords)
            {
                Console.Write(el + " ");
            }
            Console.WriteLine("\n");

        }

        public bool KwExists(string? keywrd)
        {
            if (keywrd == null)
            {
                return false;
            }    
            else if (keywrd.IsWhiteSpace())
            {
                return false;
            }
            else if (this.Keywords.Contains(keywrd.ToLower().Trim()))
            {
                return true;
            }
            return false;
        }
        public List<String> GetKeywords()
        {
            return this.Keywords;
        }

        public void DeleteKeyword(string? keyword)
        {
    
            if (keyword == null)
            {
                throw new WrongInputException("Cuvantul nu poate fi null!");
            }
            else if (keyword.Trim().Length == 0)
            {
                throw new WrongInputException("Cuvantul nu poate fi gol!");

            }else if (!this.Keywords.Contains(keyword.ToLower().Trim()))
            {
                throw new WrongInputException("Cuvantul nu exista nu ai cum sa il stergi!");

            }else if (keyword.Trim().Length>64)
            {
                throw new WrongInputException("Cuvantul cheie este prea lung!");
            }
            else
            {
                try{StreamWriter sw = new StreamWriter("/home/bibi/Documents/MIP_Project_1/Keywords.txt");
                keyword= keyword.ToLower().Trim();
                this.Keywords.Remove(keyword);
                this.Keywords.Sort();
                foreach(var e in this.Keywords)
                {
                    sw.WriteLine(e);

                }
                sw.Close();
            
            }catch(FileNotOpenException)
                {
                    
                }
            }

        }
        public void AddKeyword(string? Keyword)
        {
            if (Keyword == null)
            {
                throw new InvalidDataException("Cuvantul cheie nu poate fi null!");
            }
            else if (Keyword.Trim().Length == 0)
            {
                throw new InvalidDataException("Cuvantul cheie nu poate fi spatii goale!");
            }
            else if(this.Keywords.Contains(Keyword.ToLower().Trim()))
            {
                throw new InvalidDataException("Cuvantul exista deja in baza de date!");
            }else if (Keyword.Trim().Length>64)
            {
                throw new WrongInputException("Cuvantul cheie este prea lung!");
            }
            else
            
            try{
                StreamWriter sw= new StreamWriter("/home/bibi/Documents/MIP_Project_1/Keywords.txt");
                Keyword= Keyword.ToLower();
                this.Keywords.Add(Keyword);
                this.Keywords.Sort();
                foreach(string el in this.Keywords)
                    sw.WriteLine(el);
                sw.Close();
            }catch(FileNotOpenException)
            {
                
            }
        }
    }

}