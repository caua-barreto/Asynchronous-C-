class Programa
{

// ===== CONFIGURAÇÕES =====
    static int max_slots = 5;      // quantos livros cabem na estante
    static int max_borrowed = 3;   // quantos podem estar emprestados ao mesmo tempo




//=========================================================
    public class Slot
    {
        public string ?Book_Name;
        public bool Available;     // true = na estante, false = emprestado

        public Slot(string book_name, bool available)
        {
            Book_Name = book_name;
            Available = available;
        }
    }
//=====================================================

    static void menu()
    {
        Console.WriteLine("\n ========== BOOKSHELF ============ \n");
        Console.WriteLine("(1) Search a book by its name:");
        Console.WriteLine("(2) Borrow a Book:");
        Console.WriteLine("(3) Add a new Book:");
        Console.WriteLine("(4) Remove a Book:");
        Console.WriteLine("(5) Resume:");
        Console.WriteLine("(6) Return a Book:");
        Console.WriteLine("--------------------");
        Console.WriteLine("\n(0) Exit\n\n");
        Console.Write("Enter your option: ");
    }

//=====================================================

    static int slot_number(string name, List<Slot> book_list)
    {
        for (int i = 0; i < book_list.Count; i++) // for pra achar o slot do livro
        {
            if (book_list[i].Book_Name == name)
            {
                return i;
            }
        }

        return -1; // se não achar retorna (-1)
    }

//=====================================================

    static void add_boook(string name, List<Slot> book_list)
    {
        if (slot_number(name, book_list) != -1) // não deixa repetir o nome
        {
            Console.WriteLine("This book is already on the shelf!");
            return;
        }

        if (book_list.Count >= max_slots)
        {
            Console.WriteLine($"The max number of books is {max_slots}!");
            return;
        }

        book_list.Add(new Slot(name, true)); // livro novo começa disponível
        Console.WriteLine($"Book {name} added!");
    }

//=====================================================

    static void borrow_book(string name, List<Slot> book_list)
    {
        int position = slot_number(name, book_list);

        if (position == -1)
        {
            Console.WriteLine("Book not found!");
            return;
        }

        if (!book_list[position].Available)
        {
            Console.WriteLine("This book is already borrowed!");
            return;
        }

        // conta quantos livros estão emprestados agora
        int borrowed = book_list.Count(slot => !slot.Available);

        if (borrowed >= max_borrowed)
        {
            Console.WriteLine($"You can only borrow {max_borrowed} books at the same time!");
            return;
        }

        book_list[position].Available = false; // emprestado = false
        Console.WriteLine($"You borrowed {name}!");
        show_remaining(book_list);
    }

//=====================================================

    static void return_book(string name, List<Slot> book_list)
    {
        int position = slot_number(name, book_list);

        if (position == -1)
        {
            Console.WriteLine("Book not found!");
            return;
        }

        if (book_list[position].Available) // já está na estante
        {
            Console.WriteLine("This book is not borrowed!");
            return;
        }

        book_list[position].Available = true; // devolvido = true
        Console.WriteLine($"You returned {name}!");
        show_remaining(book_list);
    }

//=====================================================

    // Mostra quantos livros ainda podem ser emprestados
    static void show_remaining(List<Slot> book_list)
    {
        int remaining = max_borrowed - book_list.Count(slot => !slot.Available);
        Console.WriteLine($"You still can borrow {remaining} book");
    }


    static void remove_boook(string name, List<Slot> book_list)
    {
       int position = slot_number(name, book_list);

        if (position == -1)
        {
            Console.WriteLine("Book not found!");
            return;
        }

        if (!book_list[position].Available)
        {
            Console.WriteLine("This book is already borrowed!");
            return;
        }

        book_list.RemoveAt(position);
        Console.WriteLine($"Book {name} removed!");
    }

//=====================================================

    static void search_book(string name, List<Slot> book_list)
    {
        int position = slot_number(name, book_list);

        if (position == -1)
        {
            Console.WriteLine("Book not found!");
            return;
        }

        Console.WriteLine($"Slot {position + 1} || Name = {name} || Available = {book_list[position].Available}");
    }


    static void resume(List<Slot> book_list)
    {
        int borrow_number = 0;
    
        for(int i =0; i< book_list.Count;i++)
        {
            if (book_list[i].Available != true)
            {
              borrow_number++;   
            }
        }
        


        int count = 1;
        foreach(Slot Slot in book_list)
        {
           Console.WriteLine($"\nSlot {count} || Name = {Slot.Book_Name} || Available = {Slot.Available}\n");
           count++;
        
        }

        Console.WriteLine($"\n ======================== \n Total Borrowed = {borrow_number}");


    }


    // Pergunta o nome do livro ao usuário
    static string ask_name()
    {
        Console.Write("Book name: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    public static void Main()
    {
        List<Slot> book_list = new List<Slot>(); // lista dos livros

        int option;

        while (true)
        {
            menu();

            string? entrada = Console.ReadLine();

            if (entrada == null) // não há mais o que ler
            {
                break;
            }

            if (!int.TryParse(entrada, out option))
            {
                Console.WriteLine("Invalid option!");
                continue; // volta para o menu
            }

            if (option == 0)
            {
                break;
            }

            switch (option)
            {
                case 1:
                    search_book(ask_name(), book_list);
                    break;

                case 2:
                    borrow_book(ask_name(), book_list);
                    break;

                case 3:
                    string name = ask_name();

                    if (name == "")
                    {
                        Console.WriteLine("The name cannot be empty!");
                    }
                    else
                    {
                        add_boook(name, book_list);
                    }
                    break;

                case 4:
                    remove_boook(ask_name(), book_list);
                    break;

                case 5:
                    resume(book_list);
                    break;

                case 6:
                    return_book(ask_name(), book_list);
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }

        foreach (Slot slot in book_list)
        {
            Console.WriteLine($"Book {slot.Book_Name} || Condition = {slot.Available}");
        }
    }
}
