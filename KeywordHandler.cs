using System;
using System.Reflection;
using FileException;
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
        public List<String> GetKeywords()
        {
            return this.Keywords;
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
            }
            
            try{
                StreamWriter sw= new StreamWriter("/home/bibi/Documents/MIP_Project_1/Keywords.txt");
                Keyword= Keyword.ToLower();
                this.Keywords.Add(Keyword);
                this.Keywords.Order();
                foreach(string el in this.Keywords)
                    sw.WriteLine(el);
                sw.Close();
            }catch(FileNotOpenException)
            {
                
            }
        }
    }

}