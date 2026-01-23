import { useEffect, useState, type ImgHTMLAttributes } from 'react';
import styles from './Author.module.css';
import { getAuthors } from '../services/authorService';

export interface AuthorType{
    id: number;
    name: string;
    role: string;
    avatar: string;
}

type AuthorCardProps = {
    author: AuthorType
}

interface AvatarProps extends ImgHTMLAttributes<HTMLImageElement>{
    hasBorder?: boolean
    src: string
}

export function Author(){

    const [authors, setAuthors] = useState<AuthorType[]>([]);

    useEffect(() => {
      getAuthors()
      .then(setAuthors)
      .catch(error => console.error(error.message));
    }, []);

    return (
        <div>
            {authors.map(author => (
                <AuthorCard key={author.id} author={author} />
            ))}
        </div>
        
    )
}

export function AuthorCard({author}: AuthorCardProps){
    return (
        <div className={styles.author}>
            <div key={author.id} className={styles.authorInfo}>
                <strong>{author.name}</strong>
                <span>{author.role}</span>
            </div>
        </div>
    )
}

export function Avatar({hasBorder = true, ...props}: AvatarProps){
    return (
        <img
            className={hasBorder ? styles.avatarWithBorder : styles.avatar}            
            {...props}
        />
    )
}