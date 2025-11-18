using System.Text.Json;
using UserPostJSON;

namespace ConsoleApp1
{
    public class DataContext
    {
        private string UsersFile = "users.json";
        private string PostsFile = "posts.json";

        public List<User> Users = new List<User>();
        public List<Post> Posts = new List<Post>();
        public int NextUserId = 1;
        public int NextPostId = 1;

        public DataContext()
        {
            LoadData();
            UpdateNextIds();
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(UsersFile))
                {
                    var json = File.ReadAllText(UsersFile);
                    Users = JsonSerializer.Deserialize<List<User>>(json);
                }

                if (File.Exists(PostsFile))
                {
                    var json = File.ReadAllText(PostsFile);
                    Posts = JsonSerializer.Deserialize<List<Post>>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading: {ex.Message}");
                Users = new List<User>();
                Posts = new List<Post>();
            }
        }

        public void SaveData()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(UsersFile, JsonSerializer.Serialize(Users, options));
                File.WriteAllText(PostsFile, JsonSerializer.Serialize(Posts, options));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Saving error: {ex.Message}");
            }
        }

        private void UpdateNextIds()
        {
            if (Users.Any()) NextUserId = Users.Max(u => u.Id) + 1;
            if (Posts.Any()) NextPostId = Posts.Max(p => p.Id) + 1;
        }

        public int GenerateUserId() => NextUserId++;
        public int GeneratePostId() => NextPostId++;
    }
}