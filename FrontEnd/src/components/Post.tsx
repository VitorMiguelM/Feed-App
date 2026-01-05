import { format, formatDistanceToNow } from 'date-fns';
import { ptBR } from 'date-fns/locale/pt-BR';
import { useState, type ChangeEvent, type FormEvent, type InvalidEvent } from 'react';

import { Comment } from './Comment';
//import { Avatar } from './Avatar';

import styles from './Post.module.css';


interface Content{
    type: 'Paragraph' | 'Link'
    content: string
}

export interface PostType{
    id: number
    // author: {
    //     name: string
    //     role: string
    //     avatarUrl: string
    // }
    publishedAt: Date
    content: Content[]
}

interface PostProps{
    post: PostType
}


export function Post({ post }: PostProps){
    const [comments, setComments] = useState([
        'Nice comment'
    ])

    const [newCommentText, setNewCommentText] = useState('')

    const publishedDateFormat = format(post.publishedAt, "d 'de' LLLL 'às' HH:mm'h'", {
        locale: ptBR
    })

    const publishedDateRelativeToNow = formatDistanceToNow(post.publishedAt, {
        locale: ptBR,
        addSuffix: true
    })

    function handleCreateNewComment(event: FormEvent){
        event.preventDefault()

        setComments([...comments, newCommentText])
        setNewCommentText('')
    }

    function handleNewCommentChange(event: ChangeEvent<HTMLTextAreaElement>){
        event.target.setCustomValidity('')
        setNewCommentText(event.target.value)
    }

    function handleInvalidNewComment(event: InvalidEvent<HTMLTextAreaElement>){
        event.target.setCustomValidity('Please fill out this field!')
    }

    function deleteComment(commentToDelete: string){
        const commentsWithoutDeletedOne = comments.filter(comment => {
            return comment !== commentToDelete
        })

        setComments(commentsWithoutDeletedOne)
    }

    const newCommentTextIsEmpty = newCommentText.length === 0

    return(
        <article className={styles.post}>
            <header>
                {/* <div className={styles.author}>
                    <Avatar src={post.author.avatarUrl} />
                    <div className={styles.authorInfo}>
                        <strong>{post.author.name}</strong>
                        <span>{post.author.role}</span>
                    </div>
                </div> */}

                <time title={publishedDateFormat} dateTime={post.publishedAt.toISOString()}>{publishedDateRelativeToNow}</time>
            </header>

            <div className={styles.content}>
               {post.content.map(row => {
                    if(row.type === 'Paragraph'){
                        return <p key={row.content}>{row.content}</p>
                    }
                    else if(row.type === 'Link'){
                        return <p key={row.content}><a href='#'>{row.content}</a></p>
                    }
               })}
            </div>

            <form onSubmit={handleCreateNewComment} className={styles.commentSection}>
                <strong>leave your feedback</strong>
                
                <textarea name='comment'
                          placeholder="what do you think?"
                          value={newCommentText}
                          onChange={handleNewCommentChange}
                          onInvalid={handleInvalidNewComment}
                          required
                />

                <footer>
                    <button type="submit" disabled={newCommentTextIsEmpty}>Comment</button>
                </footer>
            </form>

            <div className={styles.commentList}>
                {comments.map(comment => {
                    return <Comment key={comment} content={comment} onDeleteComment={deleteComment}/>
                })}
            </div>
        </article>  
    )
}