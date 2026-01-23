import { api } from "./api";

export interface AuthorType {
    id: number;
    name: string;
    role: string;
    avatar: string;
}

export function getAuthors() {
    return api<AuthorType[]>("/Authors");
}

export function createAuthor(author: Omit<AuthorType, "id">) {
    return api<AuthorType, Omit<AuthorType, "id">>("/Authors", {
        method: "POST",
        body: author
    });
}