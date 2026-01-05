import { Header } from './components/Header';
import { Post, type PostType } from './components/Post';
import { Sidebar } from './components/Sidebar';

import './global.css';
import styles from './App.module.css';
import { useEffect, useState } from 'react';
import { getPosts } from './services/postService';

export function App(){

  //const posts: PostType[] = []

  const [posts, setPosts] = useState<PostType[]>([]);

  useEffect(() => {
    getPosts()
    .then(posts => 
      setPosts(
        posts.map(post => ({
          ...post,
          publishedAt: new Date(post.publishedAt)
        }))
      ))
    .catch(error => console.error(error.message));
  }, []);
  
  return (
    <div>
      <Header />

      <div className={styles.wrapper}>
        <Sidebar/>
        <main>
          {posts.map(post => {
            return (
              <Post
                key={post.id}
                post={post}
              />
            )
          })}
        </main>
      </div> 
    </div>
  )
}

