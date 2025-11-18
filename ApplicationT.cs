using ConsoleApp1;

namespace UserPostJSON
{
    public class App
    {
        private readonly DataContext _data;
        public App()
        {
            _data = new DataContext();
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Main menu");
                Console.WriteLine("1. Show users");
                Console.WriteLine("2. Show posts");
                Console.WriteLine("3. Create a user");
                Console.WriteLine("4. Create a post");
                Console.WriteLine("5. Show user's posts");
                Console.WriteLine("6. Delete user");
                Console.WriteLine("7. Delete post");
                Console.WriteLine("0. Exit");
                Console.Write("\nYour choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowUsers(); break;
                    case "2": ShowPosts(); break;
                    case "3": CreateUser(); break;
                    case "4": CreatePost(); break;
                    case "5": ShowUserPosts(); break;
                    case "6": DeleteUser(); break;
                    case "7": DeletePost(); break;
                    case "0":
                        Console.WriteLine("Bye-bye!");
                        return;
                    default:
                        Console.WriteLine("Wrong imput!");
                        break;
                }

                Console.WriteLine("\nEnter to continue...");
                Console.ReadLine();
            }
        }

        private void ShowUsers()
        {
            Console.Clear();
            Console.WriteLine("Users\n");
            var active = _data.Users.Where(u => !u.IsDeleted).ToList();

            if (!active.Any())
            {
                Console.WriteLine("No user");
                return;
            }

            foreach (var u in active)
            {
                Console.WriteLine($"ID: {u.Id}");
                Console.WriteLine($"Name: {u.Name}");
                Console.WriteLine($"Username: {u.Username}");
                Console.WriteLine($"Email: {u.Email}");
                Console.WriteLine($"Phone: {u.Phone}");
                Console.WriteLine($"Website: {u.Website}");
                Console.WriteLine(new string('-', 30));
            }
        }

        private void ShowPosts()
        {
            Console.Clear();
            Console.WriteLine("posts\n");
            var activePosts = _data.Posts.Where(p => !p.IsDeleted).ToList();

            if (!activePosts.Any())
            {
                Console.WriteLine("post is not found");
                return;
            }

            foreach (var p in activePosts)
            {
                var user = _data.Users.FirstOrDefault(u => u.Id == p.UserId && !u.IsDeleted);
                string userInfo = user != null ? $"{user.Name} (ID: {user.Id})" : "User is deleted";

                Console.WriteLine($"Post ID: {p.Id} | User: {userInfo}");
                Console.WriteLine($"Title: {p.Title}");
                Console.WriteLine($"Body: {p.Body.Substring(0, p.Body.Length)}...");
                Console.WriteLine(new string('-', 50));
            }
        }

        private void CreateUser()
        {
            Console.Clear();
            Console.WriteLine("create new user \n");

            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Website: ");
            string website = Console.ReadLine();

            var user = new User
            {
                Id = _data.GenerateUserId(),
                Name = name,
                Username = username,
                Email = email,
                Phone = phone,
                Website = website
            };

            _data.Users.Add(user);
            _data.SaveData();
            Console.WriteLine($"\nUser is successfully created! ID: {user.Id}");
        }

        private void CreatePost()
        {
            Console.Clear();
            ShowUsers();
            Console.Write("\nEnter user ID: ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("wrond ID.");
                return;
            }

            var user = _data.Users.FirstOrDefault(u => u.Id == userId && !u.IsDeleted);
            if (user == null)
            {
                Console.WriteLine("User is not found");
                return;
            }

            Console.Write("title: ");
            string title = Console.ReadLine();
            Console.Write("body (text): ");
            string body = Console.ReadLine();

            var post = new Post
            {
                Id = _data.GeneratePostId(),
                UserId = userId,
                Title = title,
                Body = body
            };

            _data.Posts.Add(post);
            _data.SaveData();
            Console.WriteLine("\npost is successfully created!");
        }

        private void ShowUserPosts()
        {
            Console.Clear();
            ShowUsers();
            Console.Write("\nEnter user id: ");
            if (!int.TryParse(Console.ReadLine(), out int userId)) return;

            var user = _data.Users.FirstOrDefault(u => u.Id == userId && !u.IsDeleted);
            if (user == null)
            {
                Console.WriteLine("User is not found");
                return;
            }

            var userPosts = _data.Posts.Where(p => p.UserId == userId && !p.IsDeleted).ToList();
            Console.WriteLine($"\nUser posts {user.Name}\n");

            if (!userPosts.Any())
            {
                Console.WriteLine("user doesn't have any posts yet");
                return;
            }

            foreach (var p in userPosts)
            {
                Console.WriteLine($"ID: {p.Id}");
                Console.WriteLine($"Title: {p.Title}");
                Console.WriteLine($"Body: {p.Body}");
                Console.WriteLine(new string('-', 40));
            }
        }

        private void DeleteUser()
        {
            Console.Clear();
            ShowUsers();
            Console.Write("\nUser id to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            var user = _data.Users.FirstOrDefault(u => u.Id == id && !u.IsDeleted);
            if (user != null)
            {
                user.IsDeleted = true;
                _data.SaveData();
                Console.WriteLine($"User ID: {id} is deleted");
            }
            else
            {
                Console.WriteLine("User is not found");
            }
        }

        private void DeletePost()
        {
            Console.Clear();
            ShowPosts();
            Console.Write("\nEnter post ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            var post = _data.Posts.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
            if (post != null)
            {
                post.IsDeleted = true;
                _data.SaveData();
                Console.WriteLine($"Post ID: {id} is deleted");
            }
            else
            {
                Console.WriteLine("post ist not found");
            }
        }
    }
}
