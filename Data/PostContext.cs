// TaskContext.cs
using System;
using System.Collections.Generic;
using ProjektKreddit.Model;
using Microsoft.EntityFrameworkCore;

namespace Model
{
    public class PostContext : DbContext
    {
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
   
        
       public PostContext(DbContextOptions<PostContext> options)
           : base(options) { }
    }
}