import type { PostType } from "../components/Post";
import { api } from "./api";

export function getPosts(){
    return api<PostType[]>("/Posts");
}

export function createPost(post: Omit<PostType, "id">){
    return api<PostType[], Omit<PostType, "id">> ("Posts", {
        method: "POST",
        body: post
    });
}