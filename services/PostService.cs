public class PostService
{
    public void Publish()
    {
        System.Console.WriteLine("The post is published.");
    }
    public PostService  Like()
    {
        return LikeCount +=1;
    }
}